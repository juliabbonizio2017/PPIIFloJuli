<%@ Page Title="Proveedores" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeFile="Proveedores.aspx.vb" Inherits="Proveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">Gestión de Proveedores</h2>

    <div class="row mb-3">
        <div class="col-md-6">

            <asp:Label ID="lblRazon" runat="server" Text="Razón Social:"></asp:Label>
            <asp:TextBox ID="txtRazon" runat="server" CssClass="form-control"></asp:TextBox>

            <asp:Label ID="lblCuit" runat="server" Text="CUIT:" CssClass="mt-2"></asp:Label>
            <asp:TextBox ID="txtCuit" runat="server" CssClass="form-control"></asp:TextBox>

            <asp:Label ID="lblDomicilio" runat="server" Text="Domicilio:" CssClass="mt-2"></asp:Label>
            <asp:TextBox ID="txtDomicilio" runat="server" CssClass="form-control"></asp:TextBox>

            <asp:Label ID="lblProvincia" runat="server" Text="Provincia:" CssClass="mt-2"></asp:Label>
            <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="form-select"></asp:DropDownList>

            <asp:Label ID="lblLocalidad" runat="server" Text="Localidad:" CssClass="mt-2"></asp:Label>
            <asp:DropDownList ID="ddlLocalidad" runat="server" CssClass="form-select"></asp:DropDownList>

            <asp:Label ID="lblCodIva" runat="server" Text="Condición IVA:" CssClass="mt-2"></asp:Label>
            <asp:DropDownList ID="ddlCodIva" runat="server" CssClass="form-select"></asp:DropDownList>

            <div class="mt-3">
                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success" />
                <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-warning" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" />
            </div>

        </div>
    </div>

    <asp:GridView ID="gvProveedores" runat="server" CssClass="table table-striped table-bordered"
        AutoGenerateColumns="False" DataKeyNames="IdProveedor" AllowPaging="True" PageSize="5">
        <Columns>
            <asp:BoundField DataField="IdProveedor" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="RazonSocial" HeaderText="Razón Social" />
            <asp:BoundField DataField="Cuit" HeaderText="CUIT" />
            <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" />
            <asp:BoundField DataField="IdProvincia" HeaderText="Provincia" />
            <asp:BoundField DataField="IdLocalidad" HeaderText="Localidad" />
            <asp:BoundField DataField="IdCodIva" HeaderText="Cond. IVA" />
            <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
        </Columns>
    </asp:GridView>

    <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger"></asp:Label>

</asp:Content>
