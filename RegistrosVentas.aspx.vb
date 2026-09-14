
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Public Class RegistrosVentas
    Inherits System.Web.UI.Page
    Private IdRubroProducto As Integer = 0

    Private IVAProducto As Decimal = 0D
    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"
    Private Property IndiceEdicion As Integer
        Get
            If ViewState("IndiceEdicion") Is Nothing Then
                Return -1
            End If
            Return Convert.ToInt32(ViewState("IndiceEdicion"))
        End Get
        Set(value As Integer)
            ViewState("IndiceEdicion") = value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            lblMensaje.Text = ""

            lblMensaje.CssClass = "alert d-none"

            txtFechaVenta.Text = Date.Now.ToString("yyyy-MM-dd")

            CargarClientes()
            CargarProductos()

            CrearTablaDetalle()
            MostrarDetalle()

            CargarVentas("")

        End If

    End Sub

    '====================================================
    ' CREAR TABLA TEMPORAL DETALLE de memoria, va guardando los productos agregados antes de grabar o guardar la venta definitivamente en SQL, carrito de compras temporal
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

        dt.Columns.Add("Cantidad", GetType(Integer))
        dt.Columns.Add("PrecioUnitarioVenta", GetType(Decimal))
        dt.Columns.Add("ImpuestoIVA", GetType(Decimal))
        dt.Columns.Add("Subtotal", GetType(Decimal))

        Session("DetalleVenta") = dt

    End Sub

    '====================================================
    ' CARGAR CLIENTES
    '====================================================
    Sub CargarClientes()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdCliente,
       RazonSocial
FROM T_CLIENTES
WHERE Estado = 1
ORDER BY RazonSocial"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlCliente.DataSource = dt
            ddlCliente.DataTextField = "RazonSocial"
            ddlCliente.DataValueField = "IdCliente"
            ddlCliente.DataBind()

            ddlCliente.Items.Insert(0, New ListItem("Seleccione Cliente", "0"))

        End Using

    End Sub

    '====================================================
    ' CARGAR PRODUCTOS
    '====================================================
    Sub CargarProductos()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT
IdProducto,
Nombre,
PrecioUnitarioVenta,
Stock
FROM T_PRODUCTOS
WHERE Estado = 1
ORDER BY Nombre"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlProductos.DataSource = dt
            ddlProductos.DataTextField = "Nombre"
            ddlProductos.DataValueField = "IdProducto"
            ddlProductos.DataBind()

            ddlProductos.Items.Insert(0, New ListItem("Seleccione Producto", "0"))
        End Using

    End Sub



    '====================================================
    ' AUTOCOMPLETAR PRECIO AL SELECCIONAR PRODUCTO
    '====================================================
    Protected Sub ddlProductos_SelectedIndexChanged(
    sender As Object,
    e As EventArgs) Handles ddlProductos.SelectedIndexChanged

        If ddlProductos.SelectedIndex <= 0 Then

            txtPrecioUnitarioVenta.Text = ""

            Exit Sub

        End If

        Using con As New SqlConnection(conexion)

            Dim sql As String =
            "SELECT

P.PrecioUnitarioVenta,
P.IdRubro,
R.Rubro,
R.ImpuestoIVA

FROM T_PRODUCTOS P

INNER JOIN T_RUBROS R
ON P.IdRubro=R.IdRubro

WHERE
P.IdProducto=@IdProducto
AND P.Estado=1"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.Add(
            "@IdProducto",
            SqlDbType.BigInt).Value =
            Convert.ToInt64(
                ddlProductos.SelectedValue)

            con.Open()

            Dim dr As SqlDataReader =
cmd.ExecuteReader()

            If dr.Read() Then

                Dim precio As Decimal =
        Convert.ToDecimal(dr("PrecioUnitarioVenta"))

                txtPrecioUnitarioVenta.Text =
        precio.ToString(
        "0.00",
        CultureInfo.InvariantCulture)

                IdRubroProducto =
        Convert.ToInt32(dr("IdRubro"))

                IVAProducto =
        Convert.ToDecimal(dr("ImpuestoIVA"))

                Dim nombreRubro As String =
