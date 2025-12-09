<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="CambioPlato.aspx.cs" Inherits="AppRestoSoft.Vista.CambioPlato" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="carritoPosicion">
        <button type="button" class="btn btn-dark cartButton" onclick="abrirCarrito(); return false;">
            <i class="bi bi-cart3"></i>
            <span id="contadorCarrito" class="badge bg-danger cartBadge">0</span>
        </button>
    </div>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div class="botonesCategorias">
                <asp:Repeater ID="RptBotones" runat="server" OnItemCommand="Categorias">
                    <ItemTemplate>
                        <asp:Button runat="server"
                            Text='<%# Eval("platoCategoria") %>'
                            CssClass="btn botonCategoria"
                            CommandArgument='<%# Eval("idPlatoCategoria") %>'
                            CommandName="filtrarCategorias" />
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="gridPlatos">
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>

                        <div class="cardPlato cardFade">
                            <div class="card cardEstilo">

                                <asp:Image ID="img5" runat="server"
                                    ImageUrl='<%# Eval("imagen") %>'
                                    CssClass="imagenPlato" />

                                <div class="card-body">

                                    <h5 class="tituloPlato"><%# Eval("nombrePlato") %></h5>
                                    <p class="descripcionPlato"><%# Eval("descripcion") %></p>
                                    <p class="precioPlato">Precio: <%# Eval("precio", "{0:C}") %></p>

                                    <asp:Button ID="btnInscribirse" runat="server"
                                        Text="Cambiar"
                                        CssClass="btn btnAgregar"
                                        CommandArgument='<%# Eval("idPlato") %>'
                                        CommandName="Inscribir"
                                        OnClientClick="agregarAlCarrito(this); return true;"
                                        data-id='<%# Eval("idPlato") %>'
                                        data-nombre='<%# Eval("nombrePlato") %>'
                                        data-precio='<%# Eval("precio") %>'
                                        data-imagen='<%# Eval("imagen") %>' />

                                </div>

                            </div>
                        </div>

                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="modal fade" id="modalCarrito" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content modalCarrito">

                <div class="modal-header modalHeader">
                    <h5 class="modal-title">Carrito de Platos</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <div id="listaCarrito" class="table-responsive"></div>

                    <textarea id="txtMotivoCambio" class="form-control textareaModal" rows="3"
                        placeholder="Escribe aquí el motivo del Cambio..." runat="server"></textarea>

                </div>

                <div class="modal-footer modalFooter">
                    <h5 class="me-auto">Total: $<span id="totalCarrito">0</span></h5>

                    <asp:TextBox ID="valorTotalCarrito" runat="server"
                        ClientIDMode="Static" Style="display: none"></asp:TextBox>

                    <asp:Button ID="btnGenerarPedido" runat="server"
                        Text="Cambiar Plato" CssClass="btn btn-success"
                        OnClick="btnGenerarPedido_Click" />

                    <button type="button" class="btn btn-outline-light" data-bs-dismiss="modal">Cerrar</button>
                </div>

            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfIdPlatoAntiguo" runat="server" />
    <asp:HiddenField ID="hfIdDetallePedido" runat="server" />
    <asp:HiddenField ID="hfIdPedido" runat="server" />

    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="JsCarroPlatos/carritoJs.js"></script>
</asp:Content>
