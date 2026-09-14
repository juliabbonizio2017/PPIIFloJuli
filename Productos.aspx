<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Productos.aspx.vb" Inherits="PROYECTOPPII.Productos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link rel="stylesheet"
href="https://cdnjs.cloudflare.com/ajax/libs/animate.css/4.1.1/animate.min.css" />

<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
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
    border: 1px solid #000000;
    text-decoration: none;
    color: #ff4f00;
    font-weight: 500;
}

.pagination a:hover {
    background-color: #000000;
    color: white;
}

.pagination span {
    background-color: #000000;
    color: #ff4f00;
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
   .card-header-sistema{
    background:linear-gradient(
        90deg,
        #ff4f00,
        #ffa43b
    );
    border:none;
    padding:20px;
}

.card-header-sistema h3{
    font-size:2rem;
    font-weight:800;
    letter-spacing:.8px;
    margin:0;
    text-shadow:0 2px 4px rgba(0,0,0,.15);
}

.card-header-sistema h4{
    font-size:1.7rem;
    font-weight:800;
    letter-spacing:.8px;
    margin:0;
    text-shadow:0 2px 4px rgba(0,0,0,.15);
}

 .texto-consulta{
    font-weight:700;
    color:#000000;
    font-family:'Segoe UI',Tahoma,Geneva,Verdana,sans-serif;
    letter-spacing:.4px;

 }
        .btn-sistema {
    font-weight:700;
    border:none;
    border-radius:10px;
    padding:12px 25px;
    box-shadow:0 5px 15px rgba(0,0,0,.18);
    transition:all .3s ease;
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

.btn-gris{
    background:#6c757d;
    color:white;
}

.btn-gris:hover{
    background:#5a6268;
    color:white;
}
.combo-sistema{
    font-weight:480;
    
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
.btn-editar{
    background:#111111;
    color:#ffa43b !important;
    border:none;
}

.btn-editar:hover{
    background:#000000;
    color:#ffde94 !important;
}



/* SECCION FORMULARIO */

.seccion-formulario{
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

/* Mantiene centrado el contenido */
.seccion-formulario .container{
    max-width:1200px;
}




/*====================================
    SECCION CONSULTAS
====================================*/

.seccion-consultas{

    width:100vw;

    background:linear-gradient(
        180deg,
        #f8f9fa 0%,
        #ececec 50%,
        #e5e5e5 100%
    );

    padding-top:80px;
    padding-bottom:90px;

    margin-top:0;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-top:4px solid #d6d6d6;
}

.seccion-consultas .container{
    max-width:1200px;
}

/* Titulo de seccion */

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
.btn-historial{

    background:linear-gradient(
        135deg,
        #ff4f00,
        #ffde94);

    color:#000000;

    border:none;

    border-radius:12px;

    min-width:300px;

    height:55px;

    font-size:18px;

    font-weight:700;

    box-shadow:0 8px 20px rgba(13,110,253,.30);

    transition:.30s;
}

.btn-historial:hover{

    background:linear-gradient(
        135deg,
        #ff4f00,
#ffde94);

    transform:translateY(-2px);

    color:#000000;
}
    </style>


    <!-- FORMULARIO -->
    <div class="seccion-formulario">
   
   <div class="container mt-4 px-1">
      <div class="row">
        <div class="col-md-15 mx-auto">
        <div class="card card-custom">
         <div class="card-header card-header-sistema text-white d-flex align-items-center justify-content-center gap-2">

        <h3 class="text-center text-white" style="font-family:'Poppins',sans-serif;"><i class="bi bi-box-seam me-2"></i>Gestión de Inventario</h3>
        </div>
        
       <div Class="card-body">

              <div class="section-header venta-header mb-4">

<h4 class="mb-0 fw-bold text-dark">
        <i class="bi bi-box-seam"></i>
        Datos Generales del Producto
    </h4>

</div>
        <div class="row mb-3">
            <div class="col-md-12">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Nombre Del Producto*</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" requiered="true"></asp:TextBox>
            </div>
       </div>

        <div class="row mb-3">
            <div class="col-md-12">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Descripción*</label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control form-control-lg" requiered="true" style="border: 2px solid #ff4f00;" TextMode="MultiLine" Rows="8" MaxLength="500"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-3">
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b"  requiered="true">Rubro*</label>
                <asp:DropDownList ID="ddlRubro" runat="server" CssClass="form-control form-control-lg combo-sistema" style="border: 2px solid #ff4f00;" AutoPostBack="true"><asp:ListItem Value="">Seleccione Rubro</asp:ListItem></asp:DropDownList>            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">N° de Lote*</label>
                <asp:DropDownList ID="ddlLote" runat="server" CssClass="form-control form-control-lg combo-sistema" style="border: 2px solid #ff4f00;" AutoPostBack="true"><asp:ListItem Value="">Seleccione Lote</asp:ListItem></asp:DropDownList>

            </div>
        </div>

        <div class="row mb-3 ">
            <div class="col-md-6 ">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b"  requiered="true">Cantidad en Stock*</label>
                <asp:TextBox ID="txtStock" runat="server" CssClass="form-control w-100 form-control-lg" style="border: 2px solid #ff4f00;" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Unidad de Medida*</label>
                <asp:TextBox ID="txtUnidadMedida" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;"  requiered="true"></asp:TextBox>
            </div>
        </div>

          <div class="section-header venta-header mb-4">

<h4 class="mb-0 fw-bold text-dark">
        <i class="bi bi-bag-plus"></i>
        Precios Unitarios de Compra y Venta
    </h4>

</div>

        <div class="row mb-3">
            <div class="col-md-6">
              <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Precio de Compra (u$s)*</label>
              <asp:TextBox ID="txtPrecioUnitCompra" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" TextMode="Number"  step="0.01"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <label class="form-label fw-bold text-muted fs-5" style="color:#ffa43b">Precio de Venta (u$s)*</label>
                <asp:TextBox ID="txtPrecioUnitVenta" runat="server" CssClass="form-control form-control-lg" style="border: 2px solid #ff4f00;" TextMode="Number" step="0.01"></asp:TextBox>
            </div>
        </div>

<!-- bOX PARA GUARDAR EL CODIGO DE PRODUCTO, NECESARIO PARA LA CARGA EN LA GRILLA Y TAMBIEN´PARA PROGRAMAR BOTON EDITAR Y MODIFICAR -->
      
            <div class="col-md-3">
                <asp:TextBox ID="txtIdProducto" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
            </div>

           <div class="row mt-4 mb-3 ms-2">
    <div class="col-md-12">
        <label class=" fs-5 text-start" style="color:#6c757d;">(*) Campos Obligatorios</label>
    </div>
</div>
        <!-- BOTONES -->
            <div class="row mt-5 mb-3">
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" Class="btn btn-sistema btn-naranja btn-lg w-75" style="background-color:#ff4f00; color:white;" />
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnModificar" runat="server" Text="Modificar" Class="btn btn-sistema btn-naranja btn-lg w-75" style="background-color:#ff4f00; color:white;"/>
            </div>
            <div class="col-md-4 text-center mb-4">
                <asp:Button ID="btnEliminar" runat="server" Text="Cerrar" Class="btn btn-sistema btn-gris btn-lg w-75" style="background-color:#6c757d; color:white;" />
            </div>

            </div>

            </div>
           </div>
        </div>
       </div>
    </div>

</div>

             <!-- Contenedor o caja de BUSQUEDA -->
    <div class="seccion-consultas">

    <div class="container">

                  <div class="mb-3" style="font-family:'Poppins',sans-serif;">
<span class="titulo-seccion-consulta">
                CONSULTAS Y ADMINISTRACIÓN DE PRODUCTOS
            </span>
        </div>








   

        <div class="container mt-5 mb-5  px-1">
            <div class="row">
                <div class="col-md-15 mx-auto">
                    <div class="card card-custom">
                        <div Class="card-body">
                            <div class="row mb-3 mt-3">
                                <div class="col-md-4 mt-2 mb-2">
                                    <h6 class="text-center fs-3 texto-consulta" style="font-family:'Poppins',sans-serif;" placeholder="🔍 Buscar cliente..."> Ingrese Iniciales:</h6>
                                </div>
                                <div class="col-md-4">
                                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control form-control-lg mt-1  w-10" style="border: 3px solid #ff4f00;" placeholder="🔍 Buscar Producto..."></asp:TextBox>
                                </div>
                                <div class="col-md-4 text-center">
                                    <asp:Button ID="btnConsultar" runat="server" Text="Consultar" Class="btn btn-sistema btn-editar mt-1 fs-5 w-75" style="background-color:#000000;" />                 
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        

        <!-- MENSAJE -->


        <!-- GRIDVIEW -->
       <div class="px-1">

       <div class="row mt-4 mb-5">
          <div class="col-md-12 mx-auto" >
              <div class="card card-custom">
<div class="card-header card-header-grid d-flex align-items-center justify-content-center text-center">
    <h4 class="mb-0" style="font-family:'Poppins',sans-serif;">Listado de Productos</h4>
</div>
                  <div id="HistorialProductos" class="card-body">
<asp:GridView ID="gvProductos" 
    runat="server" 
    CssClass="table table-bordered table-striped table-hover text-center"
    AutoGenerateColumns="False" 
    ShowHeaderWhenEmpty="true" 
    EmptyDataText="Sin Registro de Productos" 
    AllowPaging="true" 
    DataKeyNames="IdProducto" 
    PageSize="15"
    OnPageIndexChanging="gvProductos_PageIndexChanging"
    OnRowCommand="gvProductos_RowCommand"
    PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">
    
            <Columns>
                <asp:BoundField DataField="IdProducto"  HeaderText="Código" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Nombre Producto" ReadOnly="true" > <HeaderStyle CssClass="gv-header"  /></asp:BoundField >
                <asp:BoundField DataField="Descripcion"  HeaderText="Presentación" ReadOnly="true" > <HeaderStyle CssClass="gv-header"  /></asp:BoundField >
                <asp:BoundField DataField="Numero"  HeaderText="N° Lote" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="Rubro"  HeaderText="Rubro" ReadOnly="true" > <HeaderStyle CssClass="gv-header"  /></asp:BoundField >
                <asp:BoundField DataField="Stock"  HeaderText="Cantidad en Stock" ReadOnly="true" > <HeaderStyle CssClass="gv-header"  /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioCompra"  HeaderText="Precio Unit. Compra" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta" ReadOnly="true" ><HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:TemplateField  HeaderText="Acciones">
                    

    <HeaderStyle CssClass="gv-header" />
    
    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">

            <asp:Button ID="btnEditar"
runat="server"
Text="Editar"
CssClass="btn btn-sistema btn-editar btn-sm px-3"
CommandName="Editar"
CommandArgument='<%# Eval("IdProducto") %>' />

            <asp:Button ID="btnEliminarGrid" runat="server"
                Text="Inactivar"
                CssClass="btn btn-sistema btn-gris btn-sm px-3"
                style="color:#ffa43b;"
                OnClientClick="return confirmarSaldo(this);"
                CommandName="Eliminar"
                CommandArgument='<%# Eval("IdProducto") %>' />
        </div>

    </ItemTemplate>
</asp:TemplateField>
            </Columns>
</asp:GridView>

<div class="row mt-3 align-items-center">

    <div class="col-md-6 text-center">
    </div>

    <div class="col-md-6 mb-2 mt-1 text-end">
        <asp:Button ID="btnReactivarProducto"
            runat="server"
            Text="↻ Reactivar Productos"
    CssClass="btn btn-historial"

    Style="
    background-color:#000000;
    color:black;
    border-radius:10px;
    min-width:290px;
    height:50px;
    font-weight:1000;"/>
    </div>

</div>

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

                title: '¿Estas seguro de desactivar al producto seleccionado?',

                html:
                    'Se inactivará el producto.<br><br><b>¿Desea continuar?</b>',

                icon: 'question',

                showCancelButton: true,

                confirmButtonColor: '#ff4f00',

                cancelButtonColor: '#6c757d',

                confirmButtonText: 'Sí, desactivar',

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
