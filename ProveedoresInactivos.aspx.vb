Imports System.Data
Imports System.Data.SqlClient

Public Class ProveedoresInactivos
    Inherits System.Web.UI.Page

    Private conexion As String =
    "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"
    Protected Sub Page_Load(
    ByVal sender As Object,
    ByVal e As System.EventArgs) _
    Handles Me.Load

        If Not IsPostBack Then

            CargarProveedoresInactivos()

        End If

    End Sub
    Private Sub CargarProveedoresInactivos()

        Using con As New SqlConnection(conexion)

            Dim sql As String =
        "SELECT
            P.IdProveedor,
            P.RazonSocial,
            P.Cuit,
            P.Domicilio,
            L.Localidad,
            PR.Provincia,
            CI.CondicionIva,
            P.Telefono
         FROM T_PROVEEDORES P
         INNER JOIN T_LOCALIDADES L
            ON L.IdLocalidad = P.IdLocalidad
         INNER JOIN T_PROVINCIAS PR
            ON PR.IdProvincia = P.IdProvincia
         INNER JOIN T_CONDIVA CI
            ON CI.IdConIva = P.IdCodIva
         WHERE P.Estado = 0
         ORDER BY P.RazonSocial"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable

            da.Fill(dt)

            gvProveedoresInactivos.DataSource = dt
            gvProveedoresInactivos.DataBind()

        End Using

    End Sub

    Protected Sub gvProveedoresInactivos_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub gvProveedoresInactivos_PageIndexChanging(
    sender As Object,
    e As GridViewPageEventArgs) _
    Handles gvProveedoresInactivos.PageIndexChanging

        gvProveedoresInactivos.PageIndex = e.NewPageIndex

        CargarProveedoresInactivos()

    End Sub
    Protected Sub gvProveedoresInactivos_RowCommand(
    sender As Object,
    e As GridViewCommandEventArgs) _
    Handles gvProveedoresInactivos.RowCommand

        If e.CommandName = "Activar" Then

            Dim idProveedor As Integer =
            Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String =
            "UPDATE T_PROVEEDORES
             SET Estado = 1
             WHERE IdProveedor = @IdProveedor"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue(
                "@IdProveedor",
                idProveedor)

                con.Open()

                cmd.ExecuteNonQuery()

            End Using

            ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "msgProveedor",
        "Swal.fire({
            icon:'success',
            title:'Proveedor Reactivado',
            text:'El proveedor fue activado correctamente.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff4f00',
            confirmButtonColor:'#ffa43b',
            confirmButtonText:'Aceptar',
            timer:3500,
            timerProgressBar:true,
            showClass:{
                popup:'animate__animated animate__fadeInDown'
            },
            hideClass:{
                popup:'animate__animated animate__fadeOutUp'
            }
        });",
        True)

            CargarProveedoresInactivos()

        End If

        If e.CommandName = "Cerrar" Then

            Response.Redirect("Inicio.aspx")

        End If

    End Sub

    Protected Sub btnSalir_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnSalir.Click

        Response.Redirect("Proveedores.aspx#HistorialProveedores")

    End Sub


End Class














