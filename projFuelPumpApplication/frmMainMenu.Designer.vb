<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainMenu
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
        btnMainApplication = New Button()
        btnAdminLogin = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' btnMainApplication
        ' 
        btnMainApplication.BackColor = Color.White
        btnMainApplication.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnMainApplication.Location = New Point(240, 128)
        btnMainApplication.Name = "btnMainApplication"
        btnMainApplication.Size = New Size(314, 46)
        btnMainApplication.TabIndex = 0
        btnMainApplication.Text = "Main Application"
        btnMainApplication.UseVisualStyleBackColor = False
        ' 
        ' btnAdminLogin
        ' 
        btnAdminLogin.BackColor = Color.White
        btnAdminLogin.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnAdminLogin.Location = New Point(240, 198)
        btnAdminLogin.Name = "btnAdminLogin"
        btnAdminLogin.Size = New Size(312, 46)
        btnAdminLogin.TabIndex = 1
        btnAdminLogin.Text = "Admin Login"
        btnAdminLogin.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.White
        btnExit.Font = New Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point)
        btnExit.Location = New Point(240, 268)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(314, 46)
        btnExit.TabIndex = 2
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.CornflowerBlue
        ClientSize = New Size(800, 450)
        Controls.Add(btnExit)
        Controls.Add(btnAdminLogin)
        Controls.Add(btnMainApplication)
        Name = "frmMainMenu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmMainMenu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnMainApplication As Button
    Friend WithEvents btnAdminLogin As Button
    Friend WithEvents btnExit As Button
End Class
