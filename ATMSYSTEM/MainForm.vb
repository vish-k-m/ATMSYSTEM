Public Class MainForm
    Private LoginForm As Object

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LblWelcome.Text = "Welcome, Account: " & Form1.CurrentAccount.AccountNumber
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles BtnLogout.Click
        Form1.CurrentAccount = Nothing
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub BtnCheckBalance_Click(sender As Object, e As EventArgs) Handles BtnCheckBalance.Click
        MessageBox.Show("Balance: " & Form1.CurrentAccount.Balance.ToString("C2"))
    End Sub

    Private Sub BtnWithdraw_Click(sender As Object, e As EventArgs) Handles BtnWithdraw.Click
        Dim input = InputBox("Enter withdrawal amount:")
        Dim amount As Decimal
        If Decimal.TryParse(input, amount) Then
            If Form1.CurrentAccount.Withdraw(amount) Then
                MessageBox.Show("Withdrawal successful!")
            Else
                MessageBox.Show("Insufficient balance.")
            End If
        Else
            MessageBox.Show("Invalid amount.")
        End If
    End Sub

    Private Sub BtnDeposit_Click(sender As Object, e As EventArgs) Handles BtnDeposit.Click
        Dim input = InputBox("Enter deposit amount:")
        Dim amount As Decimal
        If Decimal.TryParse(input, amount) Then
            Form1.CurrentAccount.Deposit(amount)
            MessageBox.Show("Deposit successful!")
        Else
            MessageBox.Show("Invalid amount.")
        End If
    End Sub

    Private Sub LblWelcome_Click(sender As Object, e As EventArgs) Handles LblWelcome.Click

    End Sub
End Class