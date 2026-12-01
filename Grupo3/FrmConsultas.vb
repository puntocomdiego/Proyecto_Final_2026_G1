Imports System.Data.OleDb
Imports System.Net
Imports System.Net.Mail
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports ClosedXML.Excel
Imports iTextSharp.text
Imports iTextSharp.text.Actions
Imports iTextSharp.text.pdf
Imports Excel = Microsoft.Office.Interop.Excel
Public Class FrmConsultas
    Dim cn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Ruta)
    Dim dtventas As New DataTable
    Dim opcion As Byte = 0

    ' ==========================================================
    '  BOTÓN PDF: exporta lo que está filtrado en la tabla
    ' ==========================================================
    Private Sub BtnPdf_Click(sender As Object, e As EventArgs) Handles BtnPDF.Click    ' <-- cambia BtnPdf por el nombre real de tu botón

        ' ===== PASO 1: ruta y nombre del archivo (REEMPLAZA LA CARPETA) =====
        Dim rutaCarpeta As String = "S:\pf\bin\Debug\net8.0-windows"     ' <-- AQUÍ pones tu carpeta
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

    Public Sub ExportarPDF(ByVal dgv As DataGridView, ByVal filename As String)
        Dim pdfTable As New PdfPTable(dgv.ColumnCount)
        pdfTable.DefaultCell.Padding = 3
        pdfTable.WidthPercentage = 100
        pdfTable.HorizontalAlignment = Element.ALIGN_LEFT
        ' Agregar encabezados de columna
        For Each column As DataGridViewColumn In dgv.Columns
            Dim cell As New PdfPCell(New Phrase(column.HeaderText))
            cell.BackgroundColor = New Proyecto_Final_2026_G1.iTextSharp.text.BaseColor(240, 240, 240) ' Color de fondo gris claro
            pdfTable.AddCell(cell)
        Next
        ' Agregar filas de datos
        For Each row As DataGridViewRow In dgv.Rows
            For Each cell As DataGridViewCell In row.Cells
                pdfTable.AddCell(cell.Value.ToString())
            Next
        Next

    End Sub


        Try
            ' ===== PASO 1: crear el documento (hoja A4 con márgenes de 30) =====
            Dim doc As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 30, 30, 30, 30)

            Using fs As New System.IO.FileStream(filename, System.IO.FileMode.Create)    ' crea (o reemplaza) el archivo en la ruta
                PdfWriter.GetInstance(doc, fs)              ' conecta el documento con el archivo
                doc.Open()                                  ' abre el documento para poder escribir

                ' ===== PASO 2: título y fecha de exportación =====
                Dim fuenteTitulo As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)    ' letra del título
                Dim titulo As New Paragraph("Listado de ventas", fuenteTitulo)
                titulo.Alignment = Element.ALIGN_CENTER     ' centrado
                doc.Add(titulo)                             ' se agrega al documento

                Dim fuenteFecha As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 9)           ' letra más chica
                Dim fechaExp As New Paragraph("Exportado el " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fuenteFecha)
                fechaExp.Alignment = Element.ALIGN_CENTER
                fechaExp.SpacingAfter = 10                  ' espacio antes de la tabla
                doc.Add(fechaExp)

                ' ===== PASO 3: armar la tabla (tu código) =====
                Dim pdfTable As New PdfPTable(dgv.ColumnCount)      ' una columna del PDF por cada columna de la grilla
                pdfTable.DefaultCell.Padding = 3                    ' espacio interno de las celdas
                pdfTable.WidthPercentage = 100                      ' ocupa todo el ancho de la hoja
                pdfTable.HorizontalAlignment = Element.ALIGN_LEFT

                ' Agregar encabezados de columna
                For Each column As DataGridViewColumn In dgv.Columns
                    Dim cell As New PdfPCell(New Phrase(column.HeaderText))     ' celda con el texto del encabezado
                    cell.BackgroundColor = New iTextSharp.text.BaseColor(240, 240, 240)    ' fondo gris claro
                    pdfTable.AddCell(cell)
                Next

                ' Agregar filas de datos
                For Each row As DataGridViewRow In dgv.Rows
                    If Not row.IsNewRow Then                        ' salta la fila vacía de "agregar nuevo" si existe
                        For Each cell As DataGridViewCell In row.Cells
                            Dim texto As String = ""               ' si la celda está vacía queda en blanco (evita error con Nothing)
                            If cell.Value IsNot Nothing Then
                                If TypeOf cell.Value Is Date Then
                                    texto = CDate(cell.Value).ToString("dd/MM/yyyy")    ' fechas como día/mes/año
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
        Dim rutaCarpeta As String = "S:\pf\bin\Debug\net8.0-windows"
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
                For col As Integer = 0 To dgv.ColumnCount - 1       ' recorre cada columna de la grilla
                    hoja.Cell(1, col + 1).Value = dgv.Columns(col).HeaderText
                Next
                Dim encabezado As IXLRange = hoja.Range(1, 1, 1, dgv.ColumnCount)    ' toda la fila 1
                encabezado.Style.Font.Bold = True                   ' en negrita
                encabezado.Style.Fill.BackgroundColor = XLColor.LightGray    ' fondo gris claro

                ' ===== PASO 2: datos (desde la fila 2) =====
                Dim filaExcel As Integer = 2                        ' fila de la hoja donde se escribe
                For Each row As DataGridViewRow In dgv.Rows         ' recorre cada fila de la grilla
                    If Not row.IsNewRow Then                        ' salta la fila vacía de "agregar nuevo"
                        For col As Integer = 0 To dgv.ColumnCount - 1
                            Dim valor As Object = row.Cells(col).Value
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
    Private Sub FrmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim SQL As String = ""
        ' SQL = "SELECT ventas.id, ventas.fecha, ventas.id_usuario, ventas.total From ventas;"
        SQL = "Select  ventas.id, ventas.fecha, ventas.total, usuarios.usuario From usuarios INNER Join ventas On usuarios.id = ventas.id_usuario;"


        Dim da As New OleDbDataAdapter(SQL, cn)
        da.Fill(dtventas)

        DgvListadoVentas.DataSource = dtventas
        DgvListadoVentas.Columns(0).HeaderText = "ID"
        DgvListadoVentas.Columns(1).HeaderText = "Fecha"
        DgvListadoVentas.Columns(3).HeaderText = "ID Usuario"
        DgvListadoVentas.Columns(2).HeaderText = "Total"

        ' agrega al combo box los vendedores únicos de la tabla usuarios que tengan ventas
        Dim SQLVendedores As String = "SELECT DISTINCT usuarios.usuario FROM usuarios INNER JOIN ventas ON usuarios.id = ventas.id_usuario;" ' se crea la consulta SQL para obtener los vendedores únicos

        Dim cmdVendedores As New OleDbCommand(SQLVendedores, cn) ' se crea el comando con la consulta y la conexión

        Dim daVendedores As New OleDbDataAdapter(cmdVendedores) ' se crea el adaptador de datos con el comando

        Dim dtVendedores As New DataTable() ' se crea un DataTable para almacenar los vendedores únicos

        daVendedores.Fill(dtVendedores) ' se llena el DataTable con los datos obtenidos de la consulta

        CmbVendedor.DataSource = dtVendedores ' se asigna el DataTable como fuente de datos del ComboBox

        ' se asigna el nombre de la columna que se mostrará en el ComboBox
        CmbVendedor.DisplayMember = "usuario"


    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        MsgBox("¿Desea cerrar la ventana consultas?", MessageBoxButtons.YesNo)
        Me.Close()
    End Sub

    Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click



        ' ===== PASO 1: leer lo que eligió el usuario =====
        Dim fechaInicial As Date = DtpInicial.Value.Date    ' fecha "desde" (.Date descarta la hora)
        Dim fechaFinal As Date = DtpFinal.Value.Date        ' fecha "hasta"
        Dim opcion As Integer = 0                           ' guarda qué filtro se eligió: 1 = Fecha, 2 = Vendedor, 3 = Ambas

        If RadioButton1.Checked Then                             ' según el RadioButton marcado se asigna el número de caso
            opcion = 1
        ElseIf RadioButton2.Checked Then
            opcion = 2
        ElseIf RadioButton3.Checked Then
            opcion = 3
        End If

        ' ===== PASO 2: validaciones (si algo falla, se avisa y se sale con Return) =====
        If opcion = 0 Then                                  ' ninguna opción marcada en "Filtrar por"
            MessageBox.Show("Seleccione cómo filtrar: Fecha, Vendedor o Ambas.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return                                          ' corta el procedimiento: no se ejecuta nada más
        End If

        If (opcion = 2 OrElse opcion = 3) AndAlso CmbVendedor.SelectedIndex = -1 Then    ' casos que usan vendedor, pero no eligió ninguno
            MessageBox.Show("Debe seleccionar un vendedor.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If opcion = 1 OrElse opcion = 3 Then                ' casos que usan fecha
            If fechaInicial > fechaFinal Then               ' rango al revés: "desde" mayor que "hasta"
                MessageBox.Show("La fecha inicial no puede ser mayor que la final.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            If fechaInicial < #5/3/2026# Then               ' #mes/día/año# es el formato de fecha literal de VB: 3 de mayo de 2026
                MessageBox.Show("No hay ventas registradas antes del 03/05/2026.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        End If

        ' ===== PASO 3: consulta base (igual para los tres casos) =====
        Dim sqlBase As String = "SELECT ventas.id AS ID, ventas.fecha AS Fecha, ventas.total AS Total, usuarios.usuario AS Vendedor " &
                            "FROM usuarios INNER JOIN ventas ON usuarios.id = ventas.id_usuario "    ' columnas con alias (encabezados de la grilla) y el JOIN

        Try                                                 ' si algo falla con la base de datos, salta al Catch
            Using cmd As New OleDbCommand("", cn)           ' crea el comando con la conexión cn; el SQL se asigna en cada caso

                ' ===== PASO 4: según el filtro, se completa el SQL y se agregan los parámetros =====
                ' Los parámetros van en el MISMO ORDEN en que aparecen los ? en el SQL
                Select Case opcion

                    Case 1                                  ' ---- solo por FECHA ----
                        cmd.CommandText = sqlBase & "WHERE ventas.fecha >= ? AND ventas.fecha < ?"      ' dos ?: desde y hasta
                        cmd.Parameters.Add("?", OleDbType.Date).Value = fechaInicial                    ' 1er ?: fecha desde
                        cmd.Parameters.Add("?", OleDbType.Date).Value = fechaFinal.AddDays(1)           ' 2do ?: hasta + 1 día, con "<" para incluir todo el último día

                    Case 2                                  ' ---- solo por VENDEDOR ----
                        cmd.CommandText = sqlBase & "WHERE usuarios.usuario = ?"                        ' un ?: el vendedor
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = CmbVendedor.Text            ' nombre elegido en el combo

                    Case 3                                  ' ---- FECHA y VENDEDOR juntos ----
                        cmd.CommandText = sqlBase & "WHERE ventas.fecha >= ? AND ventas.fecha < ? AND usuarios.usuario = ?"    ' tres ?: desde, hasta y vendedor
                        cmd.Parameters.Add("?", OleDbType.Date).Value = fechaInicial                    ' 1er ?: fecha desde
                        cmd.Parameters.Add("?", OleDbType.Date).Value = fechaFinal.AddDays(1)           ' 2do ?: fecha hasta + 1 día
                        cmd.Parameters.Add("?", OleDbType.VarWChar).Value = CmbVendedor.Text            ' 3er ?: vendedor

                End Select

                ' ===== PASO 5: ejecutar y llenar el DataTable =====
                Dim da As New OleDbDataAdapter(cmd)         ' el adaptador ejecuta el comando y trae los resultados
                dtventas.Clear()                            ' vacía el DataTable para no acumular resultados anteriores
                da.Fill(dtventas)                           ' abre la conexión, ejecuta la consulta, llena el DataTable y la cierra
            End Using                                       ' fin del Using: se libera el comando

            DgvListadoVentas.DataSource = dtventas          ' muestra los datos filtrados en la grilla

            If dtventas.Rows.Count = 0 Then                 ' si no hubo resultados, se avisa
                MessageBox.Show("No se encontraron ventas con ese filtro.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception                               ' ===== PASO 6: manejo de errores =====
            MessageBox.Show("Error al filtrar las ventas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)    ' muestra qué falló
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