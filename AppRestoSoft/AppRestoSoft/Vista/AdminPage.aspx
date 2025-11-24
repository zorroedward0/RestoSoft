<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="AppRestoSoft.Vista.AdminPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="layout-container">
        <form runat="server">
            <aside class="sidebar">
                <span class="sidebar-title">AdminLTE 4</span>
                <div class="sidebar-menu">

                    <div class="sidebar-button">
                        <asp:Button ID="btnModificarMenu" runat="server" Text="Menu platos" CssClass="btn-custom" OnClick="btnModificarMenu_Click" />
                    </div>

                    <div class="sidebar-button">
                        <asp:Button ID="Button1" runat="server" Text="Funcion1" CssClass="btn-custom" OnClick="btnModificarMenu_Click" />
                    </div>

                    <div class="sidebar-button">
                        <asp:Button ID="Button2" runat="server" Text="Funcion2" CssClass="btn-custom" OnClick="btnModificarMenu_Click" />
                    </div>

                </div>
    </aside>


           

            </form>
         <main class="main-content">
             <h2>Welcome to the Admin Panel</h2>
             <p>Select an option from the sidebar to begin.</p>
         </main>
        <main class="main-menuEditar">

        </main>
    </div>

</asp:Content>
