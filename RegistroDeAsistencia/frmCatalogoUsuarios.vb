Imports System.IO
Imports DPFP
Imports HuellaDigitalPersona.My
Imports MySql.Data.MySqlClient

Public Class frmCatalogoUsuarios
    Property Usuario As clsUsurioHuella
    Private Sub frmCatalogoUsuarios_Load(sender As Object, e As EventArgs) Handles Me.Load
        sCargaRoles()
        sCargaDatos()
    End Sub
    Private Sub sCargaDatos()
        dgvUsuarios.Columns.Clear()
        dgvUsuarios.DataSource = Nothing

        dgvUsuarios.DataSource = ListaUsuarios()
        dgvUsuarios.Columns(0).Visible = False
        dgvUsuarios.Columns(2).Visible = False
        dgvUsuarios.Columns(6).Visible = False
        dgvUsuarios.Columns(8).Visible = False
        dgvUsuarios.Columns(11).Visible = False
        dgvUsuarios.Columns(12).Visible = False
        dgvUsuarios.Columns(13).Visible = False
        dgvUsuarios.Columns(14).Visible = False

        Dim btn As New DataGridViewButtonColumn
        btn.HeaderText = "Administrar huella"
        btn.Text = "Agregar"
        btn.Name = "btnHuella"
        btn.UseColumnTextForButtonValue = True
        dgvUsuarios.Columns.Insert(15, btn)

        'btn = New DataGridViewButtonColumn
        'btn.HeaderText = "Administrar fotografía"
        'btn.Text = "Fotografia"
        'btn.Name = "btnFotografia"
        'btn.UseColumnTextForButtonValue = True
        'dgvUsuarios.Columns.Insert(16, btn)

    End Sub
    Private Sub sCargaRoles()
        ddlRoles.DataSource = ListaRoles()
        ddlRoles.DisplayMember = "rol"
        ddlRoles.ValueMember = "idRol"
        ddlRoles.SelectedValue = 0
    End Sub
    Private Sub dgvUsuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsuarios.CellContentClick
        Dim colName As String = dgvUsuarios.Columns(e.ColumnIndex).Name
        If colName = "btnHuella" Then
            Dim objUsuaruioActual As New clsUsurioHuella
            objUsuaruioActual.IdUsuario = dgvUsuarios.Rows(e.RowIndex).Cells("idUsuario").Value
            objUsuaruioActual.IdEmpleado = dgvUsuarios.Rows(e.RowIndex).Cells("idEmpleado").Value
            objUsuaruioActual.Nombre = dgvUsuarios.Rows(e.RowIndex).Cells("nombre").Value
            objUsuaruioActual.APaterno = dgvUsuarios.Rows(e.RowIndex).Cells("apaterno").Value
            objUsuaruioActual.AMaterno = dgvUsuarios.Rows(e.RowIndex).Cells("amaterno").Value
            objUsuaruioActual.TieneHuella = dgvUsuarios.Rows(e.RowIndex).Cells("tienehuella").Value
            Dim objAbrir As New frmCapturaHuella
            objAbrir.objUsuario = objUsuaruioActual
            objAbrir.idOperador = Usuario.IdUsuario
            objAbrir.ShowDialog()
            sCargaDatos()
        End If
        'If colName = "btnFotografia" Then
        '    Dim objUsuaruioActual As New clsUsuario
        '    objUsuaruioActual.idUsuario = dgvUsuarios.Rows(e.RowIndex).Cells("idUsuario").Value
        '    objUsuaruioActual.nombre = dgvUsuarios.Rows(e.RowIndex).Cells("nombre").Value
        '    objUsuaruioActual.apaterno = dgvUsuarios.Rows(e.RowIndex).Cells("apaterno").Value
        '    objUsuaruioActual.amaterno = dgvUsuarios.Rows(e.RowIndex).Cells("amaterno").Value
        '    Dim objAbrir As New frmCapturaHuella
        '    objAbrir.objUsuario = objUsuaruioActual
        '    objAbrir.idOperador = Usuario.IdUsuario
        '    objAbrir.ShowDialog()
        '    sCargaDatos()
        'End If
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If fValidaDatos() Then
            MessageBox.Show("Guarda usuario")
            'Dim lsCNN As New MySqlConnectionStringBuilder()
            'lsCNN.Server = MySettings.Default.BDServer
            'lsCNN.UserID = MySettings.Default.BDUsuario
            'lsCNN.Password = MySettings.Default.BDPassword
            'lsCNN.Database = MySettings.Default.BD
            'Dim objCNN As New MySqlConnection(lsCNN.ToString())
            'objCNN.Open()
            'Dim objCMD As MySqlCommand
            'objCMD = objCNN.CreateCommand()
            'objCMD.CommandText = "INSERT INTO usuario (usuario, clave, nombre, apaterno, amaterno, idrol, correo, idEstatus, ultimoCambioIdPersonal, ultimoCambioFecha) 
            '                                   VALUES (?      , ?    , ?     , ?       , ?       , ?    , ?     , ?        , ?                     , ?)"
            'objCMD.Parameters.AddWithValue("usuario", txtUsuario.Text)
            'objCMD.Parameters.AddWithValue("clave", txtClave.Text)
            'objCMD.Parameters.AddWithValue("nombre", txtNombre.Text)
            'objCMD.Parameters.AddWithValue("apaterno", txtAPaterno.Text)
            'objCMD.Parameters.AddWithValue("amaterno", txtAMaterno.Text)
            'objCMD.Parameters.AddWithValue("idrol", ddlRoles.SelectedValue)
            'objCMD.Parameters.AddWithValue("correo", txtCorreo.Text)
            'objCMD.Parameters.AddWithValue("idEstatus", 1)
            'objCMD.Parameters.AddWithValue("ultimoCambioIdPersonal", Usuario.IdUsuario)
            'objCMD.Parameters.AddWithValue("ultimoCambioFecha", DateTime.Now)
            'Try
            '    objCMD.ExecuteNonQuery()
            '    MessageBox.Show("Registro realizado")
            '    btnGuardar.Enabled = False
            'Catch ex As Exception
            '    MessageBox.Show("Error: " & ex.Message)
            'Finally
            '    objCMD.Dispose()
            '    objCNN.Close()
            '    objCNN.Dispose()
            'End Try
            sCargaDatos()
        End If
    End Sub
    Private Function fValidaDatos() As Boolean
        Dim lbDevuelve As Boolean = True
        Return lbDevuelve
    End Function
End Class