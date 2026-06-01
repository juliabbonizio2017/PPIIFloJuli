<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Productos.aspx.vb" Inherits="PROYECTOPPII.Productos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- COBTENEDOR DEL FORMULARIO COMO CAJA -->
    <style>
        .pagination {
    display: flex;
    justify-content: center;
    padding: 10px;
}

.pagination a, .pagination span {
    margin: 0 5px;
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

        <h3 class="text-center text-white"><i class="bi bi-box-seam me-2"></i>Gestión de Inventario</h3>
        </div>
        <!-- FORMULARIO -->
       <div Class="card-body">

        <div class="row mb-3">
            <div class="col-md-12">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Nombre Del Producto:</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control form-control-lg" requiered="true"></asp:TextBox>
            </div>
       </div>

        <div class="row mb-3">
            <div class="col-md-12">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Descripción:</label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control form-control-lg" requiered="true" TextMode="MultiLine" Rows="8" MaxLength="500"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b"  requiered="true">Rubro:</label>
                <asp:DropDownList ID="ddlRubro" runat="server" CssClass="form-control form-control-lg" AutoPostBack="true"><asp:ListItem Value="">Seleccione Rubro</asp:ListItem></asp:DropDownList>            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">N° de Lote:</label>
                <asp:DropDownList ID="ddlLote" runat="server" CssClass="form-control form-control-lg" AutoPostBack="true"><asp:ListItem Value="">Seleccione Lote</asp:ListItem></asp:DropDownList>

            </div>
        </div>

        <div class="row mb-3 ">
            <div class="col-md-6 ">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b"  requiered="true">Cantidad en Stock:</label>
                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control w-100 form-control-lg" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Unidad de Medida:</label>
                <asp:TextBox ID="txtUnidadMedida" runat="server" CssClass="form-control form-control-lg" requiered="true"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-12 text-center">
                <label class="form-label fw-bold fs-4" style="color:#ffa43b">Precios Unitarios</label>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
              <label class="form-label fw-bold text-muted" style="color:#ffa43b">Precio de Compra (u$d):</label>
              <asp:TextBox ID="txtPrecioUnitCompra" runat="server" CssClass="form-control form-control-lg" TextMode="Number"     step="0.01">></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Precio de Venta (u$d):</label>
                <asp:TextBox ID="txtPrecioUnitVenta" runat="server" CssClass="form-control form-control-lg" TextMode="Number"    step="0.01">></asp:TextBox>
            </div>
        </div>

<!-- bOX PARA GUARDAR EL CODIGO DE PRODUCTO, NECESARIO PARA LA CARGA EN LA GRILLA Y TAMBIEN´PARA PROGRAMAR BOTON EDITAR Y MODIFICAR -->
      
            <div class="col-md-3">
                <asp:TextBox ID="txtIdProducto" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
            </div>


        <!-- BOTONES -->
            <div class="row mt-5 mb-3">
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;" />
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-secondary m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;"/>
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnEliminar" runat="server" Text="Cerrar" CssClass="btn btn-secondary m-1 btn-lg w-75 px-4" style="background-color:#6c757d; color:white;" />
            </div>

            </div>

            </div>
           </div>
        </div>
       </div>
    </div>

            <!-- Contenedor o caja de BUSQUEDA -->

        <div class="container mt-5 mb-5  px-1">
            <div class="row">
                <div class="col-md-15 mx-auto">
                    <div class="card card-custom">
                        <div Class="card-body">
                            <div class="row mb-3 mt-3">
                                <div class="col-md-4 mt-1 mb-1">
                                    <h6 class="form-label taxt-secondary  text-center fs-4" placeholder="🔍 Buscar cliente..."> Ingrese Iniciales:</h6>
                                </div>
                                <div class="col-md-4">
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
       <div class="px-1">

       <div class="row mt-4 mb-5">
          <div class="col-md-12 mx-auto" >
              <div class="card card-custom">
                  <div class="card-header text-white d-flex align-items-center justify-content-center gap-2 py-3" style="background: linear-gradient(90deg,#ff4f00,#ffa43b);">
                      <h4 class="mb-o fw-bold" >Listado de Productos</h4>
                  </div>
                  <div class="card-body">
<asp:GridView ID="gvProductos" 
    runat="server" 
    CssClass="table table-bordered table-striped table-hover text-center"
    AutoGenerateColumns="False" 
    ShowHeaderWhenEmpty="true" 
    EmptyDataText="Sin Registro de Productos" 
    AllowPaging="true" 
    DataKeyNames="IdProducto" 
    PageSize="3"
    OnPageIndexChanging="gvProductos_PageIndexChanging"
    OnRowCommand="gvProductos_RowCommand"
    PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">
    
            <Columns>
                <asp:BoundField DataField="IdProducto"  HeaderText="Código" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Nombre Producto" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Descripcion"  HeaderText="Presentación" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Numero"  HeaderText="N° Lote" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Rubro"  HeaderText="Rubro" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Stock"  HeaderText="Cantidad en Stock" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioCompra"  HeaderText="Precio Unit. Compra" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
 <asp:TemplateField>
    <ItemStyle CssClass="text-center" />
    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">

            <asp:Button ID="btnEditar" runat="server"
                Text="Editar"
                CssClass="btn btn-primary m-1 " style="background-color:#ff4f00;"
                CommandName="Editar"
                CommandArgument='<%# Eval("IdProducto") %>' />

            <asp:Button ID="btnEliminarGrid" runat="server"
                Text="Eliminar"
                CssClass="btn btn-primary m-1" style="background-color:#6c757d; color:white;"
                CommandName="Eliminar"
                CommandArgument='<%# Eval("IdProducto") %>' />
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





</asp:Content>
