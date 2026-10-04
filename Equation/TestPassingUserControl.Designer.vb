<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TestPassingUserControl
    Inherits System.Windows.Forms.UserControl

    'Пользовательский элемент управления (UserControl) переопределяет метод Dispose для очистки списка компонентов.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Является обязательной для конструктора форм Windows Forms
    Private components As System.ComponentModel.IContainer

    'Примечание: следующая процедура является обязательной для конструктора форм Windows Forms
    'Для ее изменения используйте конструктор форм Windows Form.  
    'Не изменяйте ее в редакторе исходного кода.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblQuestion = New System.Windows.Forms.Label()
        Me.rbtnOption1 = New System.Windows.Forms.RadioButton()
        Me.rbtnOption2 = New System.Windows.Forms.RadioButton()
        Me.rbtnOption3 = New System.Windows.Forms.RadioButton()
        Me.rbtnOption4 = New System.Windows.Forms.RadioButton()
        Me.btnSubmitAnswer = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblQuestion
        '
        Me.lblQuestion.AutoSize = True
        Me.lblQuestion.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblQuestion.ForeColor = System.Drawing.Color.Black
        Me.lblQuestion.Location = New System.Drawing.Point(27, 40)
        Me.lblQuestion.MaximumSize = New System.Drawing.Size(550, 0)
        Me.lblQuestion.Name = "lblQuestion"
        Me.lblQuestion.Size = New System.Drawing.Size(53, 17)
        Me.lblQuestion.TabIndex = 0
        Me.lblQuestion.Text = "Вопрос"
        Me.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblQuestion.UseMnemonic = False
        '
        'rbtnOption1
        '
        Me.rbtnOption1.AutoSize = True
        Me.rbtnOption1.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnOption1.Location = New System.Drawing.Point(30, 86)
        Me.rbtnOption1.Name = "rbtnOption1"
        Me.rbtnOption1.Size = New System.Drawing.Size(106, 21)
        Me.rbtnOption1.TabIndex = 2
        Me.rbtnOption1.TabStop = True
        Me.rbtnOption1.Text = "RadioButton1"
        Me.rbtnOption1.UseVisualStyleBackColor = True
        '
        'rbtnOption2
        '
        Me.rbtnOption2.AutoSize = True
        Me.rbtnOption2.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnOption2.Location = New System.Drawing.Point(30, 136)
        Me.rbtnOption2.Name = "rbtnOption2"
        Me.rbtnOption2.Size = New System.Drawing.Size(106, 21)
        Me.rbtnOption2.TabIndex = 3
        Me.rbtnOption2.TabStop = True
        Me.rbtnOption2.Text = "RadioButton2"
        Me.rbtnOption2.UseVisualStyleBackColor = True
        '
        'rbtnOption3
        '
        Me.rbtnOption3.AutoSize = True
        Me.rbtnOption3.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnOption3.Location = New System.Drawing.Point(30, 188)
        Me.rbtnOption3.Name = "rbtnOption3"
        Me.rbtnOption3.Size = New System.Drawing.Size(106, 21)
        Me.rbtnOption3.TabIndex = 4
        Me.rbtnOption3.TabStop = True
        Me.rbtnOption3.Text = "RadioButton3"
        Me.rbtnOption3.UseVisualStyleBackColor = True
        '
        'rbtnOption4
        '
        Me.rbtnOption4.AutoSize = True
        Me.rbtnOption4.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnOption4.Location = New System.Drawing.Point(30, 243)
        Me.rbtnOption4.Name = "rbtnOption4"
        Me.rbtnOption4.Size = New System.Drawing.Size(106, 21)
        Me.rbtnOption4.TabIndex = 5
        Me.rbtnOption4.TabStop = True
        Me.rbtnOption4.Text = "RadioButton4"
        Me.rbtnOption4.UseVisualStyleBackColor = True
        '
        'btnSubmitAnswer
        '
        Me.btnSubmitAnswer.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnSubmitAnswer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubmitAnswer.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnSubmitAnswer.Location = New System.Drawing.Point(30, 297)
        Me.btnSubmitAnswer.Name = "btnSubmitAnswer"
        Me.btnSubmitAnswer.Size = New System.Drawing.Size(90, 23)
        Me.btnSubmitAnswer.TabIndex = 6
        Me.btnSubmitAnswer.Text = "Далее"
        Me.btnSubmitAnswer.UseVisualStyleBackColor = False
        '
        'TestPassingUserControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.Controls.Add(Me.btnSubmitAnswer)
        Me.Controls.Add(Me.rbtnOption4)
        Me.Controls.Add(Me.rbtnOption3)
        Me.Controls.Add(Me.rbtnOption2)
        Me.Controls.Add(Me.rbtnOption1)
        Me.Controls.Add(Me.lblQuestion)
        Me.Name = "TestPassingUserControl"
        Me.Size = New System.Drawing.Size(800, 370)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblQuestion As Label
    Friend WithEvents rbtnOption1 As RadioButton
    Friend WithEvents rbtnOption2 As RadioButton
    Friend WithEvents rbtnOption3 As RadioButton
    Friend WithEvents rbtnOption4 As RadioButton
    Friend WithEvents btnSubmitAnswer As Button
End Class
