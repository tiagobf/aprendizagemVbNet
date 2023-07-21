Public Class Form4
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim comparacao As Integer

        comparacao = StrComp("Texto 1", "Texto 2")
        MsgBox("comparacao string 1" + comparacao.ToString)
        comparacao = StrComp("Texto 1", "Texto 1")
        MsgBox("comparacao string 2" + comparacao.ToString)
        comparacao = StrComp("Texto 3", "Texto 2")
        MsgBox("comparacao string 3" + comparacao.ToString)
    End Sub

    Public Sub somenteNumeros(ByRef e As System.Windows.Forms.KeyPressEventArgs)
        ' Verificar se foi pressionado letras
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
            ' Verificar se foi pressionado letras enter,shith, control etc
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        MsgBox(e.KeyChar.ToString)
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        somenteNumeros(e)
    End Sub

    Private Sub TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox2.KeyPress
        'Chama função global criada no modeulo funcoes
        somenteLetras(e)
    End Sub

End Class