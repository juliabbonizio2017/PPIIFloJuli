<%@ Page Title="Inicio" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeFile="Inicio.aspx.vb" Inherits="Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /*=========================================================
        SECCION PRODUCTOS
==========================================================*/

.seccion-productos{

    width:100vw;

    position:relative;

    left:50%;
    right:50%;

    margin-left:-50vw;
    margin-right:-50vw;

    padding:90px 0;

    background:linear-gradient(
        180deg,
        #fff9ef 0%,
        #fff4dd 50%,
        #ffe8bf 100%
    );

    border-top:4px solid #ffa43b;

}

.seccion-productos .container{

    max-width:1250px;

}

.card-producto{

    border:none;

    border-radius:22px;

    overflow:hidden;

    box-shadow:
    0 10px 25px rgba(0,0,0,.15);

    transition:.35s;

    height:100%;

}

.card-producto:hover{

    transform:translateY(-8px);

    box-shadow:
    0 18px 40px rgba(0,0,0,.25);

}

.card-producto img{

    height:260px;

    object-fit:cover;

}

.card-producto .card-title{

    font-size:2rem;

    font-weight:700;

    color:#1b1b1b;

}

.card-producto .card-text{

    font-size:1.15rem;

    color:#666;

    line-height:1.8;

}

    </style>


     <div class=" text-white py-5 text-center" style="background:#ff4f00 ">
        <div class="container">
            <h1 class="display-4" style="   font-family:'Poppins',sans-serif; font-weight:450;">Agronomía Tigre Insumos Agropecuarios</h1>
            <h3 class="lead" style=" font-size:1.8rem;">Productos de calidad superior respaldados por profesionales. </h3>
            <hr class="my-4 bg-light" />
            <p style="font-size:1.5rem;">Conocé nuestros productos</p>
            <a class="btn btn-light btn-lg mt-3" href="#productos"
                role="button" style="  font-weight:600; box-shadow:0 5px 15px rgba(0,0,0,.18);">Ver Productos</a>
        </div>
       </div>

    <section id="categorias" class="py-5 bg-light" style="    background:linear-gradient(
        180deg,
        #efefef 0%,
        #e4e4e4 50%,
        #d8d8d8 100%
    ); border-top:4px solid #000000;">
        <div class="container" >
            <div class="row text-center mb-5">
                <div class="col-12">
                    <h2 style="color:#1b1b1b; font-size:2.8rem;  font-family:'Poppins',sans-serif; font-weight:680;">Rubros principales</h2>
                    <p class="lead" style="  color:#666; font-size:2.0rem; font-weight:300;">Descubra las diferentes líneas de insumos con las que  potenciamos su rendimiento</p>
                </div>
            </div>

            <div class="row">
                <div class="col-md-4 mb-3">
                    <div class="card h-100">
                        <div class="card-header text-center" style="background:#ffa43b">
                            <h3 style="   font-family:'Poppins',sans-serif;   font-size:2.3rem;font-weight:700;">Semillas</h3>
                        </div>
                        <div class="card body text-center">
                            <div class="feature-icon" style="  font-size:2.4rem; margin-bottom:10px; opacity:.95;">
                                <i class="bi bi-flower3"></i>
                            </div>
                            <p style="color:#666; font-size:1.3rem; font-weight:280;">Genética de Vanguardia</p>
                            <p style="color:#666; font-size:1.3rem; font-weight:280;">Máxima Resistencia</p>


                        </div>
                        <div class="card-footer text-center py-3 " style="background:#ffa43b">
                            <button type="button" class="btn fs-4 w-75" href="#productos" style="background:#ff4f00; color:white; box-shadow:0 5px 15px rgba(0,0,0,.18); font-weight:600;" >Ver</button>
                        </div>
                    </div>
                </div>

                <div class="col-md-4 mb-3">
                     <div class="card h-100">
                        <div class="card-header text-center" style="background:#ffa43b">
                            <h3 style="   font-family:'Poppins',sans-serif;   font-size:2.3rem;font-weight:700;">Fetilizantes</h3>
                        </div>
                        <div class="card body text-center">
                            <div class="feature-icon" style="  font-size:2.4rem; margin-bottom:10px; opacity:.95;">
                                <i class="bi bi-leaf"></i>
                            </div>
                            <p style="color:#666; font-size:1.3rem; font-weight:280;">Nutrición inteligente</p>
                            <p style="color:#666; font-size:1.3rem; font-weight:280;">Optimización del suelo</p>
                        </div>
                        <div class="card-footer text-center py-3" style="background:#ffa43b">
                            <button type="button" href="#productos" class="btn  fs-4 w-75"  style="background:#ff4f00; color:white; box-shadow:0 5px 15px rgba(0,0,0,.18); font-weight:600;">Ver</button>
                        </div>
                     </div>
                </div>   
                
                <div class="col-md-4 mb-3">
                    <div class="card h-100">
                       <div class="card-header text-center" style="background:#ffa43b">
                           <h3 style="    font-family:'Poppins',sans-serif; padding-top:2px;  font-size:2.3rem;font-weight:700;">Fitosanitarios</h3>
                       </div>
                       <div class="card body text-center">
                           <div class="feature-icon" style="  font-size:2.4rem; margin-bottom:10px; opacity:.95;">
                               <i class="bi-droplet-fill"></i>
                           </div>
                           <p style="color:#666; font-size:1.3rem; font-weight:280;">Control de Malezas</p>
                           <p style="color:#666; font-size:1.3rem; font-weight:280;">Protección de tus cultivos</p>
                       </div>
                       <div class="card-footer text-center py-3" style="background:#ffa43b">
                           <button type="button" href="#productos" class="btn  fs-4 w-75" style="background:#ff4f00; color:white; box-shadow:0 5px 15px rgba(0,0,0,.18); font-weight:600;">Ver</button>
                       </div>
                    </div>
                </div>
            </div>
        </div>

    </section>
    <section
