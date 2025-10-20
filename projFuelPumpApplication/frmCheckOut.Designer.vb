<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCheckOut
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
        lblCheckoutTotalFuel = New Label()
        btnPay = New Button()
        Panel1 = New Panel()
        lblThankYou = New Label()
        lblTotalCost = New Label()
        lblCheckoutCost = New Label()
        lblTotalFuel = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblCheckoutTotalFuel
        ' 
        lblCheckoutTotalFuel.AutoSize = True
        lblCheckoutTotalFuel.Location = New Point(92, 29)
        lblCheckoutTotalFuel.Name = "lblCheckoutTotalFuel"
        lblCheckoutTotalFuel.Size = New Size(239, 25)
        lblCheckoutTotalFuel.TabIndex = 0
        lblCheckoutTotalFuel.Text = "Total Fuel Pumped:"
        ' 
        ' btnPay
        ' 
        btnPay.BackColor = Color.White
        btnPay.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnPay.Location = New Point(143, 328)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(516, 49)
        btnPay.TabIndex = 2
        btnPay.Text = "Pay At Kiosk"
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(lblThankYou)
        Panel1.Controls.Add(lblTotalCost)
        Panel1.Controls.Add(lblCheckoutCost)
        Panel1.Controls.Add(lblTotalFuel)
        Panel1.Controls.Add(lblCheckoutTotalFuel)
        Panel1.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        Panel1.Location = New Point(143, 82)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(516, 204)
        Panel1.TabIndex = 3
        ' 
        ' lblThankYou
        ' 
        lblThankYou.Location = New Point(59, 97)
        lblThankYou.Name = "lblThankYou"
        lblThankYou.Size = New Size(397, 81)
        lblThankYou.TabIndex = 4
        lblThankYou.Text = "Thank you for shopping at Pollocks' Petrols.  Have a great day!"
        lblThankYou.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalCost
        ' 
        lblTotalCost.AutoSize = True
        lblTotalCost.Location = New Point(352, 54)
        lblTotalCost.Name = "lblTotalCost"
        lblTotalCost.Size = New Size(80, 25)
        lblTotalCost.TabIndex = 3
        lblTotalCost.Text = "£0.00"
        ' 
        ' lblCheckoutCost
        ' 
        lblCheckoutCost.AutoSize = True
        lblCheckoutCost.Location = New Point(116, 54)
        lblCheckoutCost.Name = "lblCheckoutCost"
        lblCheckoutCost.Size = New Size(215, 25)
        lblCheckoutCost.TabIndex = 2
        lblCheckoutCost.Text = "Total Cost Today:"
        ' 
        ' lblTotalFuel
        ' 
        lblTotalFuel.Location = New Point(359, 29)
        lblTotalFuel.Name = "lblTotalFuel"
        lblTotalFuel.Size = New Size(83, 25)
        lblTotalFuel.TabIndex = 1
        lblTotalFuel.Text = "0.00"
        lblTotalFuel.TextAlign = ContentAlignment.TopRight
        ' 
        ' frmCheckOut
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(btnPay)
        Name = "frmCheckOut"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmCheckOut"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblCheckoutTotalFuel As Label
    Friend WithEvents btnPay As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents lblCheckoutCost As Label
    Friend WithEvents lblTotalFuel As Label
    Friend WithEvents lblThankYou As Label
End Class
