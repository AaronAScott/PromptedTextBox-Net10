<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
	Inherits System.Windows.Forms.Form

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()>
	Protected Overrides Sub Dispose(disposing As Boolean)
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
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		PromptedTextBox1 = New PromptedTextBox_Net10.PromptedTextBox()
		PromptedTextBox2 = New PromptedTextBox_Net10.PromptedTextBox()
		PromptedTextBox3 = New PromptedTextBox_Net10.PromptedTextBox()
		SuspendLayout()
		' 
		' PromptedTextBox1
		' 
		PromptedTextBox1.Location = New Point(328, 106)
		PromptedTextBox1.Name = "PromptedTextBox1"
		PromptedTextBox1.Prompt = "Email Address"
		PromptedTextBox1.Size = New Size(199, 23)
		PromptedTextBox1.TabIndex = 0
		' 
		' PromptedTextBox2
		' 
		PromptedTextBox2.Location = New Point(361, 223)
		PromptedTextBox2.Name = "PromptedTextBox2"
		PromptedTextBox2.Prompt = "User Name"
		PromptedTextBox2.Size = New Size(199, 23)
		PromptedTextBox2.TabIndex = 1
		' 
		' PromptedTextBox3
		' 
		PromptedTextBox3.Location = New Point(280, 281)
		PromptedTextBox3.Name = "PromptedTextBox3"
		PromptedTextBox3.Prompt = "City, State, ZIP Code"
		PromptedTextBox3.Size = New Size(199, 23)
		PromptedTextBox3.TabIndex = 2
		' 
		' Form1
		' 
		AutoScaleDimensions = New SizeF(7F, 15F)
		AutoScaleMode = AutoScaleMode.Font
		ClientSize = New Size(800, 450)
		Controls.Add(PromptedTextBox3)
		Controls.Add(PromptedTextBox2)
		Controls.Add(PromptedTextBox1)
		Name = "Form1"
		Text = "Form1"
		ResumeLayout(False)
		PerformLayout()
	End Sub

	Friend WithEvents PromptedTextBox1 As PromptedTextBox_Net10.PromptedTextBox
	Friend WithEvents PromptedTextBox2 As PromptedTextBox_Net10.PromptedTextBox
	Friend WithEvents PromptedTextBox3 As PromptedTextBox_Net10.PromptedTextBox

End Class
