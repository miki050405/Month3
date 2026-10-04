Public Class FormMain
    Private menuExpanded As Boolean = True
    ' Конструктор формы
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Событие загрузки формы
    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' При загрузке главной формы сразу загружаем управление теорией
        LoadTheoryControl()
    End Sub

    ' Метод для загрузки элемента управления теорией
    Public Sub LoadTheoryControl()
        panelMain.Controls.Clear() ' Очищаем панель перед добавлением
        Dim theoryControl As New TheoryControl() ' Создаём новый экземпляр управления теорией
        theoryControl.Dock = DockStyle.Fill ' Растягиваем его на всю панель
        panelMain.Controls.Add(theoryControl) ' Добавляем на панель
    End Sub
    Public Sub LoadUserControl2(control As UserControl)
        panelMain.Controls.Clear()
        control.Dock = DockStyle.Fill
        panelMain.Controls.Add(control)
    End Sub
    Private Sub FormMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub
    Private Sub LoadUserControl(control As UserControl)
        panelMain.Controls.Clear()
        control.Dock = DockStyle.Fill
        panelMain.Controls.Add(control)
    End Sub
    Private Sub lblEquation_Click(sender As Object, e As EventArgs) Handles lblEquation.Click
        LoadUserControl(New EquationUserControl())
    End Sub

    Private Sub lblTest_Click(sender As Object, e As EventArgs) Handles lblTest.Click
        LoadUserControl(New TestCategoryUserControl())
    End Sub

    Private Sub lblGraph_Click(sender As Object, e As EventArgs) Handles lblGraph.Click
        LoadUserControl(New GraphUserControl())
    End Sub

    Private Sub lblHistory_Click(sender As Object, e As EventArgs) Handles lblHistory.Click
        LoadUserControl(New HistoryUserControl())
    End Sub
    Private Sub lblLogout_Click(sender As Object, e As EventArgs) Handles lblLogout.Click
        Application.Exit()
    End Sub
    Private Sub lblEquation_MouseEnter(sender As Object, e As EventArgs) Handles lblEquation.MouseEnter
        lblEquation.ForeColor = Color.MediumSeaGreen
    End Sub

    Private Sub lblEquation_MouseLeave(sender As Object, e As EventArgs) Handles lblEquation.MouseLeave
        lblEquation.ForeColor = Color.Black
    End Sub

    Private Sub lblTest_MouseEnter(sender As Object, e As EventArgs) Handles lblTest.MouseEnter
        lblTest.ForeColor = Color.MediumSeaGreen
    End Sub

    Private Sub lblTest_MouseLeave(sender As Object, e As EventArgs) Handles lblTest.MouseLeave
        lblTest.ForeColor = Color.Black
    End Sub

    Private Sub lblGraph_MouseEnter(sender As Object, e As EventArgs) Handles lblGraph.MouseEnter
        lblGraph.ForeColor = Color.MediumSeaGreen
    End Sub

    Private Sub lblGraph_MouseLeave(sender As Object, e As EventArgs) Handles lblGraph.MouseLeave
        lblGraph.ForeColor = Color.Black
    End Sub

    Private Sub lblHistory_MouseEnter(sender As Object, e As EventArgs) Handles lblHistory.MouseEnter
        lblHistory.ForeColor = Color.MediumSeaGreen
    End Sub

    Private Sub lblHistory_MouseLeave(sender As Object, e As EventArgs) Handles lblHistory.MouseLeave
        lblHistory.ForeColor = Color.Black
    End Sub

    Private Sub lblLogout_MouseEnter(sender As Object, e As EventArgs) Handles lblLogout.MouseEnter
        lblLogout.ForeColor = Color.Red ' Выход всё ещё остаётся красным — логично.
    End Sub

    Private Sub lblLogout_MouseLeave(sender As Object, e As EventArgs) Handles lblLogout.MouseLeave
        lblLogout.ForeColor = Color.Black
    End Sub
    Private Sub picToggleMenu_Click(sender As Object, e As EventArgs) Handles picToggleMenu.Click
        If menuExpanded Then
            ' Меню сейчас развернуто → сворачиваем
            panelTopMenu.Height = 30

            ' Сдвинуть картинку повыше (чтобы она шла вместе с панелькой)
            picToggleMenu.Top = 5 ' Можешь подобрать под свой дизайн!

            ' Сменить картинку на стрелку ВНИЗ
            Dim ms As New IO.MemoryStream(My.Resources.Resource1.ArrowUp)
            picToggleMenu.Image = Image.FromStream(ms)

            menuExpanded = False
        Else
            ' Меню свернуто → разворачиваем
            panelTopMenu.Height = 100

            ' Вернуть картинку на место
            picToggleMenu.Top = 70 ' Или сколько у тебя по высоте!

            ' Сменить картинку на стрелку ВВЕРХ
            Dim ms As New IO.MemoryStream(My.Resources.Resource1.ArrowDown)
            picToggleMenu.Image = Image.FromStream(ms)

            menuExpanded = True
        End If
    End Sub



End Class