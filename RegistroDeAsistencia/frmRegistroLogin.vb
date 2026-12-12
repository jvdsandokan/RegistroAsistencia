Imports System.IO
Public Class frmRegistroLogin
    Dim Empleado As clsUsurioHuella
    Private Sub frmRegistroLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AutenticarUsuario()
    End Sub
    Private Sub AutenticarUsuario()
        Me.Hide()
        lblNombreUsuario.Text = ""
        lblDepartamento.Text = ""
        lblCargo.Text = ""
        btnIngresar.Visible = False
        Empleado = Nothing
        Using objAbrir As New frmValidaAcceso()
            If objAbrir.ShowDialog() <> DialogResult.OK Then
                Application.Exit()
                Return
            End If
            Empleado = objAbrir.Usuario
        End Using
        If Empleado.IdTipo = 1 Then
            btnIngresar.Visible = True
        End If
        lblNombreUsuario.Text = String.Format("{0} {1} {2}", Empleado.Nombre, Empleado.APaterno, Empleado.AMaterno)
        lblDepartamento.Text = Empleado.Departamento
        lblCargo.Text = Empleado.Puesto
        Dim lsFoto As String = Path.Combine(My.Settings.DirImagenes, "NoAsignada.jpg")
        If Empleado.Foto Then
            Dim lsArchivo As String = Path.Combine(My.Settings.DirImagenes, String.Format("FotoEmpleado{0}.jpg", Empleado.IdUsuario.ToString("000000")))
            If File.Exists(lsArchivo) Then
                lsFoto = lsArchivo
            End If
        End If
        If File.Exists(lsFoto) Then
            Using fs As New FileStream(lsFoto, FileMode.Open, FileAccess.Read)
                imgFoto.Image = Image.FromStream(fs)
            End Using
        End If
        Me.Show()
    End Sub
    Private Sub btnEntrada_Click(sender As Object, e As EventArgs) Handles btnEntrada.Click
        MessageBox.Show(RegistraMovimiento(Empleado.IdEmpleado, 1), "Registro de asistencia")
    End Sub
    Private Sub btnSalidaAComer_Click(sender As Object, e As EventArgs) Handles btnSalidaAComer.Click
        MessageBox.Show(RegistraMovimiento(Empleado.IdEmpleado, 2), "Registro de asistencia")
    End Sub
    Private Sub btnRegresoComida_Click(sender As Object, e As EventArgs) Handles btnRegresoComida.Click
        MessageBox.Show(RegistraMovimiento(Empleado.IdEmpleado, 3), "Registro de asistencia")
    End Sub
    Private Sub btnSalida_Click(sender As Object, e As EventArgs) Handles btnSalida.Click
        MessageBox.Show(RegistraMovimiento(Empleado.IdEmpleado, 4), "Registro de asistencia")
    End Sub
    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Me.Hide()
        Using objAbrir As New frmPrincipal()
            objAbrir.Usuario = Empleado
            objAbrir.ShowDialog()
        End Using
        AutenticarUsuario()
    End Sub
    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        AutenticarUsuario()
    End Sub
End Class