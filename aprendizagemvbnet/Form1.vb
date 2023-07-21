Public Class Form1

#Region "Funcoes"

    'Procedimento nao retorna valor
    Sub Saudacao()
        MsgBox("Funcao sem parametro. Ola!")
    End Sub

    'Funcao sem parametro retornando valor
    Function retonarUmValor()
        Dim saudacao As String
        saudacao = "Ola tudo bom"
        Return saudacao
    End Function

    'Funcao com parametro por valor
    Private Sub funcaoporValor(ByVal variavel As String)
        MsgBox(variavel)
        variavel = "Novo valor para a variavel passada"
        MsgBox(variavel)
    End Sub



    'Funcao com parametro por referencia
    Private Sub funcaoporReferencia(ByRef variavel As String)
        MsgBox(variavel)
        variavel = "valor modificado"
        MsgBox(variavel)
    End Sub


#End Region'Funcoes



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim inteirio As Integer = 1
        MsgBox(inteirio)
        Dim dia As Date = "14-07-23"
        MsgBox(dia)
        Dim dia2 As Date = "14-JUN-23"
        MsgBox(dia2)

#Region "Operacoes com Arrays"
        ''Array com tamanho definido
        'Dim meuarray(3) As String
        'meuarray(0) = "olá"
        'meuarray(1) = "codigo"
        'meuarray(2) = "facil"
        'MsgBox(meuarray(0) + " " + meuarray(1) + " " + meuarray(2))

        ''Array sem tamanho difinido
        'Dim meuarray2() As Integer
        'meuarray2 = New Integer() {1, 2, 3}
        'MsgBox(meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)
        ''Redefine o meuarray2 mantendo igual ate a terceira posicao //isso nao é comum de uso no vbnet mais presente no vb6
        'ReDim Preserve meuarray2(2)
        'MsgBox("Array meuarray2 redefinido com os mesmos dados: " + meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)
        'ReDim meuarray2(3)
        'MsgBox("Array meuarray2 redefinido zerando valores: " + meuarray2(0).ToString + " " + meuarray2(1).ToString + " " + meuarray2(2).ToString)

        ''Matrizes
        'Dim matriz(,) As Integer = {{1, 2, 3}, {4, 5, 6}}
        '' imprimi o valor da segunda linha e coluna do array
        'MsgBox(matriz(1, 1).ToString) '5
#End Region 'Operacoes com Arrays


#Region "Operações"
        'Dim num1, num2, operacao As Double
        'num1 = 4
        'num2 = 3
        'operacao = num1 / num2
        'MsgBox("Resultado da soma" + operacao.ToString)
#End Region 'Operações


        ' Alterado a propriedade de label e texto em tela
        texto.Text = "Texto alterado pelo codigo"
        texto.TextAlign = HorizontalAlignment.Right


#Region "Operação logica"
        'Dim resultado As Boolean
        'resultado = (1 = 1) And (2 = 2)
        'MsgBox(resultado)
        'resultado = (1 = 1) And (2 = 3)
        'MsgBox(resultado)
#End Region 'Operação logica


        'Colocando o Checkbox da Calculadora marcado inicialmente
        rdbDiv.Checked = True

#Region "EXEMPLO DE FOR"
        'Dim arrayNumeros(10) As Integer
        'Dim incremento As Integer
        'For incremento = 0 To 9
        '    arrayNumeros(incremento) = incremento + 1
        '    MsgBox("arrayNumeros (" + incremento.ToString + ")" + arrayNumeros(incremento).ToString)
        'Next
#End Region 'EXEMPLO DE FOR

#Region "EXEMPLO DO WHILE"
        'Dim x1 As Integer = 0
        'Do
        '    MsgBox("Valor atual ciclo while" + x1.ToString)
        '    x1 += 1
        'Loop While x1 < 3
#End Region 'EXEMPLO DO WHILE

#Region "Estudo de funcoes aula 18"
        Dim varX1 As String
        varX1 = "Texto Passado"
        'Variavel passada 
        funcaoporValor(varX1)
        'Continua com valor antes de passar para funcao
        MsgBox(varX1)


        Dim varX2 As String
        varX2 = "Texto 2 Passado"
        'Variavel passada 
        funcaoporReferencia(varX2)
        'Valor da variavel alterado apos passar pela funcao
        MsgBox(varX2)
