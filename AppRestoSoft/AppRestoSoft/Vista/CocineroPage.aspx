<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="CocineroPage.aspx.cs" Inherits="AppRestoSoft.Vista.CocineroPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css\stylesAdminPage.css" rel="stylesheet" />
    <title>Menu Cocinero</title>
    <link rel="icon" type="image/x-icon" href="Logo/iconCocinero.png" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="layout-container">


        <aside class="sidebar">
            <span class="sidebar-title">Cocinero</span>
            <div class="sidebar-menu">

                <div class="sidebar-button">
                    <asp:Button ID="btnCocina" runat="server" Text="Cocina" CssClass="btn-custom" OnClick="btnCocina_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnAsistencia" runat="server" Text="Asistencia" CssClass="btn-custom" OnClick="btnAsistencia_Click" />
                </div>
            </div>

        </aside>





        <main class="main-content">
            <h2>Bienvenido a panel de Mesero</h2>
            <p>Selecciona una opcion del menu para continuar.</p>
        </main>
        <main class="main-menuEditar">
        </main>
    </div>

</asp:Content>
