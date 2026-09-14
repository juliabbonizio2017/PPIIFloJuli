Imports System.Data
Imports System.Data.SqlClient

Public Class Clientes
    Inherits System.Web.UI.Page

    Dim conexion As String = "Data Source=DESKTOP-9ACFPBO\SQLEXPRESS03;Initial Catalog=BDTIGREINSUMOS;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            CargarClientes("")
            CargarCondIva()
            CargarLocalidades()
            CargarProvincias()


        End If

    End Sub

    '========================
    ' MOSTRAR CLIENTES EN GRILLA, por eso es necesario hacer los inner join con las distintas tablas de la BD para visualizarlas en las columnas de la grilla
    '========================

    Sub CargarClientes(ByVal filtro As String)

        Using con As New SqlConnection(conexion)

            Dim sql As String = "SELECT * FROM T_CLIENTES  a inner join T_PROVINCIAS B ON B.IdProvincia=a.IdProvincia
            inner join T_LOCALIDADES C ON C.IdlOCALIDAD=a.IdLOCALIDAD
            inner join T_CONDIVA d ON d.IdcONiVA=a.IdcONiVA
   WHERE A.Estado = 1
AND A.RazonSocial LIKE @filtro"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            gvClientes.DataSource = dt
            gvClientes.DataBind()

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

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Búsqueda exitosa',text: 'Se localizaron correctamente los datos del cliente solicitado',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
    timerProgressBar: true,
    showClass: {
        popup: 'animate__animated animate__fadeInDown'
    },
    hideClass: {
        popup: 'animate__animated animate__fadeOutUp'
    }
});",
True)

        CargarClientes(txtBuscar.Text)
        LimpiarCampos()


    End Sub

    '========================
    ' AGREGAR CLIENTE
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



            '====================================
            ' 2) BUSCAR CLIENTE ACTIVO
            '====================================

            Dim sqlActivo As String =
    "SELECT IdCliente
     FROM T_CLIENTES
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
            title:'Cliente Existente',
            text:'El cliente ya se encuentra registrado en el sistema',
            background:'#f8f9fa',
            color:'#333',
            iconColor:'#ff4f00',
            confirmButtonColor:'#ffa43b',
            confirmButtonText:'Aceptar',
            timer:3500,
            timerProgressBar:true
        });", True)

                Exit Sub

            End If

        End Using


        Using con As New SqlConnection(conexion)


            Dim sql As String = "INSERT INTO T_CLIENTES
(RazonSocial,
 Domicilio,
 Telefono,
 IdConIva,
 Cuit,
 IdLocalidad,
 IdProvincia,
 Estado)
           VALUES
(@RazonSocial,
 @Domicilio,
 @Telefono,
 @IdConIva,
 @Cuit,
 @IdLocalidad,
 @IdProvincia,
 1)"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@IdConIva", ddlCondIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Cliente Registrado',text: 'El cliente ha sido registrado exitosamente en el sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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

        CargarClientes("")

    End Sub


    '========================
    ' CARGAR DATOS PARA EDITAR
    '========================
    Protected Sub gvClientes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvClientes.SelectedIndexChanged

        txtIdCliente.Text = gvClientes.SelectedRow.Cells(1).Text
        txtRazonSocial.Text = gvClientes.SelectedRow.Cells(2).Text
        txtDomicilio.Text = gvClientes.SelectedRow.Cells(3).Text
        txtTelefono.Text = gvClientes.SelectedRow.Cells(4).Text

    End Sub

    Protected Sub gvClientes_RowEditing(sender As Object, e As GridViewEditEventArgs)

        Dim fila As GridViewRow = gvClientes.Rows(e.NewEditIndex)

        txtIdCliente.Text = gvClientes.DataKeys(e.NewEditIndex).Values("IdCliente").ToString()
        txtRazonSocial.Text = gvClientes.DataKeys(e.NewEditIndex).Values("RazonSocial").ToString()
        txtDomicilio.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Domicilio").ToString()
        txtTelefono.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Telefono").ToString()
        txtCuit.Text = gvClientes.DataKeys(e.NewEditIndex).Values("Cuit").ToString()

        ddlLocalidad.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdLocalidad").ToString()

        ddlProvincia.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdProvincia").ToString()

        ddlCondIva.SelectedValue = gvClientes.DataKeys(e.NewEditIndex).Values("IdConIva").ToString()

        ScriptManager.RegisterStartupScript(Me,
                            Me.GetType(),
                            "msgEditar",
                            "Swal.fire({" &
                            "icon:'info'," &
                            "title:'Modo Edición'," &
                            "text:'Los datos del cliente fueron cargados correctamente.'," &
                            "background:'#f8f9fa'," &
                            "color:'#333'," &
                            "confirmButtonColor:'#ff4f00'," &
                            "confirmButtonText:'Aceptar'," &
                            "timer:3000," &
                            "timerProgressBar:true" &
                            "});",
                            True)

    End Sub

    Protected Sub gvClientes_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvClientes.PageIndexChanging

        gvClientes.PageIndex = e.NewPageIndex
        CargarClientes(txtBuscar.Text)

    End Sub
    Protected Sub gvClientes_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvClientes.RowCommand

        If e.CommandName = "Eliminar" Then

            Dim idCliente As Integer
            idCliente = Convert.ToInt32(e.CommandArgument)

            Using con As New SqlConnection(conexion)

                Dim sql As String = "UPDATE T_CLIENTES
