Public Class Account
    Public Property AccountNumber As String
    Public Property PIN As String
    Public Property Balance As Decimal

    Public Sub New(accNo As String, pin As String, balance As Decimal)
        AccountNumber = accNo
        Me.PIN = pin
        Me.Balance = balance
    End Sub

    Public Function CheckPIN(inputPin As String) As Boolean
        Return inputPin = PIN
    End Function

    Public Function Deposit(amount As Decimal) As Decimal
        Balance += amount
        Return Balance
    End Function

    Public Function Withdraw(amount As Decimal) As Boolean
        If amount <= Balance Then
            Balance -= amount
            Return True
        Else
            Return False
        End If
    End Function
End Class
