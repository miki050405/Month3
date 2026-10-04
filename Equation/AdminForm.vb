Public Class AdminForm
    Private dbManager As New DatabaseManager()
    Private Sub AdminForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Session.CurrentUser Is Nothing OrElse Session.CurrentUser.GetRole() <> "Admin" Then
            MessageBox.Show("У вас нет прав для доступа к административной панели.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If
        'TODO: данная строка кода позволяет загрузить данные в таблицу "EquationDataSet.Questions". При необходимости она может быть перемещена или удалена.
        Me.QuestionsTableAdapter.Fill(Me.EquationDataSet.Questions)
    End Sub
    Private Sub AdminForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            ' --- Сохраняем изменения ---
            Try
                Me.Validate()
                Me.QuestionsBindingSource.EndEdit()
                Me.QuestionsTableAdapter.Update(Me.EquationDataSet.Questions)
            Catch ex As Exception
                MessageBox.Show("Ошибка при сохранении данных: " & ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If
    End Sub


    ' --- Обработка удаления строки ---
    Private Sub dgvQuestions_UserDeletingRow(sender As Object, e As DataGridViewRowCancelEventArgs) Handles dgvQuestions.UserDeletingRow
        Dim result = MessageBox.Show("Вы уверены, что хотите удалить этот вопрос?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.No Then
            e.Cancel = True ' Отмена удаления
        End If
    End Sub

    ' --- Обработка поиска по кнопке ---
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchText As String = txtSearch.Text.Trim()

        If String.IsNullOrEmpty(searchText) Then
            QuestionsBindingSource.RemoveFilter()
        Else
            QuestionsBindingSource.Filter = $"text LIKE '%{searchText}%'"
        End If
    End Sub



End Class