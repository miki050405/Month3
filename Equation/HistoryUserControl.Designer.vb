<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HistoryUserControl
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
        Me.lblHistoryTitle = New System.Windows.Forms.Label()
        Me.lstHistory = New System.Windows.Forms.ListView()
        Me.btnClearHistory = New System.Windows.Forms.Button()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.txtMinScore = New System.Windows.Forms.TextBox()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.grpFilters = New System.Windows.Forms.GroupBox()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.grpFilters.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHistoryTitle
        '
        Me.lblHistoryTitle.AutoSize = True
        Me.lblHistoryTitle.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblHistoryTitle.Location = New System.Drawing.Point(20, 26)
        Me.lblHistoryTitle.Name = "lblHistoryTitle"
        Me.lblHistoryTitle.Size = New System.Drawing.Size(68, 17)
        Me.lblHistoryTitle.TabIndex = 0
        Me.lblHistoryTitle.Text = "История"
        '
        'lstHistory
        '
        Me.lstHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lstHistory.FullRowSelect = True
        Me.lstHistory.GridLines = True
        Me.lstHistory.HideSelection = False
        Me.lstHistory.Location = New System.Drawing.Point(23, 58)
        Me.lstHistory.MultiSelect = False
        Me.lstHistory.Name = "lstHistory"
        Me.lstHistory.Size = New System.Drawing.Size(600, 300)
        Me.lstHistory.TabIndex = 1
        Me.lstHistory.UseCompatibleStateImageBehavior = False
        Me.lstHistory.View = System.Windows.Forms.View.Details
        '
        'btnClearHistory
        '
        Me.btnClearHistory.BackColor = System.Drawing.Color.Salmon
        Me.btnClearHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearHistory.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnClearHistory.Location = New System.Drawing.Point(23, 380)
        Me.btnClearHistory.Name = "btnClearHistory"
        Me.btnClearHistory.Size = New System.Drawing.Size(104, 23)
        Me.btnClearHistory.TabIndex = 2
        Me.btnClearHistory.Text = "Очистить"
        Me.btnClearHistory.UseVisualStyleBackColor = False
        '
        'cmbCategory
        '
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Items.AddRange(New Object() {"Все", "Теория", "Практика"})
        Me.cmbCategory.Location = New System.Drawing.Point(7, 46)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(121, 21)
        Me.cmbCategory.TabIndex = 3
        '
        'txtMinScore
        '
        Me.txtMinScore.Location = New System.Drawing.Point(7, 105)
        Me.txtMinScore.Name = "txtMinScore"
        Me.txtMinScore.Size = New System.Drawing.Size(100, 20)
        Me.txtMinScore.TabIndex = 4
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.BackColor = System.Drawing.Color.Salmon
        Me.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApplyFilter.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnApplyFilter.Location = New System.Drawing.Point(6, 143)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(101, 23)
        Me.btnApplyFilter.TabIndex = 5
        Me.btnApplyFilter.Text = "Фильтровать"
        Me.btnApplyFilter.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 15)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Категория"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 89)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(121, 15)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Минимальный балл:"
        '
        'grpFilters
        '
        Me.grpFilters.Controls.Add(Me.Label2)
        Me.grpFilters.Controls.Add(Me.Label1)
        Me.grpFilters.Controls.Add(Me.btnApplyFilter)
        Me.grpFilters.Controls.Add(Me.txtMinScore)
        Me.grpFilters.Controls.Add(Me.cmbCategory)
        Me.grpFilters.Location = New System.Drawing.Point(640, 114)
        Me.grpFilters.Name = "grpFilters"
        Me.grpFilters.Size = New System.Drawing.Size(146, 176)
        Me.grpFilters.TabIndex = 9
        Me.grpFilters.TabStop = False
        Me.grpFilters.Text = "Фильтрация"
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnBack.Location = New System.Drawing.Point(23, 421)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(104, 23)
        Me.btnBack.TabIndex = 10
        Me.btnBack.Text = "Назад"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'HistoryUserControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.grpFilters)
        Me.Controls.Add(Me.btnClearHistory)
        Me.Controls.Add(Me.lstHistory)
        Me.Controls.Add(Me.lblHistoryTitle)
        Me.Name = "HistoryUserControl"
        Me.Size = New System.Drawing.Size(800, 470)
        Me.grpFilters.ResumeLayout(False)
        Me.grpFilters.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHistoryTitle As Label
    Friend WithEvents lstHistory As ListView
    Friend WithEvents btnClearHistory As Button
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents txtMinScore As TextBox
    Friend WithEvents btnApplyFilter As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents grpFilters As GroupBox
    Friend WithEvents btnBack As Button
End Class
