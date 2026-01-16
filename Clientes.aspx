<%@ Page Title="Clientes" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeFile="Clientes.aspx.vb" Inherits="Clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="text-center text-warning">Gestión de Clientes</h3>
        <hr />

        <!-- FORMULARIO -->
        <div class="row mb-3">
            <div class="col-md-6">
                <label>Razón Social</label>
                <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label>Domicilio</label>
                <asp:TextBox ID="txtDomicilio" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-3">
                <label>Teléfono</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label>DNI</label>
                <asp:TextBox ID="txtDNI" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label>CUIT</label>
                <asp:TextBox ID="txtCuit" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label>ID Provincia</label>
                <asp:TextBox ID="txtIdProvincia" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-3">
                <label>ID Localidad</label>
                <asp:TextBox ID="txtIdLocalidad" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label>ID Condición IVA</label>
                <asp:TextBox ID="txtIdConIva" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <label>ID Cliente (para modificar/eliminar)</label>
                <asp:TextBox ID="txtIdCliente" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <!-- BOTONES -->
        <div class="text-center mb-4">
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success m-1" />
            <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-warning m-1" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger m-1" />
            <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="btn btn-primary m-1" />
        </div>

        <!-- MENSAJE -->
        <div class="text-center text-info mb-3">
            <asp:Label ID="lblMensaje" runat="server"></asp:Label>
        </div>

        <!-- GRIDVIEW -->
        <asp:GridView ID="gvClientes" runat="server" CssClass="table table-bordered table-dark table-hover"
            AutoGenerateColumns="True"></asp:GridView>
    </div>
</asp:Content>

