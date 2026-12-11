Public Class TermChartForm
    Inherits Form

    Private ReadOnly membershipChart As New DataVisualization.Charting.Chart()

    Public Sub New()
        Me.Text = "Функция принадлежности"
        Me.ClientSize = New Size(720, 460)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MinimizeBox = False

        Dim area As New DataVisualization.Charting.ChartArea("area")
        area.AxisX.Title = "x"
        area.AxisY.Title = "μ(x)"
        area.AxisY.Minimum = 0
        area.AxisY.Maximum = 1
        membershipChart.ChartAreas.Add(area)
        membershipChart.Legends.Add(New DataVisualization.Charting.Legend("legend"))
        membershipChart.Dock = DockStyle.Fill
        Me.Controls.Add(membershipChart)
    End Sub

    Public Sub ShowTerm(variableName As String, term As LTerm, x0 As Double, x1 As Double, stepSize As Double)
        If term Is Nothing Then
            Throw New ArgumentNullException(NameOf(term))
        End If
        If stepSize <= 0 Then stepSize = 0.1

        Me.Text = "Функция принадлежности: " & variableName & "." & term.Name
        membershipChart.Series.Clear()
        membershipChart.Series.Add(term.Name)
        membershipChart.Series(term.Name).ChartType = DataVisualization.Charting.SeriesChartType.FastLine
        membershipChart.Series(term.Name).BorderWidth = 2

        If x0 < x1 Then
            Dim x As Double = x0
            While x <= x1
                membershipChart.Series(term.Name).Points.AddXY(x, term.GetAlgn(x))
                x += stepSize
            End While
        Else
            membershipChart.Series(term.Name).Points.AddXY(x0, term.GetAlgn(x0))
        End If

        If Not Me.Visible Then Me.Show()
        Me.Activate()
    End Sub

End Class
