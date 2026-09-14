
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Public Class RegistrosCompras
    Inherits System.Web.UI.Page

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

            txtFechaCompra.Text = Date.Now.ToString("yyyy-MM-dd")

            CargarProveedores()
            CargarProductos()

            CrearTablaDetalle()
            MostrarDetalle()

            CargarCompras("")

        End If
    End Sub

    '====================================================
    ' CREAR TABLA TEMPORAL DETALLE de memoria, va guardando los productos agregados antes de grabar o guardar la compra definitivamente en SQL, carrito de compras temporal
    '====================================================
    Sub CrearTablaDetalle()

        Dim dt As New DataTable()

        dt.Columns.Add("IdNumero")
        dt.Columns.Add("Facturacion")
        dt.Columns.Add("FechaCompra")
        dt.Columns.Add("TipodePago")
        dt.Columns.Add("IdProveedor")
        dt.Columns.Add("RazonSocial")

        dt.Columns.Add("IdProducto")
        dt.Columns.Add("Nombre")

        dt.Columns.Add("Cantidad", GetType(Integer))
        dt.Columns.Add("PrecioUnitarioCompra", GetType(Decimal))
        dt.Columns.Add("Subtotal", GetType(Decimal))

        Session("DetalleCompra") = dt

    End Sub

    '====================================================
    ' CARGAR PROVEEDORES
    '====================================================
    Sub CargarProveedores()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdProveedor,
       RazonSocial
FROM T_PROVEEDORES
WHERE Estado = 1
ORDER BY RazonSocial"

            Dim da As New SqlDataAdapter(sql, con)

            Dim dt As New DataTable()

            da.Fill(dt)

            ddlProveedor.DataSource = dt
            ddlProveedor.DataTextField = "RazonSocial"
            ddlProveedor.DataValueField = "IdProveedor"
            ddlProveedor.DataBind()

            ddlProveedor.Items.Insert(0, New ListItem("Seleccione Proveedor", "0"))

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
PrecioUnitarioCompra,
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

    Protected Sub ddlProductos_SelectedIndexChanged(sender As Object, e As EventArgs)
        If ddlProductos.SelectedIndex <= 0 Then

            txtPrecioUnitarioCompra.Text = ""

            Exit Sub

        End If

        Using con As New SqlConnection(conexion)

            Dim sql As String =
            "SELECT PrecioUnitarioCompra
FROM T_PRODUCTOS
WHERE IdProducto=@IdProducto
AND Estado = 1"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.Add(
            "@IdProducto",
            SqlDbType.BigInt).Value =
            Convert.ToInt64(
                ddlProductos.SelectedValue)

            con.Open()

            Dim resultado As Object =
            cmd.ExecuteScalar()

            If resultado IsNot Nothing AndAlso
           resultado IsNot DBNull.Value Then

                Dim precio As Decimal =
                Convert.ToDecimal(resultado)
                txtPrecioUnitarioCompra.Text =
precio.ToString(
"0.00",
Globalization.CultureInfo.InvariantCulture)

            Else

                txtPrecioUnitarioCompra.Text = ""

            End If

        End Using

    End Sub

    '====================================================
    ' CALCULAR SUBTOTAL
    '====================================================
    Protected Sub txtCantidadComprada_TextChanged(sender As Object, e As EventArgs) Handles txtCantidadComprada.TextChanged

        CalcularSubtotal()

    End Sub

    Protected Sub txtPrecioUnitarioCompra_TextChanged(sender As Object, e As EventArgs) Handles txtPrecioUnitarioCompra.TextChanged

        CalcularSubtotal()

    End Sub

    Sub CalcularSubtotal()
        Dim cantidad As Integer
        Dim precio As Decimal

        If Integer.TryParse(txtCantidadComprada.Text, cantidad) AndAlso
   Decimal.TryParse(
       txtPrecioUnitarioCompra.Text,
       NumberStyles.Any,
       CultureInfo.InvariantCulture,
       precio) Then

            txtSubtotal.Text =
