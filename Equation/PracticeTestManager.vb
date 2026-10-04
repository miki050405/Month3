Public Class PracticeTestManager
    Private questions As List(Of PracticeQuestion)
    Private currentQuestionIndex As Integer = 0
    Private correctAnswersCount As Integer = 0
    Private random As New Random()
    Private userAnswers As New List(Of String)

    Public Sub New()
        GenerateQuestions()
    End Sub

    ' Генерация вопросов
    Private Sub GenerateQuestions()
        questions = New List(Of PracticeQuestion)

        While questions.Count < 10
            Dim a As Integer = random.Next(-5, 6)
            Dim b As Integer = random.Next(-10, 11)
            Dim c As Integer = random.Next(-10, 11)

            If a = 0 Then Continue While

            Dim D As Integer = b * b - 4 * a * c

            Dim correctAnswer As String
            Dim options As New List(Of String)
            Dim equationText As String = FormatEquation(a, b, c)

            If D < 0 Then
                ' Нет корней
                correctAnswer = "Нет корней"
                options.Add(correctAnswer)

                ' Неправильные корни (просто случайные пары чисел)
                While options.Count < 4
                    Dim fakeRoot = Math.Round(random.NextDouble() * 10 - 5, 2).ToString()
                    If Not options.Contains(fakeRoot) Then
                        options.Add(fakeRoot)
                    End If
                End While
            ElseIf D = 0 Then
                ' Один корень
                Dim root = Math.Round(-b / (2 * a), 2)
                correctAnswer = root.ToString()
                options.Add(correctAnswer)

                ' Добавляем неправильные корни
                While options.Count < 4
                    Dim fakeRoot = Math.Round(root + (random.NextDouble() * 4 - 2), 2)
                    If Not options.Contains(fakeRoot.ToString()) Then
                        options.Add(fakeRoot.ToString())
                    End If
                End While
            Else
                ' Два корня
                Dim root1 = Math.Round((-b + Math.Sqrt(D)) / (2 * a), 2)
                Dim root2 = Math.Round((-b - Math.Sqrt(D)) / (2 * a), 2)

                ' Пишем корни в порядке возрастания для красоты
                Dim minRoot = Math.Min(root1, root2)
                Dim maxRoot = Math.Max(root1, root2)

                correctAnswer = $"{minRoot} и {maxRoot}"
                options.Add(correctAnswer)

                ' Генерация неправильных пар
                While options.Count < 4
                    Dim fakeRoot1 = Math.Round(minRoot + (random.NextDouble() * 4 - 2), 2)
                    Dim fakeRoot2 = Math.Round(maxRoot + (random.NextDouble() * 4 - 2), 2)

                    Dim fakeAnswer = $"{fakeRoot1} и {fakeRoot2}"

                    If Not options.Contains(fakeAnswer) Then
                        options.Add(fakeAnswer)
                    End If
                End While
            End If

            ' Перемешать варианты ответов
            options = options.OrderBy(Function(x) Guid.NewGuid()).ToList()

            ' Создаём вопрос
            Dim question As New PracticeQuestion With {
                .EquationText = equationText,
                .CorrectAnswer = correctAnswer,
                .AnswerOptions = options
            }

            questions.Add(question)
        End While
    End Sub

    ' Вернуть текущий вопрос
    Public Function GetCurrentQuestion() As PracticeQuestion
        If currentQuestionIndex < questions.Count Then
            Return questions(currentQuestionIndex)
        Else
            Return Nothing
        End If
    End Function

    ' Отправить выбранный ответ пользователя
    Public Sub SubmitAnswer(selectedAnswer As String)
        Dim current = questions(currentQuestionIndex)

        userAnswers.Add(selectedAnswer)

        If selectedAnswer = current.CorrectAnswer Then
            correctAnswersCount += 1
        End If

        currentQuestionIndex += 1
    End Sub

    ' Завершён ли тест
    Public Function IsTestFinished() As Boolean
        Return currentQuestionIndex >= questions.Count
    End Function

    ' Количество правильных ответов
    Public Function GetCorrectAnswersCount() As Integer
        Return correctAnswersCount
    End Function

    ' Получить все вопросы
    Public Function GetQuestions() As List(Of PracticeQuestion)
        Return questions
    End Function

    ' Получить все ответы пользователя
    Public Function GetUserAnswers() As List(Of String)
        Return userAnswers
    End Function
    Public Function GetCurrentQuestionIndex() As Integer
        Return currentQuestionIndex
    End Function

    ' Форматирование уравнения
    Private Function FormatEquation(a As Integer, b As Integer, c As Integer) As String
        Dim result As String = ""

        ' A
        If a = -1 Then
            result &= "-x²"
        ElseIf a = 1 Then
            result &= "x²"
        Else
            result &= a.ToString() & "x²"
        End If

        ' B
        If b > 0 Then
            result &= " + " & b.ToString() & "x"
        ElseIf b < 0 Then
            result &= " - " & Math.Abs(b).ToString() & "x"
        End If

        ' C
        If c > 0 Then
            result &= " + " & c.ToString()
        ElseIf c < 0 Then
            result &= " - " & Math.Abs(c).ToString()
        End If

        result &= " = 0"
        Return result
    End Function
End Class



