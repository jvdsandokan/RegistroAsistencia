Public Class frmPrincipal
    Public Property Usuario As clsUsurioHuella
    Private Sub mpSalir_Click(sender As Object, e As EventArgs) Handles mpSalir.Click
        Close()
    End Sub

    Private Sub mpCatalogoUsuarios_Click(sender As Object, e As EventArgs) Handles mpCatalogoUsuarios.Click
        Dim objAbrir As New frmCatalogoUsuarios
        objAbrir.MdiParent = Me
        objAbrir.Usuario = Usuario
        objAbrir.Show()
    End Sub

    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUsuarioActivo.Text = ""
        lblUsuarioActivo.Text = String.Format("Usuario: {0} {1} {2}", Usuario.Nombre, Usuario.APaterno, Usuario.AMaterno)
    End Sub
End Class