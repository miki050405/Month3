Public Class TheoryTestManager
    Private questions As List(Of Question)
    Private currentQuestionIndex As Integer = 0
    Private correctAnswers As Integer = 0
    Private userAnswers As List(Of UserAnswer)
    ' Конструктор: получаем список всех вопросов
    Public Sub New(allQuestions As List(Of Question))
        ' Перемешиваем список случайно и берём первые 10 вопросов
        questions = allQuestions.OrderBy(Function(q) Guid.NewGuid()).Take(10).ToList()
        userAnswers = New List(Of UserAnswer)() ' ←  создать новый список!
    End Sub

    ' Вернуть текущий вопрос
    Public Function GetCurrentQuestion() As Question
        If currentQuestionIndex < questions.Count Then
            Return questions(currentQuestionIndex)
        Else
            Return Nothing
        End If
    End Function

    ' Отправить выбранный ответ пользователя
    Public Sub SubmitAnswer(selectedAnswerIndex As Integer)
        Dim current = GetCurrentQuestion()
        If current IsNot Nothing Then
            If current.CorrectAnswer = selectedAnswerIndex Then
                correctAnswers += 1
            End If

            ' Сохраняем ответ пользователя
            userAnswers.Add(New UserAnswer With {
            .QuestionIndex = currentQuestionIndex,
            .SelectedAnswerIndex = selectedAnswerIndex
        })

            currentQuestionIndex += 1
        End If
    End Sub


    ' Проверка: завершён ли тест
    Public Function IsTestFinished() As Boolean
        Return currentQuestionIndex >= questions.Count
    End Function

    ' Получить итоговый балл
    Public Function GetScore() As Integer
        Return correctAnswers * 10 ' по 10 баллов за правильный ответ
    End Function
    Public Function GetCurrentQuestionIndex() As Integer
        Return currentQuestionIndex
    End Function
    ' Получить общее количество вопросов
    Public Function GetTotalQuestionsCount() As Integer
        Return questions.Count
    End Function

    ' Получить количество правильных ответов
    Public Function GetCorrectAnswersCount() As Integer
        Return correctAnswers
    End Function

    ' Получить список вопросов
    Public Function GetQuestions() As List(Of Question)
        Return questions
    End Function

    ' Получить список ответов пользователя
    Public Function GetUserAnswers() As List(Of UserAnswer)
        Return userAnswers
    End Function
End Class

