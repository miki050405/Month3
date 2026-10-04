<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Форма переопределяет dispose для очистки списка компонентов.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
        Me.panelTopMenu = New System.Windows.Forms.Panel()
        Me.lblLogout = New System.Windows.Forms.Label()
        Me.lblTest = New System.Windows.Forms.Label()
        Me.lblGraph = New System.Windows.Forms.Label()
        Me.lblHistory = New System.Windows.Forms.Label()
        Me.lblEquation = New System.Windows.Forms.Label()
        Me.panelMain = New System.Windows.Forms.Panel()
        Me.picToggleMenu = New System.Windows.Forms.PictureBox()
        Me.panelTopMenu.SuspendLayout()
        CType(Me.picToggleMenu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panelTopMenu
        '
        Me.panelTopMenu.BackColor = System.Drawing.Color.Gold
        Me.panelTopMenu.Controls.Add(Me.lblLogout)
        Me.panelTopMenu.Controls.Add(Me.lblTest)
        Me.panelTopMenu.Controls.Add(Me.lblGraph)
        Me.panelTopMenu.Controls.Add(Me.lblHistory)
        Me.panelTopMenu.Controls.Add(Me.lblEquation)
        Me.panelTopMenu.Location = New System.Drawing.Point(0, -1)
        Me.panelTopMenu.Name = "panelTopMenu"
        Me.panelTopMenu.Size = New System.Drawing.Size(809, 114)
        Me.panelTopMenu.TabIndex = 0
        '
        'lblLogout
        '
        Me.lblLogout.AutoSize = True
        Me.lblLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblLogout.Location = New System.Drawing.Point(668, 45)
        Me.lblLogout.Name = "lblLogout"
        Me.lblLogout.Size = New System.Drawing.Size(39, 13)
        Me.lblLogout.TabIndex = 4
        Me.lblLogout.Text = "Выход"
        '
        'lblTest
        '
        Me.lblTest.AutoSize = True
        Me.lblTest.Location = New System.Drawing.Point(229, 45)
        Me.lblTest.Name = "lblTest"
        Me.lblTest.Size = New System.Drawing.Size(31, 13)
        Me.lblTest.TabIndex = 3
        Me.lblTest.Text = "Тест"
        '
        'lblGraph
        '
        Me.lblGraph.AutoSize = True
        Me.lblGraph.Location = New System.Drawing.Point(364, 45)
        Me.lblGraph.Name = "lblGraph"
        Me.lblGraph.Size = New System.Drawing.Size(45, 13)
        Me.lblGraph.TabIndex = 2
        Me.lblGraph.Text = "График"
        '
        'lblHistory
        '
        Me.lblHistory.AutoSize = True
        Me.lblHistory.Location = New System.Drawing.Point(514, 45)
        Me.lblHistory.Name = "lblHistory"
        Me.lblHistory.Size = New System.Drawing.Size(50, 13)
        Me.lblHistory.TabIndex = 1
        Me.lblHistory.Text = "История"
        '
        'lblEquation
        '
        Me.lblEquation.AutoSize = True
        Me.lblEquation.Location = New System.Drawing.Point(42, 45)
        Me.lblEquation.Name = "lblEquation"
        Me.lblEquation.Size = New System.Drawing.Size(108, 13)
        Me.lblEquation.TabIndex = 0
        Me.lblEquation.Text = "Решение уравнения"
        '
        'panelMain
        '
        Me.panelMain.BackColor = System.Drawing.Color.Tomato
        Me.panelMain.Location = New System.Drawing.Point(0, 119)
        Me.panelMain.Name = "panelMain"
        Me.panelMain.Size = New System.Drawing.Size(809, 470)
        Me.panelMain.TabIndex = 1
        '
        'picToggleMenu
        '
        Me.picToggleMenu.Image = CType(resources.GetObject("picToggleMenu.Image"), System.Drawing.Image)
        Me.picToggleMenu.Location = New System.Drawing.Point(770, 107)
        Me.picToggleMenu.Name = "picToggleMenu"
        Me.picToggleMenu.Size = New System.Drawing.Size(18, 17)
        Me.picToggleMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picToggleMenu.TabIndex = 2
        Me.picToggleMenu.TabStop = False
        '
        'FormMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Honeydew
        Me.ClientSize = New System.Drawing.Size(803, 596)
        Me.Controls.Add(Me.picToggleMenu)
        Me.Controls.Add(Me.panelMain)
        Me.Controls.Add(Me.panelTopMenu)
        Me.Name = "FormMain"
        Me.Text = "Квадратное уравнение"
        Me.panelTopMenu.ResumeLayout(False)
        Me.panelTopMenu.PerformLayout()
        CType(Me.picToggleMenu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTopMenu As Panel
    Friend WithEvents lblTest As Label
    Friend WithEvents lblGraph As Label
    Friend WithEvents lblHistory As Label
    Friend WithEvents lblEquation As Label
    Friend WithEvents panelMain As Panel
    Friend WithEvents picToggleMenu As PictureBox
    Friend WithEvents lblLogout As Label
End Class
