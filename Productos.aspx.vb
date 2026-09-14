Imports System.ComponentModel
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Public Class Productos
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then
            CargarProductos("")
            CargarRubros()
            CargarLotes()
        End If

    End Sub

    '========================
    ' MOSTRAR PRODUCTOS
    '========================
    Sub CargarProductos(filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT p.IdProducto, p.Nombre, p.Descripcion,
                                l.Numero, r.Rubro,
                                p.Stock, p.PrecioUnitarioCompra, p.PrecioUnitarioVenta
                                FROM T_PRODUCTOS p
                                INNER JOIN T_LOTES l ON l.IdNroLote = p.IdNroLote
                                INNER JOIN T_RUBROS r ON r.IdRubro = p.IdRubro
                               WHERE p.Estado = 1
AND p.Nombre LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            gvProductos.DataSource = dt
            gvProductos.DataBind()

        End Using

    End Sub

    '========================
    ' CARGAR RUBROS
    '========================
    Sub CargarRubros()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdRubro, Rubro FROM T_RUBROS"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlRubro.DataSource = dt
            ddlRubro.DataTextField = "Rubro"
            ddlRubro.DataValueField = "IdRubro"
            ddlRubro.DataBind()

            ddlRubro.Items.Insert(0, New ListItem("Seleccione Rubro", "0"))

        End Using

    End Sub

    '========================
    ' CARGAR LOTES
    '========================
    Sub CargarLotes()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdNroLote, Numero FROM T_LOTES"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlLote.DataSource = dt
            ddlLote.DataTextField = "Numero"
            ddlLote.DataValueField = "IdNroLote"
            ddlLote.DataBind()

            ddlLote.Items.Insert(0, New ListItem("Seleccione Lote", "0"))

        End Using

    End Sub

    '========================
    ' BUSCAR
    '========================
    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click


        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizaron correctamente los datos del producto solicitado',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

        CargarProductos(txtBuscar.Text)
        LimpiarCampos()
    End Sub

    '========================
    ' AGREGAR
    '========================
    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click


        '========================
        ' VALIDAR DATOS OBLIGATORIOS
        '========================

        If txtNombre.Text.Trim = "" _
Or txtDescripcion.Text.Trim = "" _
Or ddlRubro.SelectedValue = "0" _
Or txtStock.Text.Trim = "" _
Or txtUnidadMedida.Text.Trim = "" Then

            ScriptManager.RegisterStartupScript(Me,
                                        Me.GetType(),
                                        "msg",
"Swal.fire({
    icon:'warning',
    title:'Datos Incompletos',
    text:'Se detectaron campos obligatorios sin completar. Revise la información ingresada e intente nuevamente.',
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

            Exit Sub

        End If

        '===================================
        ' VALIDAR PRODUCTO DUPLICADO
        '===================================









        '========================
        ' VALIDAR PRODUCTO ACTIVO / INACTIVO
        '========================

        Using conValidar As New SqlConnection(conexion)

            conValidar.Open()

            '-----------------------------------------
            ' 1) VALIDAR PRODUCTO ACTIVO
            '-----------------------------------------
            Dim sqlActivo As String =
"SELECT IdProducto
 FROM T_PRODUCTOS
 WHERE UPPER(Nombre)=UPPER(@Nombre)
 AND Estado = 1"

            Dim cmdActivo As New SqlCommand(sqlActivo, conValidar)

            cmdActivo.Parameters.AddWithValue(
        "@Nombre",
        txtNombre.Text.Trim())

            Dim resultadoActivo =
        cmdActivo.ExecuteScalar()

            If resultadoActivo IsNot Nothing Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "msgProductoExiste",
        "Swal.fire({
            icon:'warning',
            title:'Producto Existente',
            text:'El producto ya se encuentra registrado en el sistema.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff4f00',
            confirmButtonColor:'#ffa43b'
        });",
        True)

                Exit Sub

            End If

            '-----------------------------------------
            ' 2) VALIDAR PRODUCTO INACTIVO
            '-----------------------------------------
            Dim sqlInactivo As String =
