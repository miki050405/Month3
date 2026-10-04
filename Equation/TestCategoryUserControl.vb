Public Class TestCategoryUserControl
    Dim dbManager As New DatabaseManager()
    Private Sub btnStartTest_Click(sender As Object, e As EventArgs) Handles btnStartTest.Click
        ' Очистка предыдущей ошибки
        lblError.Visible = False
        lblError.Text = ""

        ' Проверка: выбрана ли категория
        If Not rbtnTheory.Checked AndAlso Not rbtnPractice.Checked Then
            lblError.Visible = True
            lblError.Text = "Пожалуйста, выберите категорию теста."
            Return
        End If

        If rbtnTheory.Checked Then
            ' --- Теоретический тест ---

            Dim allQuestions As List(Of Question) = dbManager.GetAllTheoryQuestions()
            If allQuestions.Count = 0 Then
                MessageBox.Show("Нет доступных вопросов в базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Создаём элемент управления для прохождения теста
            Dim passingControl As New TestPassingUserControl()
            passingControl.Dock = DockStyle.Fill
            passingControl.StartTest(allQuestions)

            ' Переключаем панель на новый элемент
            Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
            If parentForm IsNot Nothing Then
                parentForm.panelMain.Controls.Clear()
                parentForm.panelMain.Controls.Add(passingControl)
            End If

        ElseIf rbtnPractice.Checked Then
            ' --- Практический тест ---
            Dim passingControl As New TestPassingUserControl()
            passingControl.Dock = DockStyle.Fill
            passingControl.StartTest(Nothing, practiceMode:=True) ' <-- Здесь передаём practiceMode = True

            ' Переключаем панель на новый элемент
            Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
            If parentForm IsNot Nothing Then
                parentForm.panelMain.Controls.Clear()
                parentForm.panelMain.Controls.Add(passingControl)
            End If
        End If
    End Sub
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
        If parentForm IsNot Nothing Then
            parentForm.LoadTheoryControl()
        End If
    End Sub
End Class


