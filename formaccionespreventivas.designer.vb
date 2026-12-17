<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAccionesPreventivas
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
        Me.pnlTopBar = New System.Windows.Forms.Panel()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.btnNavReportes = New System.Windows.Forms.Button()
        Me.btnNavCiudadanos = New System.Windows.Forms.Button()
        Me.btnNavAcciones = New System.Windows.Forms.Button()
        Me.btnVolverInicio = New System.Windows.Forms.Button()
        Me.pnlCardCampos = New System.Windows.Forms.Panel()
        Me.lblIdAccion = New System.Windows.Forms.Label()
        Me.txtIdAccion = New System.Windows.Forms.TextBox()
        Me.lblNombreAccion = New System.Windows.Forms.Label()
        Me.txtNombreAccion = New System.Windows.Forms.TextBox()
        Me.lblResponsable = New System.Windows.Forms.Label()
        Me.txtResponsable = New System.Windows.Forms.TextBox()
        Me.lblFechaAccion = New System.Windows.Forms.Label()
        Me.txtFechaAccion = New System.Windows.Forms.TextBox()
        Me.lblUbicacionAccion = New System.Windows.Forms.Label()
        Me.txtUbicacionAccion = New System.Windows.Forms.TextBox()
        Me.lblResultado = New System.Windows.Forms.Label()
        Me.txtResultado = New System.Windows.Forms.TextBox()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.dgvAcciones = New System.Windows.Forms.DataGridView()
        Me.pnlTopBar.SuspendLayout()
        Me.pnlCardCampos.SuspendLayout()
        CType(Me.dgvAcciones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTopBar
        '
        Me.pnlTopBar.Controls.Add(Me.lblTitulo)
        Me.pnlTopBar.Controls.Add(Me.btnNavReportes)
        Me.pnlTopBar.Controls.Add(Me.btnNavCiudadanos)
        Me.pnlTopBar.Controls.Add(Me.btnNavAcciones)
        Me.pnlTopBar.Controls.Add(Me.btnVolverInicio)
        Me.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopBar.Location = New System.Drawing.Point(0, 0)
        Me.pnlTopBar.Name = "pnlTopBar"
        Me.pnlTopBar.Size = New System.Drawing.Size(960, 66)
        Me.pnlTopBar.TabIndex = 0
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitulo.Location = New System.Drawing.Point(20, 19)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(226, 25)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Acciones Preventivas"
        '
        'btnNavReportes
        '
        Me.btnNavReportes.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavReportes.Location = New System.Drawing.Point(360, 15)
        Me.btnNavReportes.Name = "btnNavReportes"
        Me.btnNavReportes.Size = New System.Drawing.Size(125, 36)
        Me.btnNavReportes.TabIndex = 1
        Me.btnNavReportes.Text = "Reportes"
        Me.btnNavReportes.UseVisualStyleBackColor = True
        '
        'btnNavCiudadanos
        '
        Me.btnNavCiudadanos.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavCiudadanos.Location = New System.Drawing.Point(496, 15)
        Me.btnNavCiudadanos.Name = "btnNavCiudadanos"
        Me.btnNavCiudadanos.Size = New System.Drawing.Size(125, 36)
        Me.btnNavCiudadanos.TabIndex = 2
        Me.btnNavCiudadanos.Text = "Ciudadanos"
        Me.btnNavCiudadanos.UseVisualStyleBackColor = True
        '
        'btnNavAcciones
        '
        Me.btnNavAcciones.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNavAcciones.Location = New System.Drawing.Point(632, 15)
        Me.btnNavAcciones.Name = "btnNavAcciones"
        Me.btnNavAcciones.Size = New System.Drawing.Size(150, 36)
        Me.btnNavAcciones.TabIndex = 3
        Me.btnNavAcciones.Text = "Acciones Preventivas"
        Me.btnNavAcciones.UseVisualStyleBackColor = True
        '
        'btnVolverInicio
        '
        Me.btnVolverInicio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnVolverInicio.Location = New System.Drawing.Point(824, 17)
        Me.btnVolverInicio.Name = "btnVolverInicio"
        Me.btnVolverInicio.Size = New System.Drawing.Size(112, 32)
        Me.btnVolverInicio.TabIndex = 4
        Me.btnVolverInicio.Text = "Inicio"
        Me.btnVolverInicio.UseVisualStyleBackColor = True
        '
        'pnlCardCampos
        '
        Me.pnlCardCampos.Controls.Add(Me.lblIdAccion)
        Me.pnlCardCampos.Controls.Add(Me.txtIdAccion)
        Me.pnlCardCampos.Controls.Add(Me.lblNombreAccion)
        Me.pnlCardCampos.Controls.Add(Me.txtNombreAccion)
        Me.pnlCardCampos.Controls.Add(Me.lblResponsable)
        Me.pnlCardCampos.Controls.Add(Me.txtResponsable)
        Me.pnlCardCampos.Controls.Add(Me.lblFechaAccion)
        Me.pnlCardCampos.Controls.Add(Me.txtFechaAccion)
        Me.pnlCardCampos.Controls.Add(Me.lblUbicacionAccion)
        Me.pnlCardCampos.Controls.Add(Me.txtUbicacionAccion)
        Me.pnlCardCampos.Controls.Add(Me.lblResultado)
        Me.pnlCardCampos.Controls.Add(Me.txtResultado)
        Me.pnlCardCampos.Location = New System.Drawing.Point(24, 82)
        Me.pnlCardCampos.Name = "pnlCardCampos"
        Me.pnlCardCampos.Size = New System.Drawing.Size(912, 130)
        Me.pnlCardCampos.TabIndex = 1
        '
        'lblIdAccion
        '
        Me.lblIdAccion.AutoSize = True
        Me.lblIdAccion.Location = New System.Drawing.Point(20, 14)
        Me.lblIdAccion.Name = "lblIdAccion"
        Me.lblIdAccion.Size = New System.Drawing.Size(18, 15)
        Me.lblIdAccion.TabIndex = 0
        Me.lblIdAccion.Text = "ID"
        '
        'txtIdAccion
        '
        Me.txtIdAccion.Location = New System.Drawing.Point(20, 34)
        Me.txtIdAccion.Name = "txtIdAccion"
        Me.txtIdAccion.Size = New System.Drawing.Size(265, 23)
        Me.txtIdAccion.TabIndex = 1
        '
        'lblNombreAccion
        '
        Me.lblNombreAccion.AutoSize = True
        Me.lblNombreAccion.Location = New System.Drawing.Point(320, 14)
        Me.lblNombreAccion.Name = "lblNombreAccion"
        Me.lblNombreAccion.Size = New System.Drawing.Size(124, 15)
        Me.lblNombreAccion.TabIndex = 2
        Me.lblNombreAccion.Text = "NOMBRE_DE_ACCION"
        '
        'txtNombreAccion
        '
        Me.txtNombreAccion.Location = New System.Drawing.Point(320, 34)
        Me.txtNombreAccion.Name = "txtNombreAccion"
        Me.txtNombreAccion.Size = New System.Drawing.Size(265, 23)
        Me.txtNombreAccion.TabIndex = 3
        '
        'lblResponsable
        '
        Me.lblResponsable.AutoSize = True
        Me.lblResponsable.Location = New System.Drawing.Point(620, 14)
        Me.lblResponsable.Name = "lblResponsable"
        Me.lblResponsable.Size = New System.Drawing.Size(87, 15)
        Me.lblResponsable.TabIndex = 4
        Me.lblResponsable.Text = "RESPONSABLE"
        '
        'txtResponsable
        '
        Me.txtResponsable.Location = New System.Drawing.Point(620, 34)
        Me.txtResponsable.Name = "txtResponsable"
        Me.txtResponsable.Size = New System.Drawing.Size(265, 23)
        Me.txtResponsable.TabIndex = 5
        '
        'lblFechaAccion
        '
        Me.lblFechaAccion.AutoSize = True
        Me.lblFechaAccion.Location = New System.Drawing.Point(20, 72)
        Me.lblFechaAccion.Name = "lblFechaAccion"
        Me.lblFechaAccion.Size = New System.Drawing.Size(43, 15)
        Me.lblFechaAccion.TabIndex = 6
        Me.lblFechaAccion.Text = "FECHA"
        '
        'txtFechaAccion
        '
        Me.txtFechaAccion.Location = New System.Drawing.Point(20, 92)
        Me.txtFechaAccion.Name = "txtFechaAccion"
        Me.txtFechaAccion.Size = New System.Drawing.Size(265, 23)
        Me.txtFechaAccion.TabIndex = 7
        '
        'lblUbicacionAccion
        '
        Me.lblUbicacionAccion.AutoSize = True
        Me.lblUbicacionAccion.Location = New System.Drawing.Point(320, 72)
        Me.lblUbicacionAccion.Name = "lblUbicacionAccion"
        Me.lblUbicacionAccion.Size = New System.Drawing.Size(70, 15)
        Me.lblUbicacionAccion.TabIndex = 8
        Me.lblUbicacionAccion.Text = "UBICACION"
        '
        'txtUbicacionAccion
        '
        Me.txtUbicacionAccion.Location = New System.Drawing.Point(320, 92)
        Me.txtUbicacionAccion.Name = "txtUbicacionAccion"
        Me.txtUbicacionAccion.Size = New System.Drawing.Size(265, 23)
        Me.txtUbicacionAccion.TabIndex = 9
        '
        'lblResultado
        '
        Me.lblResultado.AutoSize = True
        Me.lblResultado.Location = New System.Drawing.Point(620, 72)
        Me.lblResultado.Name = "lblResultado"
        Me.lblResultado.Size = New System.Drawing.Size(70, 15)
        Me.lblResultado.TabIndex = 10
        Me.lblResultado.Text = "RESULTADO"
        '
        'txtResultado
        '
        Me.txtResultado.Location = New System.Drawing.Point(620, 92)
        Me.txtResultado.Name = "txtResultado"
        Me.txtResultado.Size = New System.Drawing.Size(265, 23)
        Me.txtResultado.TabIndex = 11
        '
        'btnGuardar
        '
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnGuardar.Location = New System.Drawing.Point(180, 226)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(132, 36)
        Me.btnGuardar.TabIndex = 2
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'btnActualizar
        '
        Me.btnActualizar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnActualizar.Location = New System.Drawing.Point(332, 226)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(132, 36)
        Me.btnActualizar.TabIndex = 3
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.UseVisualStyleBackColor = True
        '
        'btnEliminar
        '
        Me.btnEliminar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnEliminar.Location = New System.Drawing.Point(484, 226)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(132, 36)
        Me.btnEliminar.TabIndex = 4
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.btnLimpiar.Location = New System.Drawing.Point(636, 226)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(132, 36)
        Me.btnLimpiar.TabIndex = 5
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'dgvAcciones
        '
        Me.dgvAcciones.AllowUserToAddRows = False
        Me.dgvAcciones.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvAcciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAcciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAcciones.Location = New System.Drawing.Point(24, 276)
        Me.dgvAcciones.MultiSelect = False
        Me.dgvAcciones.Name = "dgvAcciones"
        Me.dgvAcciones.ReadOnly = True
        Me.dgvAcciones.RowHeadersVisible = False
        Me.dgvAcciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAcciones.Size = New System.Drawing.Size(912, 250)
        Me.dgvAcciones.TabIndex = 6
        '
        'FormAccionesPreventivas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(960, 546)
        Me.Controls.Add(Me.pnlTopBar)
        Me.Controls.Add(Me.pnlCardCampos)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.btnActualizar)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.dgvAcciones)
        Me.Name = "FormAccionesPreventivas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Acciones Preventivas - Seguridad Comunitaria"
        Me.pnlTopBar.ResumeLayout(False)
        Me.pnlTopBar.PerformLayout()
        Me.pnlCardCampos.ResumeLayout(False)
        Me.pnlCardCampos.PerformLayout()
        CType(Me.dgvAcciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents btnNavReportes As System.Windows.Forms.Button
    Friend WithEvents btnNavCiudadanos As System.Windows.Forms.Button
    Friend WithEvents btnNavAcciones As System.Windows.Forms.Button
    Friend WithEvents btnVolverInicio As System.Windows.Forms.Button
    Friend WithEvents pnlCardCampos As System.Windows.Forms.Panel
    Friend WithEvents lblIdAccion As System.Windows.Forms.Label
    Friend WithEvents txtIdAccion As System.Windows.Forms.TextBox
    Friend WithEvents lblNombreAccion As System.Windows.Forms.Label
    Friend WithEvents txtNombreAccion As System.Windows.Forms.TextBox
    Friend WithEvents lblResponsable As System.Windows.Forms.Label
    Friend WithEvents txtResponsable As System.Windows.Forms.TextBox
    Friend WithEvents lblFechaAccion As System.Windows.Forms.Label
    Friend WithEvents txtFechaAccion As System.Windows.Forms.TextBox
    Friend WithEvents lblUbicacionAccion As System.Windows.Forms.Label
    Friend WithEvents txtUbicacionAccion As System.Windows.Forms.TextBox
    Friend WithEvents lblResultado As System.Windows.Forms.Label
    Friend WithEvents txtResultado As System.Windows.Forms.TextBox
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnActualizar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvAcciones As System.Windows.Forms.DataGridView
End Class
