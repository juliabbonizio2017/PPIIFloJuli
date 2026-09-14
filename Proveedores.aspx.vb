Imports System.Data
Imports System.Data.SqlClient

Public Class Proveedores
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then

            CargarProveedores("")
            CargarProvincias()
            CargarLocalidades()
            CargarCondIva()

        End If

    End Sub

    '========================
    ' MOSTRAR PROVEEDORES
    '========================

    Sub CargarProveedores(filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT * FROM T_PROVEEDORES a
            INNER JOIN T_PROVINCIAS b ON b.IdProvincia=a.IdProvincia
            INNER JOIN T_LOCALIDADES c ON c.IdLocalidad=a.IdLocalidad
            INNER JOIN T_CONDIVA d ON d.IdConIva=a.IdCodIva
           WHERE a.Estado = 1
AND a.RazonSocial LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)

            Dim dt As New DataTable

            da.Fill(dt)

            gvProveedores.DataSource = dt
            gvProveedores.DataBind()

        End Using

    End Sub

    Sub CargarCondIva()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdConIva, CondicionIva FROM T_CONDIVA"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable()

            da.Fill(dt)

            ddlCondIva.DataSource = dt
            ddlCondIva.DataTextField = "CondicionIva"
            ddlCondIva.DataValueField = "IdConIva"
            ddlCondIva.DataBind()
            ddlCondIva.Items.Insert(0, New ListItem("Seleccione Condición de IVA", "0"))

        End Using

    End Sub
    '========================
    ' CARGAR PROVINCIAS
    '========================

    Sub CargarProvincias()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdProvincia, Provincia FROM T_PROVINCIAS"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable

            da.Fill(dt)

            ddlProvincia.DataSource = dt
            ddlProvincia.DataTextField = "Provincia"
            ddlProvincia.DataValueField = "IdProvincia"
            ddlProvincia.DataBind()

            ddlProvincia.Items.Insert(0, New ListItem("Seleccione Provincia", "0"))

        End Using

    End Sub

    '========================
    ' CARGAR LOCALIDADES
    '========================

    Sub CargarLocalidades()

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT IdLocalidad, Localidad FROM T_LOCALIDADES"

            Dim da As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable

            da.Fill(dt)

            ddlLocalidad.DataSource = dt
            ddlLocalidad.DataTextField = "Localidad"
            ddlLocalidad.DataValueField = "IdLocalidad"
            ddlLocalidad.DataBind()

            ddlLocalidad.Items.Insert(0, New ListItem("Seleccione Localidad", "0"))

        End Using

    End Sub


    '========================
    ' BUSCAR
    '========================

    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizaron correctamente los datos del proveedor solicitado',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

        CargarProveedores(txtBuscar.Text)
        LimpiarCampos()

    End Sub



    '========================
    ' AGREGAR PROVEEDORES
    '========================

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click


        If txtRazonSocial.Text = "" Or txtCuit.Text = "" Or ddlCondIva.SelectedValue = "0" Or ddlLocalidad.SelectedValue = "0" Or ddlProvincia.SelectedValue = "" Or txtDomicilio.Text = "" Or txtTelefono.Text = "" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(),
"msg",
"Swal.fire({
    icon: 'warning',
    title: 'Datos Incompletos',
    text: 'Se detectaron campos obligatorios sin completar. Revise la información ingresada e intente nuevamente',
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



        Using con As New SqlConnection(conexion)

            con.Open()

            '=========================================
            ' VALIDAR PROVEEDOR EXISTENTE ACTIVO
            '=========================================

            Dim sqlActivo As String =
        "SELECT IdProveedor
