Imports System.Data
Imports System.Data.SqlClient

Public Class CuentasCorrientesProveedores
    Inherits System.Web.UI.Page
    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            CargarCuentasCorrientes("")

        End If

    End Sub


    Private Sub CargarCuentasCorrientes(Optional filtro As String = "")

        Using con As New SqlConnection(conexion)

            Dim sql As String = "

SELECT

    C.IdProveedor,
    C.RazonSocial,
    V.FechaCompra,
    V.IdNumero,
    V.Facturacion,
    V.ImporteTotal,

    (

        SELECT
            ISNULL(SUM(V2.ImporteTotal),0)

        FROM T_COMPRAS V2

        WHERE

            V2.IdProveedor=C.IdProveedor

            AND

            V2.TipodePago='Cuenta Corriente'

    ) AS DeudaProveedor

FROM T_PROVEEDORES C

INNER JOIN T_COMPRAS V

ON C.IdProveedor=V.IdProveedor

WHERE

V.TipodePago='Cuenta Corriente'
"

            If filtro <> "" Then

                sql &= "

AND

(

C.RazonSocial LIKE @Filtro

OR

CONVERT(VARCHAR,V.IdNumero) LIKE @Filtro

)

"

            End If

            sql &= "

ORDER BY

V.FechaCompra DESC

"

            Dim da As New SqlDataAdapter(sql, con)

            If filtro <> "" Then

                da.SelectCommand.Parameters.AddWithValue("@Filtro", "%" & filtro & "%")

            End If

            Dim dt As New DataTable

            da.Fill(dt)

            gvCuentasCorrientesProveedor.DataSource = dt

            gvCuentasCorrientesProveedor.DataBind()

        End Using

    End Sub


    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizó correctamente el resumen de cuenta',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

        CargarCuentasCorrientes(txtBuscar.Text.Trim)
        txtBuscar.Text = ""
    End Sub

    Protected Sub gvCuentasCorrientesProveedor_RowCommand(
sender As Object,
e As GridViewCommandEventArgs) _
Handles gvCuentasCorrientesProveedor.RowCommand

        Select Case e.CommandName

            Case "Acreditar"

                Dim fila As Integer =
            Convert.ToInt32(e.CommandArgument)

                Dim idNumero As Long =
            CLng(gvCuentasCorrientesProveedor.DataKeys(fila).Values("IdNumero"))

                Dim idProveedor As Long =
            CLng(gvCuentasCorrientesProveedor.DataKeys(fila).Values("IdProveedor"))

                AcreditarSaldo(idNumero, idProveedor)

            Case "Cerrar"

                Response.Redirect("Inicio.aspx")

        End Select

    End Sub



    Private Sub AcreditarSaldo(idNumero As Long,
                       idProveedor As Long)

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                '=============================
                ' OBTENER IMPORTE TOTAL
                '=============================

                Dim sqlImporte As String = "

SELECT ImporteTotal

FROM T_COMPRAS

WHERE IdNumero=@IdNumero

"

                Dim cmdImporte As New SqlCommand(sqlImporte, con, trans)

                cmdImporte.Parameters.AddWithValue("@IdNumero", idNumero)

                Dim importe As Decimal =
            Convert.ToDecimal(cmdImporte.ExecuteScalar())

                '=============================
                ' ACTUALIZAR COMPRA
                '=============================

                Dim sqlCompra As String = "

UPDATE T_COMPRAS

SET

TipodePago='Contado',
Facturacion='Facturado'

WHERE

IdNumero=@IdNumero

"

                Dim cmdVenta As New SqlCommand(sqlCompra, con, trans)

                cmdVenta.Parameters.AddWithValue("@IdNumero", idNumero)

                cmdVenta.ExecuteNonQuery()



                trans.Commit()

                ScriptManager.RegisterStartupScript(Me,
Me.GetType(),
"ok",
"Swal.fire({
icon:'success',
title:'Saldo acreditado',
html:'La cuenta corriente correspondiente al comprobante <b>N° " & idNumero & "</b> fue cancelada correctamente.',
confirmButtonColor:'#ff4f00'
});",
True)

                CargarCuentasCorrientes(txtBuscar.Text.Trim)

            Catch ex As Exception

                trans.Rollback()

                ScriptManager.RegisterStartupScript(Me,
Me.GetType(),
"error",
"Swal.fire({
icon:'error',
title:'Error',
text:'No fue posible acreditar el saldo.',
confirmButtonColor:'#d33'
});",
True)

            End Try

        End Using

    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Response.Redirect("RegistrosCompras.aspx#HistorialCompras")
    End Sub

    Protected Sub gvCuentasCorrientesProveedor_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvCuentasCorrientesProveedor.PageIndex = e.NewPageIndex

        CargarCuentasCorrientes("")
    End Sub
End Class