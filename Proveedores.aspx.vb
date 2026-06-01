Imports System.Data
Imports System.Data.SqlClient

Public Class Proveedores
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then

            CargarProveedores("")
            CargarProvincias()
            CargarLocalidades()
            CargarCondIva()

        End If

    End Sub

    '========================
    ' MOSTRAR PROVEEDORES
    '========================

    Sub CargarProveedores(filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT * FROM T_PROVEEDORES a
            INNER JOIN T_PROVINCIAS b ON b.IdProvincia=a.IdProvincia
            INNER JOIN T_LOCALIDADES c ON c.IdLocalidad=a.IdLocalidad
            INNER JOIN T_CONDIVA d ON d.IdConIva=a.IdCodIva
            WHERE RazonSocial LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)

            Dim dt As New DataTable

            da.Fill(dt)

            gvProveedores.DataSource = dt
            gvProveedores.DataBind()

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

        CargarProveedores(txtBuscar.Text)

    End Sub

    '========================
    ' AGREGAR PROVEEDORES
    '========================

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click

        Using con As New SqlConnection(conexion)

            Dim sql As String = "INSERT INTO T_PROVEEDORES
            (RazonSocial,Cuit,Domicilio,IdLocalidad,IdProvincia,IdCodIva,Telefono)
            VALUES
            (@RazonSocial,@Cuit,@Domicilio,@IdLocalidad,@IdProvincia,@IdCodIva,@Telefono)"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@IdCodIva", ddlCondIva.SelectedValue)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)


            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Proveedor agregado correctamente"

        LimpiarCampos()


        CargarProveedores("")

    End Sub



    '========================
    ' PAGINACION
    '========================

    Protected Sub gvProveedores_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        gvProveedores.PageIndex = e.NewPageIndex

        CargarProveedores(txtBuscar.Text)

    End Sub



    '========================
    ' MODIFICAR
    '========================

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using con As New SqlConnection(conexion)

            Dim sql As String = "UPDATE T_PROVEEDORES SET
            RazonSocial=@RazonSocial,
            Cuit=@Cuit,
            Domicilio=@Domicilio,
            IdLocalidad=@IdLocalidad,
            IdProvincia=@IdProvincia,
            IdCodIva=@IdCodIva,
            Telefono=@Telefono
            WHERE IdProveedor=@IdProveedor"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdProveedor", txtIdProveedor.Text)
            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@IdCodIva", ddlCondIva.SelectedValue)


            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        lblMensaje.Text = "Proveedor modificado correctamente"

        LimpiarCampos()

        CargarProveedores("")

    End Sub

    '========================
    ' ELIMINAR
    '========================

    Protected Sub gvProveedores_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvProveedores.RowCommand

        If e.CommandName = "Eliminar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "DELETE FROM T_PROVEEDORES WHERE IdProveedor=@Id"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()
                cmd.ExecuteNonQuery()

            End Using

            lblMensaje.Text = "Proveedor eliminado"

            CargarProveedores("")

        End If

        '========================
        ' EDITAR (CARGAR FORMULARIO)
        '========================
        If e.CommandName = "Editar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "SELECT * FROM T_PROVEEDORES WHERE IdProveedor=@Id"

                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()

                Dim dr As SqlDataReader = cmd.ExecuteReader()

                If dr.Read() Then

                    txtIdProveedor.Text = dr("IdProveedor").ToString()
                    txtRazonSocial.Text = dr("RazonSocial").ToString()
                    txtCuit.Text = dr("Cuit").ToString()
                    txtDomicilio.Text = dr("Domicilio").ToString()

                    ddlLocalidad.SelectedValue = dr("IdLocalidad").ToString()
                    ddlProvincia.SelectedValue = dr("IdProvincia").ToString()
                    ddlCondIva.SelectedValue = dr("IdCodIva").ToString()
                    txtTelefono.Text = dr("Telefono").ToString()


                End If

            End Using

            lblMensaje.Text = "Proveedor cargado para edición"

        End If

    End Sub


    '========================
    ' LIMPIAR CAMPOS
    '========================

    Sub LimpiarCampos()

        txtIdProveedor.Text = ""
        txtRazonSocial.Text = ""
        txtCuit.Text = ""
        txtDomicilio.Text = ""
        txtTelefono.Text = ""


    End Sub

    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class