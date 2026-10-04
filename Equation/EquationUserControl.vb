Public Class EquationUserControl

    Private Sub EquationUserControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Устанавливаем увеличенный шрифт для RichTextBox
        rtbExplanation.Font = New Font("Microsoft Sans Serif", 12)
        lblError.Visible = False
    End Sub

    ' При нажатии на кнопку "Решить уравнение"
    Private Sub btnSolve_Click(sender As Object, e As EventArgs) Handles btnSolve.Click
        Dim a, b, c As Double

        ' Сначала очищаем все предыдущие ошибки
        lblError.Visible = False
        lblError.Text = ""
        ResetBorders()
        rtbExplanation.Clear()

        ' --- Проверка ввода ---

        If String.IsNullOrWhiteSpace(txtA.Text) Then
            lblError.Text = "Введите значение для коэффициента a."
            lblError.Visible = True
            HighlightError(txtA)
            txtA.Focus()
            Return
        End If
        If Not Double.TryParse(txtA.Text, a) Then
            lblError.Text = "Введите корректное числовое значение для коэффициента a."
            lblError.Visible = True
            HighlightError(txtA)
            txtA.Focus()
            Return
        End If
        If a = 0 Then
            lblError.Text = "Коэффициент a не может быть равен 0 (уравнение не является квадратным)."
            lblError.Visible = True
            HighlightError(txtA)
            txtA.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtB.Text) Then
            lblError.Text = "Введите значение для коэффициента b."
            lblError.Visible = True
            HighlightError(txtB)
            txtB.Focus()
            Return
        End If
        If Not Double.TryParse(txtB.Text, b) Then
            lblError.Text = "Введите корректное числовое значение для коэффициента b."
            lblError.Visible = True
            HighlightError(txtB)
            txtB.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtC.Text) Then
            lblError.Text = "Введите значение для коэффициента c."
            lblError.Visible = True
            HighlightError(txtC)
            txtC.Focus()
            Return
        End If
        If Not Double.TryParse(txtC.Text, c) Then
            lblError.Text = "Введите корректное числовое значение для коэффициента c."
            lblError.Visible = True
            HighlightError(txtC)
            txtC.Focus()
            Return
        End If

        ' --- Всё проверено, решаем уравнение ---
        Dim solver As New EquationSolver(a, b, c)
        solver.Solve()

        ' Очистим RichTextBox перед выводом
        rtbExplanation.Clear()

        ' Начинаем писать решение
        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
        rtbExplanation.AppendText("Решение квадратного уравнения:" & vbCrLf & vbCrLf)

        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Regular)
        rtbExplanation.AppendText($"Уравнение имеет вид: {a}x² + {b}x + {c} = 0" & vbCrLf & vbCrLf)

        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
        rtbExplanation.AppendText("Вычисляем дискриминант по формуле: D = b² - 4ac" & vbCrLf)
        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Regular)
        rtbExplanation.AppendText($"D = ({b})² - 4 × ({a}) × ({c}) = {solver.Discriminant}" & vbCrLf & vbCrLf)

        If solver.HasRealRoots Then
            If solver.Root1 = solver.Root2 Then
                rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
                rtbExplanation.AppendText("Дискриминант равен нулю, уравнение имеет один корень:" & vbCrLf)
                rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Regular)
                rtbExplanation.AppendText($"x = {-b} / (2 × {a}) = {solver.Root1}" & vbCrLf)
            Else
                rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
                rtbExplanation.AppendText("Дискриминант положительный, уравнение имеет два корня:" & vbCrLf)
                rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Regular)
                rtbExplanation.AppendText($"x₁ = (-{b} + √{solver.Discriminant}) / (2 × {a}) = {solver.Root1}" & vbCrLf)
                rtbExplanation.AppendText($"x₂ = (-{b} - √{solver.Discriminant}) / (2 × {a}) = {solver.Root2}" & vbCrLf)
            End If
        Else
            rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
            rtbExplanation.AppendText("Дискриминант отрицательный, уравнение не имеет действительных корней." & vbCrLf)
        End If

        rtbExplanation.AppendText(vbCrLf)

        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Bold)
        rtbExplanation.AppendText("Пояснение:" & vbCrLf)
        rtbExplanation.SelectionFont = New Font(rtbExplanation.Font, FontStyle.Regular)
        rtbExplanation.AppendText(solver.Explanation)
    End Sub

    ' Ограничение на ввод только цифр, запятой и минуса
    Private Sub txtA_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtA.KeyPress, txtB.KeyPress, txtC.KeyPress
        If Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ","c Or e.KeyChar = "-"c Or e.KeyChar = ControlChars.Back) Then
            e.Handled = True
        End If
    End Sub

    ' При любом вводе убираем ошибку
    Private Sub txt_TextChanged(sender As Object, e As EventArgs) Handles txtA.TextChanged, txtB.TextChanged, txtC.TextChanged
        lblError.Visible = False
        ResetBorders()
    End Sub

    ' Метод: Сброс границ полей на обычный цвет
    Private Sub ResetBorders()
        txtA.BackColor = Color.White
        txtB.BackColor = Color.White
        txtC.BackColor = Color.White
    End Sub

    ' Метод: Подсветка поля с ошибкой
    Private Sub HighlightError(txt As TextBox)
        txt.BackColor = Color.LightCoral
    End Sub

    ' Кнопка "Назад к теории"
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dim parentForm As FormMain = TryCast(Me.ParentForm, FormMain)
        If parentForm IsNot Nothing Then
            parentForm.LoadTheoryControl()
        End If
    End Sub




End Class


