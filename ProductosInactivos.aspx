<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ProductosInactivos.aspx.vb" Inherits="PROYECTOPPII.ProductosInactivos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">



    <style>
/*=========================================
    CABECERA DEL MODULO
==========================================*/

.seccion-titulo-productos{

    width:100vw;

    background:linear-gradient(
        180deg,
        #ffe9b8 0%,
        #ffde94 50%,
        #ffd67c 100%
    );

    padding-top:40px;
    padding-bottom:30px;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-bottom:3px solid #ffde94;
}

.seccion-titulo-productos .container{
    max-width:1400px;
}

.titulo-modulo{

    color:#271a1a;

    font-size:2.6rem;

    font-weight:900;

    margin-bottom:8px;

    text-shadow:0 2px 4px rgba(0,0,0,.12);

}

.subtitulo-modulo{

    color:#4f4b4b;

    font-size:1.1rem;

    font-weight:500;

}

/*=========================================
    PRODUCTOS INACTIVOS
==========================================*/

.seccion-productos-inactivos{

    width:100vw;

    background:linear-gradient(
        180deg,
        #efefef 0%,
        #e4e4e4 50%,
        #d8d8d8 100%
    );

    padding-top:50px;
    padding-bottom:80px;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-top:3px solid #ffb347;
    border-bottom:3px solid #ffb347;
}

.seccion-productos-inactivos .container{

    max-width:1400px;

}



.card-custom{
     transition: all 0.3s ease;

    border:none;

    overflow:hidden;

    border-radius:20px;

    background:linear-gradient(
        135deg,
        #ffffff,
        #f8f8f8
    );

    box-shadow:
        0 12px 35px rgba(0,0,0,.18);
}

   .card-custom:hover {
       box-shadow: 0 15px 40px rgba(0,0,0,0.4); /* efecto hover */
       transform: translateY(-3px);
   }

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

.btn-sistema {
    font-weight:700;
    border:none;
    border-radius:10px;
    padding:12px 25px;
    box-shadow:0 5px 15px rgba(0,0,0,.18);
    transition:all .3s ease;
}

        .btn-sistema:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(0,0,0,.25);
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
.btn-gris{
    background:#6c757d;
    color:white;
}

        .btn-gris:hover {
            background: #5a6268;
            color: white;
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
    background:#ffde94 !important;

    color:#000000 !important;

    font-weight:700;
    text-align:center;
    vertical-align:middle;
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

<div class="seccion-titulo-productos">

    <div class="container px-2">

        <h2 class="titulo-modulo" style="font-family:'Poppins',sans-serif;">

            <i class="bi bi-box-seam me-2"></i>

            Gestión de Productos Inactivos

        </h2>

        <p class="subtitulo-modulo" style="font-size:1.5rem">

            Administración y recuperación de productos desactivados

        </p>

    </div>

</div>




    <div class="seccion-productos-inactivos">

<div class="container px-2">

        <!-- GRIDVIEW -->
       <div class="px-0">

       <div class="row mt-0 mb-5">
          <div class="container-fluid mt-4" >
              <div class="card card-custom">
                  <div class="card-header card-header-grid d-flex align-items-center justify-content-center text-center">
                     <h4 class="mb-0 fw-bold" style="font-family:'Poppins',sans-serif;">Listado de Productos Inactivos</h4>
                  </div>
                  <div class="card-body">
<div class="table-responsive-xl">
        <asp:GridView ID="gvProductosInactivos" 
            runat="server" 
            CssClass="table table-bordered table-striped table-hover text-center"
            AutoGenerateColumns="False" 
            ShowHeaderWhenEmpty="true" 
            EmptyDataText="Sin Registro de Productos Inactivos" 
            AllowPaging="true" 
            DataKeyNames="IdProducto"
            OnSelectedIndexChanged="gvProductosInactivos_SelectedIndexChanged"
            OnPageIndexChanging="gvProductosInactivos_PageIndexChanging"
            PageSize="15" 
            OnRowCommand="gvProductosInactivos_RowCommand"
            
            PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">
            <Columns >
                <asp:BoundField DataField="IdProducto"  HeaderText="Código" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Nombre"  HeaderText="Nombre Producto" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Descripcion"  HeaderText="Presentación" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Numero"  HeaderText="N° Lote" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Rubro"  HeaderText="Rubro" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Stock"  HeaderText="Cantidad en Stock" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioCompra"  HeaderText="Precio Unit. Compra (u$d)" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="PrecioUnitarioVenta"  HeaderText="Precio Unit. Venta (u$d)" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField > 
               
<asp:TemplateField HeaderText="Acciones">

    <HeaderStyle CssClass="gv-header" />

    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2">

            <!-- ACTIVAR -->
            <asp:Button ID="btnActivarProducto"
                runat="server"
                Text="Activar"
                CommandName="Activar"
                CommandArgument='<%# Eval("IdProducto") %>'
                OnClientClick="return confirmarSaldo(this);"
                CssClass="btn btn-sistema btn-editar btn-sm px-3"

style="min-width:120px;
height:42px;" />

            <!-- CERRAR -->
            <asp:Button ID="btnCerrar"
                runat="server"
                Text="Cerrar"
                CommandName="Cerrar"
               CssClass="btn btn-sistema btn-gris btn-sm px-3"

style="min-width:120px;
height:42px;" />

        </div>

    </ItemTemplate>

</asp:TemplateField>
            </Columns>
        </asp:GridView>


                                        <div class="row mt-3 mb-2 justify-content-center">
                                            <div class="col-md-3 text-center">
    </div>
    <div class="col-md-3 text-center">
    </div>
                                         <div class="col-md-3 text-center">
 </div>

          <div class="col-md-3 text-end ">
              <asp:Button ID="btnSalir" runat="server" Text="↻ Gestión Productos" CssClass="btn btn-historial w-95"

style="



color:black;

min-width:270px;

height:50px;

font-weight:950;

" />
          </div>
          </div>
    </div>
                  </div>
                  </div>
              </div>
       </div>
        </div>   

    </div>
        </div>

                <div class="col-md-3">
                <asp:TextBox ID="txtIdProducto" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
            </div>

                    <script>

                        function confirmarSaldo(boton) {

                            Swal.fire({

                                title: '¿Desea activar este producto?',

                                html:
                                    'Al confirmar esta acción, el producto quedará habilitado para su comercialización y podrá utilizarse nuevamente en las operaciones del sistema.<br><br><b>¿Desea continuar?</b>',

                                icon: 'question',

                                showCancelButton: true,

                                confirmButtonColor: '#ff4f00',

                                cancelButtonColor: '#6c757d',

                                confirmButtonText: 'Confirmar activación',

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
