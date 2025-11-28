<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="PedidoPlatos.aspx.cs" Inherits="AppRestoSoft.Vista.EstadoMesa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="carritoPosicion">
        <asp:Literal ID="litCarrito" runat="server">
        <button type="button" class="btn btn-dark position-relative" onclick="abrirCarrito(); return false;">
            <i class="bi bi-cart3"></i>
            <span id="contadorCarrito"
                  class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">
                0
            </span>
        </button>
        </asp:Literal>
    </div>




    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="categoriasContainer">
                <asp:Repeater ID="RptBotones" runat="server" OnItemCommand="Categorias">
                    <ItemTemplate>
                        <div class="posicionBotones">
                            <asp:Button runat="server"
                                Text='<%# Eval("platoCategoria") %>'
                                CssClass="btn btn-dark m-2 tamañoBoton"
                                CommandArgument='<%# Eval("idPlatoCategoria") %>'
                                CommandName="filtrarCategorias" />
                        </div>

                        <asp:Panel ID="Panel1" runat="server" Visible="false">
                            <div class="cardsContainer">
                                <asp:Repeater ID="rptPlatos" runat="server">
                                    <ItemTemplate>
                                        <div class="cardItem">
                                            <div class="card tamañoCard shadow-sm border-0 text-center">
                                                <asp:Image ID="img5" runat="server" ImageUrl='<%# Eval("imagen") %>' CssClass="rounded-3 imagenCard mb-1" />
                                                <div class="card-body p-1">
                                                    <h5 class="card-title fw-semibold mb-0" style="font-size: 14px;">
                                                        <%# Eval("nombrePlato") %>
                                                    </h5>
                                                    <p class="card-text  small mb-2"><%# Eval("descripcion") %></p>
                                                    <p class="card-text small mb-2">Precio: <%# Eval("precio", "{0:C}") %></p>
                                                    <asp:Button ID="btnInscribirse" runat="server" Text="Agregar"
                                                        CssClass="btn btn-dark text-white w-100 ms-auto d-flex align-items-center btnAgregarCarrito"
                                                        CommandName="Inscribir"
                                                        CommandArgument='<%# Eval("idPlato") %>'
                                                        OnClientClick="agregarAlCarrito(this); return true;"
                                                        data-id='<%# Eval("idPlato") %>'
                                                        data-nombre='<%# Eval("nombrePlato") %>'
                                                        data-precio='<%# Eval("precio") %>'
                                                        data-imagen='<%# Eval("imagen") ?? "placeholder.jpg" %>'/>

                                                </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </asp:Panel>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="modal fade" id="modalCarrito" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content bg-dark text-white">
                <div class="modal-header">
                    <h5 class="modal-title">🛒 Platos</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <div id="listaCarrito" class="table-responsive"></div>
                </div>

                <div class="modal-footer">
                    <h5 class="me-auto">Total: $<span id="totalCarrito">0</span></h5>
                    <asp:TextBox ID="valorTotalCarrito" runat="server"  name="valorTotalCarrito" ClientIDMode="Static" Style="display: none"></asp:TextBox>

                    <div class="text-end mt-3">
                        <asp:Button ID="btnGenerarPedido" runat="server" Text="GenerarPedido" CssClass="btn btn-success" OnClick="btnGenerarPedido_Click" />
                    </div>
                    <button type="button" class="btn btn-outline-light" data-bs-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <asp:Button ID="btnDisponible" class="btn btn-dark text-white" runat="server" Text="Cancelar" OnClick="Click_btnDisponible" />
    <asp:HiddenField ID="hfNumeroMesa" runat="server" />
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="JsCarroPlatos/carritoJs.js"></script>


</asp:Content>
