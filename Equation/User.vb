Imports System.Security.Cryptography
Imports System.Text

Public Class User
    ' Поля
    Public Property Id As Integer
    Public Property Username As String

    Private _passwordHash As String
    Private _role As String

    ' Конструктор по умолчанию
    Public Sub New()
    End Sub

    ' Конструктор с параметрами
    Public Sub New(id As Integer, username As String, passwordHash As String, role As String)
        Me.Id = id
        Me.Username = username
        Me._passwordHash = passwordHash
        Me._role = role
    End Sub

    ' Метод для установки пароля (с хэшированием)
    Public Sub SetPassword(newPassword As String)
        _passwordHash = HashPassword(newPassword)
    End Sub

    ' Метод для проверки пароля
    Public Function VerifyPassword(plainPassword As String) As Boolean
        Dim hashedInput As String = HashPassword(plainPassword)
        Return _passwordHash = hashedInput
    End Function

    ' Метод для установки хэша напрямую из базы данных
    Public Sub SetPasswordHashDirectly(passwordHashFromDb As String)
        _passwordHash = passwordHashFromDb
    End Sub

    ' Геттер роли
    Public Function GetRole() As String
        Return _role
    End Function

    ' Сеттер роли
    Public Sub SetRole(newRole As String)
        _role = newRole
    End Sub

    ' Метод для хэширования пароля (используется только внутри User)
    Public Shared Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function


End Class


