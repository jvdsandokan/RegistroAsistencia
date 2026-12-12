Imports System.ComponentModel
Imports System.Threading
Imports DPFP
Imports DPFP.Capture
Imports DPFP.Processing

Public Class frmCapturaHuella
    Implements DPFP.Capture.EventHandler

    Private Captura As Capture
    Private Enroller As Enrollment
    Private template As Template

    Private ReadOnly Convertidor As New SampleConversion()
    Private ReadOnly Extractor As New FeatureExtraction()

    ' Bandera para bloquear eventos tardíos del lector al cerrar o terminar
    Private _cerrando As Boolean = False

    Public Property objUsuario As clsUsurioHuella
    Public Property idOperador As Int32

#Region "Ciclo de vida del Formulario"

    Private Sub frmCapturaHuella_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _cerrando = False

        If objUsuario Is Nothing Then
            MessageBox.Show("No se proporcionó información del usuario.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Close()
            Return
        End If

        btnGuardar.Enabled = False
        Dim nombreCompleto = $"{objUsuario.Nombre} {objUsuario.APaterno} {objUsuario.AMaterno}".Trim()

        If objUsuario.TieneHuella Then
            btnGuardar.Text = "Actualizar huella"
            lblTituloHuella.Text = $"Actualización de huella para {nombreCompleto}"
        Else
            btnGuardar.Text = "Registrar huella"
            lblTituloHuella.Text = $"Registro de huella para {nombreCompleto}"
        End If

        If InicializarCaptura() Then
            IniciarCaptura()
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        _cerrando = True
        LiberarCaptura()
        MyBase.OnFormClosing(e)
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Close()
    End Sub

#End Region

#Region "Control del Lector Biométrico"

    Private Function InicializarCaptura() As Boolean
        Try
            LiberarCaptura()
            Captura = New Capture()

            If Captura Is Nothing Then
                MessageBox.Show("No se pudo inicializar el lector de huellas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If

            Captura.EventHandler = Me
            Enroller = New Enrollment()
            ActualizarEstadoUI($"Necesitas pasar el dedo {Enroller.FeaturesNeeded} veces", False)
            Return True

        Catch ex As Exception
            MessageBox.Show($"Error al inicializar el lector: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub IniciarCaptura()
        If _cerrando Then Return
        Try
            Captura?.StartCapture()
        Catch ex As Exception
            ActualizarEstadoUI($"Error al iniciar captura: {ex.Message}", False)
        End Try
    End Sub

    Private Sub DetenerCaptura()
        Try
            Captura?.StopCapture()
        Catch
            ' Ignorar si ya estaba detenido
        End Try
    End Sub

    Private Sub LiberarCaptura()
        DetenerCaptura()
        If Captura IsNot Nothing Then
            Try
                Captura.EventHandler = Nothing
                Captura.Dispose()
            Catch
            Finally
                Captura = Nothing
            End Try
        End If

        If imgHuella IsNot Nothing AndAlso Not imgHuella.IsDisposed AndAlso imgHuella.Image IsNot Nothing Then
            imgHuella.Image.Dispose()
            imgHuella.Image = Nothing
        End If
    End Sub

#End Region

#Region "Procesamiento de Huella"

    Private Function ConvertirSampleToImagen(ByVal Sample As Sample) As Bitmap
        If _cerrando OrElse Sample Is Nothing Then Return Nothing
        Dim mapaBits As Bitmap = Nothing
        Convertidor.ConvertToPicture(Sample, mapaBits)
        Return mapaBits
    End Function

    Private Function ExtraerCaracteristicas(ByVal Sample As Sample, ByVal Purpose As DataPurpose) As FeatureSet
        If _cerrando OrElse Sample Is Nothing Then Return Nothing
        Dim feedback As CaptureFeedback = CaptureFeedback.None
        Dim caracteristicas As New FeatureSet()
        Extractor.CreateFeatureSet(Sample, Purpose, feedback, caracteristicas)

        Return If(feedback = CaptureFeedback.Good, caracteristicas, Nothing)
    End Function

    Private Sub Procesar(ByVal Sample As Sample)
        If _cerrando OrElse Enroller Is Nothing Then Return

        Dim caracteristicas As FeatureSet = ExtraerCaracteristicas(Sample, DataPurpose.Enrollment)

        If caracteristicas Is Nothing Then
            ActualizarEstadoUI("Calidad de lectura baja. Intenta colocar el dedo nuevamente.", False)
            Return
        End If

        Try
            Enroller.AddFeatures(caracteristicas)
        Catch ex As Exception
            ActualizarEstadoUI($"Error al procesar muestra: {ex.Message}", False)
            Return
        End Try

        Select Case Enroller.TemplateStatus
            Case Enrollment.Status.Ready
                template = Enroller.Template
                ' Detener la captura en el hilo de la UI para no bloquear el hilo del SDK
                EjecutarEnUI(Sub()
                                 DetenerCaptura()
                                 vecesDedo.Text = "Huella capturada correctamente. Lista para guardar."
                                 btnGuardar.Enabled = True
                             End Sub)

            Case Enrollment.Status.Failed
                Enroller.Clear()
                template = Nothing
                EjecutarEnUI(Sub()
                                 DetenerCaptura()
                                 vecesDedo.Text = $"Falló el registro. Pasa el dedo {Enroller.FeaturesNeeded} veces nuevamente."
                                 btnGuardar.Enabled = False
                                 IniciarCaptura()
                             End Sub)

            Case Else
                Dim faltantes = Enroller.FeaturesNeeded
                ActualizarEstadoUI($"Necesitas pasar el dedo {faltantes} veces", False)
        End Select
    End Sub

#End Region

#Region "Actualización Segura de Interfaz (Thread-Safe)"

    Private Sub EjecutarEnUI(accion As Action)
        If _cerrando OrElse Me.IsDisposed OrElse Me.Disposing OrElse Not Me.IsHandleCreated Then Return

        Try
            If Me.InvokeRequired Then
                Me.BeginInvoke(Sub()
                                   If Not _cerrando AndAlso Not Me.IsDisposed AndAlso Not Me.Disposing Then
                                       accion()
                                   End If
                               End Sub)
            Else
                accion()
            End If
        Catch ex As ObjectDisposedException
            ' El formulario se cerró justo durante la invocación; ignorar de forma segura
        Catch ex As InvalidOperationException
            ' El handle de la ventana ya no existe; ignorar de forma segura
        End Try
    End Sub

    Private Sub ActualizarImagen(ByVal nuevaImagen As Bitmap)
        If nuevaImagen Is Nothing Then Return

        If _cerrando OrElse Me.IsDisposed OrElse Not Me.IsHandleCreated Then
            nuevaImagen.Dispose()
            Return
        End If

        EjecutarEnUI(Sub()
                         If imgHuella.IsDisposed Then
                             nuevaImagen.Dispose()
                             Return
                         End If
                         Dim imagenAnterior = imgHuella.Image
                         imgHuella.Image = nuevaImagen
                         imagenAnterior?.Dispose()
                     End Sub)
    End Sub

    Private Sub ActualizarEstadoUI(ByVal mensaje As String, ByVal habilitarGuardar As Boolean)
        EjecutarEnUI(Sub()
                         vecesDedo.Text = mensaje
                         btnGuardar.Enabled = habilitarGuardar
                     End Sub)
    End Sub

#End Region

#Region "Eventos del SDK DigitalPersona"

    Public Sub OnComplete(Capture As Object, ReaderSerialNumber As String, Sample As Sample) Implements DPFP.Capture.EventHandler.OnComplete
        If _cerrando Then Return

        ' 1. Procesar características primero mientras el Sample está intacto
        Procesar(Sample)

        ' 2. Convertir a imagen después
        If Not _cerrando Then
            ActualizarImagen(ConvertirSampleToImagen(Sample))
        End If
    End Sub

    Public Sub OnFingerGone(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerGone
    End Sub

    Public Sub OnFingerTouch(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnFingerTouch
    End Sub

    Public Sub OnReaderConnect(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderConnect
        ActualizarEstadoUI("Lector conectado.", btnGuardar.Enabled)
    End Sub

    Public Sub OnReaderDisconnect(Capture As Object, ReaderSerialNumber As String) Implements DPFP.Capture.EventHandler.OnReaderDisconnect
        ActualizarEstadoUI("Lector desconectado. Verifica la conexión.", False)
    End Sub

    Public Sub OnSampleQuality(Capture As Object, ReaderSerialNumber As String, CaptureFeedback As CaptureFeedback) Implements DPFP.Capture.EventHandler.OnSampleQuality
    End Sub

#End Region

#Region "Guardado en Base de Datos"

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If template Is Nothing Then
            MessageBox.Show("Aún no se ha completado la captura de la huella.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        btnGuardar.Enabled = False
        Try
            objUsuario.huella = template.Bytes
            Dim resultado As String = AgregaHuella(objUsuario)
            MessageBox.Show(resultado, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            If Not resultado.StartsWith("Error", StringComparison.OrdinalIgnoreCase) Then
                DialogResult = DialogResult.OK
                Close()
            Else
                btnGuardar.Enabled = True
            End If
        Catch ex As Exception
            btnGuardar.Enabled = True
            MessageBox.Show($"Error al guardar la huella: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region
End Class