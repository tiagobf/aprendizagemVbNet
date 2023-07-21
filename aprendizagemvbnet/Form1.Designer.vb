<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.etiqueta = New System.Windows.Forms.Label()
        Me.texto = New System.Windows.Forms.TextBox()
        Me.btnUm = New System.Windows.Forms.Button()
        Me.textNum1 = New System.Windows.Forms.TextBox()
        Me.textNum2 = New System.Windows.Forms.TextBox()
        Me.lblNum1 = New System.Windows.Forms.Label()
        Me.lblNum2 = New System.Windows.Forms.Label()
        Me.btnSomar = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.txtPalavraOculta = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btExecutar2 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.txtNum2 = New System.Windows.Forms.TextBox()
        Me.txtNum1 = New System.Windows.Forms.TextBox()
        Me.rdbDiv = New System.Windows.Forms.RadioButton()
        Me.rdbMult = New System.Windows.Forms.RadioButton()
        Me.rdbSubtracao = New System.Windows.Forms.RadioButton()
        Me.rdbSoma = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ckRock = New System.Windows.Forms.CheckBox()
        Me.ckClassico = New System.Windows.Forms.CheckBox()
        Me.ckReggae = New System.Windows.Forms.CheckBox()
        Me.ckFunk = New System.Windows.Forms.CheckBox()
        Me.btResponder = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ArquivoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NovoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AbrirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Form2ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Form3ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Form4validarEscritaSomenteLetrasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Form5DataTableComComboBoxToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EncerrarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SairToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Form6BaseDeDadosAccessToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'etiqueta
        '
        Me.etiqueta.AutoSize = True
        Me.etiqueta.Location = New System.Drawing.Point(12, 44)
        Me.etiqueta.Name = "etiqueta"
        Me.etiqueta.Size = New System.Drawing.Size(116, 20)
        Me.etiqueta.TabIndex = 0
        Me.etiqueta.Text = "Digite um texto:"
        '
        'texto
        '
        Me.texto.Location = New System.Drawing.Point(134, 41)
        Me.texto.Name = "texto"
        Me.texto.Size = New System.Drawing.Size(321, 27)
        Me.texto.TabIndex = 1
        Me.texto.Text = "Texto inicial"
        '
        'btnUm
        '
        Me.btnUm.Location = New System.Drawing.Point(14, 74)
        Me.btnUm.Name = "btnUm"
        Me.btnUm.Size = New System.Drawing.Size(94, 29)
        Me.btnUm.TabIndex = 2
        Me.btnUm.Text = "Saudar"
        Me.btnUm.UseVisualStyleBackColor = True
        '
        'textNum1
        '
        Me.textNum1.Location = New System.Drawing.Point(12, 140)
        Me.textNum1.Name = "textNum1"
        Me.textNum1.Size = New System.Drawing.Size(94, 27)
        Me.textNum1.TabIndex = 1
        '
        'textNum2
        '
        Me.textNum2.Location = New System.Drawing.Point(112, 140)
        Me.textNum2.Name = "textNum2"
        Me.textNum2.Size = New System.Drawing.Size(94, 27)
        Me.textNum2.TabIndex = 1
        '
        'lblNum1
        '
        Me.lblNum1.AutoSize = True
        Me.lblNum1.Location = New System.Drawing.Point(12, 117)
        Me.lblNum1.Name = "lblNum1"
        Me.lblNum1.Size = New System.Drawing.Size(75, 20)
        Me.lblNum1.TabIndex = 0
        Me.lblNum1.Text = "Numero 1"
        '
        'lblNum2
        '
        Me.lblNum2.AutoSize = True
        Me.lblNum2.Location = New System.Drawing.Point(112, 117)
        Me.lblNum2.Name = "lblNum2"
        Me.lblNum2.Size = New System.Drawing.Size(75, 20)
        Me.lblNum2.TabIndex = 0
        Me.lblNum2.Text = "Numero 2"
        '
        'btnSomar
        '
        Me.btnSomar.Location = New System.Drawing.Point(12, 183)
        Me.btnSomar.Name = "btnSomar"
        Me.btnSomar.Size = New System.Drawing.Size(94, 29)
        Me.btnSomar.TabIndex = 3
        Me.btnSomar.Text = "Somar"
        Me.btnSomar.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(454, 197)
        Me.Button1.Name = "Button1"
        Me.Button1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Button1.Size = New System.Drawing.Size(94, 29)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "Fechar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(113, 182)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(94, 29)
        Me.Button2.TabIndex = 5
        Me.Button2.Text = "Comparar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'txtPalavraOculta
        '
        Me.txtPalavraOculta.Location = New System.Drawing.Point(11, 255)
        Me.txtPalavraOculta.Name = "txtPalavraOculta"
        Me.txtPalavraOculta.Size = New System.Drawing.Size(195, 27)
        Me.txtPalavraOculta.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(13, 224)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(317, 20)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Verifica frase que contenha a palavra ""Agosto"""
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(212, 253)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(94, 29)
        Me.Button3.TabIndex = 8
        Me.Button3.Text = "Verifica"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btExecutar2)
        Me.GroupBox1.Controls.Add(Me.Button4)
        Me.GroupBox1.Controls.Add(Me.txtNum2)
        Me.GroupBox1.Controls.Add(Me.txtNum1)
        Me.GroupBox1.Controls.Add(Me.rdbDiv)
        Me.GroupBox1.Controls.Add(Me.rdbMult)
        Me.GroupBox1.Controls.Add(Me.rdbSubtracao)
        Me.GroupBox1.Controls.Add(Me.rdbSoma)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 297)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(308, 169)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Calc"
        '
        'btExecutar2
        '
        Me.btExecutar2.Location = New System.Drawing.Point(170, 133)
        Me.btExecutar2.Name = "btExecutar2"
        Me.btExecutar2.Size = New System.Drawing.Size(125, 29)
        Me.btExecutar2.TabIndex = 7
        Me.btExecutar2.Text = "Executar 2"
        Me.btExecutar2.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(170, 98)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(125, 29)
        Me.Button4.TabIndex = 6
        Me.Button4.Text = "Executar"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'txtNum2
        '
        Me.txtNum2.Location = New System.Drawing.Point(170, 59)
        Me.txtNum2.Name = "txtNum2"
        Me.txtNum2.Size = New System.Drawing.Size(125, 27)
        Me.txtNum2.TabIndex = 5
        '
        'txtNum1
        '
        Me.txtNum1.Location = New System.Drawing.Point(170, 26)
        Me.txtNum1.Name = "txtNum1"
        Me.txtNum1.Size = New System.Drawing.Size(125, 27)
        Me.txtNum1.TabIndex = 4
        '
        'rdbDiv
        '
        Me.rdbDiv.AutoSize = True
        Me.rdbDiv.Location = New System.Drawing.Point(7, 104)
        Me.rdbDiv.Name = "rdbDiv"
        Me.rdbDiv.Size = New System.Drawing.Size(79, 24)
        Me.rdbDiv.TabIndex = 3
        Me.rdbDiv.TabStop = True
        Me.rdbDiv.Text = "Divisão"
        Me.rdbDiv.UseVisualStyleBackColor = True
        '
        'rdbMult
        '
        Me.rdbMult.AutoSize = True
        Me.rdbMult.Location = New System.Drawing.Point(7, 77)
        Me.rdbMult.Name = "rdbMult"
        Me.rdbMult.Size = New System.Drawing.Size(120, 24)
        Me.rdbMult.TabIndex = 2
        Me.rdbMult.TabStop = True
        Me.rdbMult.Text = "Multiplicação"
        Me.rdbMult.UseVisualStyleBackColor = True
        '
        'rdbSubtracao
        '
        Me.rdbSubtracao.AutoSize = True
        Me.rdbSubtracao.Location = New System.Drawing.Point(7, 52)
        Me.rdbSubtracao.Name = "rdbSubtracao"
        Me.rdbSubtracao.Size = New System.Drawing.Size(97, 24)
        Me.rdbSubtracao.TabIndex = 1
        Me.rdbSubtracao.TabStop = True
        Me.rdbSubtracao.Text = "Subtração"
        Me.rdbSubtracao.UseVisualStyleBackColor = True
        '
        'rdbSoma
        '
        Me.rdbSoma.AutoSize = True
        Me.rdbSoma.Location = New System.Drawing.Point(7, 27)
        Me.rdbSoma.Name = "rdbSoma"
        Me.rdbSoma.Size = New System.Drawing.Size(68, 24)
        Me.rdbSoma.TabIndex = 0
        Me.rdbSoma.TabStop = True
        Me.rdbSoma.Text = "Soma"
        Me.rdbSoma.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(13, 478)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(151, 20)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Qual Ritimo favorito?"
        '
        'ckRock
        '
        Me.ckRock.AutoSize = True
        Me.ckRock.Location = New System.Drawing.Point(18, 502)
        Me.ckRock.Name = "ckRock"
        Me.ckRock.Size = New System.Drawing.Size(63, 24)
        Me.ckRock.TabIndex = 11
        Me.ckRock.Text = "Rock"
        Me.ckRock.UseVisualStyleBackColor = True
        '
        'ckClassico
        '
        Me.ckClassico.AutoSize = True
        Me.ckClassico.Location = New System.Drawing.Point(18, 532)
        Me.ckClassico.Name = "ckClassico"
        Me.ckClassico.Size = New System.Drawing.Size(84, 24)
        Me.ckClassico.TabIndex = 12
        Me.ckClassico.Text = "Classico"
        Me.ckClassico.UseVisualStyleBackColor = True
        '
        'ckReggae
        '
        Me.ckReggae.AutoSize = True
        Me.ckReggae.Location = New System.Drawing.Point(132, 502)
        Me.ckReggae.Name = "ckReggae"
        Me.ckReggae.Size = New System.Drawing.Size(82, 24)
        Me.ckReggae.TabIndex = 13
        Me.ckReggae.Text = "Reggae"
        Me.ckReggae.UseVisualStyleBackColor = True
        '
        'ckFunk
        '
        Me.ckFunk.AutoSize = True
        Me.ckFunk.Location = New System.Drawing.Point(132, 532)
        Me.ckFunk.Name = "ckFunk"
        Me.ckFunk.Size = New System.Drawing.Size(61, 24)
        Me.ckFunk.TabIndex = 14
        Me.ckFunk.Text = "Funk"
        Me.ckFunk.UseVisualStyleBackColor = True
        '
        'btResponder
        '
        Me.btResponder.Location = New System.Drawing.Point(17, 572)
        Me.btResponder.Name = "btResponder"
        Me.btResponder.Size = New System.Drawing.Size(94, 29)
        Me.btResponder.TabIndex = 15
        Me.btResponder.Text = "Responder"
        Me.btResponder.UseVisualStyleBackColor = True
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ArquivoToolStripMenuItem, Me.SairToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(560, 28)
        Me.MenuStrip1.TabIndex = 16
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ArquivoToolStripMenuItem
        '
        Me.ArquivoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NovoToolStripMenuItem, Me.AbrirToolStripMenuItem, Me.EncerrarToolStripMenuItem})
        Me.ArquivoToolStripMenuItem.Name = "ArquivoToolStripMenuItem"
        Me.ArquivoToolStripMenuItem.Size = New System.Drawing.Size(75, 24)
        Me.ArquivoToolStripMenuItem.Text = "Arquivo"
        '
        'NovoToolStripMenuItem
        '
        Me.NovoToolStripMenuItem.Name = "NovoToolStripMenuItem"
        Me.NovoToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.NovoToolStripMenuItem.Text = "&Novo"
        '
        'AbrirToolStripMenuItem
        '
        Me.AbrirToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Form2ToolStripMenuItem, Me.Form3ToolStripMenuItem, Me.Form4validarEscritaSomenteLetrasToolStripMenuItem, Me.Form5DataTableComComboBoxToolStripMenuItem, Me.Form6BaseDeDadosAccessToolStripMenuItem})
        Me.AbrirToolStripMenuItem.Name = "AbrirToolStripMenuItem"
        Me.AbrirToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.AbrirToolStripMenuItem.Text = "A&brir"
        '
        'Form2ToolStripMenuItem
        '
        Me.Form2ToolStripMenuItem.Name = "Form2ToolStripMenuItem"
        Me.Form2ToolStripMenuItem.Size = New System.Drawing.Size(341, 26)
        Me.Form2ToolStripMenuItem.Text = "Form2"
        '
        'Form3ToolStripMenuItem
        '
        Me.Form3ToolStripMenuItem.Name = "Form3ToolStripMenuItem"
        Me.Form3ToolStripMenuItem.Size = New System.Drawing.Size(341, 26)
        Me.Form3ToolStripMenuItem.Text = "Form3 (Click e keypress)"
        '
        'Form4validarEscritaSomenteLetrasToolStripMenuItem
        '
        Me.Form4validarEscritaSomenteLetrasToolStripMenuItem.Name = "Form4validarEscritaSomenteLetrasToolStripMenuItem"
        Me.Form4validarEscritaSomenteLetrasToolStripMenuItem.Size = New System.Drawing.Size(341, 26)
        Me.Form4validarEscritaSomenteLetrasToolStripMenuItem.Text = "Form4 (validar escrita somente letras)"
        '
        'Form5DataTableComComboBoxToolStripMenuItem
        '
        Me.Form5DataTableComComboBoxToolStripMenuItem.Name = "Form5DataTableComComboBoxToolStripMenuItem"
        Me.Form5DataTableComComboBoxToolStripMenuItem.Size = New System.Drawing.Size(341, 26)
        Me.Form5DataTableComComboBoxToolStripMenuItem.Text = "Form5 (Data Table com comboBox)"
        '
        'EncerrarToolStripMenuItem
        '
        Me.EncerrarToolStripMenuItem.Name = "EncerrarToolStripMenuItem"
        Me.EncerrarToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.EncerrarToolStripMenuItem.Text = "Ence&rrar"
        '
        'SairToolStripMenuItem
        '
        Me.SairToolStripMenuItem.Name = "SairToolStripMenuItem"
        Me.SairToolStripMenuItem.Size = New System.Drawing.Size(48, 24)
        Me.SairToolStripMenuItem.Text = "Sair"
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(114, 74)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(94, 29)
        Me.Button5.TabIndex = 17
        Me.Button5.Text = "Saudacao 2"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Form6BaseDeDadosAccessToolStripMenuItem
        '
        Me.Form6BaseDeDadosAccessToolStripMenuItem.Name = "Form6BaseDeDadosAccessToolStripMenuItem"
        Me.Form6BaseDeDadosAccessToolStripMenuItem.Size = New System.Drawing.Size(341, 26)
        Me.Form6BaseDeDadosAccessToolStripMenuItem.Text = "Form6 (Base de dados Access)"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 616)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.btResponder)
        Me.Controls.Add(Me.ckFunk)
        Me.Controls.Add(Me.ckReggae)
        Me.Controls.Add(Me.ckClassico)
        Me.Controls.Add(Me.ckRock)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtPalavraOculta)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnSomar)
        Me.Controls.Add(Me.btnUm)
        Me.Controls.Add(Me.textNum2)
        Me.Controls.Add(Me.textNum1)
        Me.Controls.Add(Me.texto)
        Me.Controls.Add(Me.lblNum2)
        Me.Controls.Add(Me.lblNum1)
        Me.Controls.Add(Me.etiqueta)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents etiqueta As Label
    Friend WithEvents texto As TextBox
    Friend WithEvents btnUm As Button
    Friend WithEvents textNum1 As TextBox
    Friend WithEvents textNum2 As TextBox
    Friend WithEvents lblNum1 As Label
    Friend WithEvents lblNum2 As Label
    Friend WithEvents btnSomar As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents txtPalavraOculta As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Button4 As Button
    Friend WithEvents txtNum2 As TextBox
    Friend WithEvents txtNum1 As TextBox
    Friend WithEvents rdbDiv As RadioButton
    Friend WithEvents rdbMult As RadioButton
    Friend WithEvents rdbSubtracao As RadioButton
    Friend WithEvents rdbSoma As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents ckRock As CheckBox
    Friend WithEvents ckClassico As CheckBox
    Friend WithEvents ckReggae As CheckBox
    Friend WithEvents ckFunk As CheckBox
    Friend WithEvents btResponder As Button
    Friend WithEvents btExecutar2 As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ArquivoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NovoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AbrirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form2ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EncerrarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SairToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button5 As Button
    Friend WithEvents Form3ToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form4validarEscritaSomenteLetrasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form5DataTableComComboBoxToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Form6BaseDeDadosAccessToolStripMenuItem As ToolStripMenuItem
End Class
