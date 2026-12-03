
Public Class fmr_usurios




    Private modo As String = ""

    '████████╗██╗   ██╗███╗   ██╗██████╗
    '╚══██╔══╝██║   ██║████╗  ██║██╔════╝
    '   ██║   ██║   ██║██╔██╗ ██║██║  ███╗                                                                           
    '   ██║   ██║   ██║██║╚██╗██║██║   ██║                                                                   
    '   ██║   ╚██████╔╝██║ ╚████║╚██████╔╝                                                            
    '   ╚═╝    ╚═════╝ ╚═╝  ╚═══╝                                                                           



    '████████╗██╗   ██╗███╗   ██╗██████╗
    '╚══██╔══╝██║   ██║████╗  ██║██╔════╝
    '   ██║   ██║   ██║██╔██╗ ██║██║  ███╗
    '   ██║   ██║   ██║██║╚██╗██║██║   ██║
    '   ██║   ╚██████╔╝██║ ╚████║╚██████╔╝
    '   ╚═╝    ╚═════╝ ╚═╝  ╚═══╝ ╚═════╝



    '███████╗ █████╗ ██╗  ██╗██╗   ██╗██████╗
    '██╔════╝██╔══██╗██║  ██║██║   ██║██╔══██╗
    '███████╗███████║███████║██║   ██║██████╔╝
    '╚════██║██╔══██║██╔══██║██║   ██║██╔══██╗
    '███████║██║  ██║██║  ██║╚██████╔╝██║  ██║
    '╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═╝   
    'abrime






    Private Sub MostrarFoto(ruta As String)
        Dim marco As String = Application.StartupPath & "marco.png"

        Try
            If Not String.IsNullOrEmpty(ruta) AndAlso IO.File.Exists(ruta) Then
                Using fs As New IO.FileStream(ruta, IO.FileMode.Open, IO.FileAccess.Read)
                    picfoto.Image = Image.FromStream(fs)
                End Using
            Else
                picfoto.Image = Image.FromFile(marco)

            End If
        Catch
            picfoto.Image = Image.FromFile(marco)
        End Try
    End Sub




    Private datos As New cls_usuarios_datos()
    Private rutaFoto As String = String.Empty


    Private Sub ConfigurarGrilla()
        dgvusuarios.ReadOnly = True
        dgvusuarios.AllowUserToAddRows = False
        dgvusuarios.MultiSelect = False
        dgvusuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvusuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub MostrarUsuarios(dt As DataTable)
        dgvusuarios.DataSource = dt
        dgvusuarios.Columns("id").Visible = False
        dgvusuarios.Columns("nombre").HeaderText = "Nombre"
        dgvusuarios.Columns("apellido").HeaderText = "Apellido"
        dgvusuarios.Columns("usuario").HeaderText = "Usuario"
        dgvusuarios.Columns("contrasena").HeaderText = "Contraseña"
        dgvusuarios.Columns("fecha_creacion").Visible = False
        dgvusuarios.Columns("fecha_creacion").DefaultCellStyle.Format = "d"
        dgvusuarios.Columns("foto").Visible = False
        dgvusuarios.Columns("tipo").HeaderText = "Tipo"

    End Sub



    Private Sub fmr_usurios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrilla()
        MostrarUsuarios(datos.Listar())
        AplicarEstiloGrilla(dgvusuarios)



    End Sub



    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Limpiar()
    End Sub

    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click ''''''''''''''
        If MessageBox.Show("¿desea modificar el usuario?", "Confirmar",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Try
            Dim u As New clase_usuario(txtnombre.Text.Trim(), txtapellido.Text.Trim(), txtnomusuario.Text.Trim(), txtcontra.Text, Date.Now, rutaFoto, cmbtipo.SelectedItem.ToString())


            u.Id = Integer.Parse(dgvusuarios.CurrentRow.Cells("id").Value.ToString())

            If datos.Modificar(u) Then MostrarUsuarios(datos.Listar())

            MessageBox.Show("se pudo modificar el usuario con exito")

        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el usuario" & ex.Message)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        If dgvusuarios.CurrentRow Is Nothing Then Exit Sub
        If MessageBox.Show("¿Eliminar el usuario seleccionado?", "Confirmar",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub
        Try
            If datos.Eliminar(Integer.Parse(dgvusuarios.CurrentRow.Cells("id").Value.ToString())) Then
                MostrarUsuarios(datos.Listar())
                Limpiar()
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el usuario: " & ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        cmbtipo.SelectedIndex = -1
        txtnombre.Clear()
        txtapellido.Clear()
        txtnomusuario.Clear()
        txtcontra.Clear()
        rutaFoto = String.Empty
        picfoto.Image = Nothing
    End Sub

    Private Function DatosValidos() As Boolean
        If txtnombre.Text.Trim() = "" Then
            MessageBox.Show("Ingresá el nombre.")
            Return False
        End If
        If txtapellido.Text.Trim() = "" Then
            MessageBox.Show("Ingresá el apellido.")
            Return False
        End If
        If txtnomusuario.Text.Trim() = "" Then
            MessageBox.Show("Ingresá el usuario.")
            Return False
        End If
        If txtcontra.Text = "" Then
            MessageBox.Show("Ingresá la contraseña.")
            Return False
        End If

        If cmbtipo.SelectedIndex = -1 Then
            MessageBox.Show("Ingresá un tipo.")
            Return False
        End If

        Return True
    End Function



    Private Sub btnfoto_Click(sender As Object, e As EventArgs) Handles btnfoto.Click
        Try



            ofdfoto.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            If ofdfoto.ShowDialog() = DialogResult.OK Then
                rutaFoto = ofdfoto.FileName
                MostrarFoto(rutaFoto)
            End If
        Catch ex As Exception
            MessageBox.Show("Ha ocurrido un error: " & ex.Message)
        End Try
    End Sub



    Private Sub txtbuscar_TextChanged_1(sender As Object, e As EventArgs) Handles txtbuscar.TextChanged
        MostrarUsuarios(datos.Buscar(txtbuscar.Text.Trim))
    End Sub



    Private Sub btnlimpiar_Click(sender As Object, e As EventArgs)
        Limpiar()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dim i As DialogResult = MsgBox("desea salir del formulario de usuarios?", MsgBoxStyle.YesNo, "salir")

        If i = DialogResult.Yes Then
            Me.Close()
            MDIParent1.Show()
        ElseIf i = DialogResult.No Then
            Exit Sub
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        If Not DatosValidos() Then Exit Sub
        Try
            Dim p As New clase_usuario(txtnombre.Text.Trim(), txtapellido.Text.Trim(), txtnomusuario.Text.Trim(), txtcontra.Text.Trim(), Date.Now, rutaFoto.Trim(), cmbtipo.SelectedItem.ToString())

            If datos.Agregar(p) Then
                MostrarUsuarios(datos.Listar())
                Limpiar()
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo agregar el usuario: " & ex.Message)
        End Try
    End Sub

    'Private Sub dgvusuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvusuarios.CellContentClick


    '    actualizar()
    '    MostrarFoto(rutaFoto)
    'End Sub

    Private Sub actualizar()

        txtnombre.Text = dgvusuarios.CurrentRow.Cells("nombre").Value.ToString()
        txtapellido.Text = dgvusuarios.CurrentRow.Cells("apellido").Value.ToString()
        txtnomusuario.Text = dgvusuarios.CurrentRow.Cells("usuario").Value.ToString()
        txtcontra.Text = dgvusuarios.CurrentRow.Cells("contrasena").Value.ToString()
        rutaFoto = dgvusuarios.CurrentRow.Cells("foto").Value.ToString()
        cmbtipo.Text = dgvusuarios.CurrentRow.Cells("tipo").Value.ToString()
    End Sub

    Private Sub dgvusuarios_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvusuarios.CellMouseClick
        actualizar()
        MostrarFoto(rutaFoto)
    End Sub

    Private Sub dgvusuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvusuarios.CellContentClick

    End Sub





End Class
