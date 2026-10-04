Imports Microsoft.VisualBasic.ApplicationServices
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class DatabaseManager

    Private ReadOnly ConnectionString As String = "Data Source=WIN-IEI1LPCC1G1;Initial Catalog=Equation;Integrated Security=True"

    ' Метод для добавления нового пользователя
    Public Sub InsertUser(username As String, passwordHash As String, role As String)
        Dim query As String = "INSERT INTO Users (name, password, role) VALUES (@Username, @PasswordHash, @Role)"
        Using connection As New SqlConnection(ConnectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@Username", username)
                command.Parameters.AddWithValue("@PasswordHash", passwordHash)
                command.Parameters.AddWithValue("@Role", role)
                connection.Open()
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Метод для поиска пользователя по логину
    Public Function FindUserByName(username As String) As User
        Dim query As String = "SELECT id, name, password, role FROM Users WHERE name = @Username"
        Using connection As New SqlConnection(ConnectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@Username", username)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        Dim user As New User()
                        user.Id = reader.GetInt32(0)
                        user.Username = reader.GetString(1)
                        user.SetPasswordHashDirectly(reader.GetString(2))
                        user.SetRole(reader.GetString(3))
                        Return user
                    Else
                        Return Nothing
                    End If
                End Using
            End Using
        End Using
    End Function
    Public Function GetTestHistoryByUser(userId As Integer) As List(Of TestHistory)
        Dim history As New List(Of TestHistory)

        Dim query As String = "SELECT date, category, result FROM TestHistory WHERE userid = @UserId"

        Using connection As New SqlConnection(ConnectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@UserId", userId)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        Dim item As New TestHistory With {
                        .DatePassed = reader.GetDateTime(0),
                        .Category = reader.GetString(1),
                        .Score = reader.GetInt32(2)
                    }
                        history.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return history
    End Function

    Public Sub ClearTestHistory()
        Using connection As New SqlConnection(ConnectionString)
            Dim query As String = "DELETE FROM TestHistory"
            Dim command As New SqlCommand(query, connection)

            connection.Open()
            command.ExecuteNonQuery()
        End Using
    End Sub
    Public Function GetAllTheoryQuestions() As List(Of Question)
        Dim questions As New List(Of Question)

        Using conn As New SqlConnection(ConnectionString)
            conn.Open()

            Dim cmd As New SqlCommand("SELECT id, text, answer1, answer2, answer3, answer4, correctAnswer, description FROM Questions", conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim id As Integer = reader.GetInt32(0)
                Dim text As String = reader.GetString(1)
                Dim answers As New List(Of String) From {
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5)
            }
                Dim correctAnswer As Integer = reader.GetInt32(6)
                Dim description As String = If(Not reader.IsDBNull(7), reader.GetString(7), "")

                questions.Add(New Question(id, text, answers, correctAnswer, description))
            End While
        End Using

        Return questions
    End Function
    ' Метод: Добавить запись в историю тестов
    Public Sub InsertTestHistory(testHistory As TestHistory)
        Using conn As New SqlConnection(ConnectionString)
            conn.Open()

            Dim query As String = "INSERT INTO TestHistory (userid, date, category, result) VALUES (@userid, @date, @category, @result)"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@userid", testHistory.UserId)
                cmd.Parameters.AddWithValue("@date", testHistory.DatePassed)
                cmd.Parameters.AddWithValue("@category", testHistory.Category)
                cmd.Parameters.AddWithValue("@result", testHistory.Score)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Class
