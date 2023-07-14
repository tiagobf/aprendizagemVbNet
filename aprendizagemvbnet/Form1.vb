Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Variaveis
        Dim inteirio As Integer = 1
        MsgBox(inteirio)
        Dim dia As Date = "14-07-23"
        MsgBox(dia)
        Dim dia2 As Date = "14-JUN-23"
        MsgBox(dia2)

        'Array com tamanho definido
        Dim meuarray(3) As String
        meuarray(0) = "olá"
        meuarray(1) = "codigo"
        meuarray(2) = "facil"
        MsgBox(meuarray(0) + " " + meuarray(1) + " " + meuarray(2))

        'Array sem tamanho difinido
        Dim meuarray2() As Integer
        meuarray2 = New Integer() {1, 2, 3}
        MsgBox(meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)
        'Redefine o meuarray2 mantendo igual ate a terceira posicao //isso nao é comum de uso no vbnet mais presente no vb6
        ReDim Preserve meuarray2(2)
        MsgBox("Array meuarray2 redefinido com os mesmos dados: " + meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)
        ReDim meuarray2(3)
        MsgBox("Array meuarray2 redefinido zerando valores: " + meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)

        'Matrizes
        Dim matriz(,) As Integer = {{1, 2, 3}, {4, 5, 6}}
        ' imprimi o valor da segunda linha e coluna do array
        MsgBox(matriz(1, 1).ToString) '5

        'operações
        Dim num1, num2, operacao As Double
        num1 = 4
        num2 = 3
        operacao = num1 / num2
        MsgBox("Resultado da soma" + operacao.ToString)

        ' Alterado a propriedade de label e texto em tela
        texto.Text = "Texto alterado pelo codigo"
        texto.TextAlign = HorizontalAlignment.Right



    End Sub

    Private Sub btnUm_Click(sender As Object, e As EventArgs) Handles btnUm.Click
        MsgBox("Olá Usuario", MsgBoxStyle.Exclamation, "Titulo msgbox")
    End Sub

    Private Sub btnSomar_Click(sender As Object, e As EventArgs) Handles btnSomar.Click
        Dim n1, n2, opSoma As Integer
        n1 = textNum1.Text
        n2 = textNum2.Text
        opSoma = n1 + n2
        MsgBox("Somatorio de NUm1 e Num2 é" + opSoma.ToString)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class