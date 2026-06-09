Imports MySql.Data.MySqlClient

Public Class DBHelper

    ' ✏️ Change "root123" to YOUR MySQL password if different
    Private Shared connStr As String =
        "Server=localhost;Database=mini_bank;Uid=root;Pwd=mridhinie;"

    Public Shared Function GetConnection() As MySqlConnection
        Dim conn As New MySqlConnection(connStr)
        conn.Open()
        Return conn
    End Function

End Class
