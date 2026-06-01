Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient

Public Class Productos
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            CargarProductos("")
            CargarRubros()
            CargarLotes()
        End If

    End Sub

    '========================
    ' MOSTRAR PRODUCTOS
    '========================
    Sub CargarProductos(filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT p.IdProducto, p.Nombre, p.Descripcion,
                                l.Numero, r.Rubro,
                                p.Stock, p.PrecioUnitarioCompra, p.PrecioUnitarioVenta
                                FROM T_PRODUCTOS p
                                INNER JOIN T_LOTES l ON l.IdNroLote = p.IdNroLote
                                INNER JOIN T_RUBROS r ON r.IdRubro = p.IdRubro
                                WHERE p.Nombre LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            gvProductos.DataSource = dt
            gvProductos.DataBind()

        End Using

    End Sub

    '========================
    ' CARGAR RUBROS
    '========================
    Sub CargarRubros()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdRubro, Rubro FROM T_RUBROS"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlRubro.DataSource = dt
            ddlRubro.DataTextField = "Rubro"
            ddlRubro.DataValueField = "IdRubro"
            ddlRubro.DataBind()

            ddlRubro.Items.Insert(0, New ListItem("Seleccione Rubro", "0"))

        End Using

    End Sub

    '========================
    ' CARGAR LOTES
    '========================
    Sub CargarLotes()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdNroLote, Numero FROM T_LOTES"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlLote.DataSource = dt
            ddlLote.DataTextField = "Numero"
            ddlLote.DataValueField = "IdNroLote"
            ddlLote.DataBind()

            ddlLote.Items.Insert(0, New ListItem("Seleccione Lote", "0"))

        End Using

    End Sub

    '========================
    ' BUSCAR
    '========================
    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        CargarProductos(txtBuscar.Text)

    End Sub

    '========================
    ' AGREGAR
    '========================
    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click

        Using con As New SqlConnection(conexion)

            Dim sql As String = "INSERT INTO T_PRODUCTOS
            (Nombre,Descripcion,IdNroLote,IdRubro,Stock,UnidadMedida,PrecioUnitarioCompra,PrecioUnitarioVenta)
            VALUES
            (@Nombre,@Descripcion,@IdNroLote,@IdRubro,@Stock,@UnidadMedida,@PrecioCompra,@PrecioVenta)"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text)
            cmd.Parameters.AddWithValue("@IdNroLote", ddlLote.SelectedValue)
            cmd.Parameters.AddWithValue("@IdRubro", ddlRubro.SelectedValue)
            cmd.Parameters.AddWithValue("@Stock", txtStock.Text)
            cmd.Parameters.AddWithValue("@UnidadMedida", txtUnidadMedida.Text)
            cmd.Parameters.AddWithValue("@PrecioCompra", txtPrecioUnitCompra.Text)
            cmd.Parameters.AddWithValue("@PrecioVenta", txtPrecioUnitVenta.Text)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Producto agregado correctamente"

        LimpiarCampos()
        CargarProductos("")

    End Sub

    '========================
    ' PAGINACION
    '========================
    Protected Sub gvProductos_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvProductos.PageIndexChanging

        gvProductos.PageIndex = e.NewPageIndex
        CargarProductos(txtBuscar.Text)

    End Sub

    '========================
    ' ELIMINAR Y EDITAR (GRILLA)
    '========================
    Protected Sub gvProductos_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvProductos.RowCommand

        ' ELIMINAR
        If e.CommandName = "Eliminar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "DELETE FROM T_PRODUCTOS WHERE IdProducto=@Id"

                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()
                cmd.ExecuteNonQuery()

            End Using

            lblMensaje.Text = "Producto eliminado correctamente"
            LimpiarCampos()

            CargarProductos("")

        End If

        ' EDITAR
        If e.CommandName = "Editar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "SELECT * FROM T_PRODUCTOS WHERE IdProducto=@Id"

                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()

                Dim dr As SqlDataReader = cmd.ExecuteReader()

                If dr.Read() Then

                    txtIdProducto.Text = dr("IdProducto").ToString()
                    txtNombre.Text = dr("Nombre").ToString()
                    txtDescripcion.Text = dr("Descripcion").ToString()
                    txtStock.Text = dr("Stock").ToString()
                    txtUnidadMedida.Text = dr("UnidadMedida").ToString()
                    txtPrecioUnitCompra.Text = dr("PrecioUnitarioCompra").ToString()
                    txtPrecioUnitVenta.Text = dr("PrecioUnitarioVenta").ToString()

                    ddlLote.SelectedValue = dr("IdNroLote").ToString()
                    ddlRubro.SelectedValue = dr("IdRubro").ToString()

                End If

            End Using

            lblMensaje.Text = "Producto cargado para edición"

        End If

    End Sub

    '========================
    ' MODIFICAR
    '========================
    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using con As New SqlConnection(conexion)

            Dim sql As String = "UPDATE T_PRODUCTOS SET
            Nombre=@Nombre,
            Descripcion=@Descripcion,
            IdNroLote=@IdNroLote,
            IdRubro=@IdRubro,
            Stock=@Stock,
            UnidadMedida=@UnidadMedida,
            PrecioUnitarioCompra=@PrecioCompra,
            PrecioUnitarioVenta=@PrecioVenta
            WHERE IdProducto=@IdProducto"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdProducto", txtIdProducto.Text)
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text)
            cmd.Parameters.AddWithValue("@IdNroLote", ddlLote.SelectedValue)
            cmd.Parameters.AddWithValue("@IdRubro", ddlRubro.SelectedValue)
            cmd.Parameters.AddWithValue("@Stock", txtStock.Text)
            cmd.Parameters.AddWithValue("@UnidadMedida", txtUnidadMedida.Text)
            cmd.Parameters.AddWithValue("@PrecioCompra", txtPrecioUnitCompra.Text)
            cmd.Parameters.AddWithValue("@PrecioVenta", txtPrecioUnitVenta.Text)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Producto modificado correctamente"

        LimpiarCampos()
        CargarProductos("")

    End Sub

    '========================
    ' LIMPIAR
    '========================
    Sub LimpiarCampos()

        txtIdProducto.Text = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        txtStock.Text = ""
        txtUnidadMedida.Text = ""
        txtPrecioUnitCompra.Text = ""
        txtPrecioUnitVenta.Text = ""
        ddlLote.SelectedIndex = 0
        ddlRubro.SelectedIndex = 0

    End Sub

End Class