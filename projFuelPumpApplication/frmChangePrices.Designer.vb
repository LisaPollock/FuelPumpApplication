<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePrices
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
        btnBackToAdminMenu = New Button()
        btnUpdatePrices = New Button()
        lblPetrol = New Label()
        lblDiesel = New Label()
        txtPetrolUpdate = New TextBox()
        txtDieselUpdate = New TextBox()
        SuspendLayout()
        ' 
        ' btnBackToAdminMenu
        ' 
        btnBackToAdminMenu.BackColor = Color.White
        btnBackToAdminMenu.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnBackToAdminMenu.Location = New Point(105, 311)
        btnBackToAdminMenu.Name = "btnBackToAdminMenu"
        btnBackToAdminMenu.Size = New Size(262, 40)
        btnBackToAdminMenu.TabIndex = 0
        btnBackToAdminMenu.Text = "Admin Menu"
        btnBackToAdminMenu.UseVisualStyleBackColor = False
        ' 
        ' btnUpdatePrices
        ' 
        btnUpdatePrices.BackColor = Color.White
        btnUpdatePrices.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnUpdatePrices.Location = New Point(414, 311)
        btnUpdatePrices.Name = "btnUpdatePrices"
        btnUpdatePrices.Size = New Size(262, 40)
        btnUpdatePrices.TabIndex = 1
        btnUpdatePrices.Text = "Update Prices"
        btnUpdatePrices.UseVisualStyleBackColor = False
        ' 
        ' lblPetrol
        ' 
        lblPetrol.BackColor = Color.White
        lblPetrol.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblPetrol.Location = New Point(184, 127)
        lblPetrol.Name = "lblPetrol"
        lblPetrol.Size = New Size(198, 33)
        lblPetrol.TabIndex = 2
        lblPetrol.Text = "Petrol"
        lblPetrol.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDiesel
        ' 
        lblDiesel.BackColor = Color.White
        lblDiesel.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblDiesel.Location = New Point(184, 180)
        lblDiesel.Name = "lblDiesel"
        lblDiesel.Size = New Size(198, 33)
        lblDiesel.TabIndex = 3
        lblDiesel.Text = "Diesel"
        lblDiesel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtPetrolUpdate
        ' 
        txtPetrolUpdate.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        txtPetrolUpdate.Location = New Point(400, 127)
        txtPetrolUpdate.Name = "txtPetrolUpdate"
        txtPetrolUpdate.Size = New Size(207, 33)
        txtPetrolUpdate.TabIndex = 4
        ' 
        ' txtDieselUpdate
        ' 
        txtDieselUpdate.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        txtDieselUpdate.Location = New Point(400, 180)
        txtDieselUpdate.Name = "txtDieselUpdate"
        txtDieselUpdate.Size = New Size(207, 33)
        txtDieselUpdate.TabIndex = 5
        ' 
        ' frmChangePrices
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(txtDieselUpdate)
        Controls.Add(txtPetrolUpdate)
        Controls.Add(lblDiesel)
        Controls.Add(lblPetrol)
        Controls.Add(btnUpdatePrices)
        Controls.Add(btnBackToAdminMenu)
        Name = "frmChangePrices"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmChangePrices"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnBackToAdminMenu As Button
    Friend WithEvents btnUpdatePrices As Button
    Friend WithEvents lblPetrol As Label
    Friend WithEvents lblDiesel As Label
    Friend WithEvents txtPetrolUpdate As TextBox
    Friend WithEvents txtDieselUpdate As TextBox
End Class
