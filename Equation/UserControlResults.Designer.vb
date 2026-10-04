<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserControlResults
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
        Me.PanelResults = New System.Windows.Forms.Panel()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'PanelResults
        '
        Me.PanelResults.AutoScroll = True
        Me.PanelResults.BackColor = System.Drawing.Color.White
        Me.PanelResults.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelResults.Location = New System.Drawing.Point(0, 0)
        Me.PanelResults.Name = "PanelResults"
        Me.PanelResults.Padding = New System.Windows.Forms.Padding(10)
        Me.PanelResults.Size = New System.Drawing.Size(800, 431)
        Me.PanelResults.TabIndex = 0
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Location = New System.Drawing.Point(22, 437)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(75, 23)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "Назад"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'UserControlResults
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.PanelResults)
        Me.Name = "UserControlResults"
        Me.Size = New System.Drawing.Size(800, 470)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelResults As Panel
    Friend WithEvents btnBack As Button
End Class
