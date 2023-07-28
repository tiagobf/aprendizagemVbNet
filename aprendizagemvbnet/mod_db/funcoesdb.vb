Imports System.Data.OleDb
Imports MySql.Data.MySqlClient

Module funcoesdb

    ' Create a connection to the MySQL database
    Dim connectionString As String = "server=localhost;database=mydb;user=myuser;password=mypassword"
    Dim connection As New MySqlConnection(connectionString)


    Public Function conectar() As MySqlConnection
        Try
            Dim connectionString As String = "server=localhost;database=mydb;user=myuser;password=mypassword"
            Dim connection As New MySqlConnection(connectionString)
            Return connection
            MsgBox("Conectado com Exito")
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Function

End Module
