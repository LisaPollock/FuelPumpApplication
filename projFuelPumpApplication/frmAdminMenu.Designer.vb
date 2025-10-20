<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminMenu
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
        btnChangePrices = New Button()
        btnPrintReports = New Button()
        btnBackToMainMenu = New Button()
        SuspendLayout()
        ' 
        ' btnChangePrices
        ' 
        btnChangePrices.BackColor = Color.White
        btnChangePrices.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnChangePrices.Location = New Point(240, 128)
        btnChangePrices.Name = "btnChangePrices"
        btnChangePrices.Size = New Size(314, 46)
        btnChangePrices.TabIndex = 0
        btnChangePrices.Text = "Change Prices"
        btnChangePrices.UseVisualStyleBackColor = False
        ' 
        ' btnPrintReports
        ' 
        btnPrintReports.BackColor = Color.White
        btnPrintReports.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnPrintReports.Location = New Point(240, 198)
        btnPrintReports.Name = "btnPrintReports"
        btnPrintReports.Size = New Size(314, 46)
        btnPrintReports.TabIndex = 1
        btnPrintReports.Text = "Print Reports"
        btnPrintReports.UseVisualStyleBackColor = False
        ' 
        ' btnBackToMainMenu
        ' 
        btnBackToMainMenu.BackColor = Color.White
        btnBackToMainMenu.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnBackToMainMenu.Location = New Point(240, 268)
        btnBackToMainMenu.Name = "btnBackToMainMenu"
        btnBackToMainMenu.Size = New Size(314, 46)
        btnBackToMainMenu.TabIndex = 2
        btnBackToMainMenu.Text = "Back to Main Menu"
        btnBackToMainMenu.UseVisualStyleBackColor = False
        ' 
        ' frmAdminMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnBackToMainMenu)
        Controls.Add(btnPrintReports)
        Controls.Add(btnChangePrices)
        Name = "frmAdminMenu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmAdminMenu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnChangePrices As Button
    Friend WithEvents btnPrintReports As Button
    Friend WithEvents btnBackToMainMenu As Button
End Class
