Public Class frmMainMenu

    Private Sub btnMainApplication_Click(sender As Object, e As EventArgs) Handles btnMainApplication.Click

        frmMainApplication.Show()
        Me.Hide()

    End Sub

    Private Sub btnAdminLogin_Click(sender As Object, e As EventArgs) Handles btnAdminLogin.Click
        frmAdminLogin.Show()
        Me.Hide()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub
End Class