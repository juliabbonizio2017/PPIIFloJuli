<%@ Page Title="Reportes de Ventas" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReportesVentas.aspx.vb" Inherits="PROYECTOPPII.ReportesVentas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">



<style>

/*=========================================================
        ESTILOS GENERALES DEL DASHBOARD
==========================================================*/

body{

    background:#ffffff;

}

/*=========================================================
        SECCION PRINCIPAL
==========================================================*/

.seccion-dashboard{

    width:100vw;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    padding-top:60px;
    padding-bottom:0;

    background:linear-gradient(
        180deg,
        #ffe9b8 0%,
        #ffde94 55%,
        #ffd67c 100%
    );

    border-top:3px solid #ffb347;

    border-bottom:3px solid #ffb347;

}

.seccion-dashboard .container{

    max-width:1250px;

}

/*=========================================================
        BARRA EJECUTIVA
==========================================================*/

.barra-dashboard{

    background:#ffffff;

    padding:28px;

    border-radius:20px;

    box-shadow:

        0 8px 25px rgba(0,0,0,.10);

    border-top:7px solid #ff6200;

}

/*=========================================================
        TITULO
==========================================================*/

.titulo-consulta h2{

    margin:0;

    color:#1b1b1b;

    font-size:2rem;

    font-weight:900;

    letter-spacing:.5px;

}

.titulo-consulta span{

    display:block;

    margin-top:8px;

    color:#666;

    font-size:1rem;

}

/*=========================================================
        CONTROLES
==========================================================*/

.filtro-dashboard{

    height:56px;

    border:3px solid #ff6200;

    border-radius:12px;

    font-size:1.05rem;

    font-weight:600;

    transition:.25s;

}

.filtro-dashboard:focus{

    border-color:#111111;

    box-shadow:

        0 0 0 .20rem rgba(255,98,0,.20);

}

/*=========================================================
        BOTON
==========================================================*/

