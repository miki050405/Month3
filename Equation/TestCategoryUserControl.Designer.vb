<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TestCategoryUserControl
    Inherits System.Windows.Forms.UserControl

    'Пользовательский элемент управления (UserControl) переопределяет метод Dispose для очистки списка компонентов.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.rbtnTheory = New System.Windows.Forms.RadioButton()
        Me.rbtnPractice = New System.Windows.Forms.RadioButton()
        Me.btnStartTest = New System.Windows.Forms.Button()
        Me.lblError = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(30, 26)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(210, 17)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Выберите категорию теста: "
        '
        'rbtnTheory
        '
        Me.rbtnTheory.AutoSize = True
        Me.rbtnTheory.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnTheory.Location = New System.Drawing.Point(33, 76)
        Me.rbtnTheory.Name = "rbtnTheory"
        Me.rbtnTheory.Size = New System.Drawing.Size(119, 21)
        Me.rbtnTheory.TabIndex = 3
        Me.rbtnTheory.TabStop = True
        Me.rbtnTheory.Text = "Тест по теории"
        Me.rbtnTheory.UseVisualStyleBackColor = True
        '
        'rbtnPractice
        '
        Me.rbtnPractice.AutoSize = True
        Me.rbtnPractice.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.rbtnPractice.Location = New System.Drawing.Point(33, 141)
        Me.rbtnPractice.Name = "rbtnPractice"
        Me.rbtnPractice.Size = New System.Drawing.Size(147, 21)
        Me.rbtnPractice.TabIndex = 4
        Me.rbtnPractice.TabStop = True
        Me.rbtnPractice.Text = "Практический тест"
        Me.rbtnPractice.UseVisualStyleBackColor = True
        '
        'btnStartTest
        '
        Me.btnStartTest.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnStartTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStartTest.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnStartTest.Location = New System.Drawing.Point(33, 201)
        Me.btnStartTest.Name = "btnStartTest"
        Me.btnStartTest.Size = New System.Drawing.Size(75, 23)
        Me.btnStartTest.TabIndex = 5
        Me.btnStartTest.Text = "Начать"
        Me.btnStartTest.UseVisualStyleBackColor = False
        '
        'lblError
        '
        Me.lblError.AutoSize = True
        Me.lblError.Location = New System.Drawing.Point(33, 258)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New System.Drawing.Size(39, 13)
        Me.lblError.TabIndex = 6
        Me.lblError.Text = "Label1"
        Me.lblError.Visible = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnBack.Location = New System.Drawing.Point(33, 294)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(75, 23)
        Me.btnBack.TabIndex = 7
        Me.btnBack.Text = "Назад"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'TestCategoryUserControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.GhostWhite
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.btnStartTest)
        Me.Controls.Add(Me.rbtnPractice)
        Me.Controls.Add(Me.rbtnTheory)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "TestCategoryUserControl"
        Me.Size = New System.Drawing.Size(800, 370)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents rbtnTheory As RadioButton
    Friend WithEvents rbtnPractice As RadioButton
    Friend WithEvents btnStartTest As Button
    Friend WithEvents lblError As Label
    Friend WithEvents btnBack As Button
End Class
