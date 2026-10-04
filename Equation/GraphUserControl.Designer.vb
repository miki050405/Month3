<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GraphUserControl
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtA = New System.Windows.Forms.TextBox()
        Me.txtB = New System.Windows.Forms.TextBox()
        Me.txtC = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnPlotGraph = New System.Windows.Forms.Button()
        Me.picGraph = New System.Windows.Forms.PictureBox()
        Me.lblError = New System.Windows.Forms.Label()
        CType(Me.picGraph, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.Label1.Location = New System.Drawing.Point(28, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(196, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Введите коэффициенты a, b, c:"
        '
        'txtA
        '
        Me.txtA.Location = New System.Drawing.Point(31, 56)
        Me.txtA.Name = "txtA"
        Me.txtA.Size = New System.Drawing.Size(50, 20)
        Me.txtA.TabIndex = 1
        '
        'txtB
        '
        Me.txtB.Location = New System.Drawing.Point(167, 56)
        Me.txtB.Name = "txtB"
        Me.txtB.Size = New System.Drawing.Size(50, 20)
        Me.txtB.TabIndex = 2
        '
        'txtC
        '
        Me.txtC.Location = New System.Drawing.Point(289, 56)
        Me.txtC.Name = "txtC"
        Me.txtC.Size = New System.Drawing.Size(50, 20)
        Me.txtC.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(88, 62)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(13, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "a"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(223, 63)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(13, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "b"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(357, 63)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(13, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "c"
        '
        'btnPlotGraph
        '
        Me.btnPlotGraph.BackColor = System.Drawing.Color.LightGreen
        Me.btnPlotGraph.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPlotGraph.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.btnPlotGraph.Location = New System.Drawing.Point(31, 106)
        Me.btnPlotGraph.Name = "btnPlotGraph"
        Me.btnPlotGraph.Size = New System.Drawing.Size(84, 24)
        Me.btnPlotGraph.TabIndex = 7
        Me.btnPlotGraph.Text = "Построить"
        Me.btnPlotGraph.UseVisualStyleBackColor = False
        '
        'picGraph
        '
        Me.picGraph.BackColor = System.Drawing.Color.White
        Me.picGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picGraph.Location = New System.Drawing.Point(31, 145)
        Me.picGraph.Name = "picGraph"
        Me.picGraph.Size = New System.Drawing.Size(500, 300)
        Me.picGraph.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picGraph.TabIndex = 8
        Me.picGraph.TabStop = False
        '
        'lblError
        '
        Me.lblError.AutoSize = True
        Me.lblError.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.lblError.ForeColor = System.Drawing.Color.Red
        Me.lblError.Location = New System.Drawing.Point(28, 88)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New System.Drawing.Size(42, 15)
        Me.lblError.TabIndex = 9
        Me.lblError.Text = "Label5"
        Me.lblError.Visible = False
        '
        'GraphUserControl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightYellow
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.picGraph)
        Me.Controls.Add(Me.btnPlotGraph)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtC)
        Me.Controls.Add(Me.txtB)
        Me.Controls.Add(Me.txtA)
        Me.Controls.Add(Me.Label1)
        Me.Name = "GraphUserControl"
        Me.Size = New System.Drawing.Size(800, 466)
        CType(Me.picGraph, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtA As TextBox
    Friend WithEvents txtB As TextBox
    Friend WithEvents txtC As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnPlotGraph As Button
    Friend WithEvents picGraph As PictureBox
    Friend WithEvents lblError As Label
End Class
