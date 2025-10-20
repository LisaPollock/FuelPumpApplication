Public Class frmSplash
    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dblPetrolCost = 1.34
        dblDieselCost = 2.31

    End Sub

    Private Sub tmrSplash_Tick(sender As Object, e As EventArgs) Handles tmrSplash.Tick

        'Shows the Main Menu Form
        frmMainMenu.Show()

        'Hides the Current Form
        Me.Hide()

        'Disables the Timer
        tmrSplash.Enabled = False

    End Sub

    Private Sub picGarage_Click(sender As Object, e As EventArgs) Handles picGarage.Click

    End Sub
End Class