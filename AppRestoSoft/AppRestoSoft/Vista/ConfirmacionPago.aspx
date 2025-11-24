<%@ Page Title="Confirmación de Pago" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="ConfirmacionPago.aspx.cs" Inherits="AppRestoSoft.Vista.ConfirmacionPago" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card p-4 text-center shadow-lg rounded-4">
                    <div class="card-body">
                        <h2 class="mb-4">Confirmación de Pago</h2>
                        <div class="mb-3">
                            <i class="bi bi-hourglass-split fs-1 text-warning"></i>
                        </div>
                        <div class="fw-bold mb-3 fs-5">
                            <asp:Literal ID="ltMensaje" runat="server"></asp:Literal>
                        </div>
                        <div class="mb-3">
                            <strong>Referencia de pago:</strong>
                            <asp:Label ID="lblReferencia" runat="server" class="d-block"></asp:Label>
                        </div>
                        <div class="mt-4">
                            <asp:Button ID="btnVolver" runat="server" Text="Volver a Mesas" class="btn btn-primary btn-lg rounded-pill bi bi-arrow-left-circle me-2" onclick="Click_Volver"/>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hfNumeroMesa" runat="server" ClientIDMode="Static"/>
</asp:Content>
