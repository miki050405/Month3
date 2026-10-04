Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class RegistrationForm
    Private isReturning As Boolean = False
    ' Конструктор формы
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Обработчик кнопки Регистрация
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Try
            ' 1. Проверка заполненности полей
            If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse
               String.IsNullOrWhiteSpace(txtPassword.Text) OrElse
               String.IsNullOrWhiteSpace(txtConfirmPassword.Text) Then
                lblError.Text = "Пожалуйста, заполните все поля."
                lblError.Visible = True
                Exit Sub
            End If

            ' 2. Проверка совпадения паролей
            If txtPassword.Text <> txtConfirmPassword.Text Then
                lblError.Text = "Пароли не совпадают. Повторите Пожалуйста ввод"
                lblError.Visible = True
                Exit Sub
            End If

            ' 3. Проверка, нет ли уже пользователя с таким логином
            Dim db As New DatabaseManager()
            Dim existingUser As User = db.FindUserByName(txtUsername.Text)

            If existingUser IsNot Nothing Then
                lblError.Text = "Пользователь с таким именем уже существует."
                lblError.Visible = True
                Exit Sub
            End If

            ' 4. Всё хорошо: регистрация нового пользователя
            Dim hashedPassword As String = User.HashPassword(txtPassword.Text)
            db.InsertUser(txtUsername.Text, hashedPassword, "User")


            MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim registeredUser As User = db.FindUserByName(txtUsername.Text)
            Session.SetCurrentUser(registeredUser)
            ' 5. Переход обратно на форму входа
            Dim mainForm As New FormMain()
            mainForm.Show()
            Me.Close()

        Catch ex As SqlException
            lblError.Text = "Ошибка подключения к базе данных: " & ex.Message
            lblError.Visible = True
        Catch ex As Exception
            lblError.Text = "Произошла ошибка: " & ex.Message
            lblError.Visible = True
        End Try
    End Sub

    ' Обработчик LabelCancel (отмена регистрации)
    Private Sub LabelCancel_Click(sender As Object, e As EventArgs) Handles LabelCancel.Click
        isReturning = True
        Dim loginForm As New Form1()
        loginForm.Show()
        Me.Close()
    End Sub

    ' Обработчик чекбокса показа пароля
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    ' Обработчик чекбокса показа подтверждения пароля
    Private Sub chkShowPassword2_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword2.CheckedChanged
        txtConfirmPassword.UseSystemPasswordChar = Not chkShowPassword2.Checked
    End Sub


    ' Скрываем ошибку при изменении текста в логине
    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        lblError.Visible = False
    End Sub

    ' Скрываем ошибку при изменении текста в пароле
    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        lblError.Visible = False
    End Sub

    ' Скрываем ошибку при изменении текста в подтверждении пароля
    Private Sub txtConfirmPassword_TextChanged(sender As Object, e As EventArgs) Handles txtConfirmPassword.TextChanged
        lblError.Visible = False
    End Sub
    Private Sub RegistrationForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not isReturning Then
            Application.Exit()
        End If
    End Sub
End Class
