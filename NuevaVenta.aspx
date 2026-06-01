<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="NuevaVenta.aspx.vb" Inherits="PROYECTOPPII.NuevaVenta" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
           .card-custom {
       box-shadow: 0 10px 30px rgba(0,0,0,0.3); /* más intensa */
       border-radius: 15px;
       transition: all 0.3s ease;
   }

   .card-custom:hover {
       box-shadow: 0 15px 40px rgba(0,0,0,0.4); /* efecto hover */
       transform: translateY(-3px);
   }
    </style>
    <div class=" mt-4 mb-4 text-start fw-bold" style="color:#000000; font-size: 2.5rem; text-shadow: 2px 2px 4px rgba(0,0,0,0.3);">
    <h2><i class="bi bi-gear me-3"></i>Gestión de Ventas</h2>
    </div>
<div class="container mt-4 mb-5" style="min-height: 60vh;">
        <div class="card card-custom">
            <div class="card-body">
                <div class="row mb-3">
                    <div class="col-md-6">
                        <h3 class="fw-bold" style="color:#ffa43b">Registro de Ventas</h3>
                        <label class="form-label fs-5"  style="color:#000000">Control de operaciones de ventas</label>
                    </div>
                    <div class="col-md-6 d-flex justify-content-end align-items-center gap-2 mx-auto">
                    <asp:LinkButton 
                        ID="btnNuevaVenta" 
                        runat="server" 
                        CssClass="btn btn-danger m-1"
                        style="background-color:#ff4f00;" OnClick="btnNuevaVenta_Click">
    
                        <i class="bi bi-plus-lg me-1"></i> Nueva Venta

                    </asp:LinkButton>
                        <asp:Button ID="btnCerrar" runat="server" Text="Cerrar"  CssClass="btn btn-danger m-1" style="background-color:#ff4f00;" OnClick="btnCerrar_Click"/> 
                    </div>
                </div>


 




</div>


</div>
</div>





</asp:Content>
