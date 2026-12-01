Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports iTextSharp.text
Imports iTextSharp.text.pdf




Public Class frmCorreo

    Dim WithEvents clienteSmtp As New SmtpClient("smtp.gmail.com")
    Dim correo As MailMessage
    Dim archivoSeleccionado As String = "" ' Variable para almacenar la ruta del archivo seleccionado
    Private objProductosDatos As New cls_Productos_Datos_2()

    Private Sub btnEnviar_Click(sender As Object, e As EventArgs) Handles btnEnviar.Click

        Dim emisor = "kevinperochena4@gmail.com"
        Dim contraseña = "qqaoppieucfvhmii"
        Try

            ' 1. VALIDACIÓN PREVIA (Usando nuestra función)
            If EsMailValido(txtGmail.Text) = False Then
                ' Si el especialista dice que es falso, lanzamos un error propio
                Throw New Exception("La dirección del receptor no tiene un formato válido (ejemplo@mail.com).")
            End If

            ' 1. Preparamos el sobre (como siempre)
            correo = New MailMessage
            correo.From = New MailAddress(emisor)
            correo.To.Add(txtGmail.Text)
            'correo.CC.Add(txtCC.Text) ' Si el campo está vacío, no pasa nada
            'correo.Bcc.Add(txtCCO.Text) ' Si el campo está vacío, no pasa nada

            'correo.Subject = txtGmail.Text
            'correo.Body = txtGmail.Text

            ' For i = 0 To cmbAdjuntos.Items.Count - 1
            correo.Attachments.Add(New Attachment(archivoSeleccionado))
            '  Next


            ' 2. Configuramos el cartero
            clienteSmtp.Port = 587
            clienteSmtp.Credentials = New NetworkCredential(emisor, contraseña)
            clienteSmtp.EnableSsl = True


            ' Iniciamos el envío "de fondo"
            clienteSmtp.SendAsync(correo, "MiEnvio01")

            'alerta de que se envió el correo
            '  MessageBox.Show("No se puede generar el documento PDF.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)


            If MessageBox.Show("Correo enviado correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information) = MsgBoxResult.Ok Then
                Me.Close()
            End If

        Catch ex As Exception
            MsgBox("Error inicial: " & ex.Message)


        End Try
    End Sub

    Private Function EsMailValido(ByVal direccion As String) As Boolean
        Try
            ' Intentamos crear una dirección de correo real
            Dim prueba As New System.Net.Mail.MailAddress(direccion)
            Return True ' Si llegó aquí, el mail tiene formato correcto (@ y .)
        Catch ex As Exception
            Return False ' Si saltó al error, el mail es inválido
        End Try
    End Function


    Private Sub btnAdjuntar_Click(sender As Object, e As EventArgs) Handles btnAdjuntar.Click
        'boton para adjuntar archivos
        Dim openFileDialog As New OpenFileDialog
        openFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf|Todos los archivos (*.*)|*.*"

        If openFileDialog.ShowDialog = DialogResult.OK Then
            archivoSeleccionado = openFileDialog.FileName
            ' Aquí puedes hacer algo con el archivo seleccionado, como agregarlo a la lista de adjuntos
            ' Por ejemplo, podrías mostrar la ruta en un TextBox o agregarlo a un ListBox
            MessageBox.Show("Archivo seleccionado: " & archivoSeleccionado)
        End If

        btnAdjuntar.Enabled = False ' Deshabilitar el botón de adjuntar después de seleccionar un archivo
        btnEnviar.Enabled = True ' Habilitar el botón de enviar después de seleccionar un archivo


    End Sub

    Private Sub frmCorreo_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        'desabilitar el boton enviar mientras no se adjunte un archivo
        btnEnviar.Enabled = False
    End Sub
End Class