Imports System.Drawing

Public Class GraphUserControl

    ' Обработчик кнопки построения графика
    Private Sub btnPlotGraph_Click(sender As Object, e As EventArgs) Handles btnPlotGraph.Click
        ' Скрыть ошибку перед проверкой
        lblError.Visible = False

        ' Чтение коэффициентов
        Dim a, b, c As Double

        ' Проверка на заполненность и корректность ввода
        If Not Double.TryParse(txtA.Text, a) Then
            ShowError("Введите корректное число для a.")
            Return
        End If

        If Not Double.TryParse(txtB.Text, b) Then
            ShowError("Введите корректное число для b.")
            Return
        End If

        If Not Double.TryParse(txtC.Text, c) Then
            ShowError("Введите корректное число для c.")
            Return
        End If

        ' Проверка: a не должно быть равно 0
        If a = 0 Then
            ShowError("Коэффициент 'a' не может быть равен 0 для квадратного уравнения.")
            Return
        End If

        ' Если все проверки пройдены, рисуем график
        DrawGraph(a, b, c)
    End Sub

    ' Метод для показа ошибки
    Private Sub ShowError(message As String)
        lblError.Text = message
        lblError.Visible = True
    End Sub

    ' Метод для рисования графика
    Private Sub DrawGraph(a As Double, b As Double, c As Double)
        Dim bmp As New Bitmap(500, 300)

        Using g As Graphics = Graphics.FromImage(bmp)
            Dim drawer As New GraphDrawer(a, b, c)
            drawer.DrawGraph(g, New Rectangle(0, 0, bmp.Width, bmp.Height))
        End Using

        picGraph.Image = bmp
    End Sub

End Class