(cantidad * precio).ToString(
"0.00",
CultureInfo.InvariantCulture)

        Else

            txtSubtotal.Text = "0.00"

        End If

    End Sub

    Private Sub CalcularSubtotalGeneral()

        Dim dt As DataTable =
    CType(Session("DetalleCompra"), DataTable)

        Dim subtotalGeneral As Decimal = 0D

        For Each fila As DataRow In dt.Rows

            subtotalGeneral +=
        Convert.ToDecimal(fila("Subtotal"))

        Next
        'muestra ek SubtotalGeneral en el control label
        lblSubtotalGeneral.Text =
    subtotalGeneral.ToString("N2")
        CalcularTotalCompra()

    End Sub

    '====================================================
    ' CALCULAR TOTAL DE LA COMPRA
    '====================================================
    Private Sub CalcularTotalCompra()

        Dim subtotal As Decimal = 0D
        Dim impuesto As Decimal = 0D

        Decimal.TryParse(
        lblSubtotalGeneral.Text,
        NumberStyles.Any,
        CultureInfo.CurrentCulture,
        subtotal)

        If txtImpuesto.Text.Trim <> "" Then

            Decimal.TryParse(
            txtImpuesto.Text,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            impuesto)

        End If

        Dim total As Decimal =
        subtotal + impuesto

        lblTotal.Text =
        total.ToString("N2")

    End Sub

    Protected Sub txtImpuesto_TextChanged(
sender As Object,
e As EventArgs) Handles txtImpuesto.TextChanged

        CalcularTotalCompra()

    End Sub

    '====================================================
    ' AGREGAR PRODUCTO AL DETALLE
    '====================================================
    Protected Sub btnAgregarCompra_Click(sender As Object, e As EventArgs) Handles btnAgregarCompra.Click


        If txtIdNumero.Text = "" Or txtCantidadComprada.Text = "" Or txtPrecioUnitarioCompra.Text = "" Or ddlProductos.SelectedValue = "0" Or ddlProveedor.SelectedValue = "0" Or ddlTipoPago.SelectedValue = "" Or ddlFacturacion.SelectedValue = "" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(),
