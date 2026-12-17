Imports System
Imports System.Data
Imports System.Data.OleDb
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormCiudadanos
    Private ReadOnly conexionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\SEGURIDAD_EN_LA_COMUNIDAD1.accdb;"
    Private ReadOnly conn As New OleDbConnection(conexionString)

    Private Sub FormCiudadanos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(242, 251, 248)
        pnlTopBar.BackColor = Color.FromArgb(217, 242, 236)
        pnlCardCampos.BackColor = Color.FromArgb(230, 244, 250)

        For Each lbl As Label In {lblTitulo, lblNumCiudadano, lblNombre, lblApellido, lblEdad, lblColonia, lblTelefono}
            lbl.ForeColor = Color.FromArgb(30, 58, 95)
        Next

        EstilizarBoton(btnNavReportes, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnNavCiudadanos, Color.FromArgb(56, 178, 172), Color.White, 14)
        EstilizarBoton(btnNavAcciones, Color.FromArgb(208, 238, 232), Color.FromArgb(30, 58, 95), 14)
        EstilizarBoton(btnVolverInicio, Color.FromArgb(144, 205, 244), Color.FromArgb(30, 58, 95), 14)

        For Each btn As Button In {btnGuardar, btnActualizar, btnEliminar, btnLimpiar}
            EstilizarBoton(btn, Color.FromArgb(78, 168, 222), Color.White, 14)
        Next

        EstilizarGrid(dgvCiudadanos)
        CargarCiudadanos()
        LimpiarCampos()
    End Sub

    Public Sub CargarCiudadanos()
        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "SELECT NUM_CIUDADANOS, NOMBRE, APELLIDO, EDAD, COLONIA, TELEFONO FROM CIUDADANOS ORDER BY NUM_CIUDADANOS"
            Dim da As New OleDbDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvCiudadanos.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al cargar ciudadanos: " & ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Public Sub LimpiarCampos()
        txtNumCiudadano.Clear()
        txtNombre.Clear()
        txtApellido.Clear()
        txtEdad.Clear()
        txtColonia.Clear()
        txtTelefono.Clear()
    End Sub

    Private Sub btnNavReportes_Click(sender As Object, e As EventArgs) Handles btnNavReportes.Click
        Dim frm As New FormPrincipal()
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
        If String.IsNullOrWhiteSpace(txtNumCiudadano.Text) Then
            MessageBox.Show("Ingresa el número de ciudadano.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "INSERT INTO CIUDADANOS (NUM_CIUDADANOS, NOMBRE, APELLIDO, EDAD, COLONIA, TELEFONO) VALUES (?, ?, ?, ?, ?, ?)"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumCiudadano.Text.Trim()))
                cmd.Parameters.AddWithValue("@p2", txtNombre.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtApellido.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", Convert.ToInt32(txtEdad.Text.Trim()))
                cmd.Parameters.AddWithValue("@p5", txtColonia.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtTelefono.Text.Trim())
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Ciudadano guardado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCiudadanos()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al guardar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If String.IsNullOrWhiteSpace(txtNumCiudadano.Text) Then
            MessageBox.Show("Selecciona un ciudadano para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "UPDATE CIUDADANOS SET NOMBRE=?, APELLIDO=?, EDAD=?, COLONIA=?, TELEFONO=? WHERE NUM_CIUDADANOS=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p2", txtNombre.Text.Trim())
                cmd.Parameters.AddWithValue("@p3", txtApellido.Text.Trim())
                cmd.Parameters.AddWithValue("@p4", Convert.ToInt32(txtEdad.Text.Trim()))
                cmd.Parameters.AddWithValue("@p5", txtColonia.Text.Trim())
                cmd.Parameters.AddWithValue("@p6", txtTelefono.Text.Trim())
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumCiudadano.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Ciudadano actualizado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCiudadanos()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al actualizar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If String.IsNullOrWhiteSpace(txtNumCiudadano.Text) Then
            MessageBox.Show("Selecciona un ciudadano para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("¿Seguro que deseas eliminar este ciudadano?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Try
            If conn.State <> ConnectionState.Open Then conn.Open()
            Dim sql As String = "DELETE FROM CIUDADANOS WHERE NUM_CIUDADANOS=?"
            Using cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(txtNumCiudadano.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Ciudadano eliminado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCiudadanos()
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

    Private Sub dgvCiudadanos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCiudadanos.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila = dgvCiudadanos.Rows(e.RowIndex)
        If fila.Cells.Count >= 6 Then
            txtNumCiudadano.Text = If(fila.Cells(0).Value, "").ToString()
            txtNombre.Text = If(fila.Cells(1).Value, "").ToString()
            txtApellido.Text = If(fila.Cells(2).Value, "").ToString()
            txtEdad.Text = If(fila.Cells(3).Value, "").ToString()
            txtColonia.Text = If(fila.Cells(4).Value, "").ToString()
            txtTelefono.Text = If(fila.Cells(5).Value, "").ToString()
        End If
    End Sub
End Class
