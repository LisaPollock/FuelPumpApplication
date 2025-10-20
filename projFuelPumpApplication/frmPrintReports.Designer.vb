<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintReports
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
        lblTotalPetrol = New Label()
        lblTotalPetrolIncome = New Label()
        lblTotalDiesel = New Label()
        lblTotalDieselIncome = New Label()
        lblTotalPetrolFigure = New Label()
        lblTotalPetrolIncomeFigure = New Label()
        lblTotalDieselFigure = New Label()
        lblTotalDieselIncomeFigure = New Label()
        SuspendLayout()
        ' 
        ' btnBackToAdminMenu
        ' 
        btnBackToAdminMenu.BackColor = Color.White
        btnBackToAdminMenu.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnBackToAdminMenu.Location = New Point(211, 340)
        btnBackToAdminMenu.Name = "btnBackToAdminMenu"
        btnBackToAdminMenu.Size = New Size(369, 37)
        btnBackToAdminMenu.TabIndex = 0
        btnBackToAdminMenu.Text = "Back to Admin Menu"
        btnBackToAdminMenu.UseVisualStyleBackColor = False
        ' 
        ' lblTotalPetrol
        ' 
        lblTotalPetrol.BackColor = Color.White
        lblTotalPetrol.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalPetrol.Location = New Point(211, 100)
        lblTotalPetrol.Name = "lblTotalPetrol"
        lblTotalPetrol.Size = New Size(252, 32)
        lblTotalPetrol.TabIndex = 1
        lblTotalPetrol.Text = "Total Petrol"
        lblTotalPetrol.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalPetrolIncome
        ' 
        lblTotalPetrolIncome.BackColor = Color.White
        lblTotalPetrolIncome.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalPetrolIncome.Location = New Point(211, 145)
        lblTotalPetrolIncome.Name = "lblTotalPetrolIncome"
        lblTotalPetrolIncome.Size = New Size(252, 32)
        lblTotalPetrolIncome.TabIndex = 2
        lblTotalPetrolIncome.Text = "Total Petrol Income"
        lblTotalPetrolIncome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalDiesel
        ' 
        lblTotalDiesel.BackColor = Color.White
        lblTotalDiesel.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalDiesel.Location = New Point(211, 190)
        lblTotalDiesel.Name = "lblTotalDiesel"
        lblTotalDiesel.Size = New Size(252, 32)
        lblTotalDiesel.TabIndex = 3
        lblTotalDiesel.Text = "Total Diesel"
        lblTotalDiesel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalDieselIncome
        ' 
        lblTotalDieselIncome.BackColor = Color.White
        lblTotalDieselIncome.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalDieselIncome.Location = New Point(211, 235)
        lblTotalDieselIncome.Name = "lblTotalDieselIncome"
        lblTotalDieselIncome.Size = New Size(252, 32)
        lblTotalDieselIncome.TabIndex = 4
        lblTotalDieselIncome.Text = "Total Diesel Income"
        lblTotalDieselIncome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalPetrolFigure
        ' 
        lblTotalPetrolFigure.BackColor = Color.White
        lblTotalPetrolFigure.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalPetrolFigure.Location = New Point(480, 101)
        lblTotalPetrolFigure.Name = "lblTotalPetrolFigure"
        lblTotalPetrolFigure.Size = New Size(100, 31)
        lblTotalPetrolFigure.TabIndex = 5
        lblTotalPetrolFigure.Text = "0.00"
        ' 
        ' lblTotalPetrolIncomeFigure
        ' 
        lblTotalPetrolIncomeFigure.BackColor = Color.White
        lblTotalPetrolIncomeFigure.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalPetrolIncomeFigure.Location = New Point(480, 145)
        lblTotalPetrolIncomeFigure.Name = "lblTotalPetrolIncomeFigure"
        lblTotalPetrolIncomeFigure.Size = New Size(100, 32)
        lblTotalPetrolIncomeFigure.TabIndex = 6
        lblTotalPetrolIncomeFigure.Text = "£0.00"
        ' 
        ' lblTotalDieselFigure
        ' 
        lblTotalDieselFigure.BackColor = Color.White
        lblTotalDieselFigure.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalDieselFigure.Location = New Point(480, 190)
        lblTotalDieselFigure.Name = "lblTotalDieselFigure"
        lblTotalDieselFigure.Size = New Size(100, 32)
        lblTotalDieselFigure.TabIndex = 7
        lblTotalDieselFigure.Text = "0.00"
        ' 
        ' lblTotalDieselIncomeFigure
        ' 
        lblTotalDieselIncomeFigure.BackColor = Color.White
        lblTotalDieselIncomeFigure.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblTotalDieselIncomeFigure.Location = New Point(480, 235)
        lblTotalDieselIncomeFigure.Name = "lblTotalDieselIncomeFigure"
        lblTotalDieselIncomeFigure.Size = New Size(100, 32)
        lblTotalDieselIncomeFigure.TabIndex = 8
        lblTotalDieselIncomeFigure.Text = "£0.00"
        ' 
        ' frmPrintReports
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(lblTotalDieselIncomeFigure)
        Controls.Add(lblTotalDieselFigure)
        Controls.Add(lblTotalPetrolIncomeFigure)
        Controls.Add(lblTotalPetrolFigure)
        Controls.Add(lblTotalDieselIncome)
        Controls.Add(lblTotalDiesel)
        Controls.Add(lblTotalPetrolIncome)
        Controls.Add(lblTotalPetrol)
        Controls.Add(btnBackToAdminMenu)
        Name = "frmPrintReports"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmPrintReports"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnBackToAdminMenu As Button
    Friend WithEvents lblTotalPetrol As Label
    Friend WithEvents lblTotalPetrolIncome As Label
    Friend WithEvents lblTotalDiesel As Label
    Friend WithEvents lblTotalDieselIncome As Label
    Friend WithEvents lblTotalPetrolFigure As Label
    Friend WithEvents lblTotalPetrolIncomeFigure As Label
    Friend WithEvents lblTotalDieselFigure As Label
    Friend WithEvents lblTotalDieselIncomeFigure As Label
End Class
