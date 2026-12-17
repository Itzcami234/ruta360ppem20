<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPrincipal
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
        Me.lblNumReporte = New System.Windows.Forms.Label()
        Me.txtNumReporte = New System.Windows.Forms.TextBox()
        Me.lblTipoIncidente = New System.Windows.Forms.Label()
        Me.txtTipoIncidente = New System.Windows.Forms.TextBox()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.txtFecha = New System.Windows.Forms.TextBox()
        Me.lblUbicacion = New System.Windows.Forms.Label()
        Me.txtUbicacion = New System.Windows.Forms.TextBox()
        Me.lblDescripcion = New System.Windows.Forms.Label()
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.txtEstado = New System.Windows.Forms.TextBox()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.dgvReportes = New System.Windows.Forms.DataGridView()
        Me.pnlTopBar.SuspendLayout()
        Me.pnlCardCampos.SuspendLayout()
        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitulo.Size = New System.Drawing.Size(218, 25)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Módulo de Reportes"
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
        Me.pnlCardCampos.Controls.Add(Me.lblNumReporte)
        Me.pnlCardCampos.Controls.Add(Me.txtNumReporte)
        Me.pnlCardCampos.Controls.Add(Me.lblTipoIncidente)
        Me.pnlCardCampos.Controls.Add(Me.txtTipoIncidente)
        Me.pnlCardCampos.Controls.Add(Me.lblFecha)
        Me.pnlCardCampos.Controls.Add(Me.txtFecha)
        Me.pnlCardCampos.Controls.Add(Me.lblUbicacion)
        Me.pnlCardCampos.Controls.Add(Me.txtUbicacion)
        Me.pnlCardCampos.Controls.Add(Me.lblDescripcion)
        Me.pnlCardCampos.Controls.Add(Me.txtDescripcion)
        Me.pnlCardCampos.Controls.Add(Me.lblEstado)
        Me.pnlCardCampos.Controls.Add(Me.txtEstado)
        Me.pnlCardCampos.Location = New System.Drawing.Point(24, 82)
        Me.pnlCardCampos.Name = "pnlCardCampos"
        Me.pnlCardCampos.Size = New System.Drawing.Size(912, 130)
        Me.pnlCardCampos.TabIndex = 1
        '
        'lblNumReporte
        '
        Me.lblNumReporte.AutoSize = True
        Me.lblNumReporte.Location = New System.Drawing.Point(20, 14)
        Me.lblNumReporte.Name = "lblNumReporte"
        Me.lblNumReporte.Size = New System.Drawing.Size(91, 15)
        Me.lblNumReporte.TabIndex = 0
        Me.lblNumReporte.Text = "NUM_REPORTE"
        '
        'txtNumReporte
        '
        Me.txtNumReporte.Location = New System.Drawing.Point(20, 34)
        Me.txtNumReporte.Name = "txtNumReporte"
        Me.txtNumReporte.Size = New System.Drawing.Size(265, 23)
        Me.txtNumReporte.TabIndex = 1
        '
        'lblTipoIncidente
        '
        Me.lblTipoIncidente.AutoSize = True
        Me.lblTipoIncidente.Location = New System.Drawing.Point(320, 14)
        Me.lblTipoIncidente.Name = "lblTipoIncidente"
        Me.lblTipoIncidente.Size = New System.Drawing.Size(119, 15)
        Me.lblTipoIncidente.TabIndex = 2
        Me.lblTipoIncidente.Text = "TIPO_DE_INCIDENTE"
        '
        'txtTipoIncidente
        '
        Me.txtTipoIncidente.Location = New System.Drawing.Point(320, 34)
        Me.txtTipoIncidente.Name = "txtTipoIncidente"
        Me.txtTipoIncidente.Size = New System.Drawing.Size(265, 23)
        Me.txtTipoIncidente.TabIndex = 3
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(620, 14)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(43, 15)
        Me.lblFecha.TabIndex = 4
        Me.lblFecha.Text = "FECHA"
        '
        'txtFecha
        '
        Me.txtFecha.Location = New System.Drawing.Point(620, 34)
        Me.txtFecha.Name = "txtFecha"
        Me.txtFecha.Size = New System.Drawing.Size(265, 23)
        Me.txtFecha.TabIndex = 5
        '
        'lblUbicacion
        '
        Me.lblUbicacion.AutoSize = True
        Me.lblUbicacion.Location = New System.Drawing.Point(20, 72)
        Me.lblUbicacion.Name = "lblUbicacion"
        Me.lblUbicacion.Size = New System.Drawing.Size(70, 15)
        Me.lblUbicacion.TabIndex = 6
        Me.lblUbicacion.Text = "UBICACION"
        '
        'txtUbicacion
        '
        Me.txtUbicacion.Location = New System.Drawing.Point(20, 92)
        Me.txtUbicacion.Name = "txtUbicacion"
        Me.txtUbicacion.Size = New System.Drawing.Size(265, 23)
        Me.txtUbicacion.TabIndex = 7
        '
        'lblDescripcion
        '
        Me.lblDescripcion.AutoSize = True
        Me.lblDescripcion.Location = New System.Drawing.Point(320, 72)
        Me.lblDescripcion.Name = "lblDescripcion"
        Me.lblDescripcion.Size = New System.Drawing.Size(80, 15)
        Me.lblDescripcion.TabIndex = 8
        Me.lblDescripcion.Text = "DESCRIPCION"
        '
        'txtDescripcion
        '
        Me.txtDescripcion.Location = New System.Drawing.Point(320, 92)
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(265, 23)
        Me.txtDescripcion.TabIndex = 9
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(620, 72)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(50, 15)
        Me.lblEstado.TabIndex = 10
        Me.lblEstado.Text = "ESTADO"
        '
        'txtEstado
        '
        Me.txtEstado.Location = New System.Drawing.Point(620, 92)
        Me.txtEstado.Name = "txtEstado"
        Me.txtEstado.Size = New System.Drawing.Size(265, 23)
        Me.txtEstado.TabIndex = 11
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
        'dgvReportes
        '
        Me.dgvReportes.AllowUserToAddRows = False
        Me.dgvReportes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvReportes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReportes.Location = New System.Drawing.Point(24, 276)
        Me.dgvReportes.MultiSelect = False
        Me.dgvReportes.Name = "dgvReportes"
        Me.dgvReportes.ReadOnly = True
        Me.dgvReportes.RowHeadersVisible = False
        Me.dgvReportes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReportes.Size = New System.Drawing.Size(912, 250)
        Me.dgvReportes.TabIndex = 6
        '
        'FormPrincipal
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
        Me.Controls.Add(Me.dgvReportes)
        Me.Name = "FormPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reportes - Seguridad Comunitaria"
        Me.pnlTopBar.ResumeLayout(False)
        Me.pnlTopBar.PerformLayout()
        Me.pnlCardCampos.ResumeLayout(False)
        Me.pnlCardCampos.PerformLayout()
        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents btnNavReportes As System.Windows.Forms.Button
    Friend WithEvents btnNavCiudadanos As System.Windows.Forms.Button
    Friend WithEvents btnNavAcciones As System.Windows.Forms.Button
    Friend WithEvents btnVolverInicio As System.Windows.Forms.Button
    Friend WithEvents pnlCardCampos As System.Windows.Forms.Panel
    Friend WithEvents lblNumReporte As System.Windows.Forms.Label
    Friend WithEvents txtNumReporte As System.Windows.Forms.TextBox
    Friend WithEvents lblTipoIncidente As System.Windows.Forms.Label
    Friend WithEvents txtTipoIncidente As System.Windows.Forms.TextBox
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents txtFecha As System.Windows.Forms.TextBox
    Friend WithEvents lblUbicacion As System.Windows.Forms.Label
    Friend WithEvents txtUbicacion As System.Windows.Forms.TextBox
    Friend WithEvents lblDescripcion As System.Windows.Forms.Label
    Friend WithEvents txtDescripcion As System.Windows.Forms.TextBox
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents txtEstado As System.Windows.Forms.TextBox
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnActualizar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvReportes As System.Windows.Forms.DataGridView
End Class
