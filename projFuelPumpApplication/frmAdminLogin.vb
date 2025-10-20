Imports System.Linq.Expressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class frmAdminLogin
    Private Sub btnBackToMainMenu_Click(sender As Object, e As EventArgs) Handles btnBackToMainMenu.Click
        frmMainMenu.Show()
        Me.Hide()

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim username As String
        Dim password As String

        username = txtUsername.Text
        password = txtPassword.Text

        If username = AdminUsername And password = AdminPassword Then

            frmAdminMenu.Show()
            Me.Hide()

        ElseIf username = "" Or password = "" Then

            MessageBox.Show("You must enter a username and password to login")

        ElseIf username <> AdminUsername Or password <> AdminPassword Then

            MessageBox.Show("You have entered an incorrect username or password")

        End If

    End Sub

End Class