"SELECT IdProducto
 FROM T_PRODUCTOS
 WHERE UPPER(Nombre)=UPPER(@Nombre)
 AND Estado = 0"

            Dim cmdInactivo As New SqlCommand(
        sqlInactivo,
        conValidar)

            cmdInactivo.Parameters.AddWithValue(
        "@Nombre",
        txtNombre.Text.Trim())

            Dim resultadoInactivo =
        cmdInactivo.ExecuteScalar()

            If resultadoInactivo IsNot Nothing Then

                '========================
                ' VALIDAR PRECIOS
                '========================

                Dim precioCompra As Decimal
                Dim precioVenta As Decimal

                Dim textoCompra As String =
            txtPrecioUnitCompra.Text.Trim().Replace(",", ".")

                Dim textoVenta As String =
            txtPrecioUnitVenta.Text.Trim().Replace(",", ".")

                If Not Decimal.TryParse(
            textoCompra,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            precioCompra) Then

                    ScriptManager.RegisterStartupScript(Me,
                Me.GetType(),
                "msgErrorCompra",
                "Swal.fire({
                    icon:'error',
                    title:'Dato Incorrecto',
                    text:'El precio de compra ingresado no es válido',
                    confirmButtonColor:'#ff4f00'
                });",
                True)

                    Exit Sub

                End If

                If Not Decimal.TryParse(
            textoVenta,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            precioVenta) Then

                    ScriptManager.RegisterStartupScript(Me,
                Me.GetType(),
                "msgErrorVenta",
                "Swal.fire({
                    icon:'error',
                    title:'Dato Incorrecto',
                    text:'El precio de venta ingresado no es válido',
                    confirmButtonColor:'#ff4f00'
                });",
                True)

                    Exit Sub

                End If

                '========================
                ' REACTIVAR PRODUCTO
                '========================

                Dim sqlReactivar As String =
"UPDATE T_PRODUCTOS
 SET Descripcion=@Descripcion,
     IdNroLote=@IdNroLote,
     IdRubro=@IdRubro,
     Stock=@Stock,
     UnidadMedida=@UnidadMedida,
     PrecioUnitarioCompra=@PrecioCompra,
     PrecioUnitarioVenta=@PrecioVenta,
     Estado=1
 WHERE IdProducto=@IdProducto"

                Dim cmdReactivar As New SqlCommand(
            sqlReactivar,
            conValidar)

                cmdReactivar.Parameters.AddWithValue(
            "@Descripcion",
            txtDescripcion.Text)

                cmdReactivar.Parameters.AddWithValue(
            "@IdNroLote",
            ddlLote.SelectedValue)

                cmdReactivar.Parameters.AddWithValue(
            "@IdRubro",
            ddlRubro.SelectedValue)

                cmdReactivar.Parameters.AddWithValue(
            "@Stock",
            txtStock.Text)

                cmdReactivar.Parameters.AddWithValue(
            "@UnidadMedida",
            txtUnidadMedida.Text)

                Dim pCompra As SqlParameter =
            cmdReactivar.Parameters.Add(
                "@PrecioCompra",
                SqlDbType.Decimal)

                pCompra.Precision = 18
                pCompra.Scale = 2
                pCompra.Value = precioCompra

                Dim pVenta As SqlParameter =
            cmdReactivar.Parameters.Add(
                "@PrecioVenta",
                SqlDbType.Decimal)

                pVenta.Precision = 18
                pVenta.Scale = 2
                pVenta.Value = precioVenta

                cmdReactivar.Parameters.AddWithValue(
            "@IdProducto",
            Convert.ToInt32(resultadoInactivo))

                cmdReactivar.ExecuteNonQuery()

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "msgProductoReactivado",
        "Swal.fire({
            icon:'success',
            title:'Producto Reactivado',
            text:'El producto fue reactivado exitosamente.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff4f00',
            confirmButtonColor:'#ffa43b'
        });",
        True)

                LimpiarCampos()

                CargarProductos("")

                Exit Sub

            End If

        End Using



        Using con As New SqlConnection(conexion)

            Dim sql As String = "INSERT INTO T_PRODUCTOS
(
Nombre,
Descripcion,
IdNroLote,
IdRubro,
Stock,
UnidadMedida,
PrecioUnitarioCompra,
PrecioUnitarioVenta,
Estado
)
            VALUES
(
@Nombre,
@Descripcion,
@IdNroLote,
@IdRubro,
@Stock,
@UnidadMedida,
@PrecioCompra,
@PrecioVenta,
1
)"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text)
            cmd.Parameters.AddWithValue("@IdNroLote", ddlLote.SelectedValue)
            cmd.Parameters.AddWithValue("@IdRubro", ddlRubro.SelectedValue)
            cmd.Parameters.AddWithValue("@Stock", txtStock.Text)
            cmd.Parameters.AddWithValue("@UnidadMedida", txtUnidadMedida.Text)
            Dim precioCompra As Decimal
            Dim precioVenta As Decimal

            Dim textoCompra As String =
