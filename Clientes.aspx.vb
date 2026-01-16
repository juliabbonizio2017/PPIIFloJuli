Imports System.Data
Imports System.Data.SqlClient

Partial Class Clientes
    Inherits System.Web.UI.Page

    Dim conexion As New SqlConnection("Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True")

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarClientes()
        End If
    End Sub

    Protected Sub CargarClientes()
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM T_CLIENTES", conexion)
            Dim dt As New DataTable
            da.Fill(dt)
            gvClientes.DataSource = dt
            gvClientes.DataBind()
        Catch ex As Exception
            lblMensaje.Text = "Error al cargar los clientes: " & ex.Message
        End Try
    End Sub

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        Try
            Dim cmd As New SqlCommand("INSERT INTO T_CLIENTES (RazonSocial, Domicilio, Telefono, DNI, IdConIva, Cuit, IdLocalidad, IdProvincia)
                                       VALUES (@RazonSocial, @Domicilio, @Telefono, @DNI, @IdConIva, @Cuit, @IdLocalidad, @IdProvincia)", conexion)

            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@DNI", txtDNI.Text)
            cmd.Parameters.AddWithValue("@IdConIva", txtIdConIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", txtIdLocalidad.Text)
            cmd.Parameters.AddWithValue("@IdProvincia", txtIdProvincia.Text)

            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()

            lblMensaje.Text = "Cliente agregado correctamente."
            CargarClientes()
        Catch ex As Exception
            lblMensaje.Text = "Error al agregar: " & ex.Message
        Finally
            conexion.Close()
        End Try
    End Sub

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        Try
            Dim cmd As New SqlCommand("UPDATE T_CLIENTES SET RazonSocial=@RazonSocial, Domicilio=@Domicilio, Telefono=@Telefono,
                                       DNI=@DNI, IdConIva=@IdConIva, Cuit=@Cuit, IdLocalidad=@IdLocalidad, IdProvincia=@IdProvincia
                                       WHERE IdCliente=@IdCliente", conexion)

            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text)
            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@DNI", txtDNI.Text)
            cmd.Parameters.AddWithValue("@IdConIva", txtIdConIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", txtIdLocalidad.Text)
            cmd.Parameters.AddWithValue("@IdProvincia", txtIdProvincia.Text)

            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()

            lblMensaje.Text = "Cliente modificado correctamente."
            CargarClientes()
        Catch ex As Exception
            lblMensaje.Text = "Error al modificar: " & ex.Message
        Finally
            conexion.Close()
        End Try
    End Sub

    Protected Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Try
            Dim cmd As New SqlCommand("DELETE FROM T_CLIENTES WHERE IdCliente=@IdCliente", conexion)
            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text)

            conexion.Open()
            cmd.ExecuteNonQuery()
            conexion.Close()

            lblMensaje.Text = "Cliente eliminado correctamente."
            CargarClientes()
        Catch ex As Exception
            lblMensaje.Text = "Error al eliminar: " & ex.Message
        Finally
            conexion.Close()
        End Try
    End Sub

    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM T_CLIENTES WHERE RazonSocial LIKE '%' + @RazonSocial + '%'", conexion)
            da.SelectCommand.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)

            Dim dt As New DataTable
            da.Fill(dt)
            gvClientes.DataSource = dt
            gvClientes.DataBind()
        Catch ex As Exception
            lblMensaje.Text = "Error al consultar: " & ex.Message
        End Try
    End Sub
End Class
