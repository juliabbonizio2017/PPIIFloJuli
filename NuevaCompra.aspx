<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NuevaCompra.aspx.vb" Inherits="PROYECTOPPII.NuevaCompra" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <div class=" mt-4 mb-4 text-start fw-bold" style="color:#000000; font-size: 2.5rem; text-shadow: 2px 2px 4px rgba(0,0,0,0.3);">
    <h2><i class="bi bi-gear me-3"></i>Gestión de Compras</h2>
    </div>
<div class="container mt-4 mb-5" style="min-height: 60vh;">
        <div class="card">
            <div class="card-body">
                <div class="row mb-3">
                    <div class="col-md-6">
                        <h3 class="fw-bold" style="color:#ffa43b">Registro de Compras</h3>
                        <label class="form-label fs-5"  style="color:#000000">Control de operaciones de compras</label>
                    </div>
                    <div class="col-md-6 d-flex justify-content-end align-items-center gap-2 mx-auto">
                    <asp:LinkButton 
                        ID="btnNuevaCompra" 
                        runat="server" 
                        CssClass="btn btn-danger m-1"
                        style="background-color:#ff4f00;" OnClick="btnNuevaCompra_Click">
    
                        <i class="bi bi-plus-lg me-1"></i> Nueva Compra

                    </asp:LinkButton>
                        <asp:Button ID="btnCerrar" runat="server" Text="Cerrar"  CssClass="btn btn-danger m-1" style="background-color:#ff4f00;" OnClick="btnCerrar_Click"/> 
                    </div>
                </div>


 




</div>


</div>
</div>










</asp:Content>
