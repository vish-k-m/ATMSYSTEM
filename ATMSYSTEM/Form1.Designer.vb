<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        LblAccNo = New Label()
        LblPIN = New Label()
        TxtAccNo = New TextBox()
        TxtPIN = New TextBox()
        BtnLogin = New Button()
        BtnClose = New Button()
        SuspendLayout()
        ' 
        ' LblAccNo
        ' 
        LblAccNo.AutoSize = True
        LblAccNo.Location = New Point(25, 27)
        LblAccNo.Name = "LblAccNo"
        LblAccNo.Size = New Size(147, 25)
        LblAccNo.TabIndex = 0
        LblAccNo.Text = "Account Number"
        ' 
        ' LblPIN
        ' 
        LblPIN.AutoSize = True
        LblPIN.Location = New Point(25, 97)
        LblPIN.Name = "LblPIN"
        LblPIN.Size = New Size(40, 25)
        LblPIN.TabIndex = 1
        LblPIN.Text = "PIN"
        ' 
        ' TxtAccNo
        ' 
        TxtAccNo.Location = New Point(268, 19)
        TxtAccNo.Name = "TxtAccNo"
        TxtAccNo.Size = New Size(150, 31)
        TxtAccNo.TabIndex = 2
        ' 
        ' TxtPIN
        ' 
        TxtPIN.Location = New Point(268, 91)
        TxtPIN.Name = "TxtPIN"
        TxtPIN.PasswordChar = "*"c
        TxtPIN.Size = New Size(150, 31)
        TxtPIN.TabIndex = 3
        ' 
        ' BtnLogin
        ' 
        BtnLogin.Location = New Point(61, 181)
        BtnLogin.Name = "BtnLogin"
        BtnLogin.Size = New Size(112, 95)
        BtnLogin.TabIndex = 4
        BtnLogin.Text = "Login"
        BtnLogin.UseVisualStyleBackColor = True
        ' 
        ' BtnClose
        ' 
        BtnClose.Location = New Point(451, 168)
        BtnClose.Name = "BtnClose"
        BtnClose.Size = New Size(112, 108)
        BtnClose.TabIndex = 5
        BtnClose.Text = "Close"
        BtnClose.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnClose)
        Controls.Add(BtnLogin)
        Controls.Add(TxtPIN)
        Controls.Add(TxtAccNo)
        Controls.Add(LblPIN)
        Controls.Add(LblAccNo)
        Name = "Form1"
        Text = "Login Form"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblAccNo As Label
    Friend WithEvents LblPIN As Label
    Friend WithEvents TxtAccNo As TextBox
    Friend WithEvents TxtPIN As TextBox
    Friend WithEvents BtnLogin As Button
    Friend WithEvents BtnClose As Button

End Class
