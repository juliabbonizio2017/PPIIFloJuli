<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Clientes.aspx.vb" Inherits="PROYECTOPPII.Clientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pagination {
    display: flex;
    justify-content: center;
    padding: 10px;
}

.pagination a, .pagination span {
    margin: 0 4px;
    padding: 8px 12px;
    border-radius: 8px;
    border: 1px solid #ff4f00;
    text-decoration: none;
    color: #ff4f00;
    font-weight: 500;
}

.pagination a:hover {
    background-color: #ff4f00;
    color: white;
}

.pagination span {
    background-color: #ff4f00;
    color: white;
    font-weight: bold;
}
    .card-custom {
        box-shadow: 0 10px 30px rgba(0,0,0,0.3); /* más intensa */
        border-radius: 15px;
        transition: all 0.3s ease;
    }

    .card-custom:hover {
        box-shadow: 0 15px 40px rgba(0,0,0,0.4); /* efecto hover */
        transform: translateY(-3px);
    }
    </style>


    <div class="container mt-4 px-1">
      <div class="row">
        <div class="col-md-15 mx-auto">
        <div class="card card-custom">
        <div class="card-header text-white d-flex align-items-center justify-content-center gap-2 py-3" style="background: linear-gradient(90deg,#ff4f00,#ffa43b);">

        <h3 class="text-center text-white"><i class="bi bi-people-fill me-2"></i>Gestión de Clientes</h3>
        </div>
        <!-- FORMULARIO -->
       <div Class="card-body">

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label  fw-bold text-muted" style="color:#ffa43b">Razón Social:</label>
                <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="form-control form-control-lg" requiered="true"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Domicilio:</label>
                <asp:TextBox ID="txtDomicilio" runat="server" CssClass="form-control form-control-lg" requiered="true"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3 ">
            <div class="col-md-6 ">
                <label class="form-label fw-bold text-muted " style="color:#ffa43b"  requiered="true">Teléfono:</label>
                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control w-100 form-control-lg"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">DNI:</label>
                <asp:TextBox ID="txtDNI" runat="server" CssClass="form-control form-control-lg" requiered="true"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b"  requiered="true">Localidad:</label>
                <asp:DropDownList ID="ddlLocalidad" runat="server" CssClass="form-control form-control-lg" AutoPostBack="true"><asp:ListItem Value="">Seleccione Localidad</asp:ListItem></asp:DropDownList>            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Provincia:</label>
                <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="form-control form-control-lg" AutoPostBack="true"><asp:ListItem Value="">Seleccione Provincia</asp:ListItem></asp:DropDownList>

            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Condición Iva:</label>
                <asp:DropDownList ID="ddlCondIva" runat="server" CssClass="form-control form-control-lg" AutoPostBack="true"></asp:DropDownList>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Cuit:</label>
                <asp:TextBox ID="txtCuit" runat="server" CssClass="form-control form-control-lg"></asp:TextBox>
            </div>
        </div>

       
      
            <div class="col-md-3">
                <asp:TextBox ID="txtIdCliente" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
            </div>


        <!-- BOTONES -->

            <div class="row mt-5 mb-3">
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;" />
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-secondary m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;" />
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" CssClass="btn btn-secondary m-1 btn-lg w-75 px-4" style="background-color:#6c757d; color:white;" OnClick="btnCerrar_Click" />
            </div>

            </div>

            </div>
           </div>
        </div>
       </div>
    </div>

            <!-- Contenedor o caja de BUSQUEDA -->

        <div class="container mt-5 mb-5 px-1">
            <div class="ROW">
            <div class="col-md-15 mx-auto">
            <div class="card card-custom">
               
       <div Class="card-body">
            <div class="row mb-3 mt-3">
                <div class="col-md-4 mt-1 mb-1">
                    <h6 class="form-label  taxt-secondary  text-center fs-4" placeholder="🔍 Buscar cliente..."> Ingrese Iniciales:</h6>
                </div>
                <div class="col-md-4 ">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control form-control-lg w-10" placeholder="🔍 Buscar cliente..."></asp:TextBox>
                </div>
                <div class="col-md-4 text-center">
                 <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="btn btn-primary btn-lg px-4 " style="background-color:#ff4f00;" />                 
                </div>
            </div>
           </div>
        </div>
        </div>
        </div>
        </div>
        

        <!-- MENSAJE -->
        <div class="alert alert-info text-center mt-3">
            <asp:Label ID="lblMensaje" runat="server"></asp:Label>
        </div>

        <!-- GRIDVIEW -->
       <div class="px-0">

       <div class="row mt-4 mb-5">
          <div class="container-fluid mt-4" >
              <div class="card card-custom">
                  <div class="card-header text-white d-flex align-items-center justify-content-center gap-2 text-center py-4" style="background: linear-gradient(90deg,#ff4f00,#ffa43b);" >
                      <h3 class="mb-o fw-bold" >Listado de Clientes</h3>
                  </div>
                  <div class="card-body">
<div class="table-responsive">
        <asp:GridView ID="gvClientes" 
            runat="server" 
            CssClass="table table-bordered table-striped table-hover text-center"
            AutoGenerateColumns="False" 
            ShowHeaderWhenEmpty="true" 
            EmptyDataText="Sin Registro de clientes" 
            AllowPaging="true" 
            DataKeyNames="IdCliente,RazonSocial,Domicilio,Telefono,DNI,Cuit,IdLocalidad,IdProvincia,IdConIva"
            OnSelectedIndexChanged="gvClientes_SelectedIndexChanged" 
            OnRowEditing="gvClientes_RowEditing" 
            OnPageIndexChanging="gvClientes_PageIndexChanging" 
            PageSize="3" 
            OnRowCommand="gvClientes_RowCommand" 
            
            PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">
            <Columns >
                <asp:BoundField DataField="IdCliente"  HeaderText="Código" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="RazonSocial"  HeaderText="Razón Social" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Domicilio"  HeaderText="Domicilio" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Telefono"  HeaderText="Telefono" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="DNI"  HeaderText="DNI" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >          
                <asp:BoundField DataField="CondicionIva"  HeaderText="Condición Iva" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Cuit"  HeaderText="Cuit" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Localidad"  HeaderText="Localidad" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Provincia"  HeaderText="Provincia" ReadOnly="true" > <HeaderStyle CssClass="text-white text-center" ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
               
                <asp:TemplateField>
                    <ItemTemplate>
                        <div class="d-flex justify-content-center align-items-center gap-2">
                        <asp:Button ID="btnEditar" runat="server" Text="Editar" CssClass="btn btn-primary m-1 " style="background-color:#ff4f00;" CommandName="Edit"/>
                        <asp:Button ID="btnEliminarGrid" runat="server" Text="Eliminar" CssClass="btn btn-primary m-1" style="background-color:#6c757d; color:white;" CommandName="Eliminar"
CommandArgument='<%# Eval("IdCliente") %>'
 />
                            </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
                  </div>
                  </div>
              </div>
       </div>
        </div>   


    
</asp:Content>

