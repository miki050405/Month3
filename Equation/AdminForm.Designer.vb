<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdminForm
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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
        Me.components = New System.ComponentModel.Container()
        Me.dgvQuestions = New System.Windows.Forms.DataGridView()
        Me.QuestionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EquationDataSet = New Equation.EquationDataSet()
        Me.QuestionsTableAdapter = New Equation.EquationDataSetTableAdapters.QuestionsTableAdapter()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.TextDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Answer1DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Answer2DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Answer3DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Answer4DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CorrectanswerDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvQuestions, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QuestionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EquationDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvQuestions
        '
        Me.dgvQuestions.AutoGenerateColumns = False
        Me.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvQuestions.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TextDataGridViewTextBoxColumn, Me.Answer1DataGridViewTextBoxColumn, Me.Answer2DataGridViewTextBoxColumn, Me.Answer3DataGridViewTextBoxColumn, Me.Answer4DataGridViewTextBoxColumn, Me.CorrectanswerDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn})
        Me.dgvQuestions.DataSource = Me.QuestionsBindingSource
        Me.dgvQuestions.Location = New System.Drawing.Point(24, 39)
        Me.dgvQuestions.Name = "dgvQuestions"
        Me.dgvQuestions.Size = New System.Drawing.Size(842, 326)
        Me.dgvQuestions.TabIndex = 0
        '
        'QuestionsBindingSource
        '
        Me.QuestionsBindingSource.DataMember = "Questions"
        Me.QuestionsBindingSource.DataSource = Me.EquationDataSet
        '
        'EquationDataSet
        '
        Me.EquationDataSet.DataSetName = "EquationDataSet"
        Me.EquationDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'QuestionsTableAdapter
        '
        Me.QuestionsTableAdapter.ClearBeforeFill = True
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(24, 394)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(536, 20)
        Me.txtSearch.TabIndex = 1
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.LightCoral
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Location = New System.Drawing.Point(566, 392)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Найти"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'TextDataGridViewTextBoxColumn
        '
        Me.TextDataGridViewTextBoxColumn.DataPropertyName = "text"
        Me.TextDataGridViewTextBoxColumn.HeaderText = "text"
        Me.TextDataGridViewTextBoxColumn.Name = "TextDataGridViewTextBoxColumn"
        '
        'Answer1DataGridViewTextBoxColumn
        '
        Me.Answer1DataGridViewTextBoxColumn.DataPropertyName = "answer1"
        Me.Answer1DataGridViewTextBoxColumn.HeaderText = "answer1"
        Me.Answer1DataGridViewTextBoxColumn.Name = "Answer1DataGridViewTextBoxColumn"
        '
        'Answer2DataGridViewTextBoxColumn
        '
        Me.Answer2DataGridViewTextBoxColumn.DataPropertyName = "answer2"
        Me.Answer2DataGridViewTextBoxColumn.HeaderText = "answer2"
        Me.Answer2DataGridViewTextBoxColumn.Name = "Answer2DataGridViewTextBoxColumn"
        '
        'Answer3DataGridViewTextBoxColumn
        '
        Me.Answer3DataGridViewTextBoxColumn.DataPropertyName = "answer3"
        Me.Answer3DataGridViewTextBoxColumn.HeaderText = "answer3"
        Me.Answer3DataGridViewTextBoxColumn.Name = "Answer3DataGridViewTextBoxColumn"
        '
        'Answer4DataGridViewTextBoxColumn
        '
        Me.Answer4DataGridViewTextBoxColumn.DataPropertyName = "answer4"
        Me.Answer4DataGridViewTextBoxColumn.HeaderText = "answer4"
        Me.Answer4DataGridViewTextBoxColumn.Name = "Answer4DataGridViewTextBoxColumn"
        '
        'CorrectanswerDataGridViewTextBoxColumn
        '
        Me.CorrectanswerDataGridViewTextBoxColumn.DataPropertyName = "correctanswer"
        Me.CorrectanswerDataGridViewTextBoxColumn.HeaderText = "correctanswer"
        Me.CorrectanswerDataGridViewTextBoxColumn.Name = "CorrectanswerDataGridViewTextBoxColumn"
        '
        'DescriptionDataGridViewTextBoxColumn
        '
        Me.DescriptionDataGridViewTextBoxColumn.DataPropertyName = "description"
        Me.DescriptionDataGridViewTextBoxColumn.HeaderText = "description"
        Me.DescriptionDataGridViewTextBoxColumn.Name = "DescriptionDataGridViewTextBoxColumn"
        '
        'AdminForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(903, 450)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.dgvQuestions)
        Me.Name = "AdminForm"
        Me.Text = "Администратор"
        CType(Me.dgvQuestions, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QuestionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EquationDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvQuestions As DataGridView
    Friend WithEvents EquationDataSet As EquationDataSet
    Friend WithEvents QuestionsBindingSource As BindingSource
    Friend WithEvents QuestionsTableAdapter As EquationDataSetTableAdapters.QuestionsTableAdapter
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents TextDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Answer1DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Answer2DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Answer3DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Answer4DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CorrectanswerDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
