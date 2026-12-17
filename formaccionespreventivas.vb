Imports System
Imports System.Data
Imports System.Data.OleDb
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormAccionesPreventivas
    Private ReadOnly conexionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SEGURIDAD_EN_LA_COMUNIDAD1.accdb;"
    Private ReadOnly conn As New OleDbConnection(conexionString)

    Private Sub FormAccionesPreventivas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(242, 251, 248)
        pnlTopBar.BackColor = Color.FromArgb(217, 242, 236)
        pnlCardCampos.BackColor = Color.FromArgb(230, 244, 250)

        For Each lbl As Label In {lblTitulo, lblIdAccion, lblNombreAccion, lblResponsable, lblFechaAccion, lblUbicacionAccion, lblResultado}
            lbl.ForeColor = Color.FromArgb(30, 58, 95)
        Next

        EstilizarBoton(btnNavReportes, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnNavCiudadanos, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnNavAcciones, Color.FromArgb(56, 178, 172), Color.White, 14)
        EstilizarBoton(btnVolverInicio, Color.FromArgb(144, 205, 244), Color.FromArgb(30, 58, 95), 14)

        For Each btn As Button In {btnGuardar, btnActualizar, btnEliminar, btnLimpiar}
            EstilizarBoton(btn, Color.FromArgb(78, 168, 222), Color.White, 14)
        Next

        EstilizarGrid(dgvAcciones)
        CargarAcciones()
        LimpiarCampos()
    End Sub

    Public Sub CargarAcciones()
        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "SELECT ID, NOMBRE_DE_ACCION, RESPONSABLE, FECHA, UBICACION, RESULTADO FROM ACCIONES_PREVENTIVAS ORDER BY ID"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvAcciones.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al cargar acciones preventivas: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Public Sub LimpiarCampos()
        txtIdAccion.Clear()
        txtNombreAccion.Clear()
        txtResponsable.Clear()
        txtFechaAccion.Clear()
        txtUbicacionAccion.Clear()
        txtResultado.Clear()
    End Sub

    Private Sub btnNavReportes_Click(sender As Object, e As EventArgs) Handles btnNavReportes.Click
        Dim frm As New FormPrincipal()
        frm.Show()
        Me.Close()
    End Sub

    Private Sub btnNavCiudadanos_Click(sender As Object, e As EventArgs) Handles btnNavCiudadanos.Click
        Dim frm As New FormCiudadanos()
        frm.Show()
        Me.Close()
    End Sub

    Private Sub btnVolverInicio_Click(sender As Object, e As EventArgs) Handles btnVolverInicio.Click
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If String.IsNullOrWhiteSpace(txtIdAccion.Text) Then
            MessageBox.Show("Ingresa el ID de la acción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "INSERT INTO ACCIONES_PREVENTIVAS (ID, NOMBRE_DE_ACCION, RESPONSABLE, FECHA, UBICACION, RESULTADO) VALUES (?, ?, ?, ?, ?, ?)"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtIdAccion.Text.Trim()))
                cmd.Parameters.AddWithValue("@p2", txtNombreAccion.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtResponsable.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", DateTime.Parse(txtFechaAccion.Text.Trim()))
                cmd.Parameters.AddWithValue("@p5", txtUbicacionAccion.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtResultado.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Acción preventiva guardada.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAcciones()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrWhiteSpace(txtIdAccion.Text) Then
            MessageBox.Show("Selecciona una acción para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "UPDATE ACCIONES_PREVENTIVAS SET NOMBRE_DE_ACCION=?, RESPONSABLE=?, FECHA=?, UBICACION=?, RESULTADO=? WHERE ID=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p2", txtNombreAccion.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtResponsable.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", DateTime.Parse(txtFechaAccion.Text.Trim()))
                cmd.Parameters.AddWithValue("@p5", txtUbicacionAccion.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtResultado.Text.Trim())
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtIdAccion.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Acción preventiva actualizada.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAcciones()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtIdAccion.Text) Then
            MessageBox.Show("Selecciona una acción para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("¿Seguro que deseas eliminar esta acción?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "DELETE FROM ACCIONES_PREVENTIVAS WHERE ID=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtIdAccion.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Acción preventiva eliminada.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAcciones()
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

    Private Sub dgvAcciones_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAcciones.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila = dgvAcciones.Rows(e.RowIndex)
        If fila.Cells.Count >= 6 Then
            txtIdAccion.Text = If(fila.Cells(0).Value, "").ToString()
            txtNombreAccion.Text = If(fila.Cells(1).Value, "").ToString()
            txtResponsable.Text = If(fila.Cells(2).Value, "").ToString()
            If TypeOf fila.Cells(3).Value Is DateTime Then
                txtFechaAccion.Text = CDate(fila.Cells(3).Value).ToString("dd/MM/yyyy")
            Else
                txtFechaAccion.Text = If(fila.Cells(3).Value, "").ToString()
            End If
            txtUbicacionAccion.Text = If(fila.Cells(4).Value, "").ToString()
            txtResultado.Text = If(fila.Cells(5).Value, "").ToString()
        End If
    End Sub
End Class
