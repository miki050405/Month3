Imports System.Drawing

Public Class UserControlResults
    ' Списки вопросов и ответов пользователя
    Private Questions As List(Of Question)
    Private Answers As List(Of UserAnswer)
    Private PracticeQuestions As List(Of PracticeQuestion)
    Private PracticeAnswers As List(Of String)
    Private IsPracticeMode As Boolean = False
    ' Конструктор: передаём список вопросов и список ответов
    Public Sub New(questions As List(Of Question), answers As List(Of UserAnswer))
        InitializeComponent()
        Me.Questions = questions
        Me.Answers = answers
    End Sub
    ' Конструктор для практического теста
    Public Sub New(practiceQuestions As List(Of PracticeQuestion), practiceAnswers As List(Of String))
        InitializeComponent()
        Me.PracticeQuestions = practiceQuestions
        Me.PracticeAnswers = practiceAnswers
        IsPracticeMode = True ' Флажок, что режим практики
    End Sub


    ' Загрузка результатов на панель при открытии элемента управления
    Private Sub UserControlResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsPracticeMode Then
            GeneratePracticeResults()
        Else
            GenerateTheoryResults()
        End If
    End Sub

    ' Метод генерации визуальных элементов
    Private Sub GenerateTheoryResults()
        Dim yOffset As Integer = 10 ' Отступ сверху
        Dim correctCount As Integer = 0
        Dim wrongCount As Integer = 0

        For Each userAnswer In Answers
            Dim question = Questions(userAnswer.QuestionIndex)
            Dim isCorrect = (userAnswer.SelectedAnswerIndex = question.CorrectAnswer)
            If isCorrect Then
                correctCount += 1
            Else
                wrongCount += 1
            End If
            ' --- Вопрос ---
            Dim lblQuestion As New Label()
            Dim questionNumber As Integer = userAnswer.QuestionIndex + 1
            lblQuestion.Text = questionNumber.ToString() & ". Вопрос: " & question.Text

            lblQuestion.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lblQuestion.AutoSize = True
            lblQuestion.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblQuestion.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblQuestion)
            yOffset += lblQuestion.Height + 5

            ' --- Ответ пользователя ---
            Dim lblUserAnswer As New Label()
            lblUserAnswer.Text = "Ваш ответ: " & question.Answers(userAnswer.SelectedAnswerIndex)
            lblUserAnswer.ForeColor = If(isCorrect, Color.Green, Color.Red)
            lblUserAnswer.Font = New Font("Segoe UI", 9, FontStyle.Regular)
            lblUserAnswer.AutoSize = True
            lblUserAnswer.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblUserAnswer.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblUserAnswer)
            yOffset += lblUserAnswer.Height + 5

            ' --- Правильный ответ ---
            Dim lblCorrectAnswer As New Label()
            lblCorrectAnswer.Text = "Правильный ответ: " & question.Answers(question.CorrectAnswer)
            lblCorrectAnswer.ForeColor = Color.Blue
            lblCorrectAnswer.Font = New Font("Segoe UI", 9, FontStyle.Regular)
            lblCorrectAnswer.AutoSize = True
            lblCorrectAnswer.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblCorrectAnswer.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblCorrectAnswer)
            yOffset += lblCorrectAnswer.Height + 5

            ' --- Пояснение ---
            Dim lblExplanation As New Label()
            lblExplanation.Text = "Пояснение: " & question.Description
            lblExplanation.ForeColor = Color.Gray
            lblExplanation.Font = New Font("Segoe UI", 9, FontStyle.Italic)
            lblExplanation.AutoSize = True
            lblExplanation.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblExplanation.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblExplanation)
            yOffset += lblExplanation.Height + 10

            ' --- Разделительная линия ---
            Dim separator As New Label()
            separator.BorderStyle = BorderStyle.Fixed3D
            separator.Width = PanelResults.Width - 20
            separator.Height = 2
            separator.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(separator)
            yOffset += separator.Height + 10
        Next
        Dim lblSummary As New Label()
        lblSummary.Text = $"Результат: {correctCount} правильных, {wrongCount} неправильных"
        lblSummary.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblSummary.ForeColor = Color.DarkSlateBlue
        lblSummary.AutoSize = True
        lblSummary.Location = New Point(10, yOffset + 20)
        PanelResults.Controls.Add(lblSummary)
    End Sub
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
        If parentForm IsNot Nothing Then
            parentForm.LoadTheoryControl()
        End If
    End Sub
    Private Sub GeneratePracticeResults()
        Dim yOffset As Integer = 10
        Dim correctCount As Integer = 0
        Dim wrongCount As Integer = 0

        For i As Integer = 0 To PracticeQuestions.Count - 1
            Dim question = PracticeQuestions(i)
            Dim userAnswer = PracticeAnswers(i)

            Dim isCorrect = (userAnswer = question.CorrectAnswer)

            ' --- Уравнение ---
            Dim lblEquation As New Label()
            lblEquation.Text = $"{i + 1}. Уравнение: {question.EquationText}"
            lblEquation.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lblEquation.AutoSize = True
            lblEquation.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblEquation.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblEquation)
            yOffset += lblEquation.Height + 5

            ' --- Ответ пользователя ---
            Dim lblUserAnswer As New Label()
            lblUserAnswer.Text = $"Ваш ответ: {userAnswer}"
            lblUserAnswer.ForeColor = If(isCorrect, Color.Green, Color.Red)
            lblUserAnswer.Font = New Font("Segoe UI", 9, FontStyle.Regular)
            lblUserAnswer.AutoSize = True
            lblUserAnswer.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblUserAnswer.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblUserAnswer)
            yOffset += lblUserAnswer.Height + 5

            ' --- Правильный ответ ---
            Dim lblCorrectAnswer As New Label()
            lblCorrectAnswer.Text = $"Правильный ответ: {question.CorrectAnswer}"
            lblCorrectAnswer.ForeColor = Color.Blue
            lblCorrectAnswer.Font = New Font("Segoe UI", 9, FontStyle.Regular)
            lblCorrectAnswer.AutoSize = True
            lblCorrectAnswer.MaximumSize = New Size(PanelResults.Width - 40, 0)
            lblCorrectAnswer.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(lblCorrectAnswer)
            yOffset += lblCorrectAnswer.Height + 10

            ' --- Разделительная линия ---
            Dim separator As New Label()
            separator.BorderStyle = BorderStyle.Fixed3D
            separator.Width = PanelResults.Width - 20
            separator.Height = 2
            separator.Location = New Point(10, yOffset)
            PanelResults.Controls.Add(separator)
            yOffset += separator.Height + 10

            ' Подсчёт правильных/неправильных
            If isCorrect Then
                correctCount += 1
            Else
                wrongCount += 1
            End If
        Next

        ' --- Общий результат ---
        Dim lblSummary As New Label()
        lblSummary.Text = $"Результат: {correctCount} правильных, {wrongCount} неправильных"
        lblSummary.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblSummary.ForeColor = Color.DarkSlateBlue
        lblSummary.AutoSize = True
        lblSummary.Location = New Point(10, yOffset + 20)
        PanelResults.Controls.Add(lblSummary)
    End Sub

End Class

