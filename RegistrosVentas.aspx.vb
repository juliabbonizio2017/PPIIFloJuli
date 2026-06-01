
Imports System.Data
Imports System.Data.SqlClient

Public Class RegistrosVentas
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            txtFechaVenta.Text = Date.Now.ToString("yyyy-MM-dd")

            CargarClientes()
            CargarProductos()

            CrearTablaDetalle()
            MostrarDetalle()

            CargarVentas()

        End If

    End Sub

    '====================================================
    ' CREAR TABLA TEMPORAL DETALLE
    '====================================================
    Sub CrearTablaDetalle()

        Dim dt As New DataTable()

        dt.Columns.Add("IdNumero")
        dt.Columns.Add("Facturacion")
        dt.Columns.Add("FechaVenta")
        dt.Columns.Add("TipodePago")
        dt.Columns.Add("IdCliente")
        dt.Columns.Add("RazonSocial")

        dt.Columns.Add("IdProducto")
        dt.Columns.Add("Nombre")

        dt.Columns.Add("Cantidad", GetType(Decimal))
        dt.Columns.Add("PrecioUnitarioVenta", GetType(Decimal))
        dt.Columns.Add("Subtotal", GetType(Decimal))

        Session("DetalleVenta") = dt

    End Sub

    '====================================================
    ' CARGAR CLIENTES
    '====================================================
    Sub CargarClientes()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdCliente, RazonSocial 
                                 FROM T_CLIENTES
                                 ORDER BY RazonSocial"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlCliente.DataSource = dt
            ddlCliente.DataTextField = "RazonSocial"
            ddlCliente.DataValueField = "IdCliente"
            ddlCliente.DataBind()

        End Using

    End Sub

    '====================================================
    ' CARGAR PRODUCTOS
    '====================================================
    Sub CargarProductos()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdProducto,
                                        Nombre,
                                        PrecioUnitarioVenta,
                                        Stock
                                 FROM T_PRODUCTOS
                                 ORDER BY Nombre"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlProductos.DataSource = dt
            ddlProductos.DataTextField = "Nombre"
            ddlProductos.DataValueField = "IdProducto"
            ddlProductos.DataBind()

        End Using

    End Sub

    '====================================================
    ' CALCULAR SUBTOTAL
    '====================================================
    Protected Sub txtCantidadVendida_TextChanged(sender As Object, e As EventArgs) Handles txtCantidadVendida.TextChanged

        CalcularSubtotal()

    End Sub

    Protected Sub txtPrecioUnitarioVenta_TextChanged(sender As Object, e As EventArgs) Handles txtPrecioUnitarioVenta.TextChanged

        CalcularSubtotal()

    End Sub

    Sub CalcularSubtotal()

        If txtCantidadVendida.Text <> "" And txtPrecioUnitarioVenta.Text <> "" Then

            Dim cantidad As Decimal = Convert.ToDecimal(txtCantidadVendida.Text)
            Dim precio As Decimal = Convert.ToDecimal(txtPrecioUnitarioVenta.Text)

            txtSubtotal.Text = (cantidad * precio).ToString("0.00")

        Else

            txtSubtotal.Text = "0.00"

        End If

    End Sub

    '====================================================
    ' AGREGAR PRODUCTO AL DETALLE
    '====================================================
    Protected Sub btnAgregarVenta_Click(sender As Object, e As EventArgs) Handles btnAgregarVenta.Click

        If txtIdNumero.Text = "" Then
            Exit Sub
        End If

        If txtCantidadVendida.Text = "" Then
            Exit Sub
        End If

        If txtPrecioUnitarioVenta.Text = "" Then
            Exit Sub
        End If

        

        CalcularSubtotal()

        '===================================
        ' VALIDAR STOCK
        '===================================
        Using con As New SqlConnection(conexion)

            con.Open()

            Dim sqlStock As String = "SELECT Stock
                                      FROM T_PRODUCTOS
                                      WHERE IdProducto=@IdProducto"

            Dim cmdStock As New SqlCommand(sqlStock, con)

            cmdStock.Parameters.AddWithValue("@IdProducto", ddlProductos.SelectedValue)

            Dim stockActual As Integer = Convert.ToInt32(cmdStock.ExecuteScalar())

            Dim cantidadVendida As Decimal = Convert.ToDecimal(txtCantidadVendida.Text)

            If cantidadVendida > stockActual Then

                ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                "msg", "alert('Stock insuficiente');", True)

                Exit Sub

            End If

        End Using

        '===================================
        ' AGREGAR A SESSION
        '===================================
        Dim dt As DataTable = Session("DetalleVenta")

        Dim row As DataRow = dt.NewRow()

        row("IdNumero") = txtIdNumero.Text
        row("Facturacion") = ddlFacturacion.Text
        row("FechaVenta") = txtFechaVenta.Text
        row("TipodePago") = ddlTipoPago.Text

        row("IdCliente") = ddlCliente.SelectedValue
        row("RazonSocial") = ddlCliente.SelectedItem.Text

        row("IdProducto") = ddlProductos.SelectedValue
        row("Nombre") = ddlProductos.SelectedItem.Text

        row("Cantidad") = Convert.ToDecimal(txtCantidadVendida.Text)
        row("PrecioUnitarioVenta") = Convert.ToDecimal(txtPrecioUnitarioVenta.Text)
        row("Subtotal") = Convert.ToDecimal(txtSubtotal.Text)

        dt.Rows.Add(row)

        Session("DetalleVenta") = dt

        lblMensaje.Text = "Registro de venta agregada correctamente"

        MostrarDetalle()
        CalcularTotal()

        LimpiarDetalle()

    End Sub

    '====================================================
    ' MOSTRAR DETALLE EN GRILLA
    '====================================================
    Sub MostrarDetalle()

        gvRegistroVentas.DataSource = Session("DetalleVenta")
        gvRegistroVentas.DataBind()

    End Sub

    '====================================================
    ' CALCULAR TOTAL
    '====================================================
    Sub CalcularTotal()

        Dim total As Decimal = 0

        Dim dt As DataTable = Session("DetalleVenta")

        For Each row As DataRow In dt.Rows

            total += Convert.ToDecimal(row("Subtotal"))

        Next

        lblTotal.Text = total.ToString("0.00")

    End Sub

    '====================================================
    ' GUARDAR VENTA
    '====================================================
    Protected Sub btnRegistrarVenta_Click(sender As Object, e As EventArgs) Handles btnRegistrarVenta.Click

        If gvRegistroVentas.Rows.Count = 0 Then
            Exit Sub
        End If

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                Dim total As Decimal = Convert.ToDecimal(lblTotal.Text)

                '=====================================
                ' INSERTAR CABECERA VENTA
                '=====================================
                Dim sqlVenta As String = "INSERT INTO T_VENTAS
                (IdNumero,
                 IdCliente,
                 FechaVenta,
                 ImporteTotal,
                 Facturacion,
                 Observacion,
                 TipodePago)

                 VALUES

                (@IdNumero,
                 @IdCliente,
                 @FechaVenta,
                 @ImporteTotal,
                 @Facturacion,
                 @Observacion,
                 @TipodePago)"

                Dim cmdVenta As New SqlCommand(sqlVenta, con, trans)

                cmdVenta.Parameters.AddWithValue("@IdNumero", txtIdNumero.Text)
                cmdVenta.Parameters.AddWithValue("@IdCliente", ddlCliente.SelectedValue)
                cmdVenta.Parameters.AddWithValue("@FechaVenta", Convert.ToDateTime(txtFechaVenta.Text))
                cmdVenta.Parameters.AddWithValue("@ImporteTotal", total)
                cmdVenta.Parameters.AddWithValue("@Facturacion", ddlFacturacion.Text)
                cmdVenta.Parameters.AddWithValue("@Observacion", txtObservacion.Text)
                cmdVenta.Parameters.AddWithValue("@TipodePago", ddlTipoPago.Text)

                cmdVenta.ExecuteNonQuery()

                '=====================================
                ' INSERTAR DETALLE
                '=====================================
                Dim dt As DataTable = Session("DetalleVenta")

                For Each row As DataRow In dt.Rows

                    Dim sqlDetalle As String = "INSERT INTO T_DETALLESVENTAS
                    (IdNumero,
                     Cantidad,
                     IdProducto,
                     PrecioUnitarioVenta,
                     Subtotal)

                     VALUES

                    (@IdNumero,
                     @Cantidad,
                     @IdProducto,
                     @PrecioUnitarioVenta,
                     @Subtotal)"

                    Dim cmdDetalle As New SqlCommand(sqlDetalle, con, trans)

                    cmdDetalle.Parameters.AddWithValue("@IdNumero", row("IdNumero"))
                    cmdDetalle.Parameters.AddWithValue("@Cantidad", row("Cantidad"))
                    cmdDetalle.Parameters.AddWithValue("@IdProducto", row("IdProducto"))
                    cmdDetalle.Parameters.AddWithValue("@PrecioUnitarioVenta", row("PrecioUnitarioVenta"))
                    cmdDetalle.Parameters.AddWithValue("@Subtotal", row("Subtotal"))

                    cmdDetalle.ExecuteNonQuery()

                    '=====================================
                    ' DESCONTAR STOCK
                    '=====================================
                    Dim sqlStock As String = "UPDATE T_PRODUCTOS
                                              SET Stock = Stock - @Cantidad
                                              WHERE IdProducto=@IdProducto"

                    Dim cmdStock As New SqlCommand(sqlStock, con, trans)

                    cmdStock.Parameters.AddWithValue("@Cantidad", Convert.ToDecimal(row("Cantidad")))
                    cmdStock.Parameters.AddWithValue("@IdProducto", Convert.ToInt32(row("IdProducto")))

                    cmdStock.ExecuteNonQuery()

                Next

                '=====================================
                ' ACTUALIZAR SALDO CLIENTE
                '=====================================
                If ddlTipoPago.Text = "Cuenta Corriente" Then

                    Dim sqlSaldo As String = "UPDATE T_CLIENTES
                                              SET SaldoCliente = SaldoCliente + @Saldo
                                              WHERE IdCliente=@IdCliente"

                    Dim cmdSaldo As New SqlCommand(sqlSaldo, con, trans)

                    cmdSaldo.Parameters.AddWithValue("@Saldo", total)
                    cmdSaldo.Parameters.AddWithValue("@IdCliente", ddlCliente.SelectedValue)

                    cmdSaldo.ExecuteNonQuery()

                End If

                trans.Commit()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                "msg", "alert('Venta registrada correctamente');", True)

                LimpiarTodo()

                CargarVentas()

            Catch ex As Exception

                trans.Rollback()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(),
                "msg", "alert('Error: " & ex.Message.Replace("'", "") & "');", True)

            End Try

        End Using

    End Sub

    '====================================================
    ' CARGAR VENTAS
    '====================================================
    Sub CargarVentas()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT
                                V.IdNumero,
                                V.Facturacion,
                                C.RazonSocial,
                                V.FechaVenta,
                                V.TipodePago,
                                P.Nombre,
                                D.Cantidad,
                                D.PrecioUnitarioVenta,
                                D.Subtotal

                                FROM T_VENTAS V

                                INNER JOIN T_CLIENTES C
                                ON V.IdCliente = C.IdCliente

                                INNER JOIN T_DETALLESVENTAS D
                                ON V.IdNumero = D.IdNumero

                                INNER JOIN T_PRODUCTOS P
                                ON D.IdProducto = P.IdProducto

                                ORDER BY V.IdNumero DESC"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            gvRegistroVentas.DataSource = dt
            gvRegistroVentas.DataBind()

        End Using

    End Sub

    '====================================================
    ' ELIMINAR FILA DETALLE
    '====================================================
    Protected Sub gvRegistroVentas_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvRegistroVentas.RowDeleting

        Dim dt As DataTable = Session("DetalleVenta")

        dt.Rows.RemoveAt(e.RowIndex)

        Session("DetalleVenta") = dt

        MostrarDetalle()

        CalcularTotal()

    End Sub

    '====================================================
    ' PAGINADO
    '====================================================
    Protected Sub gvRegistroVentas_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvRegistroVentas.PageIndexChanging

        gvRegistroVentas.PageIndex = e.NewPageIndex

        CargarVentas()

    End Sub

    '====================================================
    ' SELECCIONAR FILA
    '====================================================
    Protected Sub gvRegistroVentas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvRegistroVentas.SelectedIndexChanged

        Dim fila As GridViewRow = gvRegistroVentas.SelectedRow

        txtIdNumero.Text = fila.Cells(0).Text

        ddlFacturacion.Text = fila.Cells(1).Text

        ddlCliente.ClearSelection()

        If ddlCliente.Items.FindByText(fila.Cells(2).Text) IsNot Nothing Then

            ddlCliente.Items.FindByText(fila.Cells(2).Text).Selected = True

        End If

        txtFechaVenta.Text = Convert.ToDateTime(fila.Cells(3).Text).ToString("yyyy-MM-dd")

        ddlTipoPago.Text = fila.Cells(4).Text

        ddlProductos.ClearSelection()

        If ddlProductos.Items.FindByText(fila.Cells(5).Text) IsNot Nothing Then

            ddlProductos.Items.FindByText(fila.Cells(5).Text).Selected = True

        End If

        txtCantidadVendida.Text = fila.Cells(6).Text

        txtPrecioUnitarioVenta.Text = fila.Cells(7).Text

        txtSubtotal.Text = fila.Cells(8).Text

    End Sub

    '====================================================
    ' MODIFICAR VENTA
    '====================================================
    Protected Sub btnModificarVenta_Click(sender As Object, e As EventArgs) Handles btnModificarVenta.Click

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim sql As String = "UPDATE T_VENTAS
                                 SET IdCliente=@IdCliente,
                                     FechaVenta=@FechaVenta,
                                     Facturacion=@Facturacion,
                                     Observacion=@Observacion,
                                     TipodePago=@TipodePago
                                 WHERE IdNumero=@IdNumero"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdNumero", txtIdNumero.Text)
            cmd.Parameters.AddWithValue("@IdCliente", ddlCliente.SelectedValue)
            cmd.Parameters.AddWithValue("@FechaVenta", txtFechaVenta.Text)
            cmd.Parameters.AddWithValue("@Facturacion", ddlFacturacion.Text)
            cmd.Parameters.AddWithValue("@Observacion", txtObservacion.Text)
            cmd.Parameters.AddWithValue("@TipodePago", ddlTipoPago.Text)

            cmd.ExecuteNonQuery()

        End Using

        CargarVentas()

    End Sub

    '====================================================
    ' LIMPIAR DETALLE
    '====================================================
    Sub LimpiarDetalle()

        txtCantidadVendida.Text = ""
        txtPrecioUnitarioVenta.Text = ""
        txtSubtotal.Text = ""

    End Sub

    '====================================================
    ' LIMPIAR TODO
    '====================================================
    Sub LimpiarTodo()

        txtIdNumero.Text = ""
        txtObservacion.Text = ""

        txtCantidadVendida.Text = ""
        txtPrecioUnitarioVenta.Text = ""
        txtSubtotal.Text = ""

        lblTotal.Text = "0.00"

        CrearTablaDetalle()
        MostrarDetalle()

    End Sub

    '====================================================
    ' CERRAR
    '====================================================
    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click

        Response.Redirect("Inicio.aspx")

    End Sub

End Class
