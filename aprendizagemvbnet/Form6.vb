Imports Databasic
Imports MySql.Data.MySqlClient

Public Class Form6
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim connection As MySqlConnection = conectar()

        ' Create a command to select the `id` and `nome` from the `usuarios` table
        Dim command As New MySqlCommand("SELECT id, nome FROM usuarios", connection)

        ' Open the connection
        connection.Open()

        ' Create a data reader to read the results of the command
        Dim reader As MySqlDataReader = command.ExecuteReader()

        ' Iterate through the results of the command and add them to the combobox
        While reader.Read()
            Dim id As Integer = reader("id")
            Dim nome As String = reader("nome")
            ComboBox1.Items.Add(id & " - " & nome)
        End While

        ' Close the data reader
        reader.Close()

        ' Close the connection
        connection.Close()


    End Sub
End Class
