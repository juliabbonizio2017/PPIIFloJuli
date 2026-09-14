<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ClientesInactivos.aspx.vb" Inherits="PROYECTOPPII.ClientesInactivos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>

/*=========================================
    CABECERA DEL MODULO
==========================================*/

.seccion-titulo-clientes{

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

.seccion-titulo-clientes .container{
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

    margin-bottom:0;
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

.btn-sistema:hover{
    transform:translateY(-2px);
    box-shadow:0 8px 20px rgba(0,0,0,.25);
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

.btn-gris:hover{
    background:#5a6268;
    color:white;
}
.card-header-grid{

    background:linear-gradient(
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

.card-fullwidth{
    width:100%;
    border-radius:18px;
}
.table-clientes{
    overflow-x:hidden;
}
/*=========================================
    CLIENTES INACTIVOS
==========================================*/

.seccion-clientes-inactivos{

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

.seccion-clientes-inactivos .container{
    max-width:1400px;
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
        .pagination {
    display: flex;
    justify-content: center;
    padding: 10px;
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
    color: white;
}

.pagination span {
    background-color: #000000;
    color: #ff4f00;
    font-weight: bold;
}
    </style>

<div class="seccion-titulo-clientes">

    <div class="container px-2">

        <h2 class="titulo-modulo" style="font-family:'Poppins',sans-serif;">

            <i class="bi bi-people-fill me-2"></i>

            Gestión de Clientes Inactivos

        </h2>

        <p class="subtitulo-modulo" style="font-size:1.5rem">

            Administración y recuperación de clientes desactivados

        </p>

    </div>

</div>






        <!-- GRIDVIEW -->
    <div class="seccion-clientes-inactivos">
<div class="container px-2">
       <div class="container-fluid px-0">

<div class="row mt-0 mb-5 mx-0">

<div class="col-12 px-0">
              <div class="card card-custom w-100">
                  <div class="card-header card-header-grid d-flex align-items-center justify-content-center text-center">
                      <h4 class="mb-0 fw-bold" style="font-family:'Poppins',sans-serif;">Listado de Clientes Inactivos</h4>
                  </div>
                  <div class="card-body">
<div class="table-clientes">
        <asp:GridView ID="gvClientesInactivos" 
            runat="server" 
            CssClass="table table-bordered table-striped table-hover text-center"
            AutoGenerateColumns="False" 
            ShowHeaderWhenEmpty="true" 
            EmptyDataText="Sin Registro de Clientes Inactivos" 
            AllowPaging="true" 
            DataKeyNames="IdCliente"
            OnSelectedIndexChanged="gvClientesInactivos_SelectedIndexChanged"
            OnPageIndexChanging="gvClientesInactivos_PageIndexChanging" 
            PageSize="15" 
            OnRowCommand="gvClientesInactivos_RowCommand"
            
            PagerStyle-CssClass="pagination justify-content-center"
    PagerSettings-Mode="NumericFirstLast"
    PagerSettings-FirstPageText="«"
    PagerSettings-LastPageText="»"
    PagerSettings-NextPageText="›"
    PagerSettings-PreviousPageText="‹">
            <Columns >
                <asp:BoundField DataField="IdCliente"  HeaderText="Código" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="RazonSocial"  HeaderText="Razón Social" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Domicilio"  HeaderText="Domicilio" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Telefono"  HeaderText="Telefono" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="DNI"  HeaderText="DNI" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >          
                <asp:BoundField DataField="CondicionIva"  HeaderText="Condición Iva" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Cuit"  HeaderText="Cuit" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
                <asp:BoundField DataField="Localidad"  HeaderText="Localidad" ReadOnly="true" > <HeaderStyle CssClass="gv-header"/></asp:BoundField >
                <asp:BoundField DataField="Provincia"  HeaderText="Provincia" ReadOnly="true" > <HeaderStyle CssClass="gv-header" /></asp:BoundField >
 
               
<asp:TemplateField HeaderText="Acciones">
    <HeaderStyle CssClass="gv-header" />

    <ItemTemplate>

        <div class="d-flex justify-content-center align-items-center gap-2 ">

            <!-- BOTÓN ACTIVAR -->
            <asp:Button ID="btnActivarCliente"
                runat="server"
                Text="Activar"
               CssClass="btn btn-sistema btn-editar btn-sm px-3"
Style="
min-width:120px;
height:42px;"
                OnClientClick="return confirmarSaldo(this);"
                CommandName="Activar"
                CommandArgument='<%# Eval("IdCliente") %>' />

            <!-- BOTÓN CERRAR -->
            <asp:Button ID="btnCerrar"
                runat="server"
                Text="Cerrar"
                 CssClass="btn btn-sistema btn-gris btn-sm px-3"

Style="
color:#ffa43b;
min-width:120px;
height:42px;"
                CommandName="Cerrar"
                CommandArgument='<%# Eval("IdCliente") %>' />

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

          <div class="col-md-3 text-end mb-3">
<asp:Button
    ID="btnSalir"
    runat="server"
    Text="↻ Gestión Clientes"
    CssClass="btn btn-historial"

    Style="
    background-color:#000000;
    color:black;
    border-radius:10px;
    min-width:270px;
    height:50px;
    font-weight:800;" />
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
                <asp:TextBox ID="txtIdCliente" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
            </div>

  

                    <script>

        function confirmarSaldo(boton) {

            Swal.fire({

                title: '¿Desea activar este cliente?',

                html:
                    'El cliente se encuentra actualmente inactivo. Al activarlo, recuperará el acceso a todas las funcionalidades comerciales asociadas.<br><br><b>¿Desea continuar?</b>',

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
