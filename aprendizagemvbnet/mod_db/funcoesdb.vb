Imports System.Data.OleDb

Module funcoesdb

    Dim filePath As String = "C:/Users/PC/source/repos/aprendizagemvbnet/aprendizagemvbnet/bin/Debug/net5.0-windows/codigofacilito.mdb"

    Dim connectionString As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};"
    Public conn As New OleDbConnection(connectionString)

    Public Sub conectar()
        Try
            conn.Open()
            MsgBox("Conectado com Exito")
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub

End Module
