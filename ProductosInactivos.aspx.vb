Imports System.Data
Imports System.Data.SqlClient

Public Class ProductosInactivos
    Inherits System.Web.UI.Page

    Private conexion As String =
        "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(
        ByVal sender As Object,
        ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            CargarProductosInactivos()

        End If

    End Sub

    Protected Sub btnSalir_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnSalir.Click

        Response.Redirect("Productos.aspx#HistorialProductos")

    End Sub
    Private Sub CargarProductosInactivos()

        Using con As New SqlConnection(conexion)

            Dim sql As String =
            "SELECT
                P.IdProducto,
                P.Nombre,
                P.Descripcion,
                L.Numero,
                R.Rubro,
                P.Stock,
                P.PrecioUnitarioCompra,
                P.PrecioUnitarioVenta,
                P.Estado
            FROM T_PRODUCTOS P
            INNER JOIN T_LOTES L
                ON P.IdNroLote = L.IdNroLote
            INNER JOIN T_RUBROS R
                ON P.IdRubro = R.IdRubro
            WHERE P.Estado = 0
            ORDER BY P.Nombre"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable

            da.Fill(dt)

            gvProductosInactivos.DataSource = dt
            gvProductosInactivos.DataBind()

        End Using

    End Sub

    Protected Sub gvProductosInactivos_SelectedIndexChanged(
        sender As Object,
        e As EventArgs)

    End Sub

    Protected Sub gvProductosInactivos_PageIndexChanging(
        sender As Object,
        e As GridViewPageEventArgs) _
        Handles gvProductosInactivos.PageIndexChanging

        gvProductosInactivos.PageIndex = e.NewPageIndex

        CargarProductosInactivos()

    End Sub

    Protected Sub gvProductosInactivos_RowCommand(
        sender As Object,
        e As GridViewCommandEventArgs) _
        Handles gvProductosInactivos.RowCommand

        ' ACTIVAR PRODUCTO
        If e.CommandName = "Activar" Then

            Dim idProducto As Integer =
                Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String =
                "UPDATE T_PRODUCTOS
                 SET Estado = 1
                 WHERE IdProducto = @IdProducto"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue(
                    "@IdProducto",
                    idProducto)

                con.Open()

                cmd.ExecuteNonQuery()

            End Using

            ScriptManager.RegisterStartupScript(
                Me,
                Me.GetType(),
                "msgActivar",
                "Swal.fire({
                    icon:'success',
                    title:'Producto Reactivado',
                    text:'El producto fue activado correctamente.',
                    background:'#f8f9fa',
                    color:'#333',
                    iconColor:'#ff4f00',
                    confirmButtonColor:'#ffa43b',
                    confirmButtonText:'Aceptar',
                    timer:3500,
                    timerProgressBar:true
                });",
                True)

            CargarProductosInactivos()

        End If

        ' CERRAR
        If e.CommandName = "Cerrar" Then

            Response.Redirect("Inicio.aspx")

        End If

    End Sub

End Class