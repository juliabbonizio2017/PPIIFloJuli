Imports System.Data
Imports System.Data.SqlClient

Public Class CuentasCorrientesClientes
    Inherits System.Web.UI.Page
    Dim conexion As String =
        "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            CargarCuentasCorrientes("")

        End If
    End Sub

    Private Sub CargarCuentasCorrientes(Optional filtro As String = "")

        Using con As New SqlConnection(conexion)

            Dim sql As String = "

SELECT

    C.IdCliente,
    C.RazonSocial,
    V.FechaVenta,
    V.IdNumero,
    V.Facturacion,
    V.ImporteTotal,

    (

        SELECT
            ISNULL(SUM(V2.ImporteTotal),0)

        FROM T_VENTAS V2

        WHERE

            V2.IdCliente=C.IdCliente

            AND

            V2.TipodePago='Cuenta Corriente'

    ) AS SaldoCliente

FROM T_CLIENTES C

INNER JOIN T_VENTAS V

ON C.IdCliente=V.IdCliente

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

V.FechaVenta DESC

"

            Dim da As New SqlDataAdapter(sql, con)

            If filtro <> "" Then

                da.SelectCommand.Parameters.AddWithValue("@Filtro", "%" & filtro & "%")

            End If

            Dim dt As New DataTable

            da.Fill(dt)

            gvCuentasCorrientesClientes.DataSource = dt

            gvCuentasCorrientesClientes.DataBind()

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

    Protected Sub gvCuentasCorrientesClientes_RowCommand(
sender As Object,
e As GridViewCommandEventArgs) _
Handles gvCuentasCorrientesClientes.RowCommand

        Select Case e.CommandName

            Case "Acreditar"

                Dim fila As Integer =
            Convert.ToInt32(e.CommandArgument)

                Dim idNumero As Long =
            CLng(gvCuentasCorrientesClientes.DataKeys(fila).Values("IdNumero"))

                Dim idCliente As Long =
            CLng(gvCuentasCorrientesClientes.DataKeys(fila).Values("IdCliente"))

                AcreditarSaldo(idNumero, idCliente)

            Case "Cerrar"

                Response.Redirect("Inicio.aspx")

        End Select

    End Sub
    Private Sub AcreditarSaldo(idNumero As Long,
                           idCliente As Long)

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                '=============================
                ' OBTENER IMPORTE TOTAL
                '=============================

                Dim sqlImporte As String = "

SELECT ImporteTotal

FROM T_VENTAS

WHERE IdNumero=@IdNumero

"

                Dim cmdImporte As New SqlCommand(sqlImporte, con, trans)

                cmdImporte.Parameters.AddWithValue("@IdNumero", idNumero)

                Dim importe As Decimal =
            Convert.ToDecimal(cmdImporte.ExecuteScalar())

                '=============================
                ' ACTUALIZAR VENTA
                '=============================

                Dim sqlVenta As String = "

UPDATE T_VENTAS

SET

TipodePago='Contado',
Facturacion='Facturado'

WHERE

IdNumero=@IdNumero

"

                Dim cmdVenta As New SqlCommand(sqlVenta, con, trans)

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
        Response.Redirect("RegistrosVentas.aspx#HistorialVentas")
    End Sub

    Protected Sub gvCuentasCorrientesClientes_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvCuentasCorrientesClientes.PageIndex = e.NewPageIndex

        CargarCuentasCorrientes("")
    End Sub
End Class