dr("Rubro").ToString()

                fertil.Value = nombreRubro

                'CalcularIVAProducto(nombreRubro)

            Else

                txtPrecioUnitarioVenta.Text = ""

                txtImpuestos.Text = "0.00"

            End If

            dr.Close()

        End Using

    End Sub

    Private Sub CalcularIVA21Producto(rubro As String)

        txtImpuestos.Text = "0.00"

        If ddlFacturacion.SelectedIndex <= 0 Then
            Exit Sub
        End If

        Dim comprobante As String =
        ddlFacturacion.SelectedItem.Text.Trim()

        If comprobante = "Remito" Then

            txtImpuestos.Text = "0.00"

            Exit Sub

        End If


        If rubro.ToUpper() <> "FERTILIZANTES" Then

            txtIVA.Text = (txtCantidadVendida.Text * CDbl(txtPrecioUnitarioVenta.Text.Replace(".", ",")) * 21) / 100


            txtImpuestos.Text =
IVAProducto.ToString(
"10.50",
CultureInfo.GetCultureInfo("es-AR"))

        Else

            txtImpuestos.Text = "0.00"

            'lblIvaFertilizantes.Text = "0.00"
        End If

    End Sub

    Private Sub CalcularIVAProducto(rubro As String)

        txtImpuestos.Text = "0.00"

        If ddlFacturacion.SelectedIndex <= 0 Then
            Exit Sub
        End If

        Dim comprobante As String =
        ddlFacturacion.SelectedItem.Text.Trim()

        If comprobante = "Remito" Then

            txtImpuestos.Text = "0.00"

            Exit Sub

        End If


        If rubro.ToUpper() = "FERTILIZANTES" Then

            lblIvaFertilizantes.Text = (txtCantidadVendida.Text * CDbl(txtPrecioUnitarioVenta.Text.Replace(".", ",")) * 10.5) / 100


            txtImpuestos.Text =
IVAProducto.ToString(
"10.50",
CultureInfo.GetCultureInfo("es-AR"))

        Else

            txtImpuestos.Text = "0.00"

            lblIvaFertilizantes.Text = "0.00"
        End If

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

        Dim cantidad As Integer
        Dim precio As Decimal
        Dim iva As Decimal
        Dim subtotal As Decimal

        If Integer.TryParse(txtCantidadVendida.Text, cantidad) AndAlso
       Decimal.TryParse(
            txtPrecioUnitarioVenta.Text,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            precio) Then

            If iva > 0 Then

                subtotal =
            (((precio * iva) / 100D) + precio) * cantidad

            Else

                subtotal =
            precio * cantidad

            End If

            txtSubtotal.Text =
        Math.Round(subtotal, 2).ToString(
        "0.00",
        CultureInfo.InvariantCulture)

        Else

            txtSubtotal.Text = "0.00"

        End If

    End Sub

    '====================================================
    ' AGREGAR PRODUCTO AL DETALLE
    '====================================================
    Protected Sub btnAgregarVenta_Click(sender As Object, e As EventArgs) Handles btnAgregarVenta.Click


        If txtIdNumero.Text = "" Or txtCantidadVendida.Text = "" Or txtPrecioUnitarioVenta.Text = "" Or ddlProductos.SelectedValue = "0" Or ddlCliente.SelectedValue = "0" Or ddlTipoPago.SelectedValue = "" Or ddlFacturacion.SelectedValue = "" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(),
