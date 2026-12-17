Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class FormInicio
    Private Sub FormInicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(217, 242, 236)
        pnlCardInicio.BackColor = Color.FromArgb(242, 251, 248)

        lblTituloInicio.ForeColor = Color.FromArgb(30, 58, 95)
        lblSubtituloInicio.ForeColor = Color.FromArgb(44, 110, 127)

        EstilizarBoton(btnIrReportes, Color.FromArgb(56, 178, 172), Color.White, 16)
        EstilizarBoton(btnIrCiudadanos, Color.FromArgb(78, 168, 222), Color.White, 16)
        EstilizarBoton(btnIrAcciones, Color.FromArgb(62, 146, 160), Color.White, 16)
        EstilizarBoton(btnSalirInicio, Color.FromArgb(144, 205, 244), Color.FromArgb(30, 58, 95), 14)

        AplicarRedondeo(pnlCardInicio, 24)
    End Sub

    Private Sub picLogoInicio_Paint(sender As Object, e As PaintEventArgs) Handles picLogoInicio.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim shieldPath As New GraphicsPath()
        shieldPath.AddArc(25, 8, 80, 36, 180, 180)
        shieldPath.AddLine(105, 26, 105, 60)
        shieldPath.AddBezier(105, 60, 105, 86, 65, 104, 65, 104)
        shieldPath.AddBezier(65, 104, 65, 104, 25, 86, 25, 60)
        shieldPath.AddLine(25, 60, 25, 26)
        shieldPath.CloseFigure()

        Using brushEscudo As New SolidBrush(Color.FromArgb(178, 235, 242))
            g.FillPath(brushEscudo, shieldPath)
        End Using
        Using penBorde As New Pen(Color.FromArgb(56, 178, 172), 3.5F)
            g.DrawPath(penBorde, shieldPath)
        End Using

        Using brushOjo As New SolidBrush(Color.FromArgb(30, 58, 95))
            g.FillEllipse(brushOjo, 47, 48, 9, 11)
            g.FillEllipse(brushOjo, 74, 48, 9, 11)
        End Using
        Using penBoca As New Pen(Color.FromArgb(30, 58, 95), 2.5F)
            g.DrawArc(penBoca, 58, 56, 14, 9, 15, 150)
        End Using
    End Sub

    Private Sub AbrirFormulario(destino As Form)
        AddHandler destino.FormClosed, Sub(s, args) Me.Show()
        Me.Hide()
        destino.Show()
    End Sub

    Private Sub btnIrReportes_Click(sender As Object, e As EventArgs) Handles btnIrReportes.Click
        AbrirFormulario(New FormPrincipal())
    End Sub

    Private Sub btnIrCiudadanos_Click(sender As Object, e As EventArgs) Handles btnIrCiudadanos.Click
        AbrirFormulario(New FormCiudadanos())
    End Sub

    Private Sub btnIrAcciones_Click(sender As Object, e As EventArgs) Handles btnIrAcciones.Click
        AbrirFormulario(New FormAccionesPreventivas())
    End Sub

    Private Sub btnSalirInicio_Click(sender As Object, e As EventArgs) Handles btnSalirInicio.Click
        Application.Exit()
    End Sub
End Class
