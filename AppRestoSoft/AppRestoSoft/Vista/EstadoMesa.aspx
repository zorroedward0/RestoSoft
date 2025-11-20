<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="EstadoMesa.aspx.cs" Inherits="AppRestoSoft.Vista.EstadoMesa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Button ID="btnDisponible" class="btn btn-dark text-white" runat="server" Text="Disponible" OnClick="Click_btnDisponible"/>
    <asp:HiddenField ID="hfNumeroMesa" runat="server" />
</asp:Content>
