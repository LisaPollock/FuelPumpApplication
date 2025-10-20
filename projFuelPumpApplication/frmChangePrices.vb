Public Class frmChangePrices
    Private Sub btnBackToAdminMenu_Click(sender As Object, e As EventArgs) Handles btnBackToAdminMenu.Click
        frmAdminMenu.Show()
        Me.Hide()

    End Sub

    Private Sub btnUpdatePrices_Click(sender As Object, e As EventArgs) Handles btnUpdatePrices.Click

        dblDieselCost = txtDieselUpdate.Text
        dblPetrolCost = txtPetrolUpdate.Text

        frmMainApplication.rdoPetrol.Checked = True
        frmMainApplication.rdoPetrol.Focus()
        frmMainApplication.lblSelection.Text = "You have selected Petrol. It costs £" & dblPetrolCost.ToString("0.00") & " per Litre."

        frmAdminMenu.Show()
        Me.Hide()

    End Sub
End Class