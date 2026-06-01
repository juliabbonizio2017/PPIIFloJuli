<%@ Page Title="Inicio" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeFile="Inicio.aspx.vb" Inherits="Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* Oscurece la imagen */
        .carousel-item::before {
            content: "";
            position: absolute;
            top:0;
            left:0;
            width:100%;
            height:100%;
            background: rgba(0,0,0,0.5);
        }

    </style>


<div class="bg-white py-4 text-center">
<div class="container">
     <h1 class="fw-bold mb-1 fs-1" style="color:#000000;">Bienvenidos a <span style="color:#ff4f00"> Tigre Insumos Agropecuarios</span></h1>
     <hr class="my-2" style="color:#000000" />
        <h2 class=" mb-2 fs-2 fst-italic" style="color:#000000">
            ¿Quiénes somos?
        </h2>        
        <h8 class="fs-5 mb-4" style="color:#000000;">
            <span  style="color:#ff4f00; font-weight:bold; font-size:revert; text-shadow:3px 3px 3px rgba(0); font-style:italic"> Tigre Insumos</span> es una empresa dedicada a la comercialización de insumos agropecuarios y al asesoramiento agronómico orientada a brindar soluciones eficientes,adaptadas a las necesidades de cada productor.
        </h8>
        <p class="fs-5" style="color:#000000;">
            Nos diferenciamos por contar con un <span  style="color:#ff4f00; font-weight:bold; font-size:revert; text-shadow:3px 3px 3px rgba(0); font-style:italic"> software de gestión </span> que optimiza el control
            de operaciones y mejora la toma de decisiones. 
            Un sistema que nos permite administrar de forma integral todas las operaciones comerciales, mejorando tanto la organización interna como la experiencia del cliente.
        </p>
    </div>
        
  </div> 

   
<div class="container-fluid p-2">

    <div id="carouselExampleIndicators" class="carousel slide" data-bs-ride="carousel">

        <!-- INDICADORES -->
        <div class="carousel-indicators">
            <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="0" class="active"></button>
            <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="1"></button>
            <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="2"></button>
        </div>

        <!-- IMÁGENES -->
        <div class="carousel-inner">

            <!-- SLIDE 1 -->
            <div class="carousel-item active position-relative">
                <img src="imagenes/Oficina.jpg" class="d-block w-100" style=" height: 60vh; object-fit: cover;" alt="Oficina">

                <div class="carousel-caption" style="bottom: 20%;">
                    <h2 class="fw-bold" style="    color: #ff4f00; font-size: 2.5rem;">Gestión eficiente</h2>
                    <p>Optimizá tus operaciones con nuestro sistema</p>
                </div>
            </div>

            <!-- SLIDE 2 -->
            <div class="carousel-item position-relative">
                <img src="imagenes/Cliente.jpg" class="d-block w-100"    style=" height: 60vh; object-fit: cover;" alt="Clientes">

                <div class="carousel-caption" style="bottom: 20%;">
                    <h2 class="fw-bold" style="    color: #ff4f00; font-size: 2.5rem;">Relación con clientes</h2>
                    <p style="color: #ffffff; font-size: 1.2rem;">Fortalecemos vínculos a largo plazo</p>
                </div>
            </div>

            <!-- SLIDE 3 -->
            <div class="carousel-item position-relative">
                <img src="imagenes/Campo.jpg" class="d-block w-100 " style="     height: 60vh; object-fit: cover;" alt="Campo">

                <div class="carousel-caption" style="bottom: 20%;">
                    <h2 class="fw-bold" style="     color: #ff4f00; font-size : 2.5rem;">Compromiso con el campo</h2>
                    <p style="color: #ffffff; font-size: 1.2rem;">Soluciones reales para el productor</p>
                </div>
            </div>

        </div>

        <!-- CONTROLES -->
        <button class="carousel-control-prev" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="prev">
            <span class="carousel-control-prev-icon"></span>
        </button>

        <button class="carousel-control-next" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="next">
            <span class="carousel-control-next-icon"></span>
        </button>

    </div>

</div>

</asp:Content>