txtPrecioUnitCompra.Text.Trim().Replace(",", ".")

            Dim textoVenta As String =
txtPrecioUnitVenta.Text.Trim().Replace(",", ".")

            If Not Decimal.TryParse(
textoCompra,
NumberStyles.Any,
CultureInfo.InvariantCulture,
precioCompra) Then

                ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgErrorCompra",
                                    "Swal.fire({icon:'error',title:'Dato Incorrecto',text:'El precio de compra ingresado no es válido',confirmButtonColor:'#ff4f00'});",
                                    True)

                Exit Sub

            End If

            If Not Decimal.TryParse(
textoVenta,
NumberStyles.Any,
CultureInfo.InvariantCulture,
precioVenta) Then

                ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgErrorVenta",
                                    "Swal.fire({icon:'error',title:'Dato Incorrecto',text:'El precio de venta ingresado no es válido',confirmButtonColor:'#ff4f00'});",
                                    True)

                Exit Sub


            End If

            Dim pCompra As SqlParameter =
cmd.Parameters.Add("@PrecioCompra", SqlDbType.Decimal)

            pCompra.Precision = 18
            pCompra.Scale = 2
            pCompra.Value = precioCompra

            Dim pVenta As SqlParameter =
cmd.Parameters.Add("@PrecioVenta", SqlDbType.Decimal)

            pVenta.Precision = 18
            pVenta.Scale = 2
            pVenta.Value = precioVenta
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Producto Registrado',text: 'Producto agregado exitosamente en el sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)
        LimpiarCampos()
        CargarProductos("")

    End Sub

    '========================
    ' PAGINACION
    '========================
    Protected Sub gvProductos_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvProductos.PageIndexChanging

        gvProductos.PageIndex = e.NewPageIndex
        CargarProductos(txtBuscar.Text)

    End Sub

    Protected Sub btnReactivarProducto_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnReactivarProducto.Click

        Response.Redirect("ProductosInactivos.aspx")

    End Sub




    '========================
    ' ELIMINAR Y EDITAR (GRILLA)
    '========================
    Protected Sub gvProductos_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvProductos.RowCommand

        ' ELIMINAR


        If e.CommandName = "Eliminar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "
        UPDATE T_PRODUCTOS
        SET Estado = 0
        WHERE IdProducto = @Id"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()
                cmd.ExecuteNonQuery()

            End Using

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Producto Inactivado',text: ' El Producto ha sido inactivado correctamente del sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

            LimpiarCampos()

            CargarProductos("")

        End If




        ' EDITAR
        If e.CommandName = "Editar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "SELECT *
