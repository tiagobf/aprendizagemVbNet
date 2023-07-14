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
        Me.SuspendLayout()
        '
        'etiqueta
        '
        Me.etiqueta.AutoSize = True
        Me.etiqueta.Location = New System.Drawing.Point(10, 9)
        Me.etiqueta.Name = "etiqueta"
        Me.etiqueta.Size = New System.Drawing.Size(116, 20)
        Me.etiqueta.TabIndex = 0
        Me.etiqueta.Text = "Digite um texto:"
        '
        'texto
        '
        Me.texto.Location = New System.Drawing.Point(132, 6)
        Me.texto.Name = "texto"
        Me.texto.Size = New System.Drawing.Size(321, 27)
        Me.texto.TabIndex = 1
        Me.texto.Text = "Texto inicial"
        '
        'btnUm
        '
        Me.btnUm.Location = New System.Drawing.Point(12, 32)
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
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 238)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnSomar)
        Me.Controls.Add(Me.btnUm)
        Me.Controls.Add(Me.textNum2)
        Me.Controls.Add(Me.textNum1)
        Me.Controls.Add(Me.texto)
        Me.Controls.Add(Me.lblNum2)
        Me.Controls.Add(Me.lblNum1)
        Me.Controls.Add(Me.etiqueta)
        Me.Name = "Form1"
        Me.Text = "Form1"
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
End Class