SET Estado = 0
WHERE IdCliente = @IdCliente"
                Dim cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@IdCliente", idCliente)
                con.Open()
                cmd.ExecuteNonQuery()
            End Using

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Cliente Inactivado',text: ' El Cliente ha sido inactivado correctamente del sistema',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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
            CargarClientes(txtBuscar.Text)
        End If

    End Sub

    '========================
    ' MODIFICAR
    '========================

    Protected Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click

        Using conValida As New SqlConnection(conexion)

            Dim sqlValidacion As String =
    "SELECT COUNT(*)
     FROM T_CLIENTES
     WHERE IdCliente = @IdCliente"

            Dim cmdValidacion As New SqlCommand(sqlValidacion, conValida)

            cmdValidacion.Parameters.AddWithValue("@IdCliente",
                                          txtIdCliente.Text)

            conValida.Open()

            Dim existe As Integer =
        Convert.ToInt32(cmdValidacion.ExecuteScalar())

            If existe = 0 Then

                ScriptManager.RegisterStartupScript(Me,
        Me.GetType(),
        "msg",
        "Swal.fire({
            icon:'warning',
            title:'Cliente No Registrado',
            text:'El cliente no posee antecedentes de registro en el sistema. Complete los datos requeridos para efectuar su incorporación.',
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


            Dim sql As String = "UPDATE T_CLIENTES SET
            RazonSocial=@RazonSocial,
            Domicilio=@Domicilio,
            Telefono=@Telefono,
            IdConIva=@IdConIva,
            Cuit=@Cuit,
            IdLocalidad=@IdLocalidad,
            IdProvincia=@IdProvincia
            WHERE IdCliente=@IdCliente"

            Dim cmd As New SqlCommand(sql, con)

            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text)
            cmd.Parameters.AddWithValue("@RazonSocial", txtRazonSocial.Text)
            cmd.Parameters.AddWithValue("@Domicilio", txtDomicilio.Text)
            cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text)
            cmd.Parameters.AddWithValue("@IdConIva", ddlCondIva.Text)
            cmd.Parameters.AddWithValue("@Cuit", txtCuit.Text)
            cmd.Parameters.AddWithValue("@IdLocalidad", ddlLocalidad.SelectedValue)
            cmd.Parameters.AddWithValue("@IdProvincia", ddlProvincia.SelectedValue)

            con.Open()
            cmd.ExecuteNonQuery()

        End Using

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "Swal.fire({icon: 'success',title: 'Cliente Modificado',text: 'El Cliente ha sido modificado correctamente',background: '#f8f9fa',color: '#333',iconColor: '#ff4f00',confirmButtonColor: '#ffa43b',confirmButtonText: 'Aceptar',    timer: 3500,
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

        CargarClientes("")

    End Sub
    Protected Sub btnReactivarClientes_Click(
    sender As Object,
    e As EventArgs) _
    Handles btnReactivarClientes.Click

        Response.Redirect("ClientesInactivos.aspx")

    End Sub


    '========================
    ' LIMPIAR CAMPOS
    '========================

    Sub LimpiarCampos()

        txtIdCliente.Text = ""
        txtRazonSocial.Text = ""
        txtDomicilio.Text = ""
        txtTelefono.Text = ""
        txtCuit.Text = ""
        ddlCondIva.SelectedIndex = 0
        ddlProvincia.SelectedIndex = 0
        ddlLocalidad.SelectedIndex = 0
        txtBuscar.Text = ""



    End Sub

    Protected Sub btnCerrar_Click(sender As Object, e As EventArgs)
        Try
            Response.Redirect("Inicio.aspx")

        Catch ex As Exception

        End Try
    End Sub
End Class