"msg",
"Swal.fire({
    icon: 'warning',
    title: 'Atención',
    text: 'Debe ingresar todos los datos obligatorios para registrar la compra',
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
    CType(Session("DetalleCompra"), DataTable)

        For Each fila As DataRow In dt.Rows

            If fila("IdProducto").ToString() =
           ddlProductos.SelectedValue Then

                ScriptManager.RegisterStartupScript(
            Me,
            Me.GetType(),
            "producto Duplicado",
            "
            Swal.fire({
                icon:'warning',
                title:'Producto ya agregado',
                text:'El producto seleccionado ya fue agregado a la compra.',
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

            Dim cantidadComprada As Integer =
        Convert.ToInt32(txtCantidadComprada.Text)

            Dim ReposicionStock As Integer =
        stockActual + cantidadComprada


            '========================================
            ' STOCK REPUESTO CORRECTAMENTE
            '========================================
            If ReposicionStock > stockActual Then

                lblMensaje.Text =
        "<i class='bi bi-check-circle-fill me-2'></i>" &
        "La compra fue agregada correctamente. " &
        "Se incorporaran <strong>" & cantidadComprada.ToString() &
        "</strong> unidades del producto <strong>" &
        ddlProductos.SelectedItem.Text &
        "</strong> al inventario. " &
        "El stock disponible se actualizará automáticamente de <strong>" &
        stockActual.ToString() &
        "</strong> a <strong>" &
        ReposicionStock.ToString() &
        "</strong> unidades."

                lblMensaje.CssClass =
        "alert alert-success d-block shadow-sm border-start border-5 border-success fw-semibold"

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "stockRepuesto",
        "
        Swal.fire({
            icon: 'success',
            title: 'Reposición de Stock Exitosa',
            html: 'La compra fue registrada correctamente.<br><br>' +
                  'Producto: <b>" & ddlProductos.SelectedItem.Text & "</b><br>' +
                  'Stock anterior: <b>" & stockActual.ToString() & "</b><br>' +
                  'Cantidad incorporada: <b>" & cantidadComprada.ToString() & "</b><br>' +
                  'Stock actual: <b>" & ReposicionStock.ToString() & "</b> unidades.',
            background: '#f8f9fa',
            color: '#333',
            iconColor: '#198754',
            confirmButtonColor: '#198754',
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
        row("FechaCompra") = txtFechaCompra.Text
        row("TipodePago") = ddlTipoPago.Text

        row("IdProveedor") = ddlProveedor.SelectedValue
        row("RazonSocial") = ddlProveedor.SelectedItem.Text

        row("IdProducto") = ddlProductos.SelectedValue
        row("Nombre") = ddlProductos.SelectedItem.Text

        row("Cantidad") =
Convert.ToInt32(txtCantidadComprada.Text)

        row("PrecioUnitarioCompra") =
Math.Round(
Decimal.Parse(
txtPrecioUnitarioCompra.Text,
CultureInfo.InvariantCulture), 2)

        row("Subtotal") =
Math.Round(
Decimal.Parse(
txtSubtotal.Text,
CultureInfo.InvariantCulture), 2)

        dt.Rows.Add(row)

        Session("DetalleCompra") = dt

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Producto Añadido',text: 'Producto agregado correctamente a la compra',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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


        LimpiarDetalle()

    End Sub


    '====================================================
    ' GUARDAR VENTA -- aqui se graba un registro en la tabla T_ventas y varios registros en T_detallesventas, grabar definitivamnete la venta
    '====================================================
    Protected Sub btnRegistrarCompra_Click(sender As Object, e As EventArgs) Handles btnRegistrarCompra.Click

        If gvDetalleCompra.Rows.Count = 0 Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'warning',title: 'Atención',text: 'No hay registros de compras',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)
            Exit Sub
        End If

        Using con As New SqlConnection(conexion)

            con.Open()




            '=========================================
            ' VALIDAR EXISTENCIA DEL COMPROBANTE
            '=========================================
            Dim sqlExiste As String =
"SELECT COUNT(*) FROM T_COMPRAS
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
html:'El comprobante Nº <b>" & txtIdNumero.Text & "</b> ya se encuentra registrado en el sistema.<br><br>No es posible registrar nuevamente la misma compra.',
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

                Dim total As Decimal = Convert.ToDecimal(lblTotal.Text)


                '=====================================
                ' INSERTAR CABECERA COMPRA  
                '=====================================
                Dim sqlCompra As String = "INSERT INTO T_COMPRAS
                (IdNumero,
                 IdProveedor,
                 FechaCompra,
                 ImporteTotal,
                 Facturacion,
                 Observacion,
                 TipodePago,
                 SubtotalGeneral,
                 Impuesto)

                 VALUES

                (@IdNumero,
                 @IdProveedor,
                 @FechaCompra,
                 @ImporteTotal,
                 @Facturacion,
                 @Observacion,
                 @TipodePago,
                 @SubtotalGeneral,
                 @Impuesto)"

                Dim cmdCompra As New SqlCommand(sqlCompra, con, trans)

                cmdCompra.Parameters.AddWithValue("@IdNumero", txtIdNumero.Text)
                cmdCompra.Parameters.AddWithValue("@IdProveedor", ddlProveedor.SelectedValue)
                cmdCompra.Parameters.AddWithValue("@FechaCompra", Convert.ToDateTime(txtFechaCompra.Text))
                Dim pTotal As SqlParameter =
cmdCompra.Parameters.Add(
"@ImporteTotal",
SqlDbType.Decimal)

                pTotal.Precision = 18
                pTotal.Scale = 2
                pTotal.Value = total
                cmdCompra.Parameters.AddWithValue("@Facturacion", ddlFacturacion.Text)
                cmdCompra.Parameters.AddWithValue("@Observacion", txtObservacion.Text)
                cmdCompra.Parameters.AddWithValue("@TipodePago", ddlTipoPago.Text)
                Dim SubtotalGeneral As SqlParameter =
cmdCompra.Parameters.Add(
"@SubtotalGeneral",
SqlDbType.Decimal)
                SubtotalGeneral.Precision = 18
                SubtotalGeneral.Scale = 2

                SubtotalGeneral.Value =
Convert.ToDecimal(lblSubtotalGeneral.Text)

                Dim Impuesto As SqlParameter =
cmdCompra.Parameters.Add(
"@Impuesto",
SqlDbType.Decimal)
                Impuesto.Precision = 18
                Impuesto.Scale = 2

                If txtImpuesto.Text.Trim = "" Then

                    Impuesto.Value = 0

                Else

                    Impuesto.Value =
Convert.ToDecimal(
txtImpuesto.Text,
CultureInfo.InvariantCulture)

                End If
                cmdCompra.ExecuteNonQuery()

                '=====================================
                ' INSERTAR DETALLE
                '=====================================
                Dim dt As DataTable = Session("DetalleCompra")

                For Each row As DataRow In dt.Rows

                    Dim sqlDetalle As String = "INSERT INTO T_DETALLESCOMPRAS
                    (IdNumero,
                     Cantidad,
                     IdProducto,
                     PrecioUnitarioCompra,
                     Subtotal)

                     VALUES

                    (@IdNumero,
                     @Cantidad,
                     @IdProducto,
                     @PrecioUnitarioCompra,
                     @Subtotal)"

                    Dim cmdDetalle As New SqlCommand(sqlDetalle, con, trans)

                    cmdDetalle.Parameters.AddWithValue("@IdNumero", row("IdNumero"))
                    cmdDetalle.Parameters.AddWithValue("@Cantidad", row("Cantidad"))
                    cmdDetalle.Parameters.AddWithValue("@IdProducto", row("IdProducto"))
                    Dim pPrecio As SqlParameter =
cmdDetalle.Parameters.Add(
"@PrecioUnitarioCompra",
SqlDbType.Decimal)

                    pPrecio.Precision = 18
                    pPrecio.Scale = 2
                    pPrecio.Value =
Convert.ToDecimal(row("PrecioUnitarioCompra"))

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
                    ' ADICIONAR STOCK
                    '=====================================
                    Dim sqlStock As String = "UPDATE T_PRODUCTOS
                                              SET Stock = Stock + @Cantidad
                                              WHERE IdProducto=@IdProducto"

                    Dim cmdStock As New SqlCommand(sqlStock, con, trans)

                    cmdStock.Parameters.AddWithValue("@Cantidad", Convert.ToDecimal(row("Cantidad")))
                    cmdStock.Parameters.AddWithValue("@IdProducto", Convert.ToInt32(row("IdProducto")))

                    cmdStock.ExecuteNonQuery()

                Next



                trans.Commit()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Compra Registrada',text: 'La transacción fue registrada exitosamente en el sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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

                CargarCompras("")

            Catch ex As Exception

                trans.Rollback()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'error',title: 'Error',text: 'Ocurrió un problema al registrar la compra',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)

            End Try

        End Using

    End Sub

    '====================================================
    ' MOSTRAR DETALLE EN GRILLA
    '====================================================
    Sub MostrarDetalle()

        gvDetalleCompra.DataSource = Session("DetalleCompra")
        gvDetalleCompra.DataBind()

    End Sub

    '====================================================
    ' CARGAR COMPRA -- mostrar en grilla de forma definitiva por eso los inner, cuando se guardo la compra y agrego productos bajo el mismo num de comprobante
    '====================================================
    Sub CargarCompras(ByVal filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "
        SELECT
            C.IdNumero,
            C.Facturacion,
            C.SubtotalGeneral,
            C.ImporteTotal,
            C.Impuesto,
            P.RazonSocial,
            C.FechaCompra,
            C.TipodePago,
            O.Nombre,
            D.IdProducto,
            D.Cantidad,
            D.PrecioUnitarioCompra,
            D.Subtotal


        FROM T_COMPRAS C

        INNER JOIN T_PROVEEDORES P
            ON C.IdProveedor = P.IdProveedor

        INNER JOIN T_DETALLESCOMPRAS D
            ON C.IdNumero = D.IdNumero

        INNER JOIN T_PRODUCTOS O
            ON D.IdProducto = O.IdProducto "

            If filtro.Trim() <> "" Then

                sql &= "
            WHERE
                P.RazonSocial LIKE @Filtro
                OR
                CAST(C.IdNumero AS VARCHAR(50)) LIKE @Filtro "

            End If

            sql &= "
        ORDER BY C.IdNumero DESC"

            Dim cmd As New SqlCommand(sql, con)

            If filtro.Trim() <> "" Then

                cmd.Parameters.AddWithValue("@Filtro", filtro & "%")

            End If

            Dim da As New SqlDataAdapter(cmd)

            Dim dt As New DataTable()

            da.Fill(dt)

            gvRegistroCompras.DataSource = dt
            gvRegistroCompras.DataBind()

        End Using

    End Sub



    '====================================================
    ' LIMPIAR DETALLE
    '====================================================
    Sub LimpiarDetalle()

        txtCantidadComprada.Text = ""
        txtPrecioUnitarioCompra.Text = ""
        txtSubtotal.Text = ""
        ddlProductos.SelectedIndex = 0


    End Sub

    '====================================================
    ' LIMPIAR TODO
    '====================================================
    Sub LimpiarTodo()

        txtIdNumero.Text = ""
        txtObservacion.Text = ""

        txtCantidadComprada.Text = ""
        txtPrecioUnitarioCompra.Text = ""
        txtSubtotal.Text = ""

        lblTotal.Text = "0.00"
        ddlProveedor.SelectedIndex = 0
        ddlProductos.SelectedIndex = 0
        ddlFacturacion.SelectedIndex = 0
        ddlTipoPago.SelectedIndex = 0
        txtBuscar.Text = ""


        lblMensaje.Text = ""

        lblMensaje.CssClass = "alert d-none"
        txtImpuesto.Text = ""
        lblSubtotalGeneral.Text = "0.00"
        lblTotal.Text = "0.00"

        CrearTablaDetalle()
        MostrarDetalle()

    End Sub

    '====================================================
    ' CERRAR
    '====================================================
    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Response.Redirect("Inicio.aspx")
    End Sub

    '====================================================
    ' ELIMINAR FILA DETALLE -- RowDeleting es el evento que se programa tambien desde el archivo .aspx en el control GridView para eliminar un registro o fila desde la grilla
    '====================================================
    Protected Sub gvDetalleCompra_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvDetalleCompra.RowDeleting


        Dim dt As DataTable =
CType(Session("DetalleCompra"), DataTable)

        '========================================
        ' OBTENER NOMBRE DEL PRODUCTO
        '========================================
        Dim nombreProducto As String =
    gvDetalleCompra.DataKeys(e.RowIndex).Value.ToString()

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

        Session("DetalleCompra") = dt

        MostrarDetalle()

        CalcularSubtotalGeneral()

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

    Protected Sub gvDetalleCompra_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Editar" Then

            Dim index As Integer =
            Convert.ToInt32(e.CommandArgument)

            Dim dt As DataTable =
            Session("DetalleCompra")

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

            txtFechaCompra.Text =
            Convert.ToDateTime(dt.Rows(index)("FechaCompra")).ToString("yyyy-MM-dd")

            ddlTipoPago.Text =
            dt.Rows(index)("TipodePago").ToString()

            ddlProveedor.SelectedValue =
            dt.Rows(index)("IdProveedor").ToString()

            ddlProductos.SelectedValue =
            dt.Rows(index)("IdProducto").ToString()

            txtCantidadComprada.Text =
            dt.Rows(index)("Cantidad").ToString()

            txtPrecioUnitarioCompra.Text =
Convert.ToDecimal(
dt.Rows(index)("PrecioUnitarioCompra")
).ToString(
"0.00",
Globalization.CultureInfo.InvariantCulture)

            txtSubtotal.Text =
Convert.ToDecimal(
dt.Rows(index)("Subtotal")
).ToString(
"0.00",
Globalization.CultureInfo.InvariantCulture)


        End If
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

            Dim cantidadComprada As Integer =
        Convert.ToInt32(txtCantidadComprada.Text)

            Dim ReposicionStock As Integer =
        stockActual + cantidadComprada


            '========================================
            ' STOCK REPUESTO CORRECTAMENTE
            '========================================
            If ReposicionStock > stockActual Then

                lblMensaje.Text =
        "<i class='bi bi-check-circle-fill me-2'></i>" &
        "La compra fue agregada correctamente. " &
        "Se incorporaran <strong>" & cantidadComprada.ToString() &
        "</strong> unidades del producto <strong>" &
        ddlProductos.SelectedItem.Text &
        "</strong> al inventario. " &
        "El stock disponible se actualizará automáticamente de <strong>" &
        stockActual.ToString() &
        "</strong> a <strong>" &
        ReposicionStock.ToString() &
        "</strong> unidades."

                lblMensaje.CssClass =
        "alert alert-success d-block shadow-sm border-start border-5 border-success fw-semibold"

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "stockRepuesto",
        "
        Swal.fire({
            icon: 'success',
            title: 'Reposición de Stock Exitosa',
            html: 'La compra fue registrada correctamente.<br><br>' +
                  'Producto: <b>" & ddlProductos.SelectedItem.Text & "</b><br>' +
                  'Stock anterior: <b>" & stockActual.ToString() & "</b><br>' +
                  'Cantidad incorporada: <b>" & cantidadComprada.ToString() & "</b><br>' +
                  'Stock actual: <b>" & ReposicionStock.ToString() & "</b> unidades.',
            background: '#f8f9fa',
            color: '#333',
            iconColor: '#198754',
            confirmButtonColor: '#198754',
            confirmButtonText: 'Aceptar'
        });
        ", True)

            End If

        End Using

        Dim index As Integer =
        Convert.ToInt32(Session("IndiceEditar"))

        Dim dt As DataTable =
        Session("DetalleCompra")

        '===========================================
        ' ACTUALIZAR FILA
        '===========================================
        dt.Rows(index)("IdNumero") =
        txtIdNumero.Text

        dt.Rows(index)("Facturacion") =
        ddlFacturacion.Text

        dt.Rows(index)("FechaCompra") =
        txtFechaCompra.Text

        dt.Rows(index)("TipodePago") =
        ddlTipoPago.Text

        dt.Rows(index)("IdProveedor") =
        ddlProveedor.SelectedValue

        dt.Rows(index)("RazonSocial") =
        ddlProveedor.SelectedItem.Text

        dt.Rows(index)("IdProducto") =
        ddlProductos.SelectedValue

        dt.Rows(index)("Nombre") =
        ddlProductos.SelectedItem.Text

        dt.Rows(index)("Cantidad") =
        Convert.ToDecimal(txtCantidadComprada.Text)

        dt.Rows(index)("PrecioUnitarioCompra") =
Math.Round(
Decimal.Parse(
txtPrecioUnitarioCompra.Text,
CultureInfo.InvariantCulture), 2)

        dt.Rows(index)("Subtotal") =
Math.Round(
Decimal.Parse(
txtSubtotal.Text,
CultureInfo.InvariantCulture), 2)

        '===========================================
        ' GUARDAR SESSION
        '===========================================
        Session("DetalleCompra") = dt

        '===========================================
        ' RECARGAR GRILLA
        '===========================================
        MostrarDetalle()

        CalcularSubtotalGeneral()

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

    Protected Sub gvRegistroCompras_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvRegistroCompras.RowDeleting

        Dim idNumero As Long =
Convert.ToInt64(
gvRegistroCompras.DataKeys(e.RowIndex).Values("IdNumero"))

        Dim idProducto As Long =
Convert.ToInt64(
gvRegistroCompras.DataKeys(e.RowIndex).Values("IdProducto"))

        Using con As New SqlConnection(conexion)

            con.Open()

            Dim trans As SqlTransaction = con.BeginTransaction()

            Try

                '========================================
                ' ELIMINAR DETALLE
                '========================================
                Dim sqlDetalle As String = "
            DELETE FROM T_DETALLESCOMPRAS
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
            FROM T_DETALLESCOMPRAS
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
                DELETE FROM T_COMPRAS
                WHERE IdNumero=@IdNumero"

                    Dim cmdVenta As New SqlCommand(sqlVenta, con, trans)

                    cmdVenta.Parameters.AddWithValue("@IdNumero", idNumero)

                    cmdVenta.ExecuteNonQuery()

                End If

                trans.Commit()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Compra Eliminada',text: 'El registro de la compra se ha eliminado exitosamente del sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

                CargarCompras("")

            Catch ex As Exception

                trans.Rollback()


                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'error',title: 'Error',text: 'Ocurrió un error al eliminar la venta',background: '#f8f9fa',color: '#333',confirmButtonColor: '#d33'});", True)


            End Try

        End Using

    End Sub

    Private Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizaron correctamente los datos de la compra realizada',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)


        CargarCompras(txtBuscar.Text.Trim())
        LimpiarTodo()
    End Sub

    Protected Sub gvRegistroCompras_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvRegistroCompras.PageIndex = e.NewPageIndex

        CargarCompras("")
    End Sub

    Protected Sub gvDetalleCompra_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        gvDetalleCompra.PageIndex = e.NewPageIndex

        MostrarDetalle()
    End Sub
End Class