Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports iTextSharp.text
Imports iTextSharp.text.pdf



Public Class frmCorreo
    Private objProductosDatos As New cls_Productos_Datos_2()
    Private frm_juegos As New frm_Juegos()
    Private Const CORREO_EMISOR As String = "tucuenta@gmail.com"
    Private Const CLAVE_APP As String = "xxxxxxxxxxxxxxxx" ' contraseña de aplicación (16 letras, sin espacios)

    Private Sub btnEnviar_Click(sender As Object, e As EventArgs) Handles btnEnviar.Click
        Dim rutaTemporal As String = Path.Combine(Path.GetTempPath(), "Listado_Juegos.pdf")

        Try
            ' Validaciones
            If frm_juegos.dgvJuegos.Rows.Count = 0 Then
                MessageBox.Show("No hay datos para enviar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim destinatario As String = txtGmail.Text.Trim()
            Try
                Dim validar As New MailAddress(destinatario)
            Catch
                MessageBox.Show("Ingresa un correo válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtGmail.Focus()
                Return
            End Try

            Me.Cursor = Cursors.WaitCursor
            btnEnviar.Enabled = False

            ' 1. Generar el PDF en una carpeta temporal
            objProductosDatos.ExportarDatosPDF(frm_juegos.dgvJuegos, rutaTemporal)

            ' 2. Armar y enviar el correo
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

            Using mensaje As New MailMessage()
                mensaje.From = New MailAddress(CORREO_EMISOR, "Sistema de Juegos")
                mensaje.To.Add(destinatario)
                mensaje.Subject = "Listado de Juegos"
                mensaje.Body = "Hola, adjunto el listado de juegos en formato PDF."
                mensaje.IsBodyHtml = False

                Using adjunto As New Attachment(rutaTemporal)
                    mensaje.Attachments.Add(adjunto)

                    Using smtp As New SmtpClient("smtp.gmail.com", 587)
                        smtp.EnableSsl = True
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network
                        smtp.UseDefaultCredentials = False
                        smtp.Credentials = New NetworkCredential(CORREO_EMISOR, CLAVE_APP)
                        smtp.Send(mensaje)
                    End Using
                End Using
            End Using

            MessageBox.Show("Correo enviado correctamente a " & destinatario, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As SmtpException
            MessageBox.Show("Error al enviar el correo: " & ex.Message & vbCrLf & vbCrLf &
                            "Revisa la contraseña de aplicación y tu conexión a internet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
            btnEnviar.Enabled = True
            ' Borrar el PDF temporal
            Try
                If File.Exists(rutaTemporal) Then File.Delete(rutaTemporal)
            Catch
            End Try
        End Try
    End Sub

End Class