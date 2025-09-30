<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class resultsForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        feedback = New Label()
        nextButton = New Button()
        Label3 = New Label()
        score = New Label()
        GroupBox1 = New GroupBox()
        Label8 = New Label()
        Button1 = New Button()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label9 = New Label()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' feedback
        ' 
        feedback.AutoSize = True
        feedback.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        feedback.Location = New Point(124, 231)
        feedback.Name = "feedback"
        feedback.Size = New Size(41, 15)
        feedback.TabIndex = 3
        feedback.Text = "Label2"
        ' 
        ' nextButton
        ' 
        nextButton.Location = New Point(124, 332)
        nextButton.Name = "nextButton"
        nextButton.Size = New Size(75, 23)
        nextButton.TabIndex = 5
        nextButton.Text = "Next"
        nextButton.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(524, 29)
        Label3.Name = "Label3"
        Label3.Size = New Size(148, 37)
        Label3.TabIndex = 6
        Label3.Text = "Your Score:"
        ' 
        ' score
        ' 
        score.AutoSize = True
        score.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        score.Location = New Point(558, 87)
        score.Name = "score"
        score.Size = New Size(96, 37)
        score.TabIndex = 7
        score.Text = "Label2"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Location = New Point(382, 255)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(868, 495)
        GroupBox1.TabIndex = 8
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(500, 32)
        Label8.Name = "Label8"
        Label8.Size = New Size(148, 37)
        Label8.TabIndex = 9
        Label8.Text = "Your Score:"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(105, 344)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 9
        Button1.Text = "Next"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(121, 235)
        Label7.Name = "Label7"
        Label7.Size = New Size(41, 15)
        Label7.TabIndex = 4
        Label7.Text = "Label2"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(71, 164)
        Label6.Name = "Label6"
        Label6.Size = New Size(135, 37)
        Label6.TabIndex = 3
        Label6.Text = "Feedback:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(84, 77)
        Label5.Name = "Label5"
        Label5.Size = New Size(96, 37)
        Label5.TabIndex = 2
        Label5.Text = "Label2"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(6, 19)
        Label4.Name = "Label4"
        Label4.Size = New Size(269, 37)
        Label4.TabIndex = 1
        Label4.Text = "Question Got Wrong:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(520, 77)
        Label9.Name = "Label9"
        Label9.Size = New Size(96, 37)
        Label9.TabIndex = 9
        Label9.Text = "Label2"
        ' 
        ' resultsForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1409, 832)
        Controls.Add(GroupBox1)
        Controls.Add(score)
        Controls.Add(Label3)
        Controls.Add(nextButton)
        Controls.Add(feedback)
        Name = "resultsForm"
        Text = "Your Results"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents feedback As Label
    Friend WithEvents nextButton As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents score As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label9 As Label
End Class