"msg",
"Swal.fire({
    icon: 'warning',
    title: 'Atención',
    text: 'Debe ingresar todos los datos obligatorios para registrar la venta',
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

            Exit Sub
        End If

        '===================================
        ' VALIDAR PRODUCTO DUPLICADO
        '===================================
        Dim dt As DataTable =
    CType(Session("DetalleVenta"), DataTable)

        For Each fila As DataRow In dt.Rows

            If fila("IdProducto").ToString() =
           ddlProductos.SelectedValue Then

                ScriptManager.RegisterStartupScript(
            Me,
            Me.GetType(),
            "productoDuplicado",
            "
            Swal.fire({
                icon:'warning',
                title:'Producto ya agregado',
                text:'El producto seleccionado ya fue agregado a la venta.',
                background:'#f8f9fa',
                color:'#333',
                iconColor:'#ff4f00',
                confirmButtonColor:'#ffa43b'
            });
            ", True)

                Exit Sub

            End If

        Next

        CalcularSubtotal()
        CalcularIVAProducto(fertil.Value)
        CalcularIVA21Producto(fertil.Value)
        '===================================
        ' VALIDAR STOCK
        '===================================
        Using con As New SqlConnection(conexion)

            con.Open()

            Dim sqlStock As String = "
        SELECT Stock
FROM T_PRODUCTOS
WHERE IdProducto=@IdProducto
AND Estado = 1"

            Dim cmdStock As New SqlCommand(sqlStock, con)

            cmdStock.Parameters.AddWithValue("@IdProducto", ddlProductos.SelectedValue)

            Dim stockActual As Integer =
        Convert.ToInt32(cmdStock.ExecuteScalar())

            Dim cantidadVendida As Integer =
        Convert.ToInt32(txtCantidadVendida.Text)

            Dim stockRestante As Integer =
        stockActual - cantidadVendida

            '========================================
            ' NO PERMITIR VENDER MÁS DE LO DISPONIBLE
            '========================================
            If cantidadVendida > stockActual Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "sinstock",
        "
        Swal.fire({
            icon: 'error',
            title: 'Stock insuficiente',
            html: 'El producto <b>" & ddlProductos.SelectedItem.Text & "</b> posee solamente <b>" & stockActual.ToString() & "</b> unidades disponibles.',
            background: '#f8f9fa',
            color: '#333',
            confirmButtonColor: '#d33'
        });
        ", True)

                Exit Sub

            End If

            '========================================
            ' STOCK DEFICIENTE
            '========================================
            If stockRestante <= 10 Then

                lblMensaje.Text = "<i class='bi bi-exclamation-triangle-fill me-2'></i>" &
                  "Advertencia de Inventario: El producto <strong>" &
                  ddlProductos.SelectedItem.Text &
                  "</strong> quedará con solamente <strong>" &
                  stockRestante.ToString() &
                  "</strong> unidades disponibles luego de esta venta. " &
                  "Se recomienda iniciar el proceso de reposición para evitar faltantes de stock."

                lblMensaje.CssClass =
"alert alert-warning d-block shadow-sm border-start border-5 border-warning fw-semibold"

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "stockdeficiente",
        "
        Swal.fire({
            icon: 'warning',
            title: 'Stock Deficiente',
            html: 'Luego de registrar esta venta, el producto <b>" & ddlProductos.SelectedItem.Text & "</b> tendrá solamente <b>" & stockRestante.ToString() & "</b> unidades en stock.',
            background: '#f8f9fa',
            color: '#333',
            iconColor: '#ff4f00',
            confirmButtonColor: '#ffa43b',
            confirmButtonText: 'Aceptar'
        });
        ", True)

            End If

        End Using

        '===================================
        ' AGREGAR A SESSION
        '===================================


        Dim row As DataRow = dt.NewRow()

        row("IdNumero") = txtIdNumero.Text
        row("Facturacion") = ddlFacturacion.Text
        row("FechaVenta") = txtFechaVenta.Text
        row("TipodePago") = ddlTipoPago.Text

        row("IdCliente") = ddlCliente.SelectedValue
        row("RazonSocial") = ddlCliente.SelectedItem.Text

        row("IdProducto") = ddlProductos.SelectedValue
        row("Nombre") = ddlProductos.SelectedItem.Text

        row("Cantidad") =
Convert.ToInt32(txtCantidadVendida.Text)

        row("PrecioUnitarioVenta") =
Math.Round(
Decimal.Parse(
txtPrecioUnitarioVenta.Text,
CultureInfo.InvariantCulture), 2)
        row("ImpuestoIVA") =
Math.Round(
Decimal.Parse(
txtImpuestos.Text,
CultureInfo.GetCultureInfo("es-AR")),
2)

        row("Subtotal") =
Math.Round(
Decimal.Parse(
txtSubtotal.Text,
CultureInfo.InvariantCulture), 2)

        dt.Rows.Add(row)

        Session("DetalleVenta") = dt

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Producto Añadido',text: 'Producto agregado correctamente a la venta',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)


        MostrarDetalle()
        CalcularSubtotalGeneral()
        CalcularImporteTotal()
        LimpiarDetalle()

    End Sub

    '====================================================
    ' MOSTRAR DETALLE EN GRILLA
    '====================================================
    Sub MostrarDetalle()

        gvDetalleVenta.DataSource = Session("DetalleVenta")
        gvDetalleVenta.DataBind()

    End Sub

    '====================================================
    ' CALCULAR TOTAL
    '====================================================
    Sub CalcularTotal()

        Dim total As Decimal = 0

        Dim dt As DataTable = Session("DetalleVenta")

        For Each row As DataRow In dt.Rows

            total += CType(row("Subtotal"), Decimal)

        Next

        lblTotal.Text =
total.ToString(
"N2",
CultureInfo.GetCultureInfo("es-AR"))

    End Sub
    '====================================================
    ' CALCULAR SUBTOTAL GENERAL
    '====================================================
    Sub CalcularSubtotalGeneral()

        Dim subtotalGeneral As Decimal = 0D

        Dim dt As DataTable =
    CType(Session("DetalleVenta"), DataTable)

        If dt Is Nothing Then Exit Sub

        For Each fila As DataRow In dt.Rows

            subtotalGeneral +=
        Convert.ToDecimal(fila("Subtotal"))

        Next

        lblSubtotalGeneral.Text =
    subtotalGeneral.ToString(
    "N2",
    CultureInfo.GetCultureInfo("es-AR"))

    End Sub

    '====================================================
    ' CALCULAR TOTAL FINAL DE LA VENTA
    '====================================================
    Sub CalcularImporteTotal()

        Dim subtotal As Decimal = 0D
        Dim porcentajeIVA As Decimal = 0D
        Dim importeIVA As Decimal = 0D
        Dim importeIVA1 As Decimal = 0D
        Dim total As Decimal = 0D

        Decimal.TryParse(
        lblSubtotalGeneral.Text,
        NumberStyles.Any,
        CultureInfo.GetCultureInfo("es-AR"),
        subtotal)

        Decimal.TryParse(
        txtIVA.Text,
        NumberStyles.Any,
        CultureInfo.GetCultureInfo("es-AR"),
        importeIVA)

        Decimal.TryParse(
        lblIvaFertilizantes.Text,
        NumberStyles.Any,
        CultureInfo.GetCultureInfo("es-AR"),
        importeIVA1)


        '===========================================
        ' CALCULAR IMPORTE DEL IVA
        '===========================================
        'importeIVA = (subtotal * porcentajeIVA) / 100D

        '===========================================
        ' CALCULAR IMPORTE TOTAL
        '===========================================
        total = subtotal + importeIVA + importeIVA1

        lblTotal.Text =
        total.ToString(
        "N2",
        CultureInfo.GetCultureInfo("es-AR"))

    End Sub

    '====================================================
    ' GUARDAR VENTA -- aqui se graba un registro en la tabla T_ventas y varios registros en T_detallesventas, grabar definitivamnete la venta
    '====================================================
    Protected Sub btnRegistrarVenta_Click(sender As Object, e As EventArgs) Handles btnRegistrarVenta.Click

        If gvDetalleVenta.Rows.Count = 0 Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'warning',title: 'Atención',text: 'No hay registros de ventas',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)
            Exit Sub
        End If

        CalcularImporteTotal()

        Using con As New SqlConnection(conexion)

            con.Open()



            '=========================================
            ' VALIDAR EXISTENCIA DEL COMPROBANTE
            '=========================================
            Dim sqlExiste As String =
