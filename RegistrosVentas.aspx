<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="RegistrosVentas.aspx.vb" Inherits="PROYECTOPPII.RegistrosVentas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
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

    <div class="container mt-5 px-1">
        <div class="row">
             <div class="col-md-15 mx-auto">
                <div class="card card-custom">
        <div class="card-header text-white d-flex align-items-center justify-content-center gap-2 py-3" style="background: linear-gradient(90deg,#ff4f00,#ffa43b);">

        <h2><i class="bi bi-cart-plus me-3"></i>Registro de Ventas</h2>
        </div>

                   <div class="card-body">
                <!-- CLIENTE -->
                   <div class="card-tittle text-white d-flex align-items-center justify-content-center gap-2 py-1 mb-3" style="background:#000000;">
                        <h3>Detalles de Venta</h3>
                   </div>
                        <div class="row mb-3">
                            <div class="col-md-4"> <!-- Autocompletar -->
                                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Razón Social:</label>
                                <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-control form-control-lg"></asp:DropDownList>
                            </div>
                          <div class="col-md-4">
                              <label class="form-label fw-bold text-muted" style="color:#ffa43b">N° de Comprobante:</label>
                              <asp:textBox ID="txtIdNumero" runat="server" CssClass="form-control form-control-lg" TextMode="Number"></asp:textBox>
                          </div>
                          <div class="col-md-4">
                               <label class="form-label fw-bold text-muted" style="color:#ffa43b">Tipo de Comprobante:</label>
                               <asp:DropDownList ID="ddlFacturacion" runat="server" CssClass="form-control form-control-lg">
                                    <asp:ListItem>Factura Tipo A</asp:ListItem>
                                    <asp:ListItem>Factura Tipo B</asp:ListItem>
                                    <asp:ListItem> Factura Tipo C</asp:ListItem>
                               </asp:DropDownList>
                          </div>

                        </div>

                        <div class="row mb-3">
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted" style="color:#ffa43b">Fecha de Emisión:</label>
                               <asp:TextBox ID="txtFechaVenta" runat="server" CssClass="form-control form-control-lg" TextMode="Date"></asp:TextBox>
                           </div>
                            <div class="col-md-4">
                                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Forma de Pago:</label>
                                <asp:DropDownList ID="ddlTipoPago" runat="server" CssClass="form-control form-control-lg">
                                    <asp:ListItem>Contado</asp:ListItem>
                                    <asp:ListItem>Cuenta Corriente</asp:ListItem>
                                    <asp:ListItem>Cheque</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label fw-bold text-muted" style="color:#ffa43b">Estado:</label>
                                <asp:TextBox ID="txtObservacion" runat="server" CssClass="form-control form-control-lg" ></asp:TextBox>
                            </div>
                        </div>

                <!--PRODUCTOS-->
                   <div class="card-tittle text-white d-flex align-items-center justify-content-center gap-2 py-1 mb-3" style="background:#000000">
                        <h3>Detalles Productos</h3>
                   </div>

                        <div class="row mb-3">
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted" style="color:#ffa43b">Producto:</label>
                               <asp:DropDownList ID="ddlProductos" runat="server" CssClass="form-control form-control-lg " AutoPostBack="true"></asp:DropDownList>
                           </div>
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted" style="color:#ffa43b">Cantidad:</label>
                               <asp:TextBox ID="txtCantidadVendida" runat="server" CssClass="form-control form-control-lg" TextMode="Number"></asp:TextBox>
                           </div>
                             <div class="col-md-4"> <!-- Autocompletar -->
                                 <label class="form-label fw-bold text-muted" style="color:#ffa43b">Precio Unitario de Venta (u$d):</label>
                               <asp:TextBox ID="txtPrecioUnitarioVenta" runat="server" CssClass="form-control form-control-lg" TextMode="Number"  step="0.01"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-md-12">
                                  <label class="form-label fw-bold text-muted" style="color:#ffa43b">Subtotal (u$d)</label>
                                  <asp:TextBox ID="txtSubtotal" runat="server" CssClass="form-control form-control-lg " style="border: 2px solid #ff4f00;" TextMode="Number"  step="0.01"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mt-5 mb-3 text-center">
                            <div class="col-md-4">
                                <asp:Button ID="btnAgregarVenta" runat="server" Text="Agregar" CssClass="btn btn-success m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;" />
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnModificarVenta" runat="server" Text="Modificar" CssClass="btn btn-secondary m-1 btn-lg w-75 px-4" style="background-color:#ff4f00; color:white;" />
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" CssClass="btn bbtn-secondary m-1 btn-lg w-75 px-4" style="background-color:#6c757d; color:white;" />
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


           <div class="px-1">

       <div class="row mt-4 mb-5">
          <div class="col-md-12 mx-auto" >
              <div class="card card-custom">
                  <div class="card-header text-white d-flex align-items-center justify-content-center gap-2 py-3" style="background: linear-gradient(90deg,#ff4f00,#ffa43b);">
                      <h4 class="mb-o fw-bold" >Listado de Ventas</h4>
                  </div>
                  <div class="card-body">
<asp:GridView ID="gvRegistroVentas" 
    runat="server" 
    CssClass="table table-bordered table-striped table-hover text-center"
    AutoGenerateColumns="False" 
    ShowHeaderWhenEmpty="true" 
    EmptyDataText="Sin Registro de Ventas" 
    AllowPaging="true" 
    DataKeyNames="IdNumero" 
    PageSize="3">
    
            <Columns>
                <asp:BoundField DataField="IdNumero"  HeaderText="Número de comprobante" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Facturacion"  HeaderText="Tipo de Comprobante" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="RazonSocial"  HeaderText="Cliente" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >                
                <asp:BoundField DataField="FechaVenta"  HeaderText="Fecha de Venta" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="TipodePago"  HeaderText="Forma de Pago" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Producto" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Cantidad"  HeaderText="Cantidad Vendida" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
                <asp:BoundField DataField="Subtotal"  HeaderText="Subtotal" ReadOnly="true" > <HeaderStyle ForeColor="White" BackColor="#ffa43b" Font-Bold="true" /></asp:BoundField >
 <asp:TemplateField>
    <ItemStyle CssClass="text-center" />
    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">


            

            <asp:Button ID="btnEditar" runat="server"
                Text="Editar"
                CssClass="btn btn-primary m-1 " style="background-color:#ff4f00;"

               />

            <asp:Button ID="btnEliminarGrid" runat="server"
                Text="Eliminar"
                CssClass="btn btn-primary m-1" style="background-color:#6c757d; color:white;"

 />
        </div>

    </ItemTemplate>
</asp:TemplateField>
            </Columns>
        </asp:GridView>

          <div class="row mt-5 mb-3 justify-content-center">
          <div class="col-md-4 text-center ">
              <asp:Button ID="btnRegistrarVenta" runat="server" Text="Guardar" CssClass="btn btn-success m-1 btn-lg w-100 px-4" style="background-color:#ff4f00; color:white;" />
          </div>
          </div>

                  </div>
                  </div>
              </div>
       </div>
        </div>   






                <!-- DETALLE - MOSTRAR DETALLE DE LA VENTA -->
            <!-- TOTAL -->
<div class="mt-4 mb-4 text-center">

    <h4 class=" fw-bold text-start mb-2" style="color:#000000">Total: $</h4>

    <asp:Label ID="lblTotal" runat="server"
        CssClass="d-block w-100 form-control form-control-lg text-start fw-bold bg-light"
        style="border: 2px solid #ff4f00; font-size: 1.5rem;">
    </asp:Label>

</div>

</asp:Content>
