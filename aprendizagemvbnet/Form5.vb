Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Criando DataTable
        Dim dt As DataTable = New DataTable("Tabela")

        'Adicionando colunas
        dt.Columns.Add("Codigo")
        dt.Columns.Add("Descricao")

        Dim dr As DataRow

        'Criando linha da DataTable
        dr = dt.NewRow()

        dr("Codigo") = 0
        dr("Descricao") = "Masculino"
        'Adicionado linha na DataTable
        dt.Rows.Add(dr)

        'Criando linha da DataTable
        dr = dt.NewRow()
        dr("Codigo") = 1
        dr("Descricao") = "Feminino"
        'Adicionado linha na DataTable
        dt.Rows.Add(dr)

        'Adicionando a DataTable ao Combobox
        cmbGenero.DataSource = dt
        cmbGenero.ValueMember = "Codigo"
        'Descricao vidsual que aparece no componente
        cmbGenero.DisplayMember = "Descricao"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MsgBox(cmbGenero.SelectedValue.ToString)
    End Sub
End Class