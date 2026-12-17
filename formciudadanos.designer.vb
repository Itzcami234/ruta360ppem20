<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormCiudadanos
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
        Me.lblNumCiudadano = New System.Windows.Forms.Label()
        Me.txtNumCiudadano = New System.Windows.Forms.TextBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.lblApellido = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.lblEdad = New System.Windows.Forms.Label()
        Me.txtEdad = New System.Windows.Forms.TextBox()
        Me.lblColonia = New System.Windows.Forms.Label()
        Me.txtColonia = New System.Windows.Forms.TextBox()
        Me.lblTelefono = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.dgvCiudadanos = New System.Windows.Forms.DataGridView()
        Me.pnlTopBar.SuspendLayout()
        Me.pnlCardCampos.SuspendLayout()
        CType(Me.dgvCiudadanos, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblTitulo.Size = New System.Drawing.Size(238, 25)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Módulo de Ciudadanos"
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
        Me.pnlCardCampos.Controls.Add(Me.lblNumCiudadano)
        Me.pnlCardCampos.Controls.Add(Me.txtNumCiudadano)
        Me.pnlCardCampos.Controls.Add(Me.lblNombre)
        Me.pnlCardCampos.Controls.Add(Me.txtNombre)
        Me.pnlCardCampos.Controls.Add(Me.lblApellido)
        Me.pnlCardCampos.Controls.Add(Me.txtApellido)
        Me.pnlCardCampos.Controls.Add(Me.lblEdad)
        Me.pnlCardCampos.Controls.Add(Me.txtEdad)
        Me.pnlCardCampos.Controls.Add(Me.lblColonia)
        Me.pnlCardCampos.Controls.Add(Me.txtColonia)
        Me.pnlCardCampos.Controls.Add(Me.lblTelefono)
        Me.pnlCardCampos.Controls.Add(Me.txtTelefono)
        Me.pnlCardCampos.Location = New System.Drawing.Point(24, 82)
        Me.pnlCardCampos.Name = "pnlCardCampos"
        Me.pnlCardCampos.Size = New System.Drawing.Size(912, 130)
        Me.pnlCardCampos.TabIndex = 1
        '
        'lblNumCiudadano
        '
        Me.lblNumCiudadano.AutoSize = True
        Me.lblNumCiudadano.Location = New System.Drawing.Point(20, 14)
        Me.lblNumCiudadano.Name = "lblNumCiudadano"
        Me.lblNumCiudadano.Size = New System.Drawing.Size(115, 15)
        Me.lblNumCiudadano.TabIndex = 0
        Me.lblNumCiudadano.Text = "NUM_CIUDADANOS"
        '
        'txtNumCiudadano
        '
        Me.txtNumCiudadano.Location = New System.Drawing.Point(20, 34)
        Me.txtNumCiudadano.Name = "txtNumCiudadano"
        Me.txtNumCiudadano.Size = New System.Drawing.Size(265, 23)
        Me.txtNumCiudadano.TabIndex = 1
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(320, 14)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(54, 15)
        Me.lblNombre.TabIndex = 2
        Me.lblNombre.Text = "NOMBRE"
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(320, 34)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(265, 23)
        Me.txtNombre.TabIndex = 3
        '
        'lblApellido
        '
        Me.lblApellido.AutoSize = True
        Me.lblApellido.Location = New System.Drawing.Point(620, 14)
        Me.lblApellido.Name = "lblApellido"
        Me.lblApellido.Size = New System.Drawing.Size(56, 15)
        Me.lblApellido.TabIndex = 4
        Me.lblApellido.Text = "APELLIDO"
        '
        'txtApellido
        '
        Me.txtApellido.Location = New System.Drawing.Point(620, 34)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(265, 23)
        Me.txtApellido.TabIndex = 5
        '
        'lblEdad
        '
        Me.lblEdad.AutoSize = True
        Me.lblEdad.Location = New System.Drawing.Point(20, 72)
        Me.lblEdad.Name = "lblEdad"
        Me.lblEdad.Size = New System.Drawing.Size(37, 15)
        Me.lblEdad.TabIndex = 6
        Me.lblEdad.Text = "EDAD"
        '
        'txtEdad
        '
        Me.txtEdad.Location = New System.Drawing.Point(20, 92)
        Me.txtEdad.Name = "txtEdad"
        Me.txtEdad.Size = New System.Drawing.Size(265, 23)
        Me.txtEdad.TabIndex = 7
        '
        'lblColonia
        '
        Me.lblColonia.AutoSize = True
        Me.lblColonia.Location = New System.Drawing.Point(320, 72)
        Me.lblColonia.Name = "lblColonia"
        Me.lblColonia.Size = New System.Drawing.Size(55, 15)
        Me.lblColonia.TabIndex = 8
        Me.lblColonia.Text = "COLONIA"
        '
        'txtColonia
        '
        Me.txtColonia.Location = New System.Drawing.Point(320, 92)
        Me.txtColonia.Name = "txtColonia"
        Me.txtColonia.Size = New System.Drawing.Size(265, 23)
        Me.txtColonia.TabIndex = 9
        '
        'lblTelefono
        '
        Me.lblTelefono.AutoSize = True
        Me.lblTelefono.Location = New System.Drawing.Point(620, 72)
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Size = New System.Drawing.Size(62, 15)
        Me.lblTelefono.TabIndex = 10
        Me.lblTelefono.Text = "TELEFONO"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(620, 92)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(265, 23)
        Me.txtTelefono.TabIndex = 11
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
        'dgvCiudadanos
        '
        Me.dgvCiudadanos.AllowUserToAddRows = False
        Me.dgvCiudadanos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvCiudadanos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCiudadanos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCiudadanos.Location = New System.Drawing.Point(24, 276)
        Me.dgvCiudadanos.MultiSelect = False
        Me.dgvCiudadanos.Name = "dgvCiudadanos"
        Me.dgvCiudadanos.ReadOnly = True
        Me.dgvCiudadanos.RowHeadersVisible = False
        Me.dgvCiudadanos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCiudadanos.Size = New System.Drawing.Size(912, 250)
        Me.dgvCiudadanos.TabIndex = 6
        '
        'FormCiudadanos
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
        Me.Controls.Add(Me.dgvCiudadanos)
        Me.Name = "FormCiudadanos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ciudadanos - Seguridad Comunitaria"
        Me.pnlTopBar.ResumeLayout(False)
        Me.pnlTopBar.PerformLayout()
        Me.pnlCardCampos.ResumeLayout(False)
        Me.pnlCardCampos.PerformLayout()
        CType(Me.dgvCiudadanos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTopBar As System.Windows.Forms.Panel
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents btnNavReportes As System.Windows.Forms.Button
    Friend WithEvents btnNavCiudadanos As System.Windows.Forms.Button
    Friend WithEvents btnNavAcciones As System.Windows.Forms.Button
    Friend WithEvents btnVolverInicio As System.Windows.Forms.Button
    Friend WithEvents pnlCardCampos As System.Windows.Forms.Panel
    Friend WithEvents lblNumCiudadano As System.Windows.Forms.Label
    Friend WithEvents txtNumCiudadano As System.Windows.Forms.TextBox
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents lblApellido As System.Windows.Forms.Label
    Friend WithEvents txtApellido As System.Windows.Forms.TextBox
    Friend WithEvents lblEdad As System.Windows.Forms.Label
    Friend WithEvents txtEdad As System.Windows.Forms.TextBox
    Friend WithEvents lblColonia As System.Windows.Forms.Label
    Friend WithEvents txtColonia As System.Windows.Forms.TextBox
    Friend WithEvents lblTelefono As System.Windows.Forms.Label
    Friend WithEvents txtTelefono As System.Windows.Forms.TextBox
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnActualizar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvCiudadanos As System.Windows.Forms.DataGridView
End Class
