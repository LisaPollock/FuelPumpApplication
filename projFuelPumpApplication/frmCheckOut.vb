Public Class frmCheckOut
    Private Sub lblCheckoutTotals_Click(sender As Object, e As EventArgs) Handles lblCheckoutTotalFuel.Click

    End Sub

    Private Sub lblCheckoutCost_Click(sender As Object, e As EventArgs) Handles lblCheckoutCost.Click

    End Sub

    Private Sub btnBackToApplication_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        frmMainApplication.Show()
        Me.Hide()

        If frmMainApplication.rdoDiesel.Checked = True Then

            dblTotalAppDiesel = dblTotalAppDiesel + CType(lblTotalFuel.Text, Double)
            dblTotalDieselCost = dblTotalDieselCost + CType(lblTotalCost.Text, Double)

        ElseIf frmMainApplication.rdoPetrol.Checked = True Then

            dblTotalAppPetrol = dblTotalAppPetrol + CType(lblTotalFuel.Text, Double)
            dblTotalPetrolCost = dblTotalPetrolCost + CType(lblTotalCost.Text, Double)

        End If

        frmMainApplication.rdoPetrol.Enabled = True
        frmMainApplication.rdoDiesel.Enabled = True
        frmMainApplication.btnCheckout.Enabled = False
        frmMainApplication.btnExit.Enabled = True
        frmMainApplication.txtCost.Clear()
        frmMainApplication.txtLitres.Clear()
        dblLitres = 0

    End Sub

End Class