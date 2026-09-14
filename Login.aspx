<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Login.aspx.vb" Inherits="PROYECTOPPII.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>

/********************************************
            FONDO GENERAL
*********************************************/

.login-section{

    min-height:90vh;

    display:flex;

    align-items:center;

    justify-content:center;

    background:
    linear-gradient(
    135deg,
    #fff8ef 0%,
    #fff2dc 50%,
    #ffe3ba 100%);

    padding:40px;

}

/********************************************
            CARD LOGIN
*********************************************/

.login-card{

    width:100%;
    max-width:520px;

    border:none;

    border-radius:22px;

    overflow:hidden;

    background:#ffffff;

    box-shadow:
    0 20px 50px rgba(0,0,0,.18);

}

/********************************************
            CABECERA
*********************************************/

.login-header{

    background:
    linear-gradient(
    90deg,
    #111111,
    #2d2d2d);

    padding:35px;

    text-align:center;

}

.login-header img{

    width:95px;

    margin-bottom:15px;

}

.login-header h2{

    color:#ff4f00;

    font-weight:900;

    margin-bottom:8px;

    letter-spacing:.5px;

}

.login-header p{

    color:#dddddd;

    margin-bottom:0;

    font-size:16px;

}

/********************************************
            BODY
*********************************************/

.login-body{

    padding:35px;

}

/********************************************
            LABELS
*********************************************/

.lbl-login{

    font-weight:700;

    color:#333333;

}

/********************************************
            TEXTBOX
*********************************************/

.txt-login{

    height:50px;

    border-radius:10px;

    border:2px solid #ced4da;

    transition:.25s;

}

.txt-login:focus{

    border-color:#ff4f00;

    box-shadow:
    0 0 0 .15rem rgba(255,79,0,.20);

}

/********************************************
            DROPDOWN
*********************************************/

.ddl-login{

    height:50px;

    border-radius:10px;

    border:2px solid #ced4da;

}

/********************************************
            BOTON
*********************************************/

.btn-login{

    width:100%;

    height:55px;

    font-size:18px;

    font-weight:700;

    border:none;

    border-radius:12px;

    color:white;

    background:
    linear-gradient(
    135deg,
    #ff4f00,
    #ff7b2d);

    transition:.30s;

}

.btn-login:hover{

    transform:translateY(-2px);

    box-shadow:
    0 10px 25px rgba(255,79,0,.30);

}

/********************************************
            MENSAJE
*********************************************/

.lblMensaje{

    font-weight:700;

    text-align:center;

    display:block;

    margin-top:20px;

}

</style>

<div class="login-section">

<div class="login-card">

<div class="login-header">

<img src="imagenes/logo.png"
alt="Logo"/>

<h2>

TIGRE INSUMOS

</h2>

<p>

Sistema de Gestión Comercial

</p>

</div>

<div class="login-body">

    <div class="text-center mb-4">

        <h4 class="fw-bold">
            Iniciar Sesión
        </h4>

        <p class="text-muted">
            Ingrese sus credenciales para acceder al sistema.
        </p>

    </div>

    <!-- ==========================================
                USUARIO
    =========================================== -->

    <div class="mb-3">

        <asp:Label
            ID="lblUsuario"
            runat="server"
            Text="Usuario"
            CssClass="lbl-login mb-3">
        </asp:Label>

        <asp:TextBox
            ID="txtUsuario"
            runat="server"
            CssClass="form-control txt-login"
            placeholder="Ingrese su usuario">
        </asp:TextBox>

    </div>

    <!-- ==========================================
                CONTRASEÑA
    =========================================== -->

    <div class="mb-3">

        <asp:Label
           
            ID="lblPassword"
            runat="server"
            Text="Contraseña"
            CssClass="lbl-login mb-3">
        </asp:Label>

        <asp:TextBox
            ID="txtPassword"
            runat="server"
            CssClass="form-control txt-login"
            TextMode="Password"
            placeholder="Ingrese su contraseña">
        </asp:TextBox>

    </div>

    <!-- ==========================================
                    ROL
    =========================================== -->

    <div class="mb-3">

        <asp:Label
            ID="lblRol"
            runat="server"
            Text="Rol del Usuario"
            CssClass="lbl-login mb-3">
        </asp:Label>

        <asp:DropDownList
            ID="ddlRoles"
            runat="server"
            CssClass="form-select ddl-login">
        </asp:DropDownList>

    </div>



    <!-- ==========================================
                BOTON LOGIN
    =========================================== -->

    <div class="d-grid">

        <asp:Button
            ID="btnIngresar"
            runat="server"
            Text="Iniciar Sesión"
            CssClass="btn-login" />

    </div>

    <!-- ==========================================
                MENSAJES
    =========================================== -->

    <asp:Label
        ID="lblMensaje"
        runat="server"
        CssClass="lblMensaje text-danger">
    </asp:Label>

</div>

</div>

</div>




</asp:Content>