"SELECT COUNT(*) FROM T_VENTAS
 WHERE IdNumero=@IdNumero"

            Dim cmdExiste As New SqlCommand(sqlExiste, con)

            cmdExiste.Parameters.AddWithValue("@IdNumero", txtIdNumero.Text)

            Dim existe As Integer =
Convert.ToInt32(cmdExiste.ExecuteScalar())

            If existe > 0 Then

                ScriptManager.RegisterStartupScript(Me,
    Me.GetType(),
    "ComprobanteExiste",
"
Swal.fire({
icon:'warning',
title:'Comprobante existente',
html:'El comprobante Nº <b>" & txtIdNumero.Text & "</b> ya se encuentra registrado en el sistema.<br><br>No es posible registrar nuevamente .',
background:'#f8f9fa',
color:'#333',
iconColor:'#ff9800',
confirmButtonColor:'#ff4f00'
});
", True)

                Exit Sub

            End If




            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                Dim total As Decimal

                Decimal.TryParse(
lblTotal.Text,
NumberStyles.Any,
CultureInfo.GetCultureInfo("es-AR"),
total)


                '=====================================
                ' INSERTAR CABECERA VENTA
                '=====================================
                Dim sqlVenta As String = "INSERT INTO T_VENTAS
(
IdNumero,
IdCliente,
FechaVenta,
SubtotalGeneral,
IVA,
ImporteTotal,
Facturacion,
Observacion,
TipodePago
)

VALUES
(
@IdNumero,
@IdCliente,
@FechaVenta,
@SubtotalGeneral,
@IVA,
@ImporteTotal,
@Facturacion,
@Observacion,
@TipodePago
)"

                Dim cmdVenta As New SqlCommand(sqlVenta, con, trans)

                cmdVenta.Parameters.AddWithValue("@IdNumero", txtIdNumero.Text)
                cmdVenta.Parameters.AddWithValue("@IdCliente", ddlCliente.SelectedValue)
                cmdVenta.Parameters.AddWithValue("@FechaVenta", Convert.ToDateTime(txtFechaVenta.Text))

                Dim subtotalGeneral As Decimal

                Decimal.TryParse(
lblSubtotalGeneral.Text,
NumberStyles.Any,
CultureInfo.GetCultureInfo("es-AR"),
subtotalGeneral)

                Dim ivaVenta As Decimal

                Decimal.TryParse(
txtIVA.Text,
NumberStyles.Any,
CultureInfo.GetCultureInfo("es-AR"),
ivaVenta)

                Dim pSubtotalGeneral As SqlParameter =
cmdVenta.Parameters.Add(
"@SubtotalGeneral",
SqlDbType.Decimal)

                pSubtotalGeneral.Precision = 18
                pSubtotalGeneral.Scale = 2
                pSubtotalGeneral.Value = subtotalGeneral

                Dim pIVA As SqlParameter =
cmdVenta.Parameters.Add(
"@IVA",
SqlDbType.Decimal)

                pIVA.Precision = 18
                pIVA.Scale = 2
                pIVA.Value = ivaVenta
                Dim pTotal As SqlParameter =
cmdVenta.Parameters.Add(
"@ImporteTotal",
SqlDbType.Decimal)

                pTotal.Precision = 18
                pTotal.Scale = 2
                pTotal.Value = total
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
                    Dim pPrecio As SqlParameter =
cmdDetalle.Parameters.Add(
"@PrecioUnitarioVenta",
SqlDbType.Decimal)

                    pPrecio.Precision = 18
                    pPrecio.Scale = 2
                    pPrecio.Value =
Convert.ToDecimal(row("PrecioUnitarioVenta"))

                    Dim pSubtotal As SqlParameter =
cmdDetalle.Parameters.Add(
"@Subtotal",
SqlDbType.Decimal)

                    pSubtotal.Precision = 18
                    pSubtotal.Scale = 2
                    pSubtotal.Value =
Convert.ToDecimal(row("Subtotal"))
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



                trans.Commit()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Venta Registrada',text: 'La transacción fue registrada exitosamente en el sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)
                LimpiarTodo()

                CargarVentas("")

            Catch ex As Exception

                trans.Rollback()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'error',title: 'Error',text: 'Ocurrió un problema al registrar la venta',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)

            End Try

        End Using

    End Sub

    '====================================================
    ' CARGAR VENTAS -- mostrar en grilla de forma definitiva por eso los inner, cuando se guardo la venta y agrego productos bajo el mismo num de comprobante
    '====================================================
    Sub CargarVentas(ByVal filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "
     SELECT
    V.IdNumero,
    V.Facturacion,
    C.RazonSocial,
    V.FechaVenta,
    V.TipodePago,

    P.Nombre,

    D.IdProducto,
    D.Cantidad,
    D.PrecioUnitarioVenta,
    D.Subtotal,

    V.SubtotalGeneral,
    V.IVA,
    V.ImporteTotal

FROM T_VENTAS V

INNER JOIN T_CLIENTES C
ON V.IdCliente = C.IdCliente

INNER JOIN T_DETALLESVENTAS D
ON V.IdNumero = D.IdNumero

INNER JOIN T_PRODUCTOS P
ON D.IdProducto = P.IdProducto "

            If filtro.Trim() <> "" Then

                sql &= "
            WHERE
                C.RazonSocial LIKE @Filtro
                OR
                CAST(V.IdNumero AS VARCHAR(50)) LIKE @Filtro "

            End If

            sql &= "
        ORDER BY V.IdNumero DESC"

            Dim cmd As New SqlCommand(sql, con)

            If filtro.Trim() <> "" Then

                cmd.Parameters.AddWithValue("@Filtro", filtro & "%")

            End If

            Dim da As New SqlDataAdapter(cmd)

            Dim dt As New DataTable()

            da.Fill(dt)

            gvRegistroVentas.DataSource = dt
            gvRegistroVentas.DataBind()

        End Using

    End Sub

    '====================================================
    ' ELIMINAR FILA DETALLE -- RowDeleting es el evento que se programa tambien desde el archivo .aspx en el control GridView para eliminar un registro o fila desde la grilla
    '====================================================
    Protected Sub gvDetalleVenta_RowDeleting(
    sender As Object,
    e As GridViewDeleteEventArgs) _
    Handles gvDetalleVenta.RowDeleting

        Dim dt As DataTable =
    CType(Session("DetalleVenta"), DataTable)

        '========================================
        ' OBTENER NOMBRE DEL PRODUCTO
        '========================================
        Dim nombreProducto As String =
    gvDetalleVenta.DataKeys(e.RowIndex).Value.ToString()

        '========================================
        ' BUSCAR Y ELIMINAR FILA
        '========================================
        For i As Integer = dt.Rows.Count - 1 To 0 Step -1

            If dt.Rows(i)("Nombre").ToString() =
           nombreProducto Then

                dt.Rows.RemoveAt(i)

                Exit For

            End If

        Next

        Session("DetalleVenta") = dt

        MostrarDetalle()
        CalcularSubtotalGeneral()

        CalcularImporteTotal()

        ScriptManager.RegisterStartupScript(
    Me,
    Me.GetType(),
    "msg",
    "Swal.fire({
        icon: 'success',
        title: 'Producto Eliminado',
        text: 'Producto eliminado correctamente',
        background: '#f8f9fa',
        color: '#333',
        iconColor: '#ff4f00',
        confirmButtonColor: '#ffa43b',
        confirmButtonText: 'Aceptar',
        timer: 3500,
        timerProgressBar: true
    });",
    True)

        LimpiarDetalle()



    End Sub

    '====================================================
    ' PAGINADO
    '====================================================
    Protected Sub gvRegistroVentas_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvRegistroVentas.PageIndexChanging

        gvRegistroVentas.PageIndex = e.NewPageIndex

        CargarVentas("")

    End Sub




    '====================================================
    ' LIMPIAR DETALLE
    '====================================================
    Sub LimpiarDetalle()

        txtCantidadVendida.Text = ""
        txtPrecioUnitarioVenta.Text = ""
        txtSubtotal.Text = ""
        ddlProductos.SelectedIndex = 0
        txtImpuestos.Text = ""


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
        ddlCliente.SelectedIndex = 0
        ddlProductos.SelectedIndex = 0
        ddlFacturacion.SelectedIndex = 0
        ddlTipoPago.SelectedIndex = 0
        txtBuscar.Text = ""
        lblSubtotalGeneral.Text = "0.00"
        txtIVA.Text = "0.00"
        lblMensaje.Text = ""
        lblIvaFertilizantes.Text = "0.00"

        lblMensaje.CssClass = "alert d-none"


        CrearTablaDetalle()
        MostrarDetalle()

    End Sub

    '====================================================
    ' CERRAR
    '====================================================
    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click

        Response.Redirect("Inicio.aspx")

    End Sub

    Private Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizaron correctamente los datos de la venta realizada',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

        CargarVentas(txtBuscar.Text.Trim())
        LimpiarTodo()

    End Sub


    Protected Sub gvDetalleVenta_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Editar" Then

            Dim index As Integer =
            Convert.ToInt32(e.CommandArgument)

            Dim dt As DataTable =
            Session("DetalleVenta")

            '================================================
            ' GUARDAR INDICE EN SESSION
            '================================================
            Session("IndiceEditar") = index

            '================================================
            ' CARGAR DATOS AL FORMULARIO
            '================================================
            txtIdNumero.Text =
            dt.Rows(index)("IdNumero").ToString()

            ddlFacturacion.Text =
            dt.Rows(index)("Facturacion").ToString()

            txtFechaVenta.Text =
            Convert.ToDateTime(dt.Rows(index)("FechaVenta")).ToString("yyyy-MM-dd")

            ddlTipoPago.Text =
            dt.Rows(index)("TipodePago").ToString()

            ddlCliente.SelectedValue =
            dt.Rows(index)("IdCliente").ToString()

            ddlProductos.SelectedValue =
            dt.Rows(index)("IdProducto").ToString()

            txtCantidadVendida.Text =
            dt.Rows(index)("Cantidad").ToString()

            txtPrecioUnitarioVenta.Text =
