<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormInicio
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlCardInicio = New System.Windows.Forms.Panel()
        Me.picLogoInicio = New System.Windows.Forms.PictureBox()
        Me.lblTituloInicio = New System.Windows.Forms.Label()
        Me.lblSubtituloInicio = New System.Windows.Forms.Label()
        Me.btnIrReportes = New System.Windows.Forms.Button()
        Me.btnIrCiudadanos = New System.Windows.Forms.Button()
        Me.btnIrAcciones = New System.Windows.Forms.Button()
        Me.btnSalirInicio = New System.Windows.Forms.Button()
        Me.pnlCardInicio.SuspendLayout()
        CType(Me.picLogoInicio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlCardInicio
        '
        Me.pnlCardInicio.Controls.Add(Me.picLogoInicio)
        Me.pnlCardInicio.Controls.Add(Me.lblTituloInicio)
        Me.pnlCardInicio.Controls.Add(Me.lblSubtituloInicio)
        Me.pnlCardInicio.Controls.Add(Me.btnIrReportes)
        Me.pnlCardInicio.Controls.Add(Me.btnIrCiudadanos)
        Me.pnlCardInicio.Controls.Add(Me.btnIrAcciones)
        Me.pnlCardInicio.Controls.Add(Me.btnSalirInicio)
        Me.pnlCardInicio.Location = New System.Drawing.Point(80, 32)
        Me.pnlCardInicio.Name = "pnlCardInicio"
        Me.pnlCardInicio.Size = New System.Drawing.Size(580, 446)
        Me.pnlCardInicio.TabIndex = 0
        '
        'picLogoInicio
        '
        Me.picLogoInicio.Location = New System.Drawing.Point(225, 18)
        Me.picLogoInicio.Name = "picLogoInicio"
        Me.picLogoInicio.Size = New System.Drawing.Size(130, 112)
        Me.picLogoInicio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogoInicio.TabIndex = 0
        Me.picLogoInicio.TabStop = False
        '
        'lblTituloInicio
        '
        Me.lblTituloInicio.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTituloInicio.Location = New System.Drawing.Point(30, 136)
        Me.lblTituloInicio.Name = "lblTituloInicio"
        Me.lblTituloInicio.Size = New System.Drawing.Size(520, 38)
        Me.lblTituloInicio.TabIndex = 1
        Me.lblTituloInicio.Text = "Seguridad Comunitaria"
        Me.lblTituloInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSubtituloInicio
        '
        Me.lblSubtituloInicio.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lblSubtituloInicio.Location = New System.Drawing.Point(40, 176)
        Me.lblSubtituloInicio.Name = "lblSubtituloInicio"
        Me.lblSubtituloInicio.Size = New System.Drawing.Size(500, 26)
        Me.lblSubtituloInicio.TabIndex = 2
        Me.lblSubtituloInicio.Text = "Selecciona el módulo que deseas abrir"
        Me.lblSubtituloInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnIrReportes
        '
        Me.btnIrReportes.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnIrReportes.Location = New System.Drawing.Point(155, 216)
        Me.btnIrReportes.Name = "btnIrReportes"
        Me.btnIrReportes.Size = New System.Drawing.Size(270, 42)
        Me.btnIrReportes.TabIndex = 3
        Me.btnIrReportes.Text = "Registro de Reportes"
        Me.btnIrReportes.UseVisualStyleBackColor = True
        '
        'btnIrCiudadanos
        '
        Me.btnIrCiudadanos.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnIrCiudadanos.Location = New System.Drawing.Point(155, 268)
        Me.btnIrCiudadanos.Name = "btnIrCiudadanos"
        Me.btnIrCiudadanos.Size = New System.Drawing.Size(270, 42)
        Me.btnIrCiudadanos.TabIndex = 4
        Me.btnIrCiudadanos.Text = "Registro de Ciudadanos"
        Me.btnIrCiudadanos.UseVisualStyleBackColor = True
        '
        'btnIrAcciones
        '
        Me.btnIrAcciones.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnIrAcciones.Location = New System.Drawing.Point(155, 320)
        Me.btnIrAcciones.Name = "btnIrAcciones"
        Me.btnIrAcciones.Size = New System.Drawing.Size(270, 42)
        Me.btnIrAcciones.TabIndex = 5
        Me.btnIrAcciones.Text = "Acciones Preventivas"
        Me.btnIrAcciones.UseVisualStyleBackColor = True
        '
        'btnSalirInicio
        '
        Me.btnSalirInicio.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnSalirInicio.Location = New System.Drawing.Point(215, 378)
        Me.btnSalirInicio.Name = "btnSalirInicio"
        Me.btnSalirInicio.Size = New System.Drawing.Size(150, 36)
        Me.btnSalirInicio.TabIndex = 6
        Me.btnSalirInicio.Text = "Salir"
        Me.btnSalirInicio.UseVisualStyleBackColor = True
        '
        'FormInicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 510)
        Me.Controls.Add(Me.pnlCardInicio)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FormInicio"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inicio - Seguridad Comunitaria"
        Me.pnlCardInicio.ResumeLayout(False)
        CType(Me.picLogoInicio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCardInicio As System.Windows.Forms.Panel
    Friend WithEvents picLogoInicio As System.Windows.Forms.PictureBox
    Friend WithEvents lblTituloInicio As System.Windows.Forms.Label
    Friend WithEvents lblSubtituloInicio As System.Windows.Forms.Label
    Friend WithEvents btnIrReportes As System.Windows.Forms.Button
    Friend WithEvents btnIrCiudadanos As System.Windows.Forms.Button
    Friend WithEvents btnIrAcciones As System.Windows.Forms.Button
    Friend WithEvents btnSalirInicio As System.Windows.Forms.Button
End Class
