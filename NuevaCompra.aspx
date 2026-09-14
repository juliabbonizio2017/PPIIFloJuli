<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NuevaCompra.aspx.vb" Inherits="PROYECTOPPII.NuevaCompra" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<style>

/*=========================================
    TARJETAS
==========================================*/

.card-custom{
    box-shadow:0 12px 35px rgba(0,0,0,.18);
    border-radius:18px;
    transition:all .3s ease;
}

.card-custom:hover{
    transform:translateY(-3px);
    box-shadow:0 15px 40px rgba(0,0,0,.25);
}

/*=========================================
    CABECERA DEL MODULO
==========================================*/

.seccion-titulo-compras{

    width:100vw;

    background:linear-gradient(
        180deg,
        #efefef 0%,
        #e4e4e4 50%,
        #d8d8d8 100%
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

.seccion-titulo-compras .container{
    max-width:1200px;
}

.titulo-modulo{

    color:#000;

    font-size:2.6rem;

    font-weight:900;

    margin-bottom:8px;

    text-shadow:0 2px 4px rgba(0,0,0,.12);
}

.subtitulo-modulo{

    color:#6c757d;

    font-size:1.1rem;

    font-weight:500;

    margin-bottom:0;
}

/*=========================================
    SECCION COMPRAS
==========================================*/

.seccion-formulario-compras{

    width:100vw;

    background:linear-gradient(
        180deg,
        #ffe9b8 0%,
        #ffde94 50%,
        #ffd67c 100%
    );

    padding-top:60px;
    padding-bottom:220px;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    border-top:3px solid #ffb347;
    border-bottom:3px solid #ffb347;
}

.seccion-formulario-compras .container{
    max-width:1200px;
}

/*=========================================
    BOTONES SISTEMA
==========================================*/

.btn-sistema{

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

/*=========================================
    CABECERA OPERACION
==========================================*/

.cabecera-operacion h3{

    color:#ff4f00;

    font-size:1.9rem;

    font-weight:800;

    letter-spacing:.5px;

    margin-bottom:3px;

    text-shadow:0 2px 4px rgba(0,0,0,.08);

    margin-left:10px;
}

.cabecera-operacion span{

    color:#5f6b76;

    font-size:1.05rem;

    font-weight:600;

    margin-left:10px;
}

.card-custom{

    border:none;

    overflow:hidden;

    background:linear-gradient(
        135deg,
        #ffffff 0%,
        #f8f8f8 50%,
        #ececec 100%
    );
    border-left:6px solid #5f6b76;
    border-top:none;
}

.acciones-compras{

    background:linear-gradient(
        135deg,
        #ffffff,
        #f4f4f4
    );

    border-radius:14px;

    padding:14px;

    border-left:5px solid #5f6b76;

    box-shadow:
        0 6px 18px rgba(0,0,0,.25),
        0 0 15px rgba(255,79,0,.25);
}

/*=========================================
    FOOTER
==========================================*/

.seccion-formulario-compras{
    margin-bottom:0 !important;
}

footer{
    margin-top:0 !important;
}

body{
    margin-bottom:0 !important;
}


</style>

<div class="seccion-titulo-compras">
    <div class="container px-2">

        <h2 class="titulo-modulo" style="font-family:'Poppins',sans-serif;">
            <i class="bi bi-cart-check me-2"></i>
            Gestión de Compras
        </h2>

        <p class="subtitulo-modulo" style="font-size:1.5rem">
            Administración y registro de operaciones de compras
        </p>

    </div>
</div>


<div class="flex-grow-1">
<div class="seccion-formulario-compras">

<div class="container px-2">

<div class="card card-custom w-100">

<div class="card-body">

<div class="row mb-3">

<div class="col-md-6">

<div class="cabecera-operacion">

<h3 style="font-family:'Poppins',sans-serif;">
Registro de Compras
</h3>

<span>
Control Interno de Operaciones de Compras
</span>

</div>

</div>

<div class="col-md-6 d-flex justify-content-end align-items-center">

<div class="acciones-compras d-flex flex-wrap gap-2">

<asp:LinkButton
    ID="btnNuevaCompra"
    runat="server"
    CssClass="btn btn-sistema btn-naranja btn-lg"
    OnClick="btnNuevaCompra_Click">

    <i class="bi bi-plus-circle-fill me-2"></i>
    Nueva Compra

</asp:LinkButton>

<asp:Button
    ID="btnCerrar"
    runat="server"
    Text="Cerrar"
    CssClass="btn btn-sistema btn-gris btn-lg"
    OnClick="btnCerrar_Click" />

</div>

</div>

</div>

</div>

</div>

</div>

</div>
</div>






</asp:Content>
