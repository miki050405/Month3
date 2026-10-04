Public Class Question
    Public Property Id As Integer
    Public Property Text As String
    Public Property Answers As List(Of String)
    Public Property CorrectAnswer As Integer
    Public Property Description As String

    ' Конструктор
    Public Sub New(id As Integer, text As String, answers As List(Of String), correctAnswer As Integer, description As String)
        Me.Id = id
        Me.Text = text
        Me.Answers = answers
        Me.CorrectAnswer = correctAnswer
        Me.Description = description
    End Sub
End Class

