Module Session
    ' Приватное поле для хранения текущего пользователя
    Private _currentUser As User

    ' Публичное только для чтения свойство для получения пользователя
    Public ReadOnly Property CurrentUser As User
        Get
            Return _currentUser
        End Get
    End Property

    ' Метод для установки текущего пользователя
    Public Sub SetCurrentUser(user As User)
        _currentUser = user
    End Sub

    ' Метод для очистки пользователя (например, при выходе из аккаунта)
    Public Sub ClearCurrentUser()
        _currentUser = Nothing
    End Sub
End Module