Convert.ToDecimal(
dt.Rows(index)("PrecioUnitarioVenta")
).ToString(
"0.00",
Globalization.CultureInfo.InvariantCulture)

            txtImpuestos.Text =
Convert.ToDecimal(
dt.Rows(index)("ImpuestoIVA")
).ToString(
"N2",
CultureInfo.GetCultureInfo("es-AR"))

            txtSubtotal.Text =
Convert.ToDecimal(
dt.Rows(index)("Subtotal")
).ToString(
"0.00",
Globalization.CultureInfo.InvariantCulture)


        End If

    End Sub



    Protected Sub gvRegistroVentas_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvRegistroVentas.RowDeleting

        Dim idNumero As Long =
Convert.ToInt64(
gvRegistroVentas.DataKeys(e.RowIndex).Values("IdNumero"))

        Dim idProducto As Long =
Convert.ToInt64(
gvRegistroVentas.DataKeys(e.RowIndex).Values("IdProducto"))

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                '========================================
                ' ELIMINAR DETALLE
                '========================================
                Dim sqlDetalle As String = "
            DELETE FROM T_DETALLESVENTAS
            WHERE IdNumero=@IdNumero
            AND IdProducto=@IdProducto"

                Dim cmdDetalle As New SqlCommand(sqlDetalle, con, trans)

                cmdDetalle.Parameters.AddWithValue("@IdNumero", idNumero)
                cmdDetalle.Parameters.AddWithValue("@IdProducto", idProducto)

                cmdDetalle.ExecuteNonQuery()

                '========================================
                ' VERIFICAR SI QUEDAN DETALLES
                '========================================
                Dim sqlVerificar As String = "
            SELECT COUNT(*)
            FROM T_DETALLESVENTAS
            WHERE IdNumero=@IdNumero"

                Dim cmdVerificar As New SqlCommand(sqlVerificar, con, trans)

                cmdVerificar.Parameters.AddWithValue("@IdNumero", idNumero)

                Dim cantidad As Integer =
            Convert.ToInt32(cmdVerificar.ExecuteScalar())

                '========================================
                ' SI NO QUEDAN DETALLES
                ' ELIMINAR CABECERA
                '========================================
                If cantidad = 0 Then

                    Dim sqlVenta As String = "
                DELETE FROM T_VENTAS
                WHERE IdNumero=@IdNumero"

                    Dim cmdVenta As New SqlCommand(sqlVenta, con, trans)

                    cmdVenta.Parameters.AddWithValue("@IdNumero", idNumero)

                    cmdVenta.ExecuteNonQuery()

                End If

                trans.Commit()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Venta Eliminada',text: 'La venta se eliminó exitosamente del sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

                CargarVentas("")

            Catch ex As Exception

                trans.Rollback()


                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'error',title: 'Error',text: 'Ocurrió un error al eliminar la venta',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)


            End Try

        End Using

    End Sub

    Protected Sub gvDetalleVenta_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvDetalleVenta.PageIndexChanging


        gvDetalleVenta.PageIndex = e.NewPageIndex

        MostrarDetalle()


    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click


        If Session("IndiceEditar") Is Nothing Then

            ScriptManager.RegisterStartupScript(Me, Me.GetType(),
"msg",
"Swal.fire({
    icon: 'warning',
    title: 'Atención',
    text: 'Debe seleccionar un registro para editar',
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

            Exit Sub

        End If
        '===================================
        ' VALIDAR STOCK
        '===================================
        Using con As New SqlConnection(conexion)

            con.Open()

            Dim sqlStock As String = "
SELECT Stock
FROM T_PRODUCTOS
WHERE IdProducto=@IdProducto
AND Estado = 1"

            Dim cmdStock As New SqlCommand(sqlStock, con)

            cmdStock.Parameters.AddWithValue("@IdProducto", ddlProductos.SelectedValue)

            Dim stockActual As Integer =
        Convert.ToInt32(cmdStock.ExecuteScalar())

            Dim cantidadVendida As Integer =
        Convert.ToInt32(txtCantidadVendida.Text)

            Dim stockRestante As Integer =
        stockActual - cantidadVendida

            '========================================
            ' NO PERMITIR VENDER MÁS DE LO DISPONIBLE
            '========================================
            If cantidadVendida > stockActual Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "sinstock",
        "
        Swal.fire({
            icon: 'error',
            title: 'Stock insuficiente',
            html: 'El producto <b>" & ddlProductos.SelectedItem.Text & "</b> posee solamente <b>" & stockActual.ToString() & "</b> unidades disponibles.',
            background: '#f8f9fa',
            color: '#333',
            confirmButtonColor: '#d33'
        });
        ", True)

                Exit Sub

            End If

            '========================================
            ' STOCK DEFICIENTE
            '========================================
            If stockRestante <= 10 Then

                lblMensaje.Text = "<i class='bi bi-exclamation-triangle-fill me-2'></i>" &
                  "Advertencia de Inventario: El producto <strong>" &
                  ddlProductos.SelectedItem.Text &
                  "</strong> quedará con solamente <strong>" &
                  stockRestante.ToString() &
                  "</strong> unidades disponibles luego de esta venta. " &
                  "Se recomienda iniciar el proceso de reposición para evitar faltantes de stock."

                lblMensaje.CssClass =
"alert alert-warning d-block shadow-sm border-start border-5 border-warning fw-semibold"

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "stockdeficiente",
        "
        Swal.fire({
            icon: 'warning',
            title: 'Stock Deficiente',
            html: 'Luego de registrar esta venta, el producto <b>" & ddlProductos.SelectedItem.Text & "</b> tendrá solamente <b>" & stockRestante.ToString() & "</b> unidades en stock.',
            background: '#f8f9fa',
            color: '#333',
            iconColor: '#ff4f00',
            confirmButtonColor: '#ffa43b',
            confirmButtonText: 'Aceptar'
        });
        ", True)

            End If

        End Using
        CalcularSubtotal()
        Dim index As Integer =
        Convert.ToInt32(Session("IndiceEditar"))

        Dim dt As DataTable =
        Session("DetalleVenta")

        '===========================================
        ' ACTUALIZAR FILA
        '===========================================
        dt.Rows(index)("IdNumero") =
        txtIdNumero.Text

        dt.Rows(index)("Facturacion") =
        ddlFacturacion.Text

        dt.Rows(index)("FechaVenta") =
        txtFechaVenta.Text

        dt.Rows(index)("TipodePago") =
        ddlTipoPago.Text

        dt.Rows(index)("IdCliente") =
        ddlCliente.SelectedValue

        dt.Rows(index)("RazonSocial") =
        ddlCliente.SelectedItem.Text

        dt.Rows(index)("IdProducto") =
        ddlProductos.SelectedValue

        dt.Rows(index)("Nombre") =
        ddlProductos.SelectedItem.Text

        dt.Rows(index)("Cantidad") =
        Convert.ToDecimal(txtCantidadVendida.Text)

        dt.Rows(index)("PrecioUnitarioVenta") =
Math.Round(
Decimal.Parse(
txtPrecioUnitarioVenta.Text,
CultureInfo.InvariantCulture), 2)

        dt.Rows(index)("ImpuestoIVA") =
Math.Round(
Decimal.Parse(
txtImpuestos.Text,
CultureInfo.GetCultureInfo("es-AR")),
2)


        dt.Rows(index)("Subtotal") =
Math.Round(
Decimal.Parse(
txtSubtotal.Text,
CultureInfo.InvariantCulture), 2)

        '===========================================
        ' GUARDAR SESSION
        '===========================================
        Session("DetalleVenta") = dt

        '===========================================
        ' RECARGAR GRILLA
        '===========================================
        MostrarDetalle()
        CalcularSubtotalGeneral()
        CalcularImporteTotal()
        LimpiarDetalle()

        Session.Remove("IndiceEditar")


        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Modificación exitosa',text: 'Detalle modificado correctamente',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)


    End Sub

    Protected Sub ddlFacturacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFacturacion.SelectedIndexChanged
        If ddlProductos.SelectedIndex > 0 Then

            ddlProductos_SelectedIndexChanged(Nothing, Nothing)

        End If
    End Sub
End Class
