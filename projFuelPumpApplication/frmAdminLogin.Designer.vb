<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminLogin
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
        btnBackToMainMenu = New Button()
        btnLogin = New Button()
        lblUserName = New Label()
        lblPassword = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        SuspendLayout()
        ' 
        ' btnBackToMainMenu
        ' 
        btnBackToMainMenu.BackColor = Color.White
        btnBackToMainMenu.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnBackToMainMenu.Location = New Point(105, 311)
        btnBackToMainMenu.Name = "btnBackToMainMenu"
        btnBackToMainMenu.Size = New Size(262, 40)
        btnBackToMainMenu.TabIndex = 0
        btnBackToMainMenu.Text = "Main Menu"
        btnBackToMainMenu.UseVisualStyleBackColor = False
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.White
        btnLogin.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        btnLogin.Location = New Point(414, 311)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(262, 40)
        btnLogin.TabIndex = 1
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblUserName
        ' 
        lblUserName.BackColor = Color.White
        lblUserName.BorderStyle = BorderStyle.Fixed3D
        lblUserName.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblUserName.Location = New Point(184, 127)
        lblUserName.Name = "lblUserName"
        lblUserName.Size = New Size(198, 33)
        lblUserName.TabIndex = 2
        lblUserName.Text = "Username:"
        lblUserName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPassword
        ' 
        lblPassword.BackColor = Color.White
        lblPassword.BorderStyle = BorderStyle.Fixed3D
        lblPassword.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        lblPassword.Location = New Point(184, 180)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(198, 33)
        lblPassword.TabIndex = 3
        lblPassword.Text = "Password:"
        lblPassword.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        txtUsername.Location = New Point(400, 127)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Enter Username"
        txtUsername.Size = New Size(207, 33)
        txtUsername.TabIndex = 4
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Verdana", 15.75F, FontStyle.Bold, GraphicsUnit.Point)
        txtPassword.Location = New Point(400, 180)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.PlaceholderText = "Enter Password"
        txtPassword.Size = New Size(207, 33)
        txtPassword.TabIndex = 5
        ' 
        ' frmAdminLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblPassword)
        Controls.Add(lblUserName)
        Controls.Add(btnLogin)
        Controls.Add(btnBackToMainMenu)
        Name = "frmAdminLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmAdminLogin"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnBackToMainMenu As Button
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblUserName As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
End Class
