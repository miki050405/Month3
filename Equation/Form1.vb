Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Form1

    ' Конструктор формы
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Обработчик кнопки Войти
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            ' 1. Проверка заполненности полей
            If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse
               String.IsNullOrWhiteSpace(txtPassword.Text) Then
                lblError.Text = "Пожалуйста, введите логин и пароль."
                lblError.Visible = True
                Exit Sub
            End If

            ' 2. Проверка логина и пароля в базе данных
            Dim db As New DatabaseManager()
            Dim existingUser As User = db.FindUserByName(txtUsername.Text)

            If existingUser Is Nothing Then
                lblError.Text = "Пользователь не найден."
                lblError.Visible = True
                Exit Sub
            End If



            ' 3. Проверка пароля через VerifyPassword
            If Not existingUser.VerifyPassword(txtPassword.Text) Then
                lblError.Text = "Неверный пароль."
                lblError.Visible = True
                Exit Sub
            End If


            ' 4. Успешный вход
            Session.SetCurrentUser(existingUser)

            ' Проверка роли
            If existingUser.GetRole() = "Admin" Then
                ' Открыть форму администратора
                Dim adminForm As New AdminForm()
                adminForm.Show()
                Me.Hide()
            Else
                ' Обычный пользователь
                Dim mainForm As New FormMain()
                mainForm.Show()
                Me.Hide()
            End If

        Catch ex As SqlException
            lblError.Text = "Ошибка подключения к базе данных: " & ex.Message
            lblError.Visible = True
        Catch ex As Exception
            lblError.Text = "Произошла ошибка: " & ex.Message
            lblError.Visible = True
        End Try

    End Sub

    ' Обработчик LabelRegister (переход на форму регистрации)
    Private Sub LabelRegister_Click(sender As Object, e As EventArgs) Handles LabelRegister.Click
        Dim registrationForm As New RegistrationForm()
        registrationForm.Show()
        Me.Hide()
    End Sub

    ' Обработчик чекбокса показа пароля
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        lblError.Visible = False
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        lblError.Visible = False
    End Sub
    'Private Sub btnTestHash_Click(sender As Object, e As EventArgs) Handles btnTestHash.Click
    'Dim hash As String = User.HashPassword(txtPassword.Text)
    'MessageBox.Show(hash)
    'End Sub

End Class

