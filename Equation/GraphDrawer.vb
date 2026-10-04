Imports System.Drawing

Public Class GraphDrawer
    Private a As Double
    Private b As Double
    Private c As Double

    ' Конструктор
    Public Sub New(a As Double, b As Double, c As Double)
        Me.a = a
        Me.b = b
        Me.c = c
    End Sub

    ' Метод рисования графика
    Public Sub DrawGraph(g As Graphics, area As Rectangle)
        g.Clear(Color.White)

        Dim axisPen As New Pen(Color.Black, 2)
        Dim gridPen As New Pen(Color.LightGray, 1)
        Dim graphPen As New Pen(Color.Blue, 2)
        Dim font As New Font("Segoe UI", 8)

        Dim centerX As Integer = area.Width \ 2
        Dim centerY As Integer = area.Height \ 2
        Dim scale As Double = 20 ' 20 пикселей = 1 единица

        ' --- Рисуем сетку ---
        For x As Integer = centerX To area.Width Step CInt(scale)
            g.DrawLine(gridPen, x, 0, x, area.Height)
        Next
        For x As Integer = centerX To 0 Step -CInt(scale)
            g.DrawLine(gridPen, x, 0, x, area.Height)
        Next
        For y As Integer = centerY To area.Height Step CInt(scale)
            g.DrawLine(gridPen, 0, y, area.Width, y)
        Next
        For y As Integer = centerY To 0 Step -CInt(scale)
            g.DrawLine(gridPen, 0, y, area.Width, y)
        Next

        ' --- Рисуем оси ---
        g.DrawLine(axisPen, 0, centerY, area.Width, centerY) ' Ось X
        g.DrawLine(axisPen, centerX, 0, centerX, area.Height) ' Ось Y

        ' --- Рисуем подписи осей ---
        For i As Integer = -((area.Width \ 2) \ scale) To (area.Width \ 2) \ scale
            If i <> 0 Then
                Dim xPixel As Integer = centerX + CInt(i * scale)
                g.DrawString(i.ToString(), font, Brushes.Black, xPixel - 10, centerY + 5)
            End If
        Next
        For i As Integer = -((area.Height \ 2) \ scale) To (area.Height \ 2) \ scale
            If i <> 0 Then
                Dim yPixel As Integer = centerY - CInt(i * scale)
                g.DrawString(i.ToString(), font, Brushes.Black, centerX + 5, yPixel - 8)
            End If
        Next

        ' --- Рисуем график параболы ---
        Dim prevPoint As Point? = Nothing

        For xPixel As Integer = 0 To area.Width
            Dim xReal As Double = (xPixel - centerX) / scale
            Dim yReal As Double = a * xReal * xReal + b * xReal + c
            Dim yPixel As Integer = centerY - CInt(yReal * scale)

            Dim currentPoint As New Point(xPixel, yPixel)

            If prevPoint IsNot Nothing Then
                g.DrawLine(graphPen, prevPoint.Value, currentPoint)
            End If

            prevPoint = currentPoint
        Next
    End Sub
End Class



