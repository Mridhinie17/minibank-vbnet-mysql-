Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Drawing

Public Class Dashboard
    Inherits Form

    Private _userId As Integer
    Private _username As String
    Private _accountId As Integer

    Private lblWelcome As Label
    Private lblBalance As Label
    Private lblLoan As Label
    Private txtAmount As TextBox
    Private lstTransactions As ListBox

    Public Sub New(userId As Integer, username As String)
        _userId = userId
        _username = username
        BuildUI()
        LoadDashboard()
    End Sub

    ' ── Build the UI ─────────────────────────────────────────
    Private Sub BuildUI()
        Me.Text = "Mini Bank - Dashboard"
        Me.Size = New Size(540, 620)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.White

        lblWelcome = New Label With {
            .Font = New Font("Arial", 13, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 80, 160),
            .Location = New Point(20, 15), .AutoSize = True
        }

        lblBalance = New Label With {
            .Font = New Font("Arial", 11),
            .Location = New Point(20, 48), .AutoSize = True
        }

        lblLoan = New Label With {
            .Font = New Font("Arial", 10),
            .ForeColor = Color.DarkRed,
            .Location = New Point(20, 75), .AutoSize = True
        }

        Dim lblAmt As New Label With {
            .Text = "Amount (Rs):",
            .Location = New Point(20, 115), .AutoSize = True
        }

        txtAmount = New TextBox With {
            .Location = New Point(130, 112), .Width = 140
        }

        Dim btnDeposit As New Button With {
            .Text = "Deposit", .Location = New Point(20, 148),
            .Width = 100, .BackColor = Color.FromArgb(40, 160, 80),
            .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat
        }
        Dim btnWithdraw As New Button With {
            .Text = "Withdraw", .Location = New Point(135, 148),
            .Width = 100, .BackColor = Color.FromArgb(200, 60, 60),
            .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat
        }
        Dim btnLoan As New Button With {
            .Text = "Apply Loan", .Location = New Point(250, 148),
            .Width = 100, .BackColor = Color.FromArgb(30, 80, 160),
            .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat
        }
        Dim btnRefresh As New Button With {
            .Text = "Refresh", .Location = New Point(365, 148),
            .Width = 80, .FlatStyle = FlatStyle.Flat
        }

        Dim lblHistory As New Label With {
            .Text = "Transaction History:",
            .Font = New Font("Arial", 10, FontStyle.Bold),
            .Location = New Point(20, 192), .AutoSize = True
        }

        lstTransactions = New ListBox With {
            .Location = New Point(20, 216),
            .Size = New Size(480, 290),
            .Font = New Font("Courier New", 9)
        }

        Dim btnLogout As New Button With {
            .Text = "Logout", .Location = New Point(405, 525),
            .Width = 90, .BackColor = Color.LightCoral,
            .FlatStyle = FlatStyle.Flat
        }

        AddHandler btnDeposit.Click,  AddressOf DoDeposit
        AddHandler btnWithdraw.Click, AddressOf DoWithdraw
        AddHandler btnLoan.Click,     AddressOf ApplyLoan
        AddHandler btnRefresh.Click,  Sub(s, ev) LoadDashboard()
        AddHandler btnLogout.Click,   AddressOf DoLogout

        Me.Controls.AddRange({
            lblWelcome, lblBalance, lblLoan, lblAmt, txtAmount,
            btnDeposit, btnWithdraw, btnLoan, btnRefresh,
            lblHistory, lstTransactions, btnLogout
        })
    End Sub

    ' ── Load all data (uses YOUR exact JOIN from screenshot) ──
    Private Sub LoadDashboard()
        Try
            Using conn As MySqlConnection = DBHelper.GetConnection()

                ' QUERY 1: JOIN users + accounts + loans
                ' This is the SAME query visible in your Workbench screenshot
                Dim sqlJoin As String =
                    "SELECT u.name, a.account_id, a.balance, " &
                    "       COALESCE(l.loan_id, 0) AS loan_id, " &
                    "       COALESCE(l.amount, 0) AS loan_amount, " &
                    "       COALESCE(l.status, 'No Loan') AS status " &
                    "FROM users u " &
                    "JOIN accounts a ON u.user_id = a.user_id " &
                    "LEFT JOIN loans l ON a.account_id = l.account_id " &
                    "WHERE u.user_id = @uid"

                Dim cmd1 As New MySqlCommand(sqlJoin, conn)
                cmd1.Parameters.AddWithValue("@uid", _userId)
                Dim dr As MySqlDataReader = cmd1.ExecuteReader()

                If dr.Read() Then
                    _accountId = dr.GetInt32("account_id")
                    Dim balance As Decimal = dr.GetDecimal("balance")
                    Dim loanAmt As Decimal = dr.GetDecimal("loan_amount")
                    Dim loanStatus As String = dr.GetString("status")

                    lblWelcome.Text = "Welcome, " & _username & "!"
                    lblBalance.Text = "Balance: Rs " & balance.ToString("N2") &
                                      "   |   Account ID: " & _accountId
                    lblLoan.Text = If(loanStatus = "No Loan",
                                      "Loans: None",
                                      "Active Loan: Rs " & loanAmt.ToString("N2") &
                                      "  [" & loanStatus & "]")
                End If
                dr.Close()

                ' QUERY 2: Get last 20 transactions for this account
                Dim cmd2 As New MySqlCommand(
                    "SELECT amount, type, txn_date FROM transactions " &
                    "WHERE account_id = @aid ORDER BY txn_date DESC LIMIT 20", conn)
                cmd2.Parameters.AddWithValue("@aid", _accountId)

                lstTransactions.Items.Clear()
                lstTransactions.Items.Add(String.Format("{0,-20} {1,-10} {2,12}",
                                                        "Date & Time", "Type", "Amount"))
                lstTransactions.Items.Add(New String("-"c, 46))

                Dim dr2 As MySqlDataReader = cmd2.ExecuteReader()
                While dr2.Read()
                    Dim d As String = dr2.GetDateTime("txn_date").ToString("dd/MM/yy HH:mm")
                    Dim t As String = dr2.GetString("type")
                    Dim a As String = "Rs " & dr2.GetDecimal("amount").ToString("N2")
                    Dim arrow As String = If(t = "deposit", "[+]", "[-]")
                    lstTransactions.Items.Add(
                        String.Format("{0,-20} {1,-10} {2,12}", d, arrow & t, a))
                End While
                dr2.Close()

                If lstTransactions.Items.Count = 2 Then
                    lstTransactions.Items.Add("   No transactions yet.")
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' ── Deposit ───────────────────────────────────────────────
    Private Sub DoDeposit(sender As Object, e As EventArgs)
        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Enter a valid amount.") : Return
        End If
        Try
            Using conn As MySqlConnection = DBHelper.GetConnection()
                ' UPDATE accounts balance
                Dim cmd1 As New MySqlCommand(
                    "UPDATE accounts SET balance = balance + @amt WHERE account_id = @aid", conn)
                cmd1.Parameters.AddWithValue("@amt", amount)
                cmd1.Parameters.AddWithValue("@aid", _accountId)
                cmd1.ExecuteNonQuery()

                ' INSERT into transactions
                Dim cmd2 As New MySqlCommand(
                    "INSERT INTO transactions (account_id, amount, type) VALUES (@aid, @amt, 'deposit')", conn)
                cmd2.Parameters.AddWithValue("@aid", _accountId)
                cmd2.Parameters.AddWithValue("@amt", amount)
                cmd2.ExecuteNonQuery()
            End Using
            txtAmount.Clear()
            MessageBox.Show("Rs " & amount.ToString("N2") & " deposited!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDashboard()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ── Withdraw ──────────────────────────────────────────────
    Private Sub DoWithdraw(sender As Object, e As EventArgs)
        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Enter a valid amount.") : Return
        End If
        Try
            Using conn As MySqlConnection = DBHelper.GetConnection()
                ' Check balance first
                Dim cmdChk As New MySqlCommand(
                    "SELECT balance FROM accounts WHERE account_id = @aid", conn)
                cmdChk.Parameters.AddWithValue("@aid", _accountId)
                Dim bal As Decimal = CDec(cmdChk.ExecuteScalar())

                If amount > bal Then
                    MessageBox.Show("Insufficient balance! Available: Rs " & bal.ToString("N2"),
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim cmd1 As New MySqlCommand(
                    "UPDATE accounts SET balance = balance - @amt WHERE account_id = @aid", conn)
                cmd1.Parameters.AddWithValue("@amt", amount)
                cmd1.Parameters.AddWithValue("@aid", _accountId)
                cmd1.ExecuteNonQuery()

                Dim cmd2 As New MySqlCommand(
                    "INSERT INTO transactions (account_id, amount, type) VALUES (@aid, @amt, 'withdraw')", conn)
                cmd2.Parameters.AddWithValue("@aid", _accountId)
                cmd2.Parameters.AddWithValue("@amt", amount)
                cmd2.ExecuteNonQuery()
            End Using
            txtAmount.Clear()
            MessageBox.Show("Rs " & amount.ToString("N2") & " withdrawn!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDashboard()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ── Apply Loan ────────────────────────────────────────────
    Private Sub ApplyLoan(sender As Object, e As EventArgs)
        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Enter loan amount.") : Return
        End If
        If MessageBox.Show("Apply for loan of Rs " & amount.ToString("N2") & "?",
                           "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn As MySqlConnection = DBHelper.GetConnection()
                    Dim cmd1 As New MySqlCommand(
                        "INSERT INTO loans (account_id, amount, status) VALUES (@aid, @amt, 'active')", conn)
                    cmd1.Parameters.AddWithValue("@aid", _accountId)
                    cmd1.Parameters.AddWithValue("@amt", amount)
                    cmd1.ExecuteNonQuery()

                    ' Credit loan amount to balance
                    Dim cmd2 As New MySqlCommand(
                        "UPDATE accounts SET balance = balance + @amt WHERE account_id = @aid", conn)
                    cmd2.Parameters.AddWithValue("@amt", amount)
                    cmd2.Parameters.AddWithValue("@aid", _accountId)
                    cmd2.ExecuteNonQuery()
                End Using
                txtAmount.Clear()
                MessageBox.Show("Loan approved and credited!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDashboard()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End If
    End Sub

    ' ── Logout ────────────────────────────────────────────────
    Private Sub DoLogout(sender As Object, e As EventArgs)
        Me.Close()
        Form1.Show()
    End Sub

End Class
