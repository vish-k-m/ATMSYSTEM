Public Class Form1
    ' Simulated accounts
    Private accounts As New List(Of Account) From
        {
        New Account("12345", "12345", 1000D),
        New Account("67890", "4321", 1500D),
        New Account("1234", "1234", 2000D),
        New Account("Rose", "1234", 10000D)
    }

    Public Shared CurrentAccount As Account

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        Dim accNo = TxtAccNo.Text.Trim()
        Dim pin = TxtPIN.Text.Trim()

        For Each acc In accounts
            If acc.AccountNumber = accNo AndAlso acc.CheckPIN(pin) Then
                CurrentAccount = acc
                MainForm.Show()
                Me.Hide()
                Exit Sub
            End If
        Next

        MessageBox.Show("Invalid Account Number or PIN", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
        Me.Close()
    End Sub
End Class
