Imports System.Data.OleDb
Imports System.Net
Imports System.Net.Mail
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports ClosedXML.Excel


Imports System.IO
Imports iText = iTextSharp.text
Imports iTextPdf = iTextSharp.text.pdf

Imports Excel = Microsoft.Office.Interop.Excel
Imports iTextSharp.text.pdf
Imports iTextSharp.text
Public Class FrmConsultas
    Dim cn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Ruta)
    Dim dtventas As New DataTable

    ' ==========================================================
    '  BOTÓN PDF: exporta lo que está filtrado en la tabla
    ' ==========================================================
    Private Sub BtnPdf_Click(sender As Object, e As EventArgs) Handles BtnPDF.Click    ' <-- cambia BtnPdf por el nombre real de tu botón

        ' ===== PASO 1: ruta y nombre del archivo (REEMPLAZA LA CARPETA) =====
        Dim rutaCarpeta As String = My.Application.Info.DirectoryPath    ' <-- AQUÍ pones tu carpeta
        Dim nombreArchivo As String = "Ventas." & Date.Now.ToString("dd-MM-yyyy_HH-mm") & ".pdf"    ' nombre con fecha y hora del clic

        ' ===== PASO 2: validar que haya algo para exportar =====
        If DgvListadoVentas.Rows.Count = 0 Then                 ' la tabla está vacía
            MessageBox.Show("No hay datos para exportar. Primero filtre las ventas con el botón Ok.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return                                              ' corta el procedimiento
        End If

        ' ===== PASO 3: armar la ruta completa =====
        If Not System.IO.Directory.Exists(rutaCarpeta) Then     ' si la carpeta no existe...
            System.IO.Directory.CreateDirectory(rutaCarpeta)    ' ...se crea
        End If
        Dim rutaCompleta As String = System.IO.Path.Combine(rutaCarpeta, nombreArchivo)    ' carpeta + nombre (ya trae fecha, hora y .pdf)

        ' ===== PASO 4: exportar lo que muestra la tabla (ya filtrado) =====
        ExportaraPDF(DgvListadoVentas, rutaCompleta)
    End Sub

    ' ==========================================================
    '  Escribe el contenido de un DataGridView en un archivo PDF
    ' ==========================================================
    Public Function ExportaraPDF(ByVal dgv As DataGridView, ByVal filename As String, Optional ByVal mostrarMensaje As Boolean = True) As Boolean



    Try
            ' ===== PASO 1: crear el documento (hoja A4 con márgenes de 30) =====
            Dim doc As New Global.iTextSharp.text.Document(Global.iTextSharp.text.PageSize.A4, 30, 30, 30, 30)

            Using fs As New System.IO.FileStream(filename, System.IO.FileMode.Create)    ' crea (o reemplaza) el archivo en la ruta
                PdfWriter.GetInstance(doc, fs)              ' conecta el documento con el archivo
                doc.Open()                                  ' abre el documento para poder escribir

                ' ===== PASO 2: título y fecha de exportación =====
                Dim fuenteTitulo As Global.iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)    ' letra del título
                Dim titulo As New Paragraph("Listado de ventas", fuenteTitulo)
                titulo.Alignment = Element.ALIGN_CENTER     ' centrado
                doc.Add(titulo)                             ' se agrega al documento

                Dim fuenteFecha As Global.iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 9)           ' letra más chica
                Dim fechaExp As New Paragraph("Exportado el " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fuenteFecha)
                fechaExp.Alignment = Element.ALIGN_CENTER
                fechaExp.SpacingAfter = 10                  ' espacio antes de la tabla
                doc.Add(fechaExp)

                ' ===== PASO 3: armar la tabla (tu código) =====
                Dim columnasVisibles = dgv.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()    ' solo lo que se ve (sin IdVendedor)
                Dim pdfTable As New PdfPTable(columnasVisibles.Count)    ' una columna del PDF por cada columna visible de la grilla
                pdfTable.DefaultCell.Padding = 3                    ' espacio interno de las celdas
                pdfTable.WidthPercentage = 100                      ' ocupa todo el ancho de la hoja
                pdfTable.HorizontalAlignment = Element.ALIGN_LEFT

                ' Agregar encabezados de columna
                For Each column As DataGridViewColumn In columnasVisibles
                    Dim cell As New PdfPCell(New Phrase(column.HeaderText))     ' celda con el texto del encabezado
                    cell.BackgroundColor = New Global.iTextSharp.text.BaseColor(240, 240, 240)    ' fondo gris claro
                    pdfTable.AddCell(cell)
                Next

                ' Agregar filas de datos
                For Each row As DataGridViewRow In dgv.Rows
                    If Not row.IsNewRow Then                        ' salta la fila vacía de "agregar nuevo" si existe
                        For Each column As DataGridViewColumn In columnasVisibles
                            Dim cell As DataGridViewCell = row.Cells(column.Index)
                            Dim texto As String = ""               ' si la celda está vacía queda en blanco (evita error con Nothing)
                            If cell.Value IsNot Nothing AndAlso Not IsDBNull(cell.Value) Then
                                If TypeOf cell.Value Is Date Then
                                    texto = CDate(cell.Value).ToString("dd/MM/yyyy")    ' fechas como día/mes/año
                                ElseIf TypeOf cell.Value Is Decimal Then
                                    texto = CDec(cell.Value).ToString("N2")             ' importes con 2 decimales
                                Else
                                    texto = cell.Value.ToString()   ' números y texto tal cual
                                End If
                            End If
                            pdfTable.AddCell(texto)                 ' agrega la celda a la tabla
                        Next
                    End If
                Next

                ' ===== PASO 4: agregar la tabla y cerrar =====
                doc.Add(pdfTable)                           ' la tabla entra al documento
                doc.Close()                                 ' cierra el documento: aquí se termina de escribir el PDF
            End Using                                       ' libera el archivo

            If mostrarMensaje Then                                  ' solo muestra el cartel si se pidió (el botón PDF sí, el correo no)
                MessageBox.Show("Datos exportados correctamente a: " & filename,
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Return True                                             ' terminó bien

        Catch ex As Exception
            MessageBox.Show("Error al exportar a PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False                                        ' falló
        End Try
    End Function

    ' ==========================================================
    '  BOTÓN EXCEL: exporta lo que está filtrado en la tabla
    ' ==========================================================
    Private Sub BtnExcel_Click(sender As Object, e As EventArgs) Handles BtnExcel.Click

        ' ===== PASO 1: ruta donde se guardará el archivo (REEMPLAZA ESTOS DOS VALORES) =====
        Dim rutaCarpeta As String = My.Application.Info.DirectoryPath    ' <-- AQUÍ pones tu carpeta
        Dim nombreArchivo As String = "Ventas." & Date.Now.ToString("dd-MM-yyyy_HH-mm") & ".xlsx"

        ' ===== PASO 2: validar que haya algo para exportar =====
        If dtventas Is Nothing OrElse dtventas.Rows.Count = 0 Then      ' no hay tabla, o está vacía
            MessageBox.Show("No hay datos para exportar. Primero filtre las ventas con el botón Ok.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return                                                      ' corta el procedimiento
        End If

        ' ===== PASO 3: armar la ruta completa =====
        If Not System.IO.Directory.Exists(rutaCarpeta) Then             ' si la carpeta no existe...
            System.IO.Directory.CreateDirectory(rutaCarpeta)            ' ...se crea
        End If

        Dim rutaCompleta As String = System.IO.Path.Combine(rutaCarpeta, nombreArchivo)    ' carpeta + nombre (ya trae fecha, hora y .xlsx)

        ExportarExcel(DgvListadoVentas, rutaCompleta)
    End Sub

    ' ==========================================================
    '  Escribe el contenido de un DataGridView en un archivo Excel
    ' ==========================================================
    Public Sub ExportarExcel(ByVal dgv As DataGridView, ByVal filename As String)
        Try
            Using libro As New XLWorkbook()                         ' crea un libro nuevo en memoria (no usa Excel)
                Dim hoja As IXLWorksheet = libro.Worksheets.Add("Ventas")    ' hoja llamada "Ventas"

                ' ===== PASO 1: encabezados (fila 1) =====
                Dim columnasVisibles = dgv.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()    ' solo lo que se ve (sin IdVendedor)
                For col As Integer = 0 To columnasVisibles.Count - 1    ' recorre cada columna visible de la grilla
                    hoja.Cell(1, col + 1).Value = columnasVisibles(col).HeaderText
                Next
                Dim encabezado As IXLRange = hoja.Range(1, 1, 1, columnasVisibles.Count)    ' toda la fila 1
                encabezado.Style.Font.Bold = True                   ' en negrita
                encabezado.Style.Fill.BackgroundColor = XLColor.LightGray    ' fondo gris claro

                ' ===== PASO 2: datos (desde la fila 2) =====
                Dim filaExcel As Integer = 2                        ' fila de la hoja donde se escribe
                For Each row As DataGridViewRow In dgv.Rows         ' recorre cada fila de la grilla
                    If Not row.IsNewRow Then                        ' salta la fila vacía de "agregar nuevo"
                        For col As Integer = 0 To columnasVisibles.Count - 1
                            Dim valor As Object = row.Cells(columnasVisibles(col).Index).Value
                            Dim celda As IXLCell = hoja.Cell(filaExcel, col + 1)

                            If valor Is Nothing OrElse IsDBNull(valor) Then
                                ' celda vacía: no se escribe nada
                            ElseIf TypeOf valor Is Date Then
                                celda.Value = CDate(valor)                      ' fecha real de Excel
                                celda.Style.DateFormat.Format = "dd/MM/yyyy"    ' mostrada como día/mes/año
                            ElseIf TypeOf valor Is String Then
                                celda.Value = CStr(valor)                       ' texto (el Vendedor)
                            ElseIf IsNumeric(valor) Then
                                celda.Value = Convert.ToDouble(valor)           ' número real
                            Else
                                celda.Value = valor.ToString()
                            End If
                        Next
                        filaExcel += 1                              ' siguiente fila de la hoja
                    End If
                Next

                ' ===== PASO 3: ajustar columnas y guardar =====
                hoja.Columns().AdjustToContents()                   ' ajusta el ancho al contenido
                libro.SaveAs(filename)                              ' guarda en la ruta indicada
            End Using

            MessageBox.Show("Datos exportados correctamente a: " & filename,
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error al exportar a Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==========================================================
    '  Libera un objeto COM de Excel para que no quede el proceso abierto
    ' ==========================================================
    Private Sub ReleaseObject(obj As Object)
        Try
            Runtime.InteropServices.Marshal.ReleaseComObject(obj)
        Catch
            ' si falla al liberar, se ignora
        Finally
            obj = Nothing
        End Try
    End Sub

    Private Function ValidarMail(ByVal direccion As String) As Boolean
        Try
            ' se intenta crear una dirección de correo válida
            Dim Prueba As New System.Net.Mail.MailAddress(direccion)
            Return True ' si llega hasta aquí, la dirección es válida
        Catch ex As Exception
            Return False ' si salta al error, la dirección no es válida
        End Try
    End Function

    Private Sub RestaurarVistaPrincipal()
        ' oculta lo del correo, limpia la dirección escrita y muestra de nuevo la tabla y los botones de exportar

        ProgressBar1.Visible = False
        LblEnviandoMail.Visible = False
        BtnEnviar.Visible = False
        BtnCancelar.Visible = False
        TxtCorreo.Visible = False
        DgvListadoVentas.Visible = True
        BtnCorreo.Visible = True
        BtnExcel.Visible = True
        BtnPDF.Visible = True
        BtnOk.Visible = True
        DtpInicial.Visible = True
        DtpFinal.Visible = True
        CmbVendedor.Visible = True
        GroupBox1.Visible = True
        Label1.Visible = True
        Label2.Visible = True
        Label3.Visible = True
        Label4.Visible = True
        Label5.Visible = True
    End Sub

    ' ==========================================================
    '  BOTÓN ENVIAR: manda por correo el PDF con lo filtrado
    ' ==========================================================
    Private Sub BtnEnviar_Click(sender As Object, e As EventArgs) Handles BtnEnviar.Click
        Dim rutaPdf As String = ""                          ' ruta del PDF temporal (se borra al final)

        Try
            ' ===== PASO 1: validar el destinatario =====
            If ValidarMail(TxtCorreo.Text.Trim()) = False Then
                Throw New Exception("La dirección del receptor no tiene un formato válido (ejemplo nombre@gmail.com).")
            End If

            ' ===== PASO 2: validar que haya datos para enviar =====
            If DgvListadoVentas.Rows.Count = 0 Then
                Throw New Exception("No hay datos para enviar. Primero filtre las ventas con el botón Ok.")
            End If

            ' ===== PASO 3: cuenta que envía (REEMPLAZA LOS DOS VALORES) =====
            Dim remitente As String = "nietonazareno9@gmail.com"         ' <-- AQUÍ tu correo de Gmail
            Dim clave As String = "agwy yoay tnkm xrry"          ' <-- AQUÍ la contraseña de aplicación de 16 caracteres (no la normal)

            ' ===== PASO 4: generar el PDF en la carpeta temporal =====
            rutaPdf = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Ventas." & Date.Now.ToString("dd-MM-yyyy_HH-mm") & ".pdf")
            If Not ExportaraPDF(DgvListadoVentas, rutaPdf, False) Then Return    ' False = sin cartel de "exportado"; si falló, ya avisó y se corta

            BtnEnviar.Enabled = False                           ' evita doble clic mientras se envía

            ' ===== PASO 5: armar el mensaje =====
            Using correo As New MailMessage()
                correo.From = New MailAddress(remitente)                    ' quién envía
                correo.To.Add(TxtCorreo.Text.Trim())                        ' a quién se envía
                correo.Subject = "Listado de ventas"                        ' asunto
                correo.Body = "Se adjunta el listado de ventas filtrado (" & DgvListadoVentas.Rows.Count & " registros), exportado el " & Date.Now.ToString("dd/MM/yyyy HH:mm") & "."    ' texto del mensaje
                correo.Attachments.Add(New Attachment(rutaPdf))             ' adjunta el PDF

                ' ===== PASO 6: configurar Gmail y enviar (UNA sola vez) =====
                Using clienteSmtp As New SmtpClient("smtp.gmail.com", 587)  ' servidor y puerto de Gmail
                    clienteSmtp.EnableSsl = True                            ' conexión segura
                    clienteSmtp.DeliveryMethod = SmtpDeliveryMethod.Network
                    clienteSmtp.UseDefaultCredentials = False               ' va ANTES de Credentials
                    clienteSmtp.Credentials = New NetworkCredential(remitente, clave)    ' usuario y contraseña de aplicación
                    clienteSmtp.Timeout = 20000                             ' espera máxima: 20 segundos
                    clienteSmtp.Send(correo)                                ' envía el correo
                End Using
            End Using                                                       ' al cerrar, libera el adjunto

            For i = 0 To 100
                ProgressBar1.Value = i
                LblEnviandoMail.Text = "Enviando correo... " & i.ToString & "%"
                Application.DoEvents()
            Next

            MessageBox.Show("Correo enviado correctamente.", "Envío de correo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RestaurarVistaPrincipal()                                       ' vuelve a mostrar la tabla y los botones

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al enviar el correo", MessageBoxButtons.OK, MessageBoxIcon.Error)    ' muestra qué falló

        Finally
            BtnEnviar.Enabled = True                                        ' vuelve a habilitar el botón
            If rutaPdf <> "" AndAlso System.IO.File.Exists(rutaPdf) Then
                System.IO.File.Delete(rutaPdf)                              ' borra el PDF temporal
            End If
        End Try
    End Sub
    ' ==========================================================
    '  Trae TODAS las ventas con su vendedor y las devuelve en una tabla con tipos correctos.
    '  OJO: en la base, ventas.fecha es un campo de TEXTO (no Fecha/Hora) y tiene dos formatos
    '  ("03/05/2025" en las ventas cargadas a mano y "2026-12-09 20:33:43.7002634" en las que
    '  guarda el formulario Ventas). Por eso no se puede filtrar la fecha en el SQL (Access compararía
    '  texto contra texto y el resultado sale mal): se convierte a Date acá y se filtra en memoria.
    ' ==========================================================
    Private Function CargarVentas() As DataTable
        Dim tabla As New DataTable()
        tabla.Columns.Add("ID", GetType(Integer))
        tabla.Columns.Add("Fecha", GetType(Date))
        tabla.Columns.Add("Total", GetType(Decimal))
        tabla.Columns.Add("Vendedor", GetType(String))
        tabla.Columns.Add("IdVendedor", GetType(Integer))     ' se usa para filtrar; se oculta en la grilla

        Dim sql As String = "SELECT ventas.id, ventas.fecha, ventas.total, usuarios.usuario, usuarios.id " &
                            "FROM usuarios INNER JOIN ventas ON usuarios.id = ventas.id_usuario " &
                            "ORDER BY ventas.id;"

        Using cmd As New OleDbCommand(sql, cn)
            cn.Open()
            Try
                Using lector As OleDbDataReader = cmd.ExecuteReader()
                    While lector.Read()
                        Dim fecha As Date
                        If Not ConvertirFecha(lector(1), fecha) Then Continue While    ' fecha ilegible: se saltea la fila
                        tabla.Rows.Add(CInt(lector(0)),
                                       fecha,
                                       If(IsDBNull(lector(2)), 0D, CDec(lector(2))),
                                       lector(3).ToString(),
                                       CInt(lector(4)))
                    End While
                End Using
            Finally
                cn.Close()
            End Try
        End Using

        Return tabla
    End Function

    ' Convierte el texto de ventas.fecha a Date, aceptando los formatos que hay en la base
    Private Function ConvertirFecha(valor As Object, ByRef fecha As Date) As Boolean
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        If TypeOf valor Is Date Then
            fecha = CDate(valor)
            Return True
        End If

        Dim texto As String = valor.ToString().Trim()
        ' "2026-12-09 20:33:43.700263400": se descartan las fracciones de segundo (pueden venir con 9 dígitos)
        If texto.Length > 19 AndAlso texto(4) = "-"c Then texto = texto.Substring(0, 19)
        Dim formatos() As String = {"dd/MM/yyyy", "d/M/yyyy", "dd/MM/yyyy HH:mm:ss", "d/M/yyyy H:mm:ss",
                                    "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss.FFFFFFF"}
        If Date.TryParseExact(texto, formatos, Globalization.CultureInfo.InvariantCulture,
                              Globalization.DateTimeStyles.None, fecha) Then Return True

        Return Date.TryParse(texto, Globalization.CultureInfo.GetCultureInfo("es-AR"),
                             Globalization.DateTimeStyles.None, fecha)
    End Function

    ' Muestra la tabla en la grilla con los encabezados y formatos correctos
    Private Sub MostrarEnGrilla(tabla As DataTable)
        dtventas = tabla
        DgvListadoVentas.DataSource = dtventas
        DgvListadoVentas.Columns("IdVendedor").Visible = False
        DgvListadoVentas.Columns("Fecha").DefaultCellStyle.Format = "dd/MM/yyyy"
        DgvListadoVentas.Columns("Total").DefaultCellStyle.Format = "N2"
        DgvListadoVentas.Columns("Total").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub FrmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance)

        Try
            ' ===== listado inicial: todas las ventas =====
            MostrarEnGrilla(CargarVentas())

            ' ===== combo de vendedores: solo los usuarios que tienen ventas =====
            Dim sqlVendedores As String = "SELECT DISTINCT usuarios.id, usuarios.usuario " &
                                          "FROM usuarios INNER JOIN ventas ON usuarios.id = ventas.id_usuario " &
                                          "ORDER BY usuarios.usuario;"
            Dim dtVendedores As New DataTable()
            Using daVendedores As New OleDbDataAdapter(sqlVendedores, cn)
                daVendedores.Fill(dtVendedores)
            End Using

            CmbVendedor.DropDownStyle = ComboBoxStyle.DropDownList    ' evita que se escriba un nombre que no existe
            CmbVendedor.DisplayMember = "usuario"                     ' lo que se ve
            CmbVendedor.ValueMember = "id"                            ' lo que se usa para filtrar
            CmbVendedor.DataSource = dtVendedores

            ' rango de fechas por defecto: desde la primera venta hasta hoy
            If dtventas.Rows.Count > 0 Then
                DtpInicial.Value = CDate(dtventas.Compute("MIN(Fecha)", "")).Date
            End If
            DtpFinal.Value = Date.Today

        Catch ex As Exception
            MessageBox.Show("Error al cargar las ventas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        If MessageBox.Show("¿Desea cerrar la ventana consultas?", "Cerrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click

        ' ===== PASO 1: leer lo que eligió el usuario =====
        Dim fechaInicial As Date = DtpInicial.Value.Date    ' fecha "desde" (.Date descarta la hora)
        Dim fechaFinal As Date = DtpFinal.Value.Date        ' fecha "hasta"
        Dim opcion As Integer = 0                           ' 1 = Fecha, 2 = Vendedor, 3 = Ambas

        If RadioButton1.Checked Then
            opcion = 1
        ElseIf RadioButton2.Checked Then
            opcion = 2
        ElseIf RadioButton3.Checked Then
            opcion = 3
        End If

        ' ===== PASO 2: validaciones =====
        If opcion = 0 Then
            MessageBox.Show("Seleccione cómo filtrar: Fecha, Vendedor o Ambas.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If (opcion = 2 OrElse opcion = 3) AndAlso CmbVendedor.SelectedValue Is Nothing Then
            MessageBox.Show("Debe seleccionar un vendedor.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If (opcion = 1 OrElse opcion = 3) AndAlso fechaInicial > fechaFinal Then
            MessageBox.Show("La fecha inicial no puede ser mayor que la final.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            ' ===== PASO 3: traer las ventas actualizadas de la base =====
            Dim todas As DataTable = CargarVentas()
            Dim resultado As DataTable = todas.Clone()       ' misma estructura, sin filas
            Dim hasta As Date = fechaFinal.AddDays(1)         ' "< hasta + 1 día" incluye todo el último día
            Dim idVendedor As Integer = If(CmbVendedor.SelectedValue Is Nothing, 0, Convert.ToInt32(CmbVendedor.SelectedValue))

            ' ===== PASO 4: aplicar el filtro elegido =====
            For Each fila As DataRow In todas.Rows
                Dim fecha As Date = CDate(fila("Fecha"))
                Dim cumpleFecha As Boolean = fecha >= fechaInicial AndAlso fecha < hasta
                Dim cumpleVendedor As Boolean = CInt(fila("IdVendedor")) = idVendedor

                Dim incluir As Boolean
                Select Case opcion
                    Case 1 : incluir = cumpleFecha
                    Case 2 : incluir = cumpleVendedor
                    Case Else : incluir = cumpleFecha AndAlso cumpleVendedor
                End Select

                If incluir Then resultado.ImportRow(fila)
            Next

            ' ===== PASO 5: mostrar =====
            MostrarEnGrilla(resultado)

            If resultado.Rows.Count = 0 Then
                MessageBox.Show("No se encontraron ventas con ese filtro.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Error al filtrar las ventas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCorreo_Click(sender As Object, e As EventArgs) Handles BtnCorreo.Click
        ProgressBar1.Visible = True
        LblEnviandoMail.Visible = True
        BtnEnviar.Visible = True
        BtnCancelar.Visible = True
        TxtCorreo.Visible = True
        TxtCorreo.Focus()
        DgvListadoVentas.Visible = False
        BtnCorreo.Visible = False
        BtnExcel.Visible = False
        BtnPDF.Visible = False
        BtnOk.Visible = False
        DtpInicial.Visible = False
        DtpFinal.Visible = False
        CmbVendedor.Visible = False
        GroupBox1.Visible = False
        Label1.Visible = False
        Label2.Visible = False
        Label3.Visible = False
        Label4.Visible = False
        Label5.Visible = False
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click

        'mensaje de que se va a cancelar el envio con pregunta de si y no, si es si se cancela el envio, si es no sigue el envio
        Dim result As DialogResult = MessageBox.Show("¿Desea cancelar el envío del correo?", "Cancelar envío", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        'si el usuario hace clic en "Sí", se pregunta si desea volver a la vista principal, si hace clic en "No" se queda en la vista de correo
        If result = DialogResult.Yes Then
            RestaurarVistaPrincipal()
        End If
    End Sub
End Class