Imports System
Imports System.Collections
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Windows.Forms.Design
'*******************************************************

' Prompted Text Box Control for Net 10
' PROMPTEDTEXTBOX.VB
' Written: February 2026
' Programmer: Aaron Scott
' Copyright 2023-2026 Sirius Software All Rights Reserved

'*******************************************************
Partial Public Class PromptedTextBox
	Inherits TextBox

	' Declare variables local to this class.

	Private Shared ptbInstanceCount As Integer = 0
	Private mPrompt As String

	' Declare the public events.

	Public Event LookupRequested(sender As Object, ByVal e As EventArgs)
	Public Event PromptChanged(sender As Object, ByVal e As EventArgs)
	Public Shadows Event KeyDown(sender As Object, ByVal e As EventArgs)
	Public Shadows Event KeyUp(sender As Object, ByVal e As EventArgs)
	Public Shadows Event Enter(sender As Object, ByVal e As EventArgs)
	Public Shadows Event MouseDown(sender As Object, ByVal e As MouseEventArgs)

	'*******************************************************

	' Our constructor.

	'*******************************************************
	Public Sub New()

		MyBase.New()
		' This call is required by the designer.
		InitializeComponent()

		' Add any initialization after the InitializeComponent() call.
		ptbInstanceCount += 1
		mPrompt = "PromptedTextBox" & ptbInstanceCount

	End Sub
	'*******************************************************

	' Process the creation of the control.

	'*******************************************************
	Protected Overrides Sub OnCreateControl()

		' Pass on message to base.

		MyBase.OnCreateControl()

		' Set the control name, in design mode, if needed.

		If Me.DesignMode AndAlso String.IsNullOrEmpty(Me.Name) Then
			Me.Name = "PromptedTextBox" & ptbInstanceCount
		End If

	End Sub


	'*******************************************************

	' Override the WndProc routine to capture painting.
	' This control does not receive OnPaint events, by definition.

	'*******************************************************
	Protected Overrides Sub WndProc(ByRef m As Message)

		' Call base process
		MyBase.WndProc(m)

		' Define the windows message we want to watch for.

		Const WM_PAINT As Integer = &HF

		' If we get a paint message, proceed.

		If m.Msg = WM_PAINT Then
			' Draw prompt only when appropriate
			If Me.Text.Length = 0 AndAlso mPrompt <> "" Then
				Using g As Graphics = Graphics.FromHwndInternal(Me.Handle)
					g.DrawString(mPrompt, Me.Font, Brushes.Gray, New PointF(1, 1))
				End Using
			End If
		End If

	End Sub
	'*******************************************************

	' Replacement for the textbox KeyDown event.

	'*******************************************************
	Public Sub ptbKeyDown(sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown

		' Declare variables.

		Dim t As TextBox = sender

		' If the user pressed F7 then raise the lookup requested event.

		If e.KeyCode = Keys.F7 Or e.KeyData = 255 Then
			RaiseEvent LookupRequested(sender, e)

			' If any other key is pressed, and the text is blank, restore the prompt.

		ElseIf MyBase.Text = "" Then
			Me.Invalidate()
		End If

		' Trigger the external event.

		RaiseEvent KeyDown(sender, e)
	End Sub

	'*******************************************************

	' Handle the KeyUp event.

	'*******************************************************
	Public Sub ptbKeyUp(sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyUp

		' if any key was pressed that removed all text, redraw the control
		' to display the prompt.

		If Me.Text.Length = 0 Then Me.Invalidate()

		' Trigger the external event.

		RaiseEvent KeyUp(sender, e)
	End Sub

	'*******************************************************

	' Replacement for the textbox mousedown event

	'*******************************************************
	Public Shadows Sub ptbMouseDown(sender As Object, e As MouseEventArgs) Handles MyBase.MouseDown


		If MyBase.Text = mPrompt Then
			Me.SelectionStart = 0
			Me.SelectionLength = 0
		End If

		RaiseEvent MouseDown(sender, e)

	End Sub
	'*******************************************************

	' Replacement for the textbox enter event.

	'*******************************************************
	Public Shadows Sub ptbEnter(sender As Object, e As EventArgs) Handles MyBase.Enter


		If MyBase.Text = "" Then
			Me.SelectionStart = 0
			Me.SelectionLength = 0
		End If

		RaiseEvent Enter(sender, e)
	End Sub
	'*******************************************************

	' The new Prompt property for the control, allows us
	' to set or fetch the text of the control prompt.

	'*******************************************************
	<DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
	Public Property Prompt As String
		Get
			Return mPrompt
		End Get
		Set(value As String)
			mPrompt = value
			RaiseEvent PromptChanged(Me, New EventArgs)
			Me.Invalidate()
		End Set
	End Property
End Class
