Imports System
Imports System.Data
Imports System.Data.OleDb
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormPrincipal
    Private ReadOnly conexionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SEGURIDAD_EN_LA_COMUNIDAD1.accdb;"
    Private ReadOnly conn As New OleDbConnection(conexionString)

    Private Sub FormPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(242, 251, 248)
        pnlTopBar.BackColor = Color.FromArgb(217, 242, 236)
        pnlCardCampos.BackColor = Color.FromArgb(230, 244, 250)

        For Each lbl As Label In {lblTitulo, lblNumReporte, lblTipoIncidente, lblFecha, lblUbicacion, lblDescripcion, lblEstado}
            lbl.ForeColor = Color.FromArgb(30, 58, 95)
        Next

        EstilizarBoton(btnNavReportes, Color.FromArgb(56, 178, 172), Color.White, 14)
        EstilizarBoton(btnNavCiudadanos, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnNavAcciones, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnVolverInicio, Color.FromArgb(144, 205, 244), Color.FromArgb(30, 58, 95), 14)

        For Each btn As Button In {btnGuardar, btnActualizar, btnEliminar, btnLimpiar}
            EstilizarBoton(btn, Color.FromArgb(78, 168, 222), Color.White, 14)
        Next

        EstilizarGrid(dgvReportes)
        CargarReportes()
        LimpiarCampos()
    End Sub

    Public Sub CargarReportes()
        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "SELECT NUM_REPORTE, TIPO_DE_INCIDENTE, FECHA, UBICACION, DESCRIPCION, ESTADO FROM REPORTES_DE_SEGURIDAD ORDER BY NUM_REPORTE"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvReportes.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al cargar reportes: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Public Sub LimpiarCampos()
        txtNumReporte.Clear()
        txtTipoIncidente.Clear()
        txtFecha.Clear()
        txtUbicacion.Clear()
        txtDescripcion.Clear()
        txtEstado.Clear()
    End Sub

    Private Sub btnNavCiudadanos_Click(sender As Object, e As EventArgs) Handles btnNavCiudadanos.Click
        Dim frm As New FormCiudadanos()
        frm.Show()
        Me.Close()
    End Sub

    Private Sub btnNavAcciones_Click(sender As Object, e As EventArgs) Handles btnNavAcciones.Click
        Dim frm As New FormAccionesPreventivas()
        frm.Show()
        Me.Close()
    End Sub

    Private Sub btnVolverInicio_Click(sender As Object, e As EventArgs) Handles btnVolverInicio.Click
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If String.IsNullOrWhiteSpace(txtNumReporte.Text) Then
            MessageBox.Show("Ingresa el número de reporte.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "INSERT INTO REPORTES_DE_SEGURIDAD (NUM_REPORTE, TIPO_DE_INCIDENTE, FECHA, UBICACION, DESCRIPCION, ESTADO) VALUES (?, ?, ?, ?, ?, ?)"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumReporte.Text.Trim()))
                cmd.Parameters.AddWithValue("@p2", txtTipoIncidente.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtFecha.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", txtUbicacion.Text.Trim())
                cmd.Parameters.AddWithValue("@p5", txtDescripcion.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtEstado.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Reporte guardado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarReportes()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrWhiteSpace(txtNumReporte.Text) Then
            MessageBox.Show("Selecciona un reporte para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "UPDATE REPORTES_DE_SEGURIDAD SET TIPO_DE_INCIDENTE=?, FECHA=?, UBICACION=?, DESCRIPCION=?, ESTADO=? WHERE NUM_REPORTE=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p2", txtTipoIncidente.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtFecha.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", txtUbicacion.Text.Trim())
                cmd.Parameters.AddWithValue("@p5", txtDescripcion.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtEstado.Text.Trim())
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumReporte.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Reporte actualizado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarReportes()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtNumReporte.Text) Then
            MessageBox.Show("Selecciona un reporte para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("¿Seguro que deseas eliminar este reporte?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "DELETE FROM REPORTES_DE_SEGURIDAD WHERE NUM_REPORTE=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumReporte.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Reporte eliminado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarReportes()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al eliminar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
    End Sub

    Private Sub dgvReportes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvReportes.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila = dgvReportes.Rows(e.RowIndex)
        If fila.Cells.Count >= 6 Then
            txtNumReporte.Text = If(fila.Cells(0).Value, "").ToString()
            txtTipoIncidente.Text = If(fila.Cells(1).Value, "").ToString()
            txtFecha.Text = If(fila.Cells(2).Value, "").ToString()
            txtUbicacion.Text = If(fila.Cells(3).Value, "").ToString()
            txtDescripcion.Text = If(fila.Cells(4).Value, "").ToString()
            txtEstado.Text = If(fila.Cells(5).Value, "").ToString()
        End If
    End Sub
End Class
