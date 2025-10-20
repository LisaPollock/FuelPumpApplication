Imports System.Linq.Expressions

Public Class frmMainApplication

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        frmMainMenu.Show()
        Me.Hide()
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click

        frmCheckOut.lblTotalCost.Text = "£" & txtCost.Text
        frmCheckOut.lblTotalFuel.Text = txtLitres.Text

        frmCheckOut.Show()
        Me.Hide()
    End Sub

    Private Sub btnStartStop_Click(sender As Object, e As EventArgs) Handles btnStartStop.Click

        If btnStartStop.Text = "Start" Then

            tmrLitres.Enabled = True
            btnStartStop.Text = "Stop"
            picFuelImage.Image = My.Resources.FuelPumpOn
            btnCheckout.Enabled = True
            btnExit.Enabled = False

            If rdoPetrol.Checked = True Then

                rdoDiesel.Enabled = False

            ElseIf rdoDiesel.Checked = True Then

                rdoPetrol.Enabled = False

            End If

        ElseIf btnStartStop.Text = "Stop" Then

            tmrLitres.Enabled = False
            picFuelImage.Image = My.Resources.FuelPumpOff
            btnStartStop.Text = "Start"

        End If

    End Sub

    Private Sub picFuelImage_Click(sender As Object, e As EventArgs) Handles picFuelImage.Click

    End Sub

    Private Sub tmrLitres_Tick(sender As Object, e As EventArgs) Handles tmrLitres.Tick

        dblLitres = dblLitres + 0.1

        txtLitres.Text = dblLitres.ToString("00.00")

        If rdoPetrol.Checked = True Then

            txtCost.Text = (dblLitres * dblPetrolCost).ToString("00.00")

        ElseIf rdoDiesel.Checked = True Then

            txtCost.Text = (dblLitres * dblDieselCost).ToString("00.00")

        End If

    End Sub

    Private Sub tmrLitres_Tick_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub rdoPetrol_CheckedChanged(sender As Object, e As EventArgs) Handles rdoPetrol.CheckedChanged
        If rdoPetrol.Checked = True Then

            lblSelection.Text = "You have selected Petrol. It costs £" & dblPetrolCost.ToString & " per Litre."

        End If
    End Sub

    Private Sub rdoDiesel_CheckedChanged(sender As Object, e As EventArgs) Handles rdoDiesel.CheckedChanged
        If rdoDiesel.Checked = True Then

            lblSelection.Text = "You have selected Diesel. It costs £" & dblDieselCost.ToString & " per Litre."

        End If
    End Sub
End Class