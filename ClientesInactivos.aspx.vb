Imports System.Data
Imports System.Data.SqlClient


Public Class ClientesInactivos
    Inherits System.Web.UI.Page


    Dim conexion As String =
        "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

        Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

            If Not IsPostBack Then

                CargarClientesInactivos()

            End If

        End Sub

        Private Sub CargarClientesInactivos()

            Using con As New SqlConnection(conexion)

                Dim sql As String =
                "SELECT
                C.IdCliente,
                C.RazonSocial,
                C.Domicilio,
                C.Telefono,
                C.DNI,
                CI.CondicionIva,
                C.Cuit,
                L.Localidad,
                P.Provincia,
                C.IdLocalidad,
                C.IdProvincia,
                C.IdConIva,
                C.Estado
             FROM T_CLIENTES C
             INNER JOIN T_CONDIVA CI
                 ON CI.IdConIva = C.IdConIva
             INNER JOIN T_LOCALIDADES L
                 ON L.IdLocalidad = C.IdLocalidad
             INNER JOIN T_PROVINCIAS P
                 ON P.IdProvincia = C.IdProvincia
             WHERE C.Estado = 0
             ORDER BY C.RazonSocial"

                Dim da As New SqlDataAdapter(sql, con)

                Dim dt As New DataTable

                da.Fill(dt)

                gvClientesInactivos.DataSource = dt
                gvClientesInactivos.DataBind()

            End Using

        End Sub


    Protected Sub gvClientesInactivos_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub gvClientesInactivos_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvClientesInactivos.PageIndexChanging

        gvClientesInactivos.PageIndex = e.NewPageIndex

        CargarClientesInactivos()

    End Sub
    Protected Sub btnSalir_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnSalir.Click

        Response.Redirect("Clientes.aspx#HistorialClientes")

    End Sub

    Protected Sub gvClientesInactivos_RowCommand(
sender As Object,
e As GridViewCommandEventArgs) _
Handles gvClientesInactivos.RowCommand

        If e.CommandName = "Activar" Then

            Dim idCliente As Integer =
        Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String =
            "UPDATE T_CLIENTES
             SET Estado = 1
             WHERE IdCliente = @IdCliente"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue(
            "@IdCliente",
            idCliente)

                con.Open()

                cmd.ExecuteNonQuery()

            End Using

            ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "msgActivar",
        "Swal.fire({
            icon:'success',
            title:'Cliente Reactivado',
            text:'El cliente fue activado correctamente.',
        background: '#f8f9fa',
        color: '#333',
        iconColor: '#ff4f00',
        confirmButtonColor: '#ffa43b',
        confirmButtonText: 'Aceptar',
        timer: 3500,
        timerProgressBar: true,
        showClass: {
            popup: 'animate__animated animate__fadeInDown'
        },
        hideClass: {
            popup: 'animate__animated animate__fadeOutUp'
        }
        });",
        True)

            CargarClientesInactivos()

        End If

        If e.CommandName = "Cerrar" Then

            Response.Redirect("Inicio.aspx")

        End If

    End Sub
End Class