id="productos"
class="seccion-productos">

<div class="container">

<div class="row mb-5 text-center">

<div class="col-12">

<h2
style="
      font-family:'Poppins',sans-serif;
font-size:2.8rem;
font-weight:700;
color:#ff4f00;">

Nuestros Productos

</h2>

<p
class="lead"
style="
font-size:2.0rem; font-weight:300;
color:#666;">

Conozca las principales líneas de productos
que comercializamos

</p>

</div>

</div>

<div class="row">

<!--=============================
        SEMILLAS
==============================-->

<div class="col-lg-4 mb-4">

<div class="card card-producto">

<img
src="imagenes/Maiz.jpg"
class="card-img-top"
alt="Semillas"/>

<div class="card-body text-center">

<h3 class="card-title">

Semillas

</h3>

<p class="card-text">

Semillas híbridas y variedades de alta genética
adaptadas a las diferentes condiciones
productivas, garantizando excelente rendimiento
y máxima calidad.

</p>

</div>

</div>

</div>

<!--=============================
        FERTILIZANTES
==============================-->

<div class="col-lg-4 mb-4">

<div class="card card-producto">

<img
src="imagenes/fertilizantes.jpg"
class="card-img-top"
alt="Fertilizantes"/>

<div class="card-body text-center">

<h3 class="card-title">

Fertilizantes

</h3>

<p class="card-text">

Amplia línea de fertilizantes sólidos y líquidos
para optimizar la nutrición del cultivo y mejorar
el potencial productivo.

</p>

</div>

</div>

</div>

<!--=============================
        FITOSANITARIOS
==============================-->

<div class="col-lg-4 mb-4">

<div class="card card-producto">

<img
src="imagenes/Herbicidas2.jpg"
class="card-img-top"
alt="Fitosanitarios"/>

<div class="card-body text-center">

<h3 class="card-title">

Fitosanitarios

</h3>

<p class="card-text">

Herbicidas, insecticidas y fungicidas de
última generación para el control integral
de malezas, plagas y enfermedades.

</p>

</div>

</div>

</div>

</div>

</div>

</section>

</asp:Content>

