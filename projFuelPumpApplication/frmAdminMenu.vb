Public Class frmAdminMenu
    Private Sub btnPrintReports_Click(sender As Object, e As EventArgs) Handles btnPrintReports.Click

        frmPrintReports.lblTotalDieselFigure.Text = dblTotalAppDiesel.ToString("0.00")
        frmPrintReports.lblTotalDieselIncomeFigure.Text = "£" & dblTotalDieselCost.ToString("0.00")
        frmPrintReports.lblTotalPetrolFigure.Text = dblTotalAppPetrol.ToString("0.00")
        frmPrintReports.lblTotalPetrolIncomeFigure.Text = "£" & dblTotalPetrolCost.ToString("0.00")

        frmPrintReports.Show()
        Me.Hide()

    End Sub

    Private Sub btnChangePrices_Click(sender As Object, e As EventArgs) Handles btnChangePrices.Click

        frmChangePrices.txtDieselUpdate.PlaceholderText = dblDieselCost
        frmChangePrices.txtPetrolUpdate.PlaceholderText = dblPetrolCost

        frmChangePrices.Show()
        Me.Hide()

    End Sub

    Private Sub btnBackToMainMenu_Click(sender As Object, e As EventArgs) Handles btnBackToMainMenu.Click
        frmMainMenu.Show()
        Me.Hide()

        frmAdminLogin.txtUsername.Clear()
        frmAdminLogin.txtPassword.Clear()

    End Sub
End Class