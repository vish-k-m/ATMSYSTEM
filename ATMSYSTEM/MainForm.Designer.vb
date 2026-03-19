<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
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
        LblWelcome = New Label()
        BtnCheckBalance = New Button()
        BtnDeposit = New Button()
        BtnWithdraw = New Button()
        BtnLogout = New Button()
        SuspendLayout()
        ' 
        ' LblWelcome
        ' 
        LblWelcome.AutoSize = True
        LblWelcome.Location = New Point(23, 28)
        LblWelcome.Name = "LblWelcome"
        LblWelcome.Size = New Size(85, 25)
        LblWelcome.TabIndex = 0
        LblWelcome.Text = "Welcome"
        ' 
        ' BtnCheckBalance
        ' 
        BtnCheckBalance.Location = New Point(32, 93)
        BtnCheckBalance.Name = "BtnCheckBalance"
        BtnCheckBalance.Size = New Size(112, 88)
        BtnCheckBalance.TabIndex = 1
        BtnCheckBalance.Text = "Check Balance"
        BtnCheckBalance.UseVisualStyleBackColor = True
        ' 
        ' BtnDeposit
        ' 
        BtnDeposit.Location = New Point(32, 223)
        BtnDeposit.Name = "BtnDeposit"
        BtnDeposit.Size = New Size(112, 109)
        BtnDeposit.TabIndex = 2
        BtnDeposit.Text = "Deposit"
        BtnDeposit.UseVisualStyleBackColor = True
        ' 
        ' BtnWithdraw
        ' 
        BtnWithdraw.Location = New Point(489, 93)
        BtnWithdraw.Name = "BtnWithdraw"
        BtnWithdraw.Size = New Size(112, 88)
        BtnWithdraw.TabIndex = 3
        BtnWithdraw.Text = "Withdraw"
        BtnWithdraw.UseVisualStyleBackColor = True
        ' 
        ' BtnLogout
        ' 
        BtnLogout.Location = New Point(489, 223)
        BtnLogout.Name = "BtnLogout"
        BtnLogout.Size = New Size(112, 109)
        BtnLogout.TabIndex = 4
        BtnLogout.Text = "Logout"
        BtnLogout.UseVisualStyleBackColor = True
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnLogout)
        Controls.Add(BtnWithdraw)
        Controls.Add(BtnDeposit)
        Controls.Add(BtnCheckBalance)
        Controls.Add(LblWelcome)
        Name = "MainForm"
        Text = "MainForm"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblWelcome As Label
    Friend WithEvents BtnCheckBalance As Button
    Friend WithEvents BtnDeposit As Button
    Friend WithEvents BtnWithdraw As Button
    Friend WithEvents BtnLogout As Button
End Class
