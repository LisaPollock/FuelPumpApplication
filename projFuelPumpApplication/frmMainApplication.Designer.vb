<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainApplication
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
        components = New ComponentModel.Container()
        picFuelImage = New PictureBox()
        btnStartStop = New Button()
        btnCheckout = New Button()
        btnExit = New Button()
        rdoPetrol = New RadioButton()
        rdoDiesel = New RadioButton()
        lblLitres = New Label()
        lblCost = New Label()
        txtLitres = New TextBox()
        txtCost = New TextBox()
        tmrLitres = New Timer(components)
        lblSelection = New Label()
        CType(picFuelImage, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' picFuelImage
        ' 
        picFuelImage.Image = My.Resources.Resources.FuelPumpOff
        picFuelImage.Location = New Point(11, 12)
        picFuelImage.Name = "picFuelImage"
        picFuelImage.Size = New Size(100, 120)
        picFuelImage.TabIndex = 0
        picFuelImage.TabStop = False
        ' 
        ' btnStartStop
        ' 
        btnStartStop.BackColor = Color.White
        btnStartStop.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnStartStop.Location = New Point(121, 344)
        btnStartStop.Name = "btnStartStop"
        btnStartStop.Size = New Size(167, 51)
        btnStartStop.TabIndex = 1
        btnStartStop.Text = "Start"
        btnStartStop.UseVisualStyleBackColor = False
        ' 
        ' btnCheckout
        ' 
        btnCheckout.BackColor = Color.White
        btnCheckout.Enabled = False
        btnCheckout.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnCheckout.Location = New Point(318, 344)
        btnCheckout.Name = "btnCheckout"
        btnCheckout.Size = New Size(167, 51)
        btnCheckout.TabIndex = 2
        btnCheckout.Text = "Checkout"
        btnCheckout.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.White
        btnExit.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnExit.Location = New Point(514, 344)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(167, 51)
        btnExit.TabIndex = 3
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' rdoPetrol
        ' 
        rdoPetrol.Appearance = Appearance.Button
        rdoPetrol.AutoSize = True
        rdoPetrol.BackColor = Color.White
        rdoPetrol.Checked = True
        rdoPetrol.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        rdoPetrol.Location = New Point(260, 281)
        rdoPetrol.Name = "rdoPetrol"
        rdoPetrol.Size = New Size(92, 35)
        rdoPetrol.TabIndex = 4
        rdoPetrol.TabStop = True
        rdoPetrol.Text = "Petrol"
        rdoPetrol.UseVisualStyleBackColor = False
        ' 
        ' rdoDiesel
        ' 
        rdoDiesel.Appearance = Appearance.Button
        rdoDiesel.AutoSize = True
        rdoDiesel.BackColor = Color.White
        rdoDiesel.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        rdoDiesel.Location = New Point(451, 281)
        rdoDiesel.Name = "rdoDiesel"
        rdoDiesel.Size = New Size(93, 35)
        rdoDiesel.TabIndex = 5
        rdoDiesel.Text = "Diesel"
        rdoDiesel.UseVisualStyleBackColor = False
        ' 
        ' lblLitres
        ' 
        lblLitres.AutoSize = True
        lblLitres.BackColor = Color.White
        lblLitres.BorderStyle = BorderStyle.Fixed3D
        lblLitres.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblLitres.Location = New Point(237, 126)
        lblLitres.Name = "lblLitres"
        lblLitres.Size = New Size(191, 27)
        lblLitres.TabIndex = 6
        lblLitres.Text = "Litres Pumped:"
        lblLitres.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCost
        ' 
        lblCost.BackColor = Color.White
        lblCost.BorderStyle = BorderStyle.Fixed3D
        lblCost.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblCost.Location = New Point(237, 169)
        lblCost.Name = "lblCost"
        lblCost.Size = New Size(191, 27)
        lblCost.TabIndex = 7
        lblCost.Text = "Total Cost:"
        lblCost.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtLitres
        ' 
        txtLitres.Enabled = False
        txtLitres.Location = New Point(445, 126)
        txtLitres.Name = "txtLitres"
        txtLitres.PlaceholderText = "00.00"
        txtLitres.Size = New Size(107, 23)
        txtLitres.TabIndex = 8
        txtLitres.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtCost
        ' 
        txtCost.Enabled = False
        txtCost.Location = New Point(445, 173)
        txtCost.Name = "txtCost"
        txtCost.PlaceholderText = "£0.00"
        txtCost.Size = New Size(107, 23)
        txtCost.TabIndex = 9
        txtCost.TextAlign = HorizontalAlignment.Right
        ' 
        ' tmrLitres
        ' 
        ' 
        ' lblSelection
        ' 
        lblSelection.Font = New Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point)
        lblSelection.Location = New Point(121, 231)
        lblSelection.Name = "lblSelection"
        lblSelection.Size = New Size(560, 23)
        lblSelection.TabIndex = 10
        lblSelection.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmMainApplication
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(lblSelection)
        Controls.Add(txtCost)
        Controls.Add(txtLitres)
        Controls.Add(lblCost)
        Controls.Add(lblLitres)
        Controls.Add(rdoDiesel)
        Controls.Add(rdoPetrol)
        Controls.Add(btnExit)
        Controls.Add(btnCheckout)
        Controls.Add(btnStartStop)
        Controls.Add(picFuelImage)
        Name = "frmMainApplication"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmMainApplication"
        CType(picFuelImage, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents picFuelImage As PictureBox
    Friend WithEvents btnStartStop As Button
    Friend WithEvents btnCheckout As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents rdoPetrol As RadioButton
    Friend WithEvents rdoDiesel As RadioButton
    Friend WithEvents lblLitres As Label
    Friend WithEvents lblCost As Label
    Friend WithEvents txtLitres As TextBox
    Friend WithEvents txtCost As TextBox
    Friend WithEvents tmrLitres As Timer
    Friend WithEvents lblSelection As Label
End Class
