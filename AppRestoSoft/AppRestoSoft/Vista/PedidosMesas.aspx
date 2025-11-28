<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="PedidosMesas.aspx.cs" Inherits="AppRestoSoft.Vista.PedidosMesas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <div class="row">
            <asp:Repeater ID="RptMesas" runat="server" OnItemDataBound="estadoMesas">
                <ItemTemplate>
                    <div class="col-md-3 mb-4">
                        <div class="card h-100">
                            <h5 class="card-title">Numero Mesa:<%# Eval("numeroMesa") %></h5>
                            <asp:Image runat="server"
                                ImageUrl="~/Vista/Imagenes/mesas.png"
                                CssClass="card-img-top" />
                            <div class="card-body d-flex flex-column text-align-item-center">
                                <asp:Label ID="lblEstado" runat="server" Text=""></asp:Label>
                                <p class="card-text">Capacidad:<%# Eval("capacidad") %></p>
                                <asp:Button ID="btnEstado" class="btn btn-success" runat="server" Text="Seleccionar" OnClick="Click_btnEstado" CommandArgument='<%# Eval("numeroMesa") %>' />
                                <asp:Button ID="btnExtra" class="btn btn-secondary mt-2" runat="server" Text="Opciones Mesa" OnClick="btnExtra_Click" CommandArgument='<%# Eval("numeroMesa") %>' />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>

