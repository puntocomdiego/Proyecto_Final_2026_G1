Imports System.Data.OleDb


Public Class cls_categorias_datos
    Private Shared ReadOnly ruta As String =
       IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "level_up.accdb")
    Private Shared ReadOnly cadenaConexion As String =
        $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={ruta};"
    Private dgvcategorias As Object

    Friend Function obtenercategorias() As DataTable
        Dim dt As New DataTable
        Dim con As OleDbConnection = ObtenerConexion()
        Dim cmd As New OleDbCommand("SELECT * FROM CATEGORIAS", con)
        Dim da As New OleDbDataAdapter(cmd)
        da.Fill(dt)
        Return dt
    End Function

    Public Function guardar(p As CLS_CATEGORIAS) As Boolean

        Using cn As New OleDbConnection(cadenaConexion)
            Dim sql As String =
                "INSERT INTO categorias  (nombre, descripcion) VALUES (?, ?)"
            Using cmd As New OleDbCommand(sql, cn)
                cmd.Parameters.AddWithValue("?", p.Nombre)
                cmd.Parameters.AddWithValue("?", p.Descripcion)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using


    End Function

    Public Function ObtenerConexion() As OleDbConnection
        Return New OleDbConnection(cadenaConexion)

    End Function
    Public Function Eliminar(id As Integer) As Boolean
        Using cn As New OleDbConnection(cadenaConexion)
            Dim sql As String = "DELETE * FROM categorias WHERE ID = ?"
            Using cmd As New OleDbCommand(sql, cn)
                cmd.Parameters.AddWithValue("?", id)
                cn.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function
    Public Function Listar() As DataTable
        Dim dt As New DataTable()
        Using cn As New OleDbConnection(cadenaConexion)
            Dim sql As String =
                "SELECT ID, nombre, descripcion FROM categorias ORDER BY nombre"
            Using da As New OleDbDataAdapter(sql, cn)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function
    Public Function Modificar(id As Integer, nombre As String, descripcion As String) As Boolean
        Using con As New OleDbConnection(cadenaConexion)
            Using cmd As New OleDbCommand("UPDATE categorias SET nombre = ?, descripcion = ? WHERE id = ?", con)
                ' En Access el orden tiene que coincidir con los ? del SQL
                cmd.Parameters.AddWithValue("@nombre", nombre)
                cmd.Parameters.AddWithValue("@descripcion", descripcion)
                cmd.Parameters.AddWithValue("@id", id)
                con.Open()
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function
End Class
