Imports System.Data
Imports System.Data.SqlClient

Public Class ReportesVentas
    Inherits System.Web.UI.Page

#Region "VARIABLES"

    Dim conexion As String =
        "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"



#End Region

#Region "PAGE LOAD"

    Protected Sub Page_Load(ByVal sender As Object,
                            ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            InicializarFechas()

            CargarDashboard()

        End If

    End Sub

#End Region

#Region "INICIALIZAR FECHAS"

    Private Sub InicializarFechas()

        txtFechaDesde.Text = New Date(Date.Today.Year,
                                      Date.Today.Month,
                                      1).ToString("yyyy-MM-dd")

        txtFechaHasta.Text = Date.Today.ToString("yyyy-MM-dd")

    End Sub

#End Region




#Region "BOTON CONSULTAR"

    Protected Sub btnConsultar_Click(sender As Object,
                                     e As EventArgs) _
                                     Handles btnConsultar.Click

        Try

            If txtFechaDesde.Text.Trim = "" Then Exit Sub

            If txtFechaHasta.Text.Trim = "" Then Exit Sub

            If Convert.ToDateTime(txtFechaDesde.Text) >
   Convert.ToDateTime(txtFechaHasta.Text) Then

                ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "msg",
        "Swal.fire({
            icon:'warning',
            title:'Período inválido',
            text:'La fecha inicial no puede ser mayor que la fecha final. Verifique el período seleccionado.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff9800',
            confirmButtonColor:'#ffa43b'
        });",
        True)

                Exit Sub

            End If

            If Not ExistenVentas() Then

                ScriptManager.RegisterStartupScript(
        Me,
        Me.GetType(),
        "msg",
        "Swal.fire({
            icon:'info',
            title:'Sin resultados',
            text:'No se encontraron ventas registradas para el período seleccionado.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#0dcaf0',
            confirmButtonColor:'#0d6efd'
        });",
        True)

                Exit Sub

            End If




            CargarDashboard()



            ScriptManager.RegisterStartupScript(
    Me,
    Me.GetType(),
    "msg", "Swal.fire({

icon:'success',

title:'Reporte generado',

text:'Los indicadores comerciales fueron actualizados correctamente.',

background:'#f8f9fa',

color:'#333',

iconColor:'#ff4f00',

confirmButtonColor:'#ffa43b',

confirmButtonText:'Aceptar',

timer:3000,

timerProgressBar:true,

showClass:{
popup:'animate__animated animate__fadeInDown'
},

hideClass:{
popup:'animate__animated animate__fadeOutUp'
}

});", True)

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(
    Me,
    Me.GetType(),
    "msg", "Swal.fire({
            icon:'error',
            title:'Error al generar el reporte',
            text:'Ocurrió un problema al consultar la información. Intente nuevamente.',
            background:'#f8f9fa',
            color:'#333',
            confirmButtonColor:'#d33'
        });", True)
        End Try

    End Sub

#End Region


#Region "VALIDAR EXISTENCIA DE VENTAS"

    Private Function ExistenVentas() As Boolean

        Dim Cantidad As Integer = 0

        Dim SQL As String =
    "SELECT COUNT(*)
     FROM T_VENTAS
     WHERE FechaVenta BETWEEN @Desde AND @Hasta"

        Using cn As New SqlConnection(conexion)

            Using cmd As New SqlCommand(SQL, cn)

                cmd.Parameters.Add("@Desde", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaDesde.Text & " 00:00:00")

                cmd.Parameters.Add("@Hasta", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaHasta.Text & " 23:59:59")

                cn.Open()

                Cantidad = Convert.ToInt32(cmd.ExecuteScalar())

            End Using

        End Using

        Return Cantidad > 0

    End Function

#End Region



#Region "CARGAR DASHBOARD"

    Private Sub CargarDashboard()

        Try

            CargarVentasTotales()

            CargarCantidadVentas()

            CargarProductosVendidos()

            CargarRankingProductos()

        Catch ex As Exception

            lblVentasTotales.Text = "u$s 0,00"

            lblCantidadVentas.Text = "0"

            lblProductosVendidos.Text = "0"

            gvRankingProductos.DataSource = Nothing

            gvRankingProductos.DataBind()

            Throw

        End Try
    End Sub

#End Region



#Region "INDICADOR - VENTAS TOTALES"

    Private Sub CargarVentasTotales()

        Dim ImporteTotal As Decimal = 0

        Dim SQL As String =
