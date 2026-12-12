<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegistroLogin
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRegistroLogin))
        Me.lblNombreUsuario = New System.Windows.Forms.Label()
        Me.btnEntrada = New System.Windows.Forms.Button()
        Me.btnSalidaAComer = New System.Windows.Forms.Button()
        Me.btnRegresoComida = New System.Windows.Forms.Button()
        Me.btnSalida = New System.Windows.Forms.Button()
        Me.btnIngresar = New System.Windows.Forms.Button()
        Me.imgFoto = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblDepartamento = New System.Windows.Forms.Label()
        Me.lblCargo = New System.Windows.Forms.Label()
        Me.btnSalir = New System.Windows.Forms.Button()
        CType(Me.imgFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblNombreUsuario
        '
        Me.lblNombreUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 22.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNombreUsuario.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lblNombreUsuario.Location = New System.Drawing.Point(12, 28)
        Me.lblNombreUsuario.Name = "lblNombreUsuario"
        Me.lblNombreUsuario.Size = New System.Drawing.Size(317, 82)
        Me.lblNombreUsuario.TabIndex = 0
        Me.lblNombreUsuario.Text = "Nombre usuario"
        Me.lblNombreUsuario.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnEntrada
        '
        Me.btnEntrada.Location = New System.Drawing.Point(176, 154)
        Me.btnEntrada.Name = "btnEntrada"
        Me.btnEntrada.Size = New System.Drawing.Size(157, 38)
        Me.btnEntrada.TabIndex = 1
        Me.btnEntrada.Text = "Inicio de Jornada"
        Me.btnEntrada.UseVisualStyleBackColor = True
        '
        'btnSalidaAComer
        '
        Me.btnSalidaAComer.Location = New System.Drawing.Point(176, 198)
        Me.btnSalidaAComer.Name = "btnSalidaAComer"
        Me.btnSalidaAComer.Size = New System.Drawing.Size(157, 38)
        Me.btnSalidaAComer.TabIndex = 2
        Me.btnSalidaAComer.Text = "Salida a comer"
        Me.btnSalidaAComer.UseVisualStyleBackColor = True
        '
        'btnRegresoComida
        '
        Me.btnRegresoComida.Location = New System.Drawing.Point(176, 242)
        Me.btnRegresoComida.Name = "btnRegresoComida"
        Me.btnRegresoComida.Size = New System.Drawing.Size(157, 38)
        Me.btnRegresoComida.TabIndex = 3
        Me.btnRegresoComida.Text = "Regreso de comida"
        Me.btnRegresoComida.UseVisualStyleBackColor = True
        '
        'btnSalida
        '
        Me.btnSalida.Location = New System.Drawing.Point(176, 291)
        Me.btnSalida.Name = "btnSalida"
        Me.btnSalida.Size = New System.Drawing.Size(157, 38)
        Me.btnSalida.TabIndex = 4
        Me.btnSalida.Text = "Fin de jornada"
        Me.btnSalida.UseVisualStyleBackColor = True
        '
        'btnIngresar
        '
        Me.btnIngresar.Location = New System.Drawing.Point(12, 336)
        Me.btnIngresar.Name = "btnIngresar"
        Me.btnIngresar.Size = New System.Drawing.Size(158, 38)
        Me.btnIngresar.TabIndex = 5
        Me.btnIngresar.Text = "Panel de administración"
        Me.btnIngresar.UseVisualStyleBackColor = True
        Me.btnIngresar.Visible = False
        '
        'imgFoto
        '
        Me.imgFoto.Location = New System.Drawing.Point(13, 155)
        Me.imgFoto.Name = "imgFoto"
        Me.imgFoto.Size = New System.Drawing.Size(157, 175)
        Me.imgFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imgFoto.TabIndex = 6
        Me.imgFoto.TabStop = False
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(317, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Bienvenido"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Label2.Location = New System.Drawing.Point(13, 110)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(157, 20)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Departamento"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(176, 110)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(157, 20)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Puesto"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblDepartamento
        '
        Me.lblDepartamento.Location = New System.Drawing.Point(13, 123)
        Me.lblDepartamento.Name = "lblDepartamento"
        Me.lblDepartamento.Size = New System.Drawing.Size(157, 26)
        Me.lblDepartamento.TabIndex = 7
        Me.lblDepartamento.Text = "Departamento"
        Me.lblDepartamento.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblCargo
        '
        Me.lblCargo.Location = New System.Drawing.Point(176, 123)
        Me.lblCargo.Name = "lblCargo"
        Me.lblCargo.Size = New System.Drawing.Size(157, 26)
        Me.lblCargo.TabIndex = 7
        Me.lblCargo.Text = "Puesto"
        Me.lblCargo.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(176, 335)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(157, 38)
        Me.btnSalir.TabIndex = 8
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'frmRegistroLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(341, 383)
        Me.ControlBox = False
        Me.Controls.Add(Me.lblNombreUsuario)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.lblCargo)
        Me.Controls.Add(Me.lblDepartamento)
        Me.Controls.Add(Me.imgFoto)
        Me.Controls.Add(Me.btnIngresar)
        Me.Controls.Add(Me.btnSalida)
        Me.Controls.Add(Me.btnRegresoComida)
        Me.Controls.Add(Me.btnSalidaAComer)
        Me.Controls.Add(Me.btnEntrada)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmRegistroLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registro de asistencia"
        CType(Me.imgFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblNombreUsuario As Label
    Friend WithEvents btnEntrada As Button
    Friend WithEvents btnSalidaAComer As Button
    Friend WithEvents btnRegresoComida As Button
    Friend WithEvents btnSalida As Button
    Friend WithEvents btnIngresar As Button
    Friend WithEvents imgFoto As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblDepartamento As Label
    Friend WithEvents lblCargo As Label
    Friend WithEvents btnSalir As Button
End Class