FROM T_PROVEEDORES
WHERE Estado = 1
AND Cuit = @Cuit"

            Dim cmdActivo As New SqlCommand(sqlActivo, con)

            cmdActivo.Parameters.AddWithValue("@Cuit", txtCuit.Text.Trim())

            Dim resultadoActivo = cmdActivo.ExecuteScalar()

            If resultadoActivo IsNot Nothing Then

                ScriptManager.RegisterStartupScript(Me, Me.GetType(),
            "msg",
            "Swal.fire({
                icon:'warning',
                title:'Proveedor Existente',
                text:'El proveedor ya se encuentra registrado en el sistema ',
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
            });", True)

                Exit Sub

            End If



        End Using

        '=========================================
        ' INSERTAR NUEVO PROVEEDOR
        '=========================================

        Using con As New SqlConnection(conexion)

            Dim sql As String =
        "INSERT INTO T_PROVEEDORES
        (
        RazonSocial,
        Cuit,
        Domicilio,
        IdLocalidad,
        IdProvincia,
        IdCodIva,
        Telefono,
        Estado
        )
        VALUES
        (
        @RazonSocial,
        @Cuit,
        @Domicilio,
        @IdLocalidad,
        @IdProvincia,
        @IdCodIva,
        @Telefono,
        @Estado
        )"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@IdCodIva", ddlCondIva.SelectedValue)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@Estado", 1)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg",
    "Swal.fire({
        icon:'success',
        title:'Proveedor Registrado',
        text:'El proveedor ha sido registrado exitosamente en el sistema',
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
    });", True)

        LimpiarCampos()

        CargarProveedores("")

    End Sub


    '========================
    ' PAGINACION
    '========================

    Protected Sub gvProveedores_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        gvProveedores.PageIndex = e.NewPageIndex

        CargarProveedores(txtBuscar.Text)

    End Sub



    '========================
    ' MODIFICAR
    '========================

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using conValida As New SqlConnection(conexion)

            Dim sqlValidacion As String =
    "SELECT COUNT(*)
     FROM T_PROVEEDORES
     WHERE IdProveedor = @IdProveedor"

            Dim cmdValidacion As New SqlCommand(sqlValidacion, conValida)

            cmdValidacion.Parameters.AddWithValue("@IdProveedor",
                                          txtIdProveedor.Text)

            conValida.Open()

            Dim existe As Integer =
        Convert.ToInt32(cmdValidacion.ExecuteScalar())

            If existe = 0 Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "msg",
        "Swal.fire({
            icon:'warning',
            title:'Proveedor No Registrado',
            text:'El proveedor no posee antecedentes de registro en el sistema. Complete los datos requeridos para efectuar su incorporación.',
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

            Dim sql As String = "UPDATE T_PROVEEDORES SET
            RazonSocial=@RazonSocial,
            Cuit=@Cuit,
            Domicilio=@Domicilio,
            IdLocalidad=@IdLocalidad,
            IdProvincia=@IdProvincia,
            IdCodIva=@IdCodIva,
            Telefono=@Telefono
            WHERE IdProveedor=@IdProveedor"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdProveedor", txtIdProveedor.Text)
            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)
            cmd.Parameters.AddWithValue("@IdCodIva", ddlCondIva.SelectedValue)


            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Proveedor Modificado',text: 'El proveedor ha sido modificado correctamente',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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

        CargarProveedores("")

    End Sub

    '========================
    ' ELIMINAR
    '========================

    Protected Sub gvProveedores_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvProveedores.RowCommand

        If e.CommandName = "Eliminar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "
        UPDATE T_PROVEEDORES
        SET Estado = 0
        WHERE IdProveedor = @Id"

                Dim cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()
                cmd.ExecuteNonQuery()

            End Using

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Proveedor Inactivado',text: ' El Proveedor ha sido inactivado correctamente del sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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

            CargarProveedores("")

        End If

        '========================
        ' EDITAR (CARGAR FORMULARIO)
        '========================
        If e.CommandName = "Editar" Then

            Dim id As Integer = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "SELECT *
FROM T_PROVEEDORES
WHERE IdProveedor=@Id
AND Estado=1"

                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@Id", id)

                con.Open()

                Dim dr As SqlDataReader = cmd.ExecuteReader()

                If dr.Read() Then

                    txtIdProveedor.Text = dr("IdProveedor").ToString()
                    txtRazonSocial.Text = dr("RazonSocial").ToString()
                    txtCuit.Text = dr("Cuit").ToString()
                    txtDomicilio.Text = dr("Domicilio").ToString()

                    ddlLocalidad.SelectedValue = dr("IdLocalidad").ToString()
                    ddlProvincia.SelectedValue = dr("IdProvincia").ToString()
                    ddlCondIva.SelectedValue = dr("IdCodIva").ToString()
                    txtTelefono.Text = dr("Telefono").ToString()


                End If

            End Using

            ScriptManager.RegisterStartupScript(Me,
                                    Me.GetType(),
                                    "msgEditar",
                                    "Swal.fire({" &
                                    "icon:'info'," &
                                    "title:'Modo Edición'," &
                                    "text:'Los datos del proveedor fueron cargados correctamente.'," &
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
    ' LIMPIAR CAMPOS
    '========================

    Sub LimpiarCampos()

        txtIdProveedor.Text = ""
        txtRazonSocial.Text = ""
        txtCuit.Text = ""
        txtDomicilio.Text = ""
        txtTelefono.Text = ""



        txtBuscar.Text = ""
        ddlCondIva.SelectedIndex = 0
        ddlLocalidad.SelectedIndex = 0
        ddlProvincia.SelectedIndex = 0


    End Sub


    Protected Sub btnReactivarProveedor_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnReactivarProveedor.Click

        Response.Redirect("ProveedoresInactivos.aspx")

    End Sub

    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class