FROM T_PRODUCTOS
WHERE IdProducto=@Id
AND Estado = 1"

                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()

                Dim dr As SqlDataReader = cmd.ExecuteReader()

                If dr.Read() Then

                    txtIdProducto.Text = dr("IdProducto").ToString()
                    txtNombre.Text = dr("Nombre").ToString()
                    txtDescripcion.Text = dr("Descripcion").ToString()
                    txtStock.Text = dr("Stock").ToString()
                    txtUnidadMedida.Text = dr("UnidadMedida").ToString()
                    ddlLote.SelectedValue = dr("IdNroLote").ToString()
                    ddlRubro.SelectedValue = dr("IdRubro").ToString()
                    txtPrecioUnitCompra.Text =
    Convert.ToDecimal(dr("PrecioUnitarioCompra")) _
    .ToString("0.00", Globalization.CultureInfo.InvariantCulture)

                    txtPrecioUnitVenta.Text =
    Convert.ToDecimal(dr("PrecioUnitarioVenta")) _
    .ToString("0.00", Globalization.CultureInfo.InvariantCulture)
                End If

            End Using

            ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgEditar",
                                    "Swal.fire({" &
                                    "icon:'info'," &
                                    "title:'Modo Edición'," &
                                    "text:'Los datos del producto fueron cargados correctamente.'," &
                                    "background:'#f8f9fa'," &
                                    "color:'#333'," &
                                    "confirmButtonColor:'#ff4f00'," &
                                    "confirmButtonText:'Aceptar'," &
                                    "timer:3000," &
                                    "timerProgressBar:true" &
                                    "});",
                                    True)

        End If

    End Sub

    '========================
    ' MODIFICAR
    '========================
    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using conValida As New SqlConnection(conexion)

            Dim sqlValidacion As String =
    "SELECT COUNT(*)
     FROM T_PRODUCTOS
     WHERE IdProducto = @IdProducto"

            Dim cmdValidacion As New SqlCommand(sqlValidacion, conValida)

            cmdValidacion.Parameters.AddWithValue("@IdProducto",
                                          txtIdProducto.Text)

            conValida.Open()

            Dim existe As Integer =
        Convert.ToInt32(cmdValidacion.ExecuteScalar())

            If existe = 0 Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "msg",
        "Swal.fire({
            icon:'warning',
            title:'Producto No Registrado',
            text:'El producto no posee antecedentes de registro en el sistema. Complete los datos requeridos para efectuar su incorporación.',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff4f00',
            confirmButtonColor:'#ffa43b',
            confirmButtonText:'Aceptar'
        });", True)

                Exit Sub

            End If

        End Using





        Using con As New SqlConnection(conexion)

            Dim sql As String = "UPDATE T_PRODUCTOS SET
            Nombre=@Nombre,
            Descripcion=@Descripcion,
            IdNroLote=@IdNroLote,
            IdRubro=@IdRubro,
            Stock=@Stock,
            UnidadMedida=@UnidadMedida,
            PrecioUnitarioCompra=@PrecioCompra,
            PrecioUnitarioVenta=@PrecioVenta
            WHERE IdProducto=@IdProducto"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdProducto", txtIdProducto.Text)
            cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text)
            cmd.Parameters.AddWithValue("@Descripcion", txtDescripcion.Text)
            cmd.Parameters.AddWithValue("@IdNroLote", ddlLote.SelectedValue)
            cmd.Parameters.AddWithValue("@IdRubro", ddlRubro.SelectedValue)
            cmd.Parameters.AddWithValue("@Stock", txtStock.Text)
            cmd.Parameters.AddWithValue("@UnidadMedida", txtUnidadMedida.Text)
            Dim precioCompra As Decimal
            Dim precioVenta As Decimal

            Dim textoCompra As String =
    txtPrecioUnitCompra.Text.Trim().Replace(",", ".")

            Dim textoVenta As String =
    txtPrecioUnitVenta.Text.Trim().Replace(",", ".")

            If Not Decimal.TryParse(
        textoCompra,
        NumberStyles.Any,
        CultureInfo.InvariantCulture,
        precioCompra) Then

                ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgErrorCompra",
                                    "Swal.fire({icon:'error',title:'Dato Incorrecto',text:'El precio de compra ingresado no es válido',confirmButtonColor:'#ff4f00'});",
                                    True)

                Exit Sub


            End If

            If Not Decimal.TryParse(
        textoVenta,
        NumberStyles.Any,
        CultureInfo.InvariantCulture,
        precioVenta) Then

                ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgErrorVenta",
                                    "Swal.fire({icon:'error',title:'Dato Incorrecto',text:'El precio de venta ingresado no es válido',confirmButtonColor:'#ff4f00'});",
                                    True)

                Exit Sub


            End If

            Dim pCompra As SqlParameter =
    cmd.Parameters.Add("@PrecioCompra", SqlDbType.Decimal)

            pCompra.Precision = 18
            pCompra.Scale = 2
            pCompra.Value = precioCompra

            Dim pVenta As SqlParameter =
    cmd.Parameters.Add("@PrecioVenta", SqlDbType.Decimal)

            pVenta.Precision = 18
            pVenta.Scale = 2
            pVenta.Value = precioVenta
            con.Open()
            cmd.ExecuteNonQuery()

        End Using
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Producto Modificado',text: 'Producto modificado exitosamente',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)



        LimpiarCampos()
        CargarProductos("")

    End Sub

    '========================
    ' LIMPIAR
    '========================
    Sub LimpiarCampos()

        txtIdProducto.Text = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        txtStock.Text = ""
        txtUnidadMedida.Text = ""
        txtPrecioUnitCompra.Text = ""
        txtPrecioUnitVenta.Text = ""
        ddlLote.SelectedIndex = 0
        ddlRubro.SelectedIndex = 0
        txtBuscar.Text = ""

    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class