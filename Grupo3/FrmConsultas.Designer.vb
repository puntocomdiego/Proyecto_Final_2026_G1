<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultas
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultas))
        BtnPDF = New Button()
        BtnExcel = New Button()
        BtnCorreo = New Button()
        DgvListadoVentas = New DataGridView()
        BtnEnviar = New Button()
        BtnCancelar = New Button()
        TxtCorreo = New TextBox()
        CmbVendedor = New ComboBox()
        DtpInicial = New DateTimePicker()
        DtpFinal = New DateTimePicker()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        BtnCerrar = New Button()
        Label5 = New Label()
        BtnOk = New Button()
        GroupBox1 = New GroupBox()
        RadioButton3 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        ProgressBar1 = New ProgressBar()
        LblEnviandoMail = New Label()
        CType(DgvListadoVentas, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnPDF
        ' 
        BtnPDF.BackColor = SystemColors.GradientActiveCaption
        BtnPDF.FlatStyle = FlatStyle.Popup
        BtnPDF.Font = New Font("Segoe UI", 15.75F)
        BtnPDF.Location = New Point(343, 419)
        BtnPDF.Margin = New Padding(3, 2, 3, 2)
        BtnPDF.Name = "BtnPDF"
        BtnPDF.Size = New Size(153, 38)
        BtnPDF.TabIndex = 0
        BtnPDF.Text = "PDF"
        BtnPDF.UseVisualStyleBackColor = False
        ' 
        ' BtnExcel
        ' 
        BtnExcel.BackColor = SystemColors.GradientActiveCaption
        BtnExcel.FlatStyle = FlatStyle.Popup
        BtnExcel.Font = New Font("Segoe UI", 15.75F)
        BtnExcel.Location = New Point(501, 420)
        BtnExcel.Margin = New Padding(3, 2, 3, 2)
        BtnExcel.Name = "BtnExcel"
        BtnExcel.Size = New Size(153, 38)
        BtnExcel.TabIndex = 1
        BtnExcel.Text = "Excel"
        BtnExcel.UseVisualStyleBackColor = False
        ' 
        ' BtnCorreo
        ' 
        BtnCorreo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnCorreo.BackColor = SystemColors.GradientActiveCaption
        BtnCorreo.FlatStyle = FlatStyle.Popup
        BtnCorreo.Font = New Font("Segoe UI", 15.75F)
        BtnCorreo.Location = New Point(660, 420)
        BtnCorreo.Margin = New Padding(3, 2, 3, 2)
        BtnCorreo.Name = "BtnCorreo"
        BtnCorreo.Size = New Size(153, 38)
        BtnCorreo.TabIndex = 2
        BtnCorreo.Text = "Correo"
        BtnCorreo.UseVisualStyleBackColor = False
        ' 
        ' DgvListadoVentas
        ' 
        DgvListadoVentas.AllowUserToAddRows = False
        DgvListadoVentas.AllowUserToDeleteRows = False
        DgvListadoVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvListadoVentas.BackgroundColor = Color.White
        DgvListadoVentas.BorderStyle = BorderStyle.None
        DgvListadoVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvListadoVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvListadoVentas.EnableHeadersVisualStyles = False
        DgvListadoVentas.GridColor = Color.Gray
        DgvListadoVentas.Location = New Point(47, 84)
        DgvListadoVentas.Margin = New Padding(3, 2, 3, 2)
        DgvListadoVentas.MultiSelect = False
        DgvListadoVentas.Name = "DgvListadoVentas"
        DgvListadoVentas.ReadOnly = True
        DgvListadoVentas.RowHeadersVisible = False
        DgvListadoVentas.RowHeadersWidth = 51
        DgvListadoVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvListadoVentas.Size = New Size(1120, 301)
        DgvListadoVentas.TabIndex = 3
        ' 
        ' BtnEnviar
        ' 
        BtnEnviar.BackColor = SystemColors.GradientActiveCaption
        BtnEnviar.FlatStyle = FlatStyle.Popup
        BtnEnviar.Font = New Font("Segoe UI", 15.75F)
        BtnEnviar.Location = New Point(343, 222)
        BtnEnviar.Margin = New Padding(3, 2, 3, 2)
        BtnEnviar.Name = "BtnEnviar"
        BtnEnviar.Size = New Size(153, 38)
        BtnEnviar.TabIndex = 4
        BtnEnviar.Text = "Enviar"
        BtnEnviar.UseVisualStyleBackColor = False
        BtnEnviar.Visible = False
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.BackColor = SystemColors.GradientActiveCaption
        BtnCancelar.FlatStyle = FlatStyle.Popup
        BtnCancelar.Font = New Font("Segoe UI", 15.75F)
        BtnCancelar.Location = New Point(660, 222)
        BtnCancelar.Margin = New Padding(3, 2, 3, 2)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(153, 38)
        BtnCancelar.TabIndex = 5
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = False
        BtnCancelar.Visible = False
        ' 
        ' TxtCorreo
        ' 
        TxtCorreo.Font = New Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TxtCorreo.Location = New Point(162, 173)
        TxtCorreo.Margin = New Padding(3, 2, 3, 2)
        TxtCorreo.Name = "TxtCorreo"
        TxtCorreo.Size = New Size(849, 36)
        TxtCorreo.TabIndex = 6
        TxtCorreo.Visible = False
        ' 
        ' CmbVendedor
        ' 
        CmbVendedor.FormattingEnabled = True
        CmbVendedor.Location = New Point(463, 34)
        CmbVendedor.Margin = New Padding(3, 2, 3, 2)
        CmbVendedor.Name = "CmbVendedor"
        CmbVendedor.Size = New Size(154, 23)
        CmbVendedor.TabIndex = 7
        ' 
        ' DtpInicial
        ' 
        DtpInicial.CalendarFont = New Font("Segoe UI", 12F)
        DtpInicial.Format = DateTimePickerFormat.Short
        DtpInicial.Location = New Point(102, 33)
        DtpInicial.Margin = New Padding(3, 2, 3, 2)
        DtpInicial.Name = "DtpInicial"
        DtpInicial.Size = New Size(107, 23)
        DtpInicial.TabIndex = 8
        DtpInicial.Value = New Date(2026, 11, 19, 0, 0, 0, 0)
        ' 
        ' DtpFinal
        ' 
        DtpFinal.Format = DateTimePickerFormat.Short
        DtpFinal.Location = New Point(274, 33)
        DtpFinal.Margin = New Padding(3, 2, 3, 2)
        DtpFinal.Name = "DtpFinal"
        DtpFinal.Size = New Size(107, 23)
        DtpFinal.TabIndex = 9
        DtpFinal.Value = New Date(2026, 11, 19, 0, 0, 0, 0)
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F)
        Label1.Location = New Point(182, 5)
        Label1.Name = "Label1"
        Label1.Size = New Size(116, 21)
        Label1.TabIndex = 10
        Label1.Text = "Fecha de venta:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(48, 37)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 15)
        Label2.TabIndex = 11
        Label2.Text = "Entre"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(235, 36)
        Label3.Name = "Label3"
        Label3.Size = New Size(13, 15)
        Label3.TabIndex = 12
        Label3.Text = "y"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.Location = New Point(494, 5)
        Label4.Name = "Label4"
        Label4.Size = New Size(80, 21)
        Label4.TabIndex = 13
        Label4.Text = "Vendedor:"
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnCerrar.BackColor = SystemColors.GradientActiveCaption
        BtnCerrar.FlatStyle = FlatStyle.Popup
        BtnCerrar.ForeColor = SystemColors.ControlText
        BtnCerrar.Location = New Point(1078, 419)
        BtnCerrar.Margin = New Padding(3, 2, 3, 2)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(153, 38)
        BtnCerrar.TabIndex = 15
        BtnCerrar.Text = "X"
        BtnCerrar.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.Location = New Point(537, 394)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 21)
        Label5.TabIndex = 14
        Label5.Text = "Exportar a:"
        ' 
        ' BtnOk
        ' 
        BtnOk.BackColor = SystemColors.GradientActiveCaption
        BtnOk.FlatStyle = FlatStyle.Popup
        BtnOk.Font = New Font("Segoe UI", 15.75F)
        BtnOk.Location = New Point(1023, 33)
        BtnOk.Margin = New Padding(3, 2, 3, 2)
        BtnOk.Name = "BtnOk"
        BtnOk.Size = New Size(153, 38)
        BtnOk.TabIndex = 16
        BtnOk.Text = "Ok"
        BtnOk.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(RadioButton3)
        GroupBox1.Controls.Add(RadioButton2)
        GroupBox1.Controls.Add(RadioButton1)
        GroupBox1.Location = New Point(655, 17)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(354, 62)
        GroupBox1.TabIndex = 17
        GroupBox1.TabStop = False
        GroupBox1.Text = "Filtrar por:"
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(227, 29)
        RadioButton3.Margin = New Padding(3, 2, 3, 2)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(62, 19)
        RadioButton3.TabIndex = 2
        RadioButton3.TabStop = True
        RadioButton3.Text = "Ambas"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(112, 29)
        RadioButton2.Margin = New Padding(3, 2, 3, 2)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(75, 19)
        RadioButton2.TabIndex = 1
        RadioButton2.TabStop = True
        RadioButton2.Text = "Vendedor"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(17, 29)
        RadioButton1.Margin = New Padding(3, 2, 3, 2)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(56, 19)
        RadioButton1.TabIndex = 0
        RadioButton1.TabStop = True
        RadioButton1.Text = "Fecha"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(162, 329)
        ProgressBar1.Margin = New Padding(3, 2, 3, 2)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(847, 38)
        ProgressBar1.TabIndex = 18
        ProgressBar1.Visible = False
        ' 
        ' LblEnviandoMail
        ' 
        LblEnviandoMail.AutoSize = True
        LblEnviandoMail.BackColor = SystemColors.ActiveCaption
        LblEnviandoMail.FlatStyle = FlatStyle.Popup
        LblEnviandoMail.Font = New Font("Segoe UI", 12F)
        LblEnviandoMail.Location = New Point(521, 284)
        LblEnviandoMail.Name = "LblEnviandoMail"
        LblEnviandoMail.Size = New Size(108, 21)
        LblEnviandoMail.TabIndex = 19
        LblEnviandoMail.Text = "Enviando Mail"
        LblEnviandoMail.Visible = False
        ' 
        ' FrmConsultas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(1258, 466)
        Controls.Add(LblEnviandoMail)
        Controls.Add(ProgressBar1)
        Controls.Add(GroupBox1)
        Controls.Add(BtnOk)
        Controls.Add(Label5)
        Controls.Add(BtnCorreo)
        Controls.Add(BtnCerrar)
        Controls.Add(BtnExcel)
        Controls.Add(Label4)
        Controls.Add(BtnPDF)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(DtpFinal)
        Controls.Add(DtpInicial)
        Controls.Add(CmbVendedor)
        Controls.Add(TxtCorreo)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnEnviar)
        Controls.Add(DgvListadoVentas)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(3, 2, 3, 2)
        MinimizeBox = False
        Name = "FrmConsultas"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Consultas de ventas"
        CType(DgvListadoVentas, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnPDF As Button
    Friend WithEvents BtnExcel As Button
    Friend WithEvents BtnCorreo As Button
    Friend WithEvents DgvListadoVentas As DataGridView
    Friend WithEvents BtnEnviar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents TxtCorreo As TextBox
    Friend WithEvents CmbVendedor As ComboBox
    Friend WithEvents DtpInicial As DateTimePicker
    Friend WithEvents DtpFinal As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents BtnOk As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents LblEnviandoMail As Label
End Class
