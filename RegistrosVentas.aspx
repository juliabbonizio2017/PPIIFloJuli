<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="RegistrosVentas.aspx.vb" Inherits="PROYECTOPPII.RegistrosVentas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
          .card-custom {
      box-shadow: 0 10px 30px rgba(0,0,0,0.3); /* más intensa */
      border-radius: 15px;
      transition: all 0.3s ease;
  }

          .card-header-sistema{
    background:linear-gradient(
        90deg,
        #ff4f00,
        #ffa43b
    );
    border:none;
    padding:18px;
}
.card-header-sistema h4{
    font-size:1.45rem;
    font-weight:800;
    letter-spacing:.8px;
    text-transform:uppercase;
    margin-bottom:0;
}
.card-header-sistema h2{
    font-size:2rem;
    font-weight:800;
    letter-spacing:1px;
    margin-bottom:0;
}






 .card-header-grid{
    background: linear-gradient(
        90deg,
        #4a4a4a,
        #111111
    );
    border:none;
    padding:20px;
}

.card-header-grid h4{
    color:#ff4f00;
    font-size:2rem;
    font-weight:800;
    letter-spacing:.8px;
    margin:0;
    text-shadow:0 2px 4px rgba(0,0,0,.25);
}
.gv-header{
    background:linear-gradient(
        180deg,
        #2b2b2b,
        #ffde94
    ) !important;

    color:#000000 !important;

    font-weight:700;
    text-align:center;
    vertical-align:middle;
}

  .card-custom:hover {
      box-shadow: 0 15px 40px rgba(0,0,0,0.4); /* efecto hover */
      transform: translateY(-3px);
  }
  .pagination a, .pagination span {
    margin: 0 4px;
    padding: 8px 12px;
    border-radius: 8px;
    border: 1px solid #000000;
    text-decoration: none;
    color: #ff4f00;
    font-weight: 500;
}

.pagination a:hover {
    background-color: #000000;
    color: #ff4f00;
}

.pagination span {
    background-color: #000000;
    color: #ff4f00;
    font-weight: bold;
}

.section-header{
    padding:15px 20px;
    border-radius:12px;
    color:white;
    box-shadow:0 4px 12px rgba(0,0,0,.15);
}

