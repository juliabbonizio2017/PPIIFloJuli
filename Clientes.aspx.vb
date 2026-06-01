Imports System.Data
Imports System.Data.SqlClient

Public Class Clientes
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            CargarClientes("")
            CargarCondIva()
            CargarLocalidades()
            CargarProvincias()


        End If

    End Sub

    '========================
    ' MOSTRAR CLIENTES
    '========================

    Sub CargarClientes(ByVal filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT * FROM T_CLIENTES  a inner join T_PROVINCIAS B ON B.IdProvincia=a.IdProvincia
            inner join T_LOCALIDADES C ON C.IdlOCALIDAD=a.IdLOCALIDAD
            inner join T_CONDIVA d ON d.IdcONiVA=a.IdcONiVA
            WHERE RazonSocial LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            gvClientes.DataSource = dt
            gvClientes.DataBind()

        End Using

    End Sub
    Sub CargarCondIva()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdConIva, CondicionIva FROM T_CONDIVA"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlCondIva.DataSource = dt
            ddlCondIva.DataTextField = "CondicionIva"
            ddlCondIva.DataValueField = "IdConIva"
            ddlCondIva.DataBind()

        End Using

    End Sub
    '========================
    ' CARGAR PROVINCIAS
    '========================

    Sub CargarProvincias()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdProvincia, Provincia FROM T_PROVINCIAS"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable

            da.Fill(dt)

            ddlProvincia.DataSource = dt
            ddlProvincia.DataTextField = "Provincia"
            ddlProvincia.DataValueField = "IdProvincia"
            ddlProvincia.DataBind()

            ddlProvincia.Items.Insert(0, New ListItem("Seleccione Provincia", "1"))

        End Using

    End Sub

    '========================
    ' CARGAR LOCALIDADES
    '========================

    Sub CargarLocalidades()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdLocalidad, Localidad FROM T_LOCALIDADES"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable

            da.Fill(dt)

            ddlLocalidad.DataSource = dt
            ddlLocalidad.DataTextField = "Localidad"
            ddlLocalidad.DataValueField = "IdLocalidad"
            ddlLocalidad.DataBind()

            ddlLocalidad.Items.Insert(0, New ListItem("Seleccione Localidad", "1"))

        End Using

    End Sub


    '========================
    ' BUSCAR
    '========================

    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        CargarClientes(txtBuscar.Text)

    End Sub

    '========================
    ' AGREGAR CLIENTE
    '========================

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click

        If ddlProvincia.SelectedValue = "0" Or ddlLocalidad.SelectedValue = "0" Or ddlCondIva.SelectedValue = "0" Then

            lblMensaje.Text = "Debe seleccionar Provincia, Localidad y Condición IVA"
            Exit Sub

        End If

        Using con As New SqlConnection(conexion)


            Dim sql As String = "INSERT INTO T_CLIENTES 
            (RazonSocial,Domicilio,Telefono,DNI,IdConIva,Cuit,IdLocalidad,IdProvincia)
            VALUES
            (@RazonSocial,@Domicilio,@Telefono,@DNI,@IdConIva,@Cuit,@IdLocalidad,@IdProvincia)"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@DNI", txtDNI.Text)
            cmd.Parameters.AddWithValue("@IdConIva", ddlCondIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Cliente agregado correctamente"

        LimpiarCampos()

        CargarClientes("")

    End Sub


    '========================
    ' CARGAR DATOS PARA EDITAR
    '========================
    Protected Sub gvClientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvClientes.SelectedIndexChanged

        txtIdCliente.Text = gvClientes.SelectedRow.Cells(1).Text
        txtRazonSocial.Text = gvClientes.SelectedRow.Cells(2).Text
        txtDomicilio.Text = gvClientes.SelectedRow.Cells(3).Text
        txtTelefono.Text = gvClientes.SelectedRow.Cells(4).Text

    End Sub

    Protected Sub gvClientes_RowEditing(sender As Object, e As GridViewEditEventArgs)

        Dim fila As GridViewRow = gvClientes.Rows(e.NewEditIndex)

        txtIdCliente.Text = gvClientes.DataKeys(e.NewEditIndex).Values("IdCliente").ToString()
        txtRazonSocial.Text = gvClientes.DataKeys(e.NewEditIndex).Values("RazonSocial").ToString()
        txtDomicilio.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Domicilio").ToString()
        txtTelefono.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Telefono").ToString()
        txtDNI.Text = gvClientes.DataKeys(e.NewEditIndex).Values("DNI").ToString()
        txtCuit.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Cuit").ToString()

        ddlLocalidad.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdLocalidad").ToString()

        ddlProvincia.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdProvincia").ToString()

        ddlCondIva.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdConIva").ToString()

    End Sub

    Protected Sub gvClientes_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvClientes.PageIndexChanging

        gvClientes.PageIndex = e.NewPageIndex
        CargarClientes(txtBuscar.Text)

    End Sub
    Protected Sub gvClientes_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvClientes.RowCommand

        If e.CommandName = "Eliminar" Then
            Dim idCliente As Integer
            idCliente = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "DELETE FROM T_CLIENTES WHERE IdCliente=@IdCliente"
                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@IdCliente", idCliente)
                con.Open()
                cmd.ExecuteNonQuery()
            End Using
            lblMensaje.Text = "Cliente eliminado correctamente"
            CargarClientes(txtBuscar.Text)
        End If

    End Sub

    '========================
    ' MODIFICAR
    '========================

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using con As New SqlConnection(conexion)

            Dim sql As String = "UPDATE T_CLIENTES SET
            RazonSocial=@RazonSocial,
            Domicilio=@Domicilio,
            Telefono=@Telefono,
            DNI=@DNI,
            IdConIva=@IdConIva,
            Cuit=@Cuit,
            IdLocalidad=@IdLocalidad,
            IdProvincia=@IdProvincia
            WHERE IdCliente=@IdCliente"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text)
            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@DNI", txtDNI.Text)
            cmd.Parameters.AddWithValue("@IdConIva", ddlCondIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Cliente modificado correctamente"

        LimpiarCampos()

        CargarClientes("")

    End Sub


    '========================
    ' LIMPIAR CAMPOS
    '========================

    Sub LimpiarCampos()

        txtIdCliente.Text = ""
        txtRazonSocial.Text = ""
        txtDomicilio.Text = ""
        txtTelefono.Text = ""
        txtDNI.Text = ""
        txtCuit.Text = ""

    End Sub

    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class