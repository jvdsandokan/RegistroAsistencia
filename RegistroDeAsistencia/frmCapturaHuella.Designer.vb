<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCapturaHuella
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.imgHuella = New System.Windows.Forms.PictureBox()
        Me.vecesDedo = New System.Windows.Forms.Label()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.lblTituloHuella = New System.Windows.Forms.Label()
        Me.btnCerrar = New System.Windows.Forms.Button()
        CType(Me.imgHuella, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imgHuella
        '
        Me.imgHuella.Location = New System.Drawing.Point(35, 139)
        Me.imgHuella.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.imgHuella.Name = "imgHuella"
        Me.imgHuella.Size = New System.Drawing.Size(225, 244)
        Me.imgHuella.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.imgHuella.TabIndex = 0
        Me.imgHuella.TabStop = False
        '
        'vecesDedo
        '
        Me.vecesDedo.AutoSize = True
        Me.vecesDedo.Location = New System.Drawing.Point(33, 113)
        Me.vecesDedo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.vecesDedo.Name = "vecesDedo"
        Me.vecesDedo.Size = New System.Drawing.Size(188, 13)
        Me.vecesDedo.TabIndex = 1
        Me.vecesDedo.Text = "Toque el lector para validar su acceso"
        '
        'btnGuardar
        '
        Me.btnGuardar.Enabled = False
        Me.btnGuardar.Location = New System.Drawing.Point(172, 77)
        Me.btnGuardar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(88, 26)
        Me.btnGuardar.TabIndex = 2
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'lblTituloHuella
        '
        Me.lblTituloHuella.Location = New System.Drawing.Point(9, 7)
        Me.lblTituloHuella.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTituloHuella.Name = "lblTituloHuella"
        Me.lblTituloHuella.Size = New System.Drawing.Size(284, 62)
        Me.lblTituloHuella.TabIndex = 3
        Me.lblTituloHuella.Text = "lblTituloHuella"
        '
        'btnCerrar
        '
        Me.btnCerrar.Location = New System.Drawing.Point(35, 77)
        Me.btnCerrar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(88, 26)
        Me.btnCerrar.TabIndex = 4
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.UseVisualStyleBackColor = True
        '
        'frmCapturaHuella
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(304, 389)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnCerrar)
        Me.Controls.Add(Me.lblTituloHuella)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.vecesDedo)
        Me.Controls.Add(Me.imgHuella)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCapturaHuella"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Administración de huella"
        CType(Me.imgHuella, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents imgHuella As PictureBox
    Friend WithEvents vecesDedo As Label
    Friend WithEvents btnGuardar As Button
    Friend WithEvents lblTituloHuella As Label
    Friend WithEvents btnCerrar As Button
End Class