"SELECT ISNULL(SUM(ImporteTotal),0)
 FROM T_VENTAS
 WHERE FechaVenta BETWEEN @Desde AND @Hasta"

        Using cn As New SqlConnection(conexion)

            Using Comando As New SqlCommand(SQL, cn)

                Comando.Parameters.Add("@Desde", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaDesde.Text & " 00:00:00")

                Comando.Parameters.Add("@Hasta", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaHasta.Text & " 23:59:59")

                cn.Open()

                Dim Resultado As Object = Comando.ExecuteScalar()

                If Resultado IsNot DBNull.Value Then

                    ImporteTotal = Convert.ToDecimal(Resultado)

                End If

            End Using

        End Using

        lblVentasTotales.Text = ImporteTotal.ToString("u$s ###,###,##0.00")

    End Sub

#End Region

#Region "INDICADOR - CANTIDAD DE VENTAS"

    Private Sub CargarCantidadVentas()

        Dim Cantidad As Integer = 0

        Dim SQL As String =
        "SELECT COUNT(*)
         FROM T_VENTAS
         WHERE FechaVenta BETWEEN @Desde AND @Hasta"

        Using cn As New SqlConnection(conexion)

            Using Comando As New SqlCommand(SQL, cn)

                Comando.Parameters.Add("@Desde", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaDesde.Text & " 00:00:00")

                Comando.Parameters.Add("@Hasta", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaHasta.Text & " 23:59:59")

                cn.Open()

                Dim Resultado As Object = Comando.ExecuteScalar()

                If Resultado IsNot DBNull.Value Then

                    Cantidad = Convert.ToInt32(Resultado)

                End If

            End Using

        End Using

        lblCantidadVentas.Text = Cantidad.ToString("N0")

    End Sub

#End Region

#Region "INDICADOR - PRODUCTOS VENDIDOS"

    Private Sub CargarProductosVendidos()

        Dim Cantidad As Integer = 0

        Dim SQL As String =
       "SELECT ISNULL(SUM(DV.Cantidad),0)
        FROM T_DETALLESVENTAS DV
        INNER JOIN T_VENTAS V
            ON DV.IdNumero = V.IdNumero
        WHERE V.FechaVenta BETWEEN @Desde AND @Hasta"

        Using cn As New SqlConnection(conexion)

            Using Comando As New SqlCommand(SQL, cn)

                Comando.Parameters.Add("@Desde", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaDesde.Text & " 00:00:00")

                Comando.Parameters.Add("@Hasta", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaHasta.Text & " 23:59:59")

                cn.Open()

                Dim Resultado As Object = Comando.ExecuteScalar()

                If Resultado IsNot DBNull.Value Then

                    Cantidad = Convert.ToInt32(Resultado)

                End If

            End Using

        End Using

        lblProductosVendidos.Text = Cantidad.ToString("N0")

    End Sub

#End Region


#Region "RANKING DE PRODUCTOS"

    Private Sub CargarRankingProductos()

        Dim Tabla As New DataTable()

        Dim SQL As String =
        "SELECT
            P.Nombre,
            SUM(DV.Cantidad) AS Cantidad,
            SUM(DV.Subtotal) AS ImporteTotal
        FROM T_VENTAS V
        INNER JOIN T_DETALLESVENTAS DV
            ON V.IdNumero = DV.IdNumero
        INNER JOIN T_PRODUCTOS P
            ON DV.IdProducto = P.IdProducto
        WHERE V.FechaVenta BETWEEN @Desde AND @Hasta
        GROUP BY P.Nombre
        ORDER BY SUM(DV.Cantidad) DESC"

        Using cn As New SqlConnection(conexion)

            Using Comando As New SqlCommand(SQL, cn)

                Comando.Parameters.Add("@Desde", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaDesde.Text & " 00:00:00")

                Comando.Parameters.Add("@Hasta", SqlDbType.DateTime).Value =
                Convert.ToDateTime(txtFechaHasta.Text & " 23:59:59")

                Using Adaptador As New SqlDataAdapter(Comando)

                    Adaptador.Fill(Tabla)

                End Using

            End Using

        End Using

        gvRankingProductos.DataSource = Tabla

        gvRankingProductos.DataBind()

    End Sub

#End Region

#Region "PAGINACION GRIDVIEW"

    Protected Sub gvRankingProductos_PageIndexChanging(
        sender As Object,
        e As GridViewPageEventArgs) _
        Handles gvRankingProductos.PageIndexChanging

        gvRankingProductos.PageIndex = e.NewPageIndex

        CargarDashboard()

    End Sub

#End Region



End Class