.btn-consultar-dashboard{

    height:56px;

    background:

        linear-gradient(
            135deg,
            #111111,
            #2f2f2f);

    color:white;

    border:none;

    border-radius:12px;

    font-size:1.05rem;

    font-weight:800;

    transition:.30s;

}

.btn-consultar-dashboard:hover{

    background:

        linear-gradient(
            135deg,
            #ff6200,
            #ff8d22);

    transform:translateY(-2px);

    color:white;

}



/*=========================================
        SECCION INDICADORES VENTAS
==========================================*/

.seccion-indicadores-ventas{

    width:100vw;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    padding:80px 0;

    background:linear-gradient(
        180deg,
        #fff9ef 0%,
        #fff1d5 100%
    );

    border-top:4px solid #ffb347;

    border-bottom:4px solid #ffb347;

}

.seccion-indicadores-ventas .container{

    max-width:1250px;

}

/*=========================================
        SECCION PRODUCTOS
==========================================*/

.seccion-indicadores-productos{

    width:100vw;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    padding:80px 0 0 0;

    margin-bottom:0;


    background:linear-gradient(
        180deg,
        #efefef 0%,
        #e4e4e4 50%,
        #d8d8d8 100%
    );

    border-top:4px solid #cfcfcf;

    border-bottom:4px solid #cfcfcf;

}

.seccion-indicadores-productos .container{

    max-width:1250px;

}


.card-header-ventas{

    background:linear-gradient(
        90deg,
        #ff4f00,
        #ff9b2f
    );

    color:white;

}

.card-header-productos{

    background:linear-gradient(
        90deg,
        #2d2d2d,
        #4b4b4b
    );

    color:white;

}
/*=========================================================
        TITULO PRINCIPAL
==========================================================*/

.titulo-dashboard{

    display:block;

    position:relative;

    padding-left:22px;

    margin-bottom:35px;

    color:#111111;

    font-size:2rem;

    font-weight:900;

    text-transform:uppercase;

    letter-spacing:2px;

}

.titulo-dashboard::before{

    content:"";

    position:absolute;

    left:0;

    top:0;

    width:8px;

    height:100%;

    border-radius:15px;

    background:linear-gradient(
        180deg,
        #ff4f00,
        #ffa43b
    );

}



.card-dashboard:hover{

    transform:translateY(-3px);

    box-shadow:

        0 15px 40px rgba(0,0,0,.25);

}

/*=========================================================
        HEADER PRINCIPAL
==========================================================*/

.card-header-dashboard{

    background:linear-gradient(

        90deg,

        #ff4f00,

        #ffa43b

    );

    color:white;

    border:none;

    padding:22px;

}

.card-header-dashboard h2{

    font-size:2rem;

    font-weight:900;

    margin:0;

    letter-spacing:1px;

}





/*=========================================================
        CONTROLES
==========================================================*/

.form-control{

    border:2px solid #ff4f00;

    border-radius:10px;

    height:50px;

}

.form-label{

    font-size:1.08rem;

    font-weight:700;

    color:#555;

}

/*=========================================================
        BOTON
==========================================================*/

.btn-consultar{

    background:linear-gradient(

        135deg,

        #111111,

        #2d2d2d

    );

    color:white;

    border:3px solid #ff4f00;

    border-radius:12px;

    font-size:1.1rem;

    font-weight:800;

    transition:.30s;

    padding:12px;

}

.btn-consultar:hover{

    background:linear-gradient(

        135deg,

        #ff4f00,

        #ff7a00

    );

    color:white;

    transform:translateY(-2px);

}

/*=========================================================
        TITULOS DE INDICADORES
==========================================================*/

.titulo-indicadores{

    display:block;

    margin-top:40px;

    margin-bottom:25px;

    color:#111111;

    font-size:1.7rem;

    font-weight:900;

    text-transform:uppercase;

    letter-spacing:1px;

}


/*=========================================================
            TARJETAS DE INDICADORES
==========================================================*/

.card-indicador{

    border:none;

    border-radius:18px;

    overflow:hidden;

    box-shadow:0 8px 22px rgba(0,0,0,.18);

    transition:.35s;

    height:100%;

}

.card-indicador:hover{

    transform:translateY(-6px);

    box-shadow:0 18px 35px rgba(0,0,0,.28);

}

.card-ventas{

    background:linear-gradient(
        135deg,
        #ff4f00,
        #ff8d22
    );

    color:white;
        border-top:7px solid #2d2d2d;
}

.card-productos{

    background:linear-gradient(
        135deg,
        #1d1d1d,
        #393939
    );

    color:white;
border-top:7px solid #ffb347;

}

.icono-dashboard{

    font-size:4.4rem;

margin-bottom:25px;

    opacity:.95;

}

.titulo-card{

    font-size:1.20rem;

    font-weight:800;

    text-transform:uppercase;

    letter-spacing:1px;

}

.descripcion-card{

    font-size:.95rem;

    opacity:.95;

    margin-top:8px;

    margin-bottom:20px;

}

.valor-indicador{

    display:block;

    background:white;

    color:#ff4f00;

    border-radius:12px;

    padding:15px;

font-size:2.8rem;

font-weight:900;

    text-align:center;

    letter-spacing:1px;

    box-shadow:
        inset 0 0 12px rgba(0,0,0,.08);

}

.card-productos .valor-indicador{

    color:#111111;

}


/*=========================================================
        GRID RANKING
==========================================================*/

.table-ranking{

    border-radius:15px;

    overflow:hidden;

    border:2px solid #ff4f00;

}

.table-ranking thead th{

    background:linear-gradient(
        180deg,
        #111111,
        #303030
    ) !important;

    color:#ffb347 !important;

    font-size:1rem;

    font-weight:800;

    text-transform:uppercase;

    letter-spacing:.5px;

    border:none;

    padding:16px;

}

.table-ranking tbody td{

    vertical-align:middle;

    font-size:1rem;

    font-weight:600;

    color:#444;

    padding:14px;

}

.table-ranking tbody tr{

    transition:all .30s;

}

.table-ranking tbody tr:hover{

    background:#fff4df;

    transform:scale(1.01);

}

.table-ranking tbody tr:nth-child(1){

    background:#fff7d6;

}

.table-ranking tbody tr:nth-child(2){

    background:#f8f8f8;

}

.table-ranking tbody tr:nth-child(3){

    background:#fff0e4;

}

.badge{

    padding:10px 14px;

    border-radius:30px;

}

.titulo-seccion{

    margin-bottom:45px;

}

.titulo-seccion h2{

    font-size:2.2rem;

    font-weight:900;

    color:#1b1b1b;

    margin-bottom:8px;

}

.titulo-seccion p{

    color:#666;

    font-size:1.08rem;

    margin-bottom:18px;

}

.linea-seccion{

    width:110px;

    height:6px;

    border-radius:30px;

    background:linear-gradient(
        90deg,
        #ff4f00,
        #ffb347
    );

}

.card-ranking{

    margin-top:20px;
    margin-bottom:0;
    border-radius:22px;

    overflow:hidden;

    box-shadow:0 12px 30px rgba(0,0,0,.12);
    border-top:7px solid #ffb347;

}
</style>

<div class="seccion-dashboard">

<div class="container">





<!--=====================================================
        BARRA EJECUTIVA DE CONSULTA
======================================================-->

<div class="barra-dashboard mb-5">

    <div class="row align-items-center">

        <!-- TITULO -->

        <div class="col-xl-4 col-lg-12 mb-lg-3">

            <div class="titulo-consulta">

                <h2 style="font-family:'Poppins',sans-serif;">

                    <i class="bi bi-bar-chart-line-fill me-2"></i>

                    Reportes de Ventas

                </h2>

                <span>

                    Consulte los indicadores comerciales
                    del período seleccionado.

                </span>

            </div>

        </div>

        <!-- FILTROS -->

        <div class="col-xl-8">

            <div class="row g-3 align-items-end">

                <div class="col-lg-4">

                    <label class="form-label">

                        Fecha Desde

                    </label>

                    <asp:TextBox
                        ID="txtFechaDesde"
                        runat="server"
                        CssClass="form-control filtro-dashboard"
                        TextMode="Date">
                    </asp:TextBox>

                </div>

                <div class="col-lg-4">

                    <label class="form-label">

                        Fecha Hasta

                    </label>

                    <asp:TextBox
                        ID="txtFechaHasta"
                        runat="server"
                        CssClass="form-control filtro-dashboard"
                        TextMode="Date">
                    </asp:TextBox>

                </div>

                <div class="col-lg-4 d-grid">

                    <asp:Button
                        ID="btnConsultar"
                        runat="server"
                        Text="Consultar"
                        CssClass="btn btn-consultar-dashboard"/>

                </div>

            </div>

        </div>

    </div>

</div>









<!--=========================================
        SECCION INDICADORES VENTAS
==========================================-->

<div class="seccion-indicadores-ventas">

<div class="container">

<div class="titulo-seccion">
<h2 style="font-family:'Poppins',sans-serif;">

<i class="bi bi-currency-dollar me-2"></i>

 INDICADORES DE VENTAS

</h2>
    
    <p style="font-size:1.5rem">
       

Seguimiento económico de las operaciones
realizadas durante el período consultado.


    </p>

</div>



<div class="row">
 <!--=========================
            VENTAS TOTALES
============================-->

<div class="col-xl-6 col-lg-6 col-md-12 mb-4">

<div class="card card-indicador card-ventas">

<div class="card-body text-center p-4">

<div class="icono-dashboard mb-3">

<i class="bi bi-cash-stack"></i>

</div>

<div class="titulo-card" style="font-family:'Poppins',sans-serif;">

Ventas Totales

</div>

<div class="descripcion-card">

Importe facturado durante el período consultado.

</div>

<asp:Label
ID="lblVentasTotales"
runat="server"
CssClass="valor-indicador">

u$s 0,00

</asp:Label>

</div>

</div>

</div>

<!--==============================
            CANTIDAD DE VENTAS
==================================-->

<div class="col-xl-6 col-lg-6 col-md-12 mb-4">

<div class="card card-indicador card-ventas">

<div class="card-body text-center p-4">

<div class="icono-dashboard mb-3">

<i class="bi bi-receipt-cutoff"></i>

</div>

<div class="titulo-card" style="font-family:'Poppins',sans-serif;">

Cantidad de Ventas

</div>

<div class="descripcion-card">

Cantidad de comprobantes emitidos en el período.

</div>

<asp:Label
ID="lblCantidadVentas"
runat="server"
CssClass="valor-indicador">

0

</asp:Label>

</div>

</div>

</div>

</div>
   



</div>

</div>




    





<!--=========================================
        SECCION PRODUCTOS
==========================================-->

<div class="seccion-indicadores-productos">

<div class="container">


    <div class="titulo-seccion">


<h2 style="font-family:'Poppins',sans-serif;">

<i class="bi bi-box-seam me-2"></i>

Indicadores de Productos

</h2>
        <p style="font-size:1.5rem">
            Información estadística del rendimiento
de los productos comercializados.
        </p>

</div>


    <div class="row">

<!--=============================
            PRODUCTOS VENDIDOS
=================================-->

<div class="col-xl-12 col-lg-12 col-md-12 mb-4">

<div class="card card-indicador card-productos">

<div class="card-body text-center p-4">

<div class="icono-dashboard mb-3">

<i class="bi bi-box-fill"></i>

</div>

<div class="titulo-card" style="font-family:'Poppins',sans-serif;">

Productos Vendidos

</div>

<div class="descripcion-card">

Cantidad total de unidades comercializadas durante el período.

</div>

<asp:Label
ID="lblProductosVendidos"
runat="server"
CssClass="valor-indicador">

0

</asp:Label>

</div>

</div>

</div>

</div>

    <!--=========================================================
        RANKING DE PRODUCTOS MÁS VENDIDOS
==========================================================-->

<div class="row mt-3 mb-5">

    <div class="col-12">

        <div class="card card-ranking">

            <div class="card-header card-header-grid text-center" Style="color:#ffffff;  background: linear-gradient(
     90deg,
     #4a4a4a,
     #111111
 )">

                <h3 class="fw-bold mb-2 mt-2" style="font-family:'Poppins',sans-serif;">

                    <i class="bi bi-trophy-fill me-2"></i>

                    Ranking de Productos Más Vendidos

                </h3>

            </div>

            <div class="card-body">

                <div class="row mb-4">

                    <div class="col-md-12 text-center">

                        <p class="text-muted mb-0">

                            El siguiente listado presenta los productos con mayor volumen de ventas durante el período seleccionado.

                        </p>

                    </div>

                </div>
                

                <div class="table-responsive">
                    
                    <asp:GridView
                        ID="gvRankingProductos"
                        runat="server"
                        CssClass="table table-hover table-bordered align-middle text-center table-ranking"
                        AutoGenerateColumns="False"
                        EmptyDataText="No existen ventas registradas para el período seleccionado."
                        ShowHeaderWhenEmpty="True"
                        AllowPaging="True"
                        PageSize="15"
                        OnPageIndexChanging="gvRankingProductos_PageIndexChanging"
                        PagerStyle-CssClass="pagination justify-content-center"
                        PagerSettings-Mode="NumericFirstLast"
                        PagerSettings-FirstPageText="«"
                        PagerSettings-LastPageText="»"
                        PagerSettings-NextPageText="›"
                        PagerSettings-PreviousPageText="‹">

                        <Columns>

                            <asp:TemplateField HeaderText="Posición">

                                <ItemTemplate>

                                    <span class="badge bg-dark fs-6">

                                        <%# Container.DataItemIndex + 1 %>

                                    </span>

                                </ItemTemplate>

                                <HeaderStyle CssClass="gv-header"/>

                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="Nombre"
                                HeaderText="Producto">

                                <HeaderStyle CssClass="gv-header"/>

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="Cantidad"
                                HeaderText="Cantidad Vendida"
                                DataFormatString="{0:N0}">

                                <HeaderStyle CssClass="gv-header"/>

                            </asp:BoundField>

                            <asp:BoundField
                                DataField="ImporteTotal"
                                HeaderText="Importe Total (u$s)"
                                DataFormatString="{0:N2}">

                                <HeaderStyle CssClass="gv-header"/>

                            </asp:BoundField>

                        </Columns>

                    </asp:GridView>


                </div>

            </div>

        </div>

    </div>

</div>
   



</div>

</div>


    </div>

</div>
   
</asp:Content>
