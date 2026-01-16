<%@ Page Title="Inicio" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeFile="Inicio.aspx.vb" Inherits="Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h3 class="text-center text-warning mb-4">Bienvenido a Tigre Insumos</h3>

        <!-- CAROUSEL DE IMÁGENES -->
        <div id="carouselExampleIndicators" class="carousel slide" data-bs-ride="carousel">

            <!-- INDICADORES -->
            <div class="carousel-indicators">
                <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="0" class="active"></button>
                <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="1"></button>
                <button type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide-to="2"></button>
            </div>

            <!-- IMÁGENES -->
            <div class="carousel-inner">
                <div class="carousel-item active">
                    <img src="imagenes/tractor1.jpg" class="d-block w-100" alt="Tractor 1">
                </div>
                <div class="carousel-item">
                    <img src="imagenes/tractor2.jpg" class="d-block w-100" alt="Tractor 2">
                </div>
                <div class="carousel-item">
                    <img src="imagenes/tractor3.jpg" class="d-block w-100" alt="Tractor 3">
                </div>
            </div>

            <!-- CONTROLES -->
            <button class="carousel-control-prev" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="prev">
                <span class="carousel-control-prev-icon"></span>
                <span class="visually-hidden">Anterior</span>
            </button>
            <button class="carousel-control-next" type="button" data-bs-target="#carouselExampleIndicators" data-bs-slide="next">
                <span class="carousel-control-next-icon"></span>
                <span class="visually-hidden">Siguiente</span>
            </button>

        </div>
    </div>
</asp:Content>

