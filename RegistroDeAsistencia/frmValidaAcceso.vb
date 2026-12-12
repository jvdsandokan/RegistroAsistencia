Imports System.ComponentModel
Imports System.IO
Imports DPFP
Imports DPFP.Capture
Imports DPFP.Processing
Imports JVDSandokan.My

Public Class frmValidaAcceso
    Implements EventHandler
    Private template As Template
    Private captura As Capture
    Private verificador As Verification.Verification
    Public Property Usuario As clsUsurioHuella = Nothing
    Protected Overridable Sub Init()
        Try
            captura = New Capture()
            If captura IsNot Nothing Then
                captura.EventHandler = Me
                verificador = New Verification.Verification()
                template = New Template()
                lblConcedido.Text = ""
            Else
                MessageBox.Show("No se pudo instanciar la captura")
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo inicializar la captura: " & ex.Message)
        End Try
    End Sub
    Protected Sub iniciarCaptura()
        If captura IsNot Nothing Then
            Try
                captura.StartCapture()
            Catch ex As Exception
                MessageBox.Show("No se pudo iniciar la captura: " & ex.Message)
            End Try
        End If
    End Sub
    Protected Sub liberarCaptura()
        If captura IsNot Nothing Then
            Try
                captura.StopCapture()
                captura.EventHandler = Nothing
                captura.Dispose()
            Catch
                ' Ignorar si el lector ya estaba detenido
            Finally
                captura = Nothing
            End Try
        End If
    End Sub
    Public Sub OnComplete(Capture As Object, ReaderSerialNumber As String, Sample As Sample) Implements EventHandler.OnComplete
        Dim caracteristicas As FeatureSet = extraerCaracterisiticas(Sample, DataPurpose.Verification)
        If caracteristicas Is Nothing Then Exit Sub
        Dim result As New Verification.Verification.Result()
        Dim lstHuellas As List(Of clsUsurioHuella) = ListaHuellas()
        Dim encontrado As clsUsurioHuella = Nothing
        For Each objUsuario In lstHuellas
            Using memoria As New MemoryStream(CType(objUsuario.huella, Byte()))
                template.DeSerialize(memoria.ToArray())
            End Using

            Try
                verificador.Verify(caracteristicas, template, result)
                If result.Verified Then
                    encontrado = objUsuario
                    Exit For
                End If
            Catch ex As Exception
                ' Evitar lanzar excepciones no controladas en el hilo secundario
            End Try
        Next
        ' BeginInvoke evita el deadlock con el hilo de captura
        Me.BeginInvoke(Sub()
                           If encontrado Is Nothing Then
                               MessageBox.Show("Huella no identificada")
                           Else
                               Usuario = encontrado
                               liberarCaptura()
                               Me.DialogResult = DialogResult.OK
                           End If
                       End Sub)
    End Sub
    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim objUsuario As clsUsurioHuella = BdSqlServer.fValidaAccesoXClave(txtUsuario.Text, txtClave.Text)
        If objUsuario IsNot Nothing AndAlso objUsuario.IdUsuario > 0 Then
            liberarCaptura()
            Usuario = objUsuario
            Me.DialogResult = DialogResult.OK
        Else
            MessageBox.Show("Usuario o contraseña inválidos")
        End If
    End Sub
    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        liberarCaptura()
        Me.DialogResult = DialogResult.Cancel
    End Sub
    Private Sub frmValidaAcceso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Init()
        iniciarCaptura()
        Dim rutaLogo As String = Path.Combine(MySettings.Default.DirImagenes, "Logo.jpg")
        If File.Exists(rutaLogo) Then
            Using fs As New FileStream(rutaLogo, FileMode.Open, FileAccess.Read)
                imgLogo.Image = Image.FromStream(fs)
            End Using
        End If
    End Sub
    Private Sub frmValidaAcceso_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        liberarCaptura()
    End Sub
    Protected Function extraerCaracterisiticas(ByVal Sample As Sample, ByVal Purpose As DataPurpose) As FeatureSet
        Dim extractor As New FeatureExtraction()
        Dim alimentacion As CaptureFeedback = CaptureFeedback.None
        Dim caracteristicas As New FeatureSet()
        extractor.CreateFeatureSet(Sample, Purpose, alimentacion, caracteristicas)
        If alimentacion = CaptureFeedback.Good Then
            Return caracteristicas
        End If
        Return Nothing
    End Function
    Public Sub OnFingerGone(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnFingerGone
    End Sub
    Public Sub OnFingerTouch(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnFingerTouch
    End Sub
    Public Sub OnReaderConnect(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnReaderConnect
    End Sub
    Public Sub OnReaderDisconnect(Capture As Object, ReaderSerialNumber As String) Implements EventHandler.OnReaderDisconnect
    End Sub
    Public Sub OnSampleQuality(Capture As Object, ReaderSerialNumber As String, CaptureFeedback As CaptureFeedback) Implements EventHandler.OnSampleQuality
    End Sub
End Class