#End Region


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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Condicional
        Dim number1, number2 As Integer
        number1 = textNum1.Text
        number2 = textNum2.Text
        If (number1 > number2) Then
            MsgBox("Numero 1 maior que numero 2")
        ElseIf (number1 = number2) Then
            MsgBox("Numero 1 igual ao numero 2")
        ElseIf (number1 < number2) Then
            MsgBox("Numero 1 menor que numero 2")
        End If
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Verifica a existencia de uma palavra num componente de texto
        If (txtPalavraOculta.Text.Contains("Agosto")) Then
            MsgBox("A frase contem a palavra Agosto")
        Else
            MsgBox("A frase NAO contem a palavra Agosto")
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim n1, n2 As Integer
        Dim resultado As Double

        n1 = txtNum1.Text
        n2 = txtNum2.Text

        ' Vericicar se o radiobutton esta selecionado
        If (rdbSoma.Checked = True) Then
            resultado = n1 + n2
        ElseIf (rdbSubtracao.Checked = True) Then
            resultado = n1 - n2
        ElseIf (rdbMult.Checked = True) Then
            resultado = n1 * n2
        ElseIf (rdbDiv.Checked = True) Then
            resultado = n1 / n2
        End If

        MsgBox("O Resultado da operação é :" + resultado)







    End Sub

    Private Sub btResponder_Click(sender As Object, e As EventArgs) Handles btResponder.Click
        'CHECKBOX
        Dim rock, reggae, funk, classico As Boolean

        If Me.ckRock.Checked = True Then
            rock = True
        End If
        If Me.ckReggae.Checked = True Then
            reggae = True
        End If
        If Me.ckFunk.Checked = True Then
            funk = True
        End If
        If Me.ckClassico.Checked = True Then
            classico = True
        End If

        MsgBox("Generos slecionaos :")
        If rock = True Then
            MsgBox("Rock")
        End If
        If reggae = True Then
            MsgBox("Reggae")
        End If
        If funk = True Then
            MsgBox("Funk")
        End If
        If classico = True Then
            MsgBox("Classico")
        End If


    End Sub

    Private Sub btExecutar2_Click(sender As Object, e As EventArgs) Handles btExecutar2.Click
        Dim n1, n2 As Integer
        Dim operacao As Double
        Dim opc As String
        If rdbSoma.Checked = True Then
            opc = "Soma"
        End If
        If rdbSubtracao.Checked = True Then
            opc = "Subtrair"
        End If
        If rdbMult.Checked = True Then
            opc = "Multiplicar"
        End If
        If rdbDiv.Checked = True Then
            opc = "Dividir"
        End If

        n1 = txtNum1.Text
        n2 = txtNum2.Text

        Select Case opc
            Case "Somar"
                operacao = n1 + n2
            Case "Subtrair"
                operacao = n1 - n2
            Case "Multiplicar"
                operacao = n1 * n2
            Case "Dividir"
                operacao = n1 / n2
            Case Else
                MsgBox("Não selecionou a operaçõ")
                Exit Sub
        End Select

        MsgBox("A operação tem como resultado :" + operacao.ToString)

    End Sub

    Private Sub Form2ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form2ToolStripMenuItem.Click
        Form2.ShowDialog()
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim ola As String
        ola = retonarUmValor()
        MsgBox(ola)
    End Sub

    Private Sub Form3ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form3ToolStripMenuItem.Click
        Form3.ShowDialog()
    End Sub

    Private Sub Form4validarEscritaSomenteLetrasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form4validarEscritaSomenteLetrasToolStripMenuItem.Click
        Form4.ShowDialog()
    End Sub

    Private Sub Form5DataTableComComboBoxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form5DataTableComComboBoxToolStripMenuItem.Click
        Form5.ShowDialog()
    End Sub

    Private Sub Form6BaseDeDadosAccessToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form6BaseDeDadosAccessToolStripMenuItem.Click
        Form6.ShowDialog()
    End Sub
End Class