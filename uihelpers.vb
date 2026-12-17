Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Module UiHelpers
    Public Sub AplicarRedondeo(ctrl As Control, radio As Integer)
        If ctrl Is Nothing OrElse ctrl.Width <= 0 OrElse ctrl.Height <= 0 Then Return
        Dim rect As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Dim path As New GraphicsPath()
        Dim d As Integer = radio * 2

        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        ctrl.Region = New Region(path)
    End Sub

    Public Sub EstilizarBoton(btn As Button, colorFondo As Color, colorTexto As Color, Optional radio As Integer = 14)
        If btn Is Nothing Then Return
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = colorFondo
        btn.ForeColor = colorTexto
        AplicarRedondeo(btn, radio)
    End Sub

    Public Sub EstilizarGrid(dgv As DataGridView)
        If dgv Is Nothing Then Return
        dgv.BackgroundColor = Color.FromArgb(242, 251, 248)
        dgv.BorderStyle = BorderStyle.None
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(56, 178, 172)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 95)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(144, 205, 244)
        dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 95)
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 244, 250)
    End Sub
End Module
