Imports System.Data
Imports System.Data.SqlClient

Public Class Login
    Inherits System.Web.UI.Page

    Dim conexion As String =
"Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(
ByVal sender As Object,
ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            CargarRoles()

        End If

    End Sub


    Private Sub CargarRoles()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "

SELECT

IdRol,
Rol

FROM T_ROLES

ORDER BY Rol

"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlRoles.DataSource = dt

            ddlRoles.DataTextField = "Rol"

            ddlRoles.DataValueField = "IdRol"

            ddlRoles.DataBind()

            ddlRoles.Items.Insert(0,
        New ListItem(
        "-- Seleccione un Rol --",
        "0"))

        End Using

    End Sub

    Protected Sub btnIngresar_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnIngresar.Click

        If txtUsuario.Text.Trim = "" Or
txtPassword.Text.Trim = "" Or
   ddlRoles.SelectedValue = "0" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                                                "campos", "
Swal.fire({

icon:'warning',

title:'Datos incompletos',

text:'Debe ingresar usuario, contraseña y seleccionar un rol.',

background:'#f8f9fa',

color:'#333',

iconColor:'#ff4f00',

confirmButtonColor:'#ff4f00'

});

", True)


            Exit Sub

        End If

        Using con As New SqlConnection(conexion)

            Dim sql As String = "

SELECT

U.IdUsuario,
U.Usuario,
U.Password,
U.IdRol,
R.Rol

FROM T_USUARIOS U

INNER JOIN T_ROLES R

ON U.IdRol=R.IdRol

WHERE

U.Usuario=@Usuario

AND

U.Password=@Password

AND

U.IdRol=@IdRol



"
            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue(
"@Usuario",
txtUsuario.Text.Trim)

            cmd.Parameters.AddWithValue(
"@Password",
txtPassword.Text.Trim)

            cmd.Parameters.AddWithValue(
"@IdRol",
ddlRoles.SelectedValue)

            con.Open()

            Dim dr As SqlDataReader =
cmd.ExecuteReader()

            If dr.Read() Then

                Session("IdUsuario") = dr("IdUsuario")

                Session("Usuario") = dr("Usuario").ToString()
                Session("IdRol") =
    dr("IdRol")

                Session("Rol") =
    dr("Rol").ToString()

                Response.Redirect("PaginaInicio.aspx")

            Else
                ScriptManager.RegisterStartupScript(Me,
Me.GetType(),
"error",
"
Swal.fire({

    icon:'warning',

    title:'Inicio de sesión rechazado',

    html:'No se pudo validar la información ingresada.<br><br>Verifique  <b>usuario</b>,  <b>contraseña</b> y  <b>rol</b> e intente nuevamente.',

    background:'#f8f9fa',

    color:'#333',

    iconColor:'#d33',

    confirmButtonColor:'#ff4f00',

    confirmButtonText:'Aceptar',

    showClass:{
        popup:'animate__animated animate__fadeInDown'
    },

    hideClass:{
        popup:'animate__animated animate__fadeOutUp'
    }

});

", True)

            End If

            dr.Close()

        End Using

    End Sub

End Class