.section-header{
    padding:18px 25px;
    border-radius:12px;
    background:linear-gradient(90deg,#ffffff,#ffde94);
    border-left:6px solid #ff4f00;
    box-shadow:0 4px 15px rgba(0,0,0,.08);
}

.btn-sistema {
    font-weight:700;
    border:none;
    border-radius:10px;
    padding:12px 25px;
    box-shadow:0 5px 15px rgba(0,0,0,.18);
    transition:all .3s ease;
}
.btn-grid{
    min-width:95px;
    font-size:.90rem;
    font-weight:700;
    border-radius:8px;
}
.btn-sistema:hover{
    transform:translateY(-2px);
    box-shadow:0 8px 20px rgba(0,0,0,.25);
}

.btn-naranja{
    background:#ff4f00;
    color:white;
}

.btn-naranja:hover{
    background:#e34700;
    color:white;
}



.btn-sistema-negro {
    font-weight:700;
    border-radius:10px;
    padding:12px 25px;
    box-shadow:0 5px 15px rgba(0,0,0,.18);
    transition:all .3s ease;
    border: 3px solid #000000
    
}
.btn-grid{
    min-width:95px;
    font-size:.90rem;
    font-weight:700;
    border-radius:8px;
}
.btn-sistema-negro:hover{
    transform:translateY(-2px);
    box-shadow:0 8px 20px rgba(0,0,0,.25);
}
.btn-negro{
    background: #ff4f00;
    color:#000000
  
}

.btn-negro:hover{
       background: #ff4f00;
    color:#000000;
}

.btn-gris{
    background:#6c757d;
    color:white;
}

.btn-gris:hover{
    background:#5a6268;
    color:white;
}


.btn-editar{
    background:#111111;
    color:#ffa43b !important;
    border:none;
}

.btn-editar:hover{
    background:#000000;
    color:#ffde94 !important;
}





.table-sistema{
    border-radius:12px;
    overflow:hidden;
}

.table-sistema thead th{
    background:#ff4f00 !important;
    color:white !important;
    font-weight:700;
    border:none;
}

.table-sistema tbody td{
    background:white;
    color:#c24a00;
    font-weight:500;
    vertical-align:middle;
}

.table-sistema tbody tr:hover{
    background:#fff7ea;
}

.total-titulo{
    color:#6c757d;
    font-size:1.8rem;
    font-weight:700;
    margin-bottom:8px;
}

.total-box{

    border:3px solid #ff4f00;

    border-radius:15px;

    background:linear-gradient(
        135deg,
        #fff7ea,
        #ffffff
    );

    box-shadow:0 8px 20px rgba(255,79,0,.18);

    color:#ff4f00;

    font-size:2rem;

    font-weight:900;

    letter-spacing:1px;

    text-align:right;

    width:100%;

    padding:18px 22px;
}
.table-sistema tbody tr{
    transition:all .25s ease;
}

.table-sistema tbody tr:hover{
    background:#fff7ea !important;
    transform:scale(1.003);
}



/*=========================================
    SECCION REGISTRO DE VENTAS
==========================================*/

.seccion-ventas{
    width:100vw;

    background:linear-gradient(
        180deg,
        #ffe9b8 0%,
        #ffde94 50%,
        #ffd67c 100%
    );

    padding-top:60px;
    padding-bottom:90px;

    margin-top:0;
    margin-bottom:0;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-top:3px solid #ffb347;
    border-bottom:3px solid #ffb347;
}

/* Mantiene el contenido centrado */
.seccion-ventas .container{
    max-width:1400px;
}


/*=========================================
    SECCION CONSULTAS Y LISTADOS
==========================================*/

.seccion-historial{
    width:100vw;

    background:linear-gradient(
        180deg,
        #efefef 0%,
        #e4e4e4 50%,
        #d8d8d8 100%
    );

    padding-top:70px;
    padding-bottom:80px;

    margin-top:0;
    margin-bottom:0;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-top:3px solid #cfcfcf;
    border-bottom:3px solid #cfcfcf;
}

.seccion-historial .container{
    max-width:1400px;
}


/* TITULO DE SECCION */

.titulo-seccion-consulta{

    display:block;

    color:#111111;

    font-size:2rem;

    font-weight:900;

    text-transform:uppercase;

    letter-spacing:2px;

    margin-bottom:30px;

    position:relative;

    padding-left:22px;
}

.titulo-seccion-consulta::before{

    content:"";

    position:absolute;

    left:0;
    top:0;

    width:8px;

    height:100%;

    border-radius:10px;

    background:linear-gradient(
        180deg,
        #ff4f00,
        #ffa43b
    );
}
.btn-guardar-principal{

    background:linear-gradient(
        135deg,
        #111111,
        #2d2d2d
    );

    color:#ffffff !important;

    font-size:1.2rem;

    font-weight:900;

    text-transform:uppercase;

    letter-spacing:1px;

    border:3px solid #ff4f00;

    border-radius:14px;

    padding:16px 30px;

    box-shadow:
        0 10px 25px rgba(0,0,0,.30);

    transition:all .35s ease;
}

.btn-guardar-principal:hover{

    background:linear-gradient(
        135deg,
        #ff4f00,
        #ff7b00
    );

    color:#ffffff !important;

    transform:translateY(-3px);

    box-shadow:
        0 15px 30px rgba(255,79,0,.40);
}
.total-titulo{

    display:flex;

    justify-content:flex-end;

    align-items:center;

    gap:10px;

    width:100%;

    color:#212529;

    font-size:1.4rem;

    font-weight:800;

    text-transform:uppercase;

    letter-spacing:1px;

    margin-bottom:12px;

    text-align:right;
}
.total-titulo::before{

    content:"";

    font-size:1.6rem;
    color:white;
}


.card-busqueda{

    background:#ffffff;

    border-left:5px solid #ff4f00;

    border-radius:15px;

    box-shadow:0 5px 15px rgba(0,0,0,.08);
}

.total-titulo i{

    color:#ff4f00;

    font-size:1.5rem;
}

.gv-detalle-ventas{

    border:2px solid #ff4f00;
}

.gv-detalle-ventas th{

    border:1px solid #ff4f00 !important;
}

.gv-detalle-ventas td{

    border:1px solid #ffb347 !important;
}

.pager-custom table{
    margin:auto;
}

.pager-custom td{

    padding:8px;

}

.pager-custom a{

    display:inline-block;

    width:40px;

    height:40px;

    line-height:40px;

    text-align:center;

    text-decoration:none;

    border-radius:8px;

    background:#fff7ef;

    color:#ff4f00;

    border:1px solid #ffb36a;

    font-weight:600;

    transition:.25s;

}

.pager-custom a:hover{

    background:#ff4f00;

    color:white;

}

.pager-custom span{

    display:inline-block;

    width:40px;

    height:40px;

    line-height:40px;

    text-align:center;

    border-radius:8px;

    background:#ff4f00;

    color:white;

    border:none;

    font-weight:bold;

}
    </style>




    <div class="seccion-ventas">

<div class="container">

    <div class="mb-3">
    <span class="titulo-seccion-consulta" style="font-family:'Poppins',sans-serif;">
       NUEVA OPERACIÓN COMERCIAL
    </span>
</div>



    <!--FORMULARIO DE LAS VENTAS -->
    <div class="px-1">
        <div class="row">
             <div class="col-md-15 mx-auto">
                <div class="card card-custom">
        <div class="card-header card-header-sistema text-white d-flex align-items-center justify-content-center gap-2">

        <h2 style="font-family:'Poppins',sans-serif;"><i class="bi bi-cart-plus me-3"></i>Registros de Ventas</h2>
        </div>

                   <div class="card-body">
                <!-- CLIENTE -->
   <div class="section-header venta-header mb-4">

<h4 class="mb-0 fw-bold text-dark">
        <i class="bi bi-receipt-cutoff me-2"></i>
        Datos Generales de la Venta
    </h4>

</div>
                        <div class="row mb-3">
                            <div class="col-md-4"> <!-- Autocompletar -->
                                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Razón Social:</label>
                                <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;"><asp:ListItem Value="">Seleccione Cliente</asp:ListItem></asp:DropDownList>
                            </div>
                          <div class="col-md-4">
                              <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">N° de Comprobante:</label>
                              <asp:textBox ID="txtIdNumero" runat="server" CssClass="form-control form-control-lg" TextMode="Number" style="border: 2px solid #ff4f00;"></asp:textBox>
                          </div>
                          <div class="col-md-4">
                               <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Tipo de Comprobante:</label>
                               <asp:DropDownList ID="ddlFacturacion" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" AutoPostBack="true" OnSelectedIndexChanged="ddlFacturacion_SelectedIndexChanged">
                                    <asp:ListItem Value="">Seleccione Tipo de Comprobante</asp:ListItem>
                                    <asp:ListItem>Factura Tipo A</asp:ListItem>
                                    <asp:ListItem>Factura Tipo B</asp:ListItem>
                                    <asp:ListItem> Factura Tipo C</asp:ListItem>
                                    <asp:ListItem> Remito</asp:ListItem>
                               </asp:DropDownList>
                          </div>

                        </div>

                        <div class="row mb-3">
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Fecha de Emisión:</label>
                               <asp:TextBox ID="txtFechaVenta" runat="server" CssClass="form-control form-control-lg" TextMode="Date" style="border: 2px solid #ff4f00;"></asp:TextBox>
                           </div>
                            <div class="col-md-4">
                                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Forma de Pago:</label>
                                <asp:DropDownList ID="ddlTipoPago" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;">
                                    <asp:ListItem Value="">Seleccione Forma de Pago</asp:ListItem>
                                    <asp:ListItem>Contado</asp:ListItem>
                                    <asp:ListItem>Cuenta Corriente</asp:ListItem>
                                    <asp:ListItem>Pesificado</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Estado:</label>
                                <asp:TextBox ID="txtObservacion" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" ></asp:TextBox>
                            </div>
                        </div>

                <!--PRODUCTOS-->
<div class="section-header productos-header mb-4">

<h4 class="mb-0 fw-bold text-dark">
        <i class="bi bi-box-seam me-2"></i>
        Datos del Detalle de Productos de la Venta
    </h4>

</div>

                        <div class="row mb-3">
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Producto:</label>
                               <asp:DropDownList ID="ddlProductos" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" OnselectedIndexChanged="ddlProductos_SelectedIndexChanged" AutoPostBack="true" ><asp:ListItem Value="">Seleccione Producto</asp:ListItem></asp:DropDownList>
                           </div>
                           <div class="col-md-4">
                               <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Cantidad:</label>
                               <asp:TextBox ID="txtCantidadVendida" runat="server" CssClass="form-control form-control-lg" TextMode="Number" style="border: 2px solid #ff4f00;"></asp:TextBox>
                           </div>
                             <div class="col-md-4"> <!-- Autocompletar -->
                                 <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Precio Unitario de Venta (u$s)</label>
                               <asp:TextBox ID="txtPrecioUnitarioVenta" runat="server" CssClass="form-control form-control-lg" TextMode="Number"  step="0.01" style="border: 2px solid #ff4f00;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-md-4">
                                  <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Impuestos (%)</label>
                                  <asp:TextBox ID="txtImpuestos"
    runat="server"
    CssClass="form-control form-control-lg"
    style="border: 2px solid #ff4f00;"
    ReadOnly="True"
    Text="0.00">
</asp:TextBox>
                                   
                                    
                                  
                            </div>
                            <div class="col-md-8">
                                  <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Subtotal (u$s)</label>
                                  <asp:TextBox ID="txtSubtotal" runat="server" CssClass="form-control form-control-lg " style="border: 2px solid #ff4f00;" TextMode="Number"  step="0.01"></asp:TextBox>

                            </div>

                        </div>
                        <div class="row mt-5 mb-3 text-center justify-content-center">
                            <div class="col-md-4">
                                <asp:Button ID="btnAgregarVenta" runat="server" Text="Agregar" CssClass="btn btn-sistema btn-naranja btn-lg w-75" style="background-color:#ff4f00; color:white;" />
                            </div>
                            <div class="col-md-4 text-center mb-4">
                                <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-sistema btn-naranja btn-lg w-75" style="background-color:#ff4f00; color:white;" />
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnCerrar" runat="server" Text="Cerrar"  CssClass="btn btn-sistema btn-gris btn-lg w-75" style="background-color:#6c757d; color:white;" />
                            </div>
                        </div>
                  </div>
        </div>
    </div>
</div>
</div>




                <!-- GRILLA DE DATALLES DE VENTAS: GRILLA 1 -->
           <div class="px-1">

       <div class="row mt-4 mb-4">
          <div class="col-md-12 mx-auto" >
              <div class="card card-custom">
                 <div class="card-header card-header-sistema text-white d-flex align-items-center justify-content-center gap-2">
                      <h4 class="mb-o" style="font-family:'Poppins',sans-serif;" >Detalles de Ventas</h4>
                  </div>
                  <div class="card-body">
<asp:GridView ID="gvDetalleVenta" 
    runat="server" 
    CssClass="table table-bordered table-striped table-hover text-center gv-detalle-ventas"
    AutoGenerateColumns="False" 
    ShowHeaderWhenEmpty="true" 
    EmptyDataText="Sin Productos Agregados"
    OnRowCommand="gvDetalleVenta_RowCommand"
    OnRowDeleting="gvDetalleVenta_RowDeleting"
    AllowPaging="true" 
    OnPageIndexChanging="gvDetalleVenta_PageIndexChanging"
    DataKeyNames="Nombre"
    PageSize="15"
    PagerStyle-CssClass="pager-custom"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹"
    >
    
            <Columns>
                <asp:BoundField DataField="IdNumero"  HeaderText="Número de comprobante" ReadOnly="true" ><HeaderStyle 
    BackColor="White"
    ForeColor="#c24a00"
    Font-Bold="true"
    Font-Size="15pt" /></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Producto" ReadOnly="true" > <HeaderStyle
    BackColor="White"
    ForeColor="#c24a00"
    Font-Bold="true"
    Font-Size="15pt" /></asp:BoundField >
                <asp:BoundField DataField="Cantidad"  HeaderText="Cantidad Vendida" ReadOnly="true" ><HeaderStyle
    BackColor="White"
    ForeColor="#c24a00"
    Font-Bold="true"
    Font-Size="15pt" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta (u$s)" ReadOnly="true" ><HeaderStyle
    BackColor="White"
    ForeColor="#c24a00"
    Font-Bold="true"
    Font-Size="15pt"
                    /></asp:BoundField >

<asp:BoundField
    DataField="ImpuestoIVA"
    HeaderText="Impuestos (%)"
    ReadOnly="true"
    DataFormatString="{0:N2}"
    HtmlEncode="false">

    <HeaderStyle
        BackColor="White"
        ForeColor="#c24a00"
        Font-Bold="true"
        Font-Size="15pt" />

</asp:BoundField>
                <asp:BoundField DataField="Subtotal"  HeaderText="Subtotal (u$s)" ReadOnly="true" ><HeaderStyle
    BackColor="White"
    ForeColor="#c24a00"
    Font-Bold="true"
    Font-Size="15pt" /></asp:BoundField >
 <asp:TemplateField HeaderText="Acciones">
                    

    <HeaderStyle BackColor="White"
ForeColor="#c24a00"
Font-Bold="true"
Font-Size="15pt" />
    <ItemStyle CssClass="text-center" />
    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">
<asp:Button ID="btnEditar"
    runat="server"
    Text="Editar"
    CssClass="btn btn-sistema btn-naranja btn-grid"
    CommandName="Editar"
    CommandArgument='<%# Container.DataItemIndex %>' />
<asp:Button ID="btnEliminar1"
    runat="server"
    Text="Eliminar"
    CommandName="Delete"
    CssClass="btn btn-sistema btn-gris btn-grid" />
        </div>

    </ItemTemplate>
</asp:TemplateField>
            </Columns>
        </asp:GridView>
                      
                <div class="row mt-4 mb-3">
    <div class="col-md-12">

        <asp:Label ID="lblMensaje"
            runat="server"
            CssClass="alert d-none rounded-3 shadow-sm">
        </asp:Label>

    </div>
        </div>


                              <div class="col-12">

        <div class="d-flex flex-column align-items-end">

            <h4 class="total-titulo mt-4 mb-3" style="font-family:'Poppins',sans-serif;">

                <i class="bi bi-cash-stack me-2"></i>

                Subtotal (u$s)

            </h4>

            <asp:Label
                ID="lblSubtotalGeneral"
                runat="server"
                CssClass="d-block w-100 form-control form-control-lg total-box">
            </asp:Label>

        </div>

    </div>
                      <asp:HiddenField ID="fertil" runat="server" /> 

                              <div class="col-12">

        <div class="d-flex flex-column align-items-end">

            <h4 class="total-titulo mt-4 mb-3" style="font-family:'Poppins',sans-serif;">

                <i class="bi bi-cash-stack me-2"></i>

                Impuesto 10,5 IVA (%)

            </h4>

            <asp:label
                ID="lblIvaFertilizantes"
                runat="server"
                CssClass="d-block w-100 form-control form-control-lg total-box">
            </asp:label>

        </div>

    </div>


        <div class="col-12">

        <div class="d-flex flex-column align-items-end">

            <h4 class="total-titulo mt-4 mb-3" style="font-family:'Poppins',sans-serif;">

                <i class="bi bi-cash-stack me-2"></i>

                Impuesto IVA (%)

            </h4>

            <asp:textbox
                ID="txtIVA"
                runat="server"
                CssClass="d-block w-100 form-control form-control-lg total-box">
            </asp:textbox>

        </div>

    </div>
                          <div class="col-12">

        <div class="d-flex flex-column align-items-end">

            <h4 class="total-titulo mt-4 mb-3" style="font-family:'Poppins',sans-serif;">

                <i class="bi bi-cash-stack me-2"></i>

                Total (u$s)

            </h4>

            <asp:Label
                ID="lblTotal"
                runat="server"
                CssClass="d-block w-100 form-control form-control-lg total-box">
            </asp:Label>

        </div>

    </div>

                                <div class="row mt-3 mb-2 justify-content-center">
          <div class="col-md-4 text-center ">
              <asp:Button ID="btnRegistrarVenta" runat="server" Text="Guardar Venta" CssClass="btn btn-guardar-principal w-100"  />
          </div>
          </div>


                  </div>
                  </div>
              </div>
       </div>
        </div>   
    
               
           
<!-- TOTAL -->
<div class="row mt-0 mb-4 ">







</div>


                    <div class="row mt-3 mb-3">
    <div class="col-md-12">

        <asp:Label ID="lblMensaje1"
            runat="server"
            CssClass="alert d-none rounded-3 shadow-sm">
        </asp:Label>

    </div>
        </div>
    </div>
</div>










    <div class="seccion-historial">

<div class="container">

<div class="mb-3">
    <span class="titulo-seccion-consulta" style="font-family:'Poppins',sans-serif;">
        CONSULTAS Y TRAZABILIDAD COMERCIAL
    </span>
</div>

                    <!-- CONSULTA -->
            <div class="px-1">
            <div class="ROW">
            <div class="col-md-15 mx-auto">
            <div class="card card-custom card-busqueda">
               
       <div Class="card-body">
           
<div class="row align-items-center mb-3 mt-3">

<div class="col-md-12 text-center mb-4">

    <h4 class="fw-bold " style="color:#000000; font-family:'Poppins',sans-serif;">
        <i class="bi bi-search me-2"></i>
        Busque  por Cliente o Número de Comprobante
    </h4>

    <p class="text-muted mb-0"
       style="font-size:1.1rem;">
        Puede ingresar las primeras letras del cliente o el número del comprobante.
    </p>

</div>

<div class="row justify-content-center align-items-center mb-3 mt-1">

    <div class="col-md-6">
        <asp:TextBox
            ID="txtBuscar"
            runat="server"
            style="border: 3px solid #000000;"
            CssClass="form-control form-control-lg"
            placeholder="🔍 Buscar Venta...">
        </asp:TextBox>
    </div>
<div class="col-md-3 d-flex justify-content-center">
    <asp:Button
        ID="btnConsultar"
        runat="server"
        Text="Consultar"
        Class="btn btn-sistema btn-editar mt-1 fs-5 w-100" style="background-color:#000000; color:#ff4f00"
        />
</div>

</div>

           </div>
        </div>
        </div>
        </div>
        </div>
</div>

                    <!-- GRILLA DE  LAS VENTAS GUARDADAS EN SQL: GRILLA 2 -->

           <div class="px-1">

       <div class="row mt-5 mb-5">
          <div class="col-md-12 mx-auto" >
              <div class="card card-custom">
                 <div class="card-header card-header-grid d-flex align-items-center justify-content-center text-center">
                      <h4 class="mb-o " style="font-family:'Poppins',sans-serif;" >Historial de Ventas</h4>
                  </div>
                  <div id="HistorialVentas" class="card-body">
<asp:GridView ID="gvRegistroVentas" 
    runat="server" 
   CssClass="table table-bordered table-striped table-hover text-center"
    AutoGenerateColumns="False" 
    ShowHeaderWhenEmpty="true" 
    EmptyDataText="Sin Registro de Ventas"
    OnRowDeleting="gvRegistroVentas_RowDeleting"
    AllowPaging="true" 
    OnPageIndexChanging="gvRegistroVentas_PageIndexChanging"
    DataKeyNames="IdNumero,IdProducto"
    PageSize="15"
    PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">

            <Columns>
                <asp:BoundField DataField="IdNumero"  HeaderText="Número de comprobante" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Facturacion"  HeaderText="Tipo de Comprobante" ReadOnly="true" ><HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="RazonSocial"  HeaderText="Cliente" ReadOnly="true" ><HeaderStyle CssClass="gv-header" /></asp:BoundField >                
                <asp:BoundField DataField="FechaVenta"  HeaderText="Fecha de Venta" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="TipodePago"  HeaderText="Forma de Pago" ReadOnly="true" ><HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Producto" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="Cantidad"  HeaderText="Cantidad Vendida" ReadOnly="true" ><HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta (u$s)" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="Subtotal"  HeaderText="Subtotal (u$s)" ReadOnly="true" ><HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField
    DataField="SubtotalGeneral"
    HeaderText="Subtotal General (u$s)"
    ReadOnly="true">
    <HeaderStyle CssClass="gv-header" />
    <ItemStyle HorizontalAlign="Right" />
</asp:BoundField>

<asp:BoundField
    DataField="IVA"
    HeaderText="IVA (%)"
    ReadOnly="true">
    <HeaderStyle CssClass="gv-header" />
    <ItemStyle HorizontalAlign="Center" />
</asp:BoundField>

<asp:BoundField
    DataField="ImporteTotal"
    HeaderText="Importe Total (u$s)"
    ReadOnly="true"
    DataFormatString="{0:N2}">
    <HeaderStyle CssClass="gv-header" />
    <ItemStyle HorizontalAlign="Right" />
</asp:BoundField>
 <asp:TemplateField HeaderText="Acciones">
                    

    <HeaderStyle CssClass="gv-header" />
    <ItemStyle CssClass="text-center" />
    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">

            
            


<asp:Button ID="btnEliminarGrid"
    runat="server"
    Text="Eliminar"
    CommandName="Delete"
    OnClientClick="return confirmarSaldo(this);"
   CssClass="btn btn-sistema btn-gris btn-grid" style="color:#ffa43b"/>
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
</div>


        <script>

        function confirmarSaldo(boton) {

            Swal.fire({

                title: '¿Eliminar Venta?',

                html:
                    'Se eliminará la venta del comprobante seleccionado.<br><br><b>¿Desea continuar?</b>',

                icon: 'question',

                showCancelButton: true,

                confirmButtonColor: '#ff4f00',

                cancelButtonColor: '#6c757d',

                confirmButtonText: 'Sí, eliminar',

                cancelButtonText: 'Cancelar'

            }).then((result) => {

                if (result.isConfirmed) {

                    boton.onclick = null;

                    boton.click();

                }

            });

            return false;

        }

        </script>

</asp:Content>
