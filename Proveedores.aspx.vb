Imports System.Data
Imports System.Data.SqlClient


Partial Class Proveedores
    Inherits System.Web.UI.Page

    Dim conexion As New SqlConnection("Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True")

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarProveedores()
            CargarProvincias()
            CargarLocalidades()
            CargarCondIVA()
        End If
    End Sub

    Sub CargarProveedores()
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM T_PROVEEDORES", conexion)
            Dim dt As New DataTable
            da.Fill(dt)
            gvProveedores.DataSource = dt
            gvProveedores.DataBind()
        Catch ex As Exception
            lblMensaje.Text = "Error al cargar proveedores: " & ex.Message
        End Try
    End Sub

    Sub CargarProvincias()
        Dim da As New SqlDataAdapter("SELECT IdProvincia,Provincia FROM T_PROVINCIAS", conexion)
        Dim dt As New DataTable
        da.Fill(dt)
        ddlProvincia.DataSource = dt
        ddlProvincia.DataTextField = "Provincia"
        ddlProvincia.DataValueField = "IdProvincia"
        ddlProvincia.DataBind()
    End Sub

    Sub CargarLocalidades()
        Dim da As New SqlDataAdapter("SELECT IdLocalidad, Localidad FROM T_LOCALIDADES", conexion)
        Dim dt As New DataTable
        da.Fill(dt)
        ddlLocalidad.DataSource = dt
        ddlLocalidad.DataTextField = "Localidad"
        ddlLocalidad.DataValueField = "IdLocalidad"
        ddlLocalidad.DataBind()
    End Sub

    Sub CargarCondIVA()
        Dim da As New SqlDataAdapter("SELECT IdConIva, CondicionIva FROM T_CONDIVA", conexion)
        Dim dt As New DataTable
        da.Fill(dt)
        ddlCodIva.DataSource = dt
        ddlCodIva.DataTextField = "CondicionIva"
        ddlCodIva.DataValueField = "IdConIva"
        ddlCodIva.DataBind()
    End Sub

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        Try
            Dim cmd As New SqlCommand("INSERT INTO T_PROVEEDORES (RazonSocial, Cuit, Domicilio, IdLocalidad, IdProvincia, IdCodIva) VALUES (@Razon, @Cuit, @Dom, @Loc, @Prov, @Iva)", conexion)
            cmd.Parameters.AddWithValue("@Razon", txtRazon.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Dom", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Loc", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@Prov", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@Iva", ddlCodIva.SelectedValue)
            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()
            CargarProveedores()
            lblMensaje.Text = "Proveedor agregado correctamente."
        Catch ex As Exception
            lblMensaje.Text = "Error al agregar: " & ex.Message
            conexion.Close()
        End Try
    End Sub

    Protected Sub gvProveedores_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvProveedores.SelectedIndexChanged
        Dim fila As GridViewRow = gvProveedores.SelectedRow
        ViewState("IdProveedor") = gvProveedores.SelectedDataKey.Value
        txtRazon.Text = fila.Cells(1).Text
        txtCuit.Text = fila.Cells(2).Text
        txtDomicilio.Text = fila.Cells(3).Text
        ddlProvincia.SelectedValue = fila.Cells(4).Text
        ddlLocalidad.SelectedValue = fila.Cells(5).Text
        ddlCodIva.SelectedValue = fila.Cells(6).Text
    End Sub

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        Try
            Dim id As Integer = ViewState("IdProveedor")
            Dim cmd As New SqlCommand("UPDATE T_PROVEEDORES SET RazonSocial=@Razon, Cuit=@Cuit, Domicilio=@Dom, IdLocalidad=@Loc, IdProvincia=@Prov, IdCodIva=@Iva WHERE IdProveedor=@Id", conexion)
            cmd.Parameters.AddWithValue("@Razon", txtRazon.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Dom", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Loc", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@Prov", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@Iva", ddlCodIva.SelectedValue)
            cmd.Parameters.AddWithValue("@Id", id)
            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()
            CargarProveedores()
            lblMensaje.Text = "Proveedor modificado correctamente."
        Catch ex As Exception
            lblMensaje.Text = "Error al modificar: " & ex.Message
            conexion.Close()
        End Try
    End Sub

    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Try
            Dim id As Integer = ViewState("IdProveedor")
            Dim cmd As New SqlCommand("DELETE FROM T_PROVEEDORES WHERE IdProveedor=@Id", conexion)
            cmd.Parameters.AddWithValue("@Id", id)
            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()
            CargarProveedores()
            lblMensaje.Text = "Proveedor eliminado correctamente."
        Catch ex As Exception
            lblMensaje.Text = "Error al eliminar: " & ex.Message
            conexion.Close()
        End Try
    End Sub
End Class
