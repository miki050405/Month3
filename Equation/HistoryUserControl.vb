Imports System.Data.SqlClient

Public Class HistoryUserControl
    Private dbManager As New DatabaseManager()
    Private allHistory As List(Of TestHistory)

    ' Загрузка истории при открытии элемента управления
    Private Sub HistoryUserControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Настроим столбцы ListView
        lstHistory.Columns.Clear()
        lstHistory.Columns.Add("Дата", 120)
        lstHistory.Columns.Add("Категория", 150)
        lstHistory.Columns.Add("Баллы", 100)

        ' Настроим фильтр по категориям
        cmbCategory.Items.Clear()
        cmbCategory.Items.Add("Все")
        cmbCategory.Items.Add("Теория")
        cmbCategory.Items.Add("Практика")
        cmbCategory.SelectedIndex = 0

        ' Загрузим все записи истории
        LoadHistory()
    End Sub

    ' Метод для загрузки всей истории
    Private Sub LoadHistory()
        lstHistory.Items.Clear()
        allHistory = dbManager.GetTestHistoryByUser(Session.CurrentUser.Id)


        For Each item In allHistory
            Dim listItem As New ListViewItem(item.DatePassed.ToShortDateString())
            listItem.SubItems.Add(item.Category)
            listItem.SubItems.Add(item.Score.ToString())
            lstHistory.Items.Add(listItem)
        Next
    End Sub

    ' Кнопка: Применить фильтр
    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs) Handles btnApplyFilter.Click
        lstHistory.Items.Clear()

        Dim selectedCategory As String = cmbCategory.SelectedItem.ToString()
        Dim minScore As Integer = 0
        If Integer.TryParse(txtMinScore.Text, minScore) = False Then
            minScore = 0
        End If

        For Each item In allHistory
            Dim categoryMatch As Boolean = (selectedCategory = "Все" OrElse item.Category = selectedCategory)
            Dim scoreMatch As Boolean = (item.Score >= minScore)

            If categoryMatch AndAlso scoreMatch Then
                Dim listItem As New ListViewItem(item.DatePassed.ToShortDateString())
                listItem.SubItems.Add(item.Category)
                listItem.SubItems.Add(item.Score.ToString())
                lstHistory.Items.Add(listItem)
            End If
        Next
    End Sub

    ' Кнопка: Очистить историю
    Private Sub btnClearHistory_Click(sender As Object, e As EventArgs) Handles btnClearHistory.Click
        If MessageBox.Show("Вы уверены, что хотите очистить всю историю?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            dbManager.ClearTestHistory() ' Очистить БД
            allHistory.Clear()            ' Очистить список в памяти
            lstHistory.Items.Clear()       ' Очистить ListView
        End If
    End Sub
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
        If parentForm IsNot Nothing Then
            parentForm.LoadTheoryControl()
        End If
    End Sub
End Class

