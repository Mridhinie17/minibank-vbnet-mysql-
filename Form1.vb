Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Mini Bank - Login"
        Me.Size = New Size(360, 260)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.White

        Dim lblTitle As New Label With {
            .Text = "Mini Bank Login",
            .Font = New Font("Arial", 14, FontStyle.Bold),
            .Location = New Point(70, 20),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(30, 80, 160)
        }

        Dim lblUser As New Label With {.Text = "Username:", .Location = New Point(30, 75), .AutoSize = True}
        Dim lblPass As New Label With {.Text = "Password:", .Location = New Point(30, 115), .AutoSize = True}

        Dim txtUsername As New TextBox With {
            .Name = "txtUsername", .Location = New Point(120, 72), .Width = 180
        }
        Dim txtPassword As New TextBox With {
            .Name = "txtPassword", .Location = New Point(120, 112),
            .Width = 180, .PasswordChar = "*"c
        }

        Dim lblHint As New Label With {
            .Text = "e.g.  Jiya / jiya123",
            .Location = New Point(120, 138),
            .AutoSize = True,
            .ForeColor = Color.Gray,
            .Font = New Font("Arial", 8)
        }

        Dim btnLogin As New Button With {
            .Text = "Login",
            .Location = New Point(120, 165),
            .Width = 100,
            .BackColor = Color.FromArgb(30, 80, 160),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat
        }

        AddHandler btnLogin.Click, AddressOf btnLogin_Click
        Me.Controls.AddRange({lblTitle, lblUser, lblPass, txtUsername, txtPassword, lblHint, btnLogin})
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim txtUsername As TextBox = CType(Me.Controls("txtUsername"), TextBox)
        Dim txtPassword As TextBox = CType(Me.Controls("txtPassword"), TextBox)

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("Please enter username and password.")
            Return
        End If

        Try
            Using conn As MySqlConnection = DBHelper.GetConnection()
                ' Matches YOUR users table: name + password columns
                Dim cmd As New MySqlCommand(
                    "SELECT user_id FROM users WHERE name=@name AND password=@pass", conn)
                cmd.Parameters.AddWithValue("@name", username)
                cmd.Parameters.AddWithValue("@pass", password)

                Dim userId As Object = cmd.ExecuteScalar()

                If userId IsNot Nothing Then
                    Dim dash As New Dashboard(CInt(userId), username)
                    dash.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Invalid username or password.", "Login Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Cannot connect to database." & vbNewLine &
                            "Check MySQL is running and password in DBHelper.vb." &
                            vbNewLine & vbNewLine & ex.Message, "Connection Error")
        End Try
    End Sub

End Class
