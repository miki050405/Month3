Public Class TestPassingUserControl
    Private testManager As TheoryTestManager
    Private practiceTestManager As PracticeTestManager
    Private selectedAnswerIndex As Integer = -1 ' выбранный вариант ответа
    Private isTheoryMode As Boolean = True
    ' Метод: Начать тест
    Public Sub StartTest(questions As List(Of Question), Optional practiceMode As Boolean = False)
        If practiceMode Then
            practiceTestManager = New PracticeTestManager()
            isTheoryMode = False
        Else
            If questions.Count < 10 Then
                MessageBox.Show("Недостаточно вопросов для теста. Добавьте ещё вопросы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            testManager = New TheoryTestManager(questions)
            isTheoryMode = True
        End If

        ShowCurrentQuestion()
    End Sub

    ' Показать текущий вопрос и варианты ответов
    Private Sub ShowCurrentQuestion()
        selectedAnswerIndex = -1
        rbtnOption1.Checked = False
        rbtnOption2.Checked = False
        rbtnOption3.Checked = False
        rbtnOption4.Checked = False

        If isTheoryMode Then
            Dim currentQuestion = testManager.GetCurrentQuestion()
            If currentQuestion IsNot Nothing Then
                Dim questionNumber As Integer = testManager.GetCurrentQuestionIndex() + 1
                lblQuestion.Text = $"Вопрос {questionNumber}: {currentQuestion.Text}"

                rbtnOption1.Text = currentQuestion.Answers(0)
                rbtnOption2.Text = currentQuestion.Answers(1)
                rbtnOption3.Text = currentQuestion.Answers(2)
                rbtnOption4.Text = currentQuestion.Answers(3)

                If testManager.GetCurrentQuestionIndex() = testManager.GetTotalQuestionsCount() - 1 Then
                    btnSubmitAnswer.Text = "Завершить"
                Else
                    btnSubmitAnswer.Text = "Продолжить"
                End If
            End If
        Else
            Dim currentPracticeQuestion = practiceTestManager.GetCurrentQuestion()
            If currentPracticeQuestion.EquationText <> "" Then
                Dim questionNumber As Integer = practiceTestManager.GetCurrentQuestionIndex() + 1
                lblQuestion.Text = $"Вопрос {questionNumber}: {currentPracticeQuestion.EquationText}"

                rbtnOption1.Text = currentPracticeQuestion.AnswerOptions(0).ToString()
                rbtnOption2.Text = currentPracticeQuestion.AnswerOptions(1).ToString()
                rbtnOption3.Text = currentPracticeQuestion.AnswerOptions(2).ToString()
                rbtnOption4.Text = currentPracticeQuestion.AnswerOptions(3).ToString()

                If practiceTestManager.GetCurrentQuestionIndex() = 9 Then
                    btnSubmitAnswer.Text = "Завершить"
                Else
                    btnSubmitAnswer.Text = "Продолжить"
                End If
            End If
        End If
    End Sub


    ' Событие: пользователь нажал кнопку ответа
    Private Sub btnSubmitAnswer_Click(sender As Object, e As EventArgs) Handles btnSubmitAnswer.Click
        If selectedAnswerIndex = -1 Then
            MessageBox.Show("Пожалуйста, выберите вариант ответа.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If isTheoryMode Then
            Dim currentQuestion = testManager.GetCurrentQuestion()

            If currentQuestion IsNot Nothing Then
                testManager.SubmitAnswer(selectedAnswerIndex)
            End If

            If testManager.IsTestFinished() Then
                ' --- Сохраняем историю прохождения теоретического теста ---
                Dim dbManager As New DatabaseManager()

                Dim correctAnswersCount As Integer = testManager.GetCorrectAnswersCount()

                Dim historyEntry As New TestHistory With {
                .UserId = CurrentUser.Id,
                .DatePassed = DateTime.Now,
                .Category = "Теория",
                .Score = correctAnswersCount
            }

                dbManager.InsertTestHistory(historyEntry)

                ' --- Переход на UserControlResults ---
                Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
                If parentForm IsNot Nothing Then
                    Dim resultsControl As New UserControlResults(testManager.GetQuestions(), testManager.GetUserAnswers())
                    parentForm.LoadUserControl2(resultsControl)
                End If
            Else
                ShowCurrentQuestion()
            End If

        Else ' Практика
            Dim currentPracticeQuestion = practiceTestManager.GetCurrentQuestion()

            If currentPracticeQuestion.EquationText <> "" Then
                Dim selectedText As String = GetSelectedAnswerText()
                practiceTestManager.SubmitAnswer(selectedText)
            End If

            If practiceTestManager.IsTestFinished() Then
                ' --- Сохраняем историю прохождения практического теста ---
                Dim dbManager As New DatabaseManager()

                Dim correctAnswersCount As Integer = practiceTestManager.GetCorrectAnswersCount()

                Dim historyEntry As New TestHistory With {
                .UserId = CurrentUser.Id,
                .DatePassed = DateTime.Now,
                .Category = "Практика",
                .Score = correctAnswersCount
            }

                dbManager.InsertTestHistory(historyEntry)

                ' --- Переход на форму результатов ---
                Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
                If parentForm IsNot Nothing Then
                    Dim resultsControl As New UserControlResults(practiceTestManager.GetQuestions(), practiceTestManager.GetUserAnswers())
                    parentForm.LoadUserControl2(resultsControl)
                End If
            Else
                ShowCurrentQuestion()
            End If
        End If
    End Sub


    ' События выбора вариантов ответа
    Private Sub rbtnOption1_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOption1.CheckedChanged
        If rbtnOption1.Checked Then selectedAnswerIndex = 0
    End Sub

    Private Sub rbtnOption2_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOption2.CheckedChanged
        If rbtnOption2.Checked Then selectedAnswerIndex = 1
    End Sub

    Private Sub rbtnOption3_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOption3.CheckedChanged
        If rbtnOption3.Checked Then selectedAnswerIndex = 2
    End Sub

    Private Sub rbtnOption4_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOption4.CheckedChanged
        If rbtnOption4.Checked Then selectedAnswerIndex = 3
    End Sub
    Private Function GetSelectedAnswerText() As String
        If rbtnOption1.Checked Then Return rbtnOption1.Text
        If rbtnOption2.Checked Then Return rbtnOption2.Text
        If rbtnOption3.Checked Then Return rbtnOption3.Text
        If rbtnOption4.Checked Then Return rbtnOption4.Text
        Return ""
    End Function

End Class


