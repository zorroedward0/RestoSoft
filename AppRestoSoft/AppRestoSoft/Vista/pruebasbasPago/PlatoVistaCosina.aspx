<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlatoVistaCosina.aspx.cs" Inherits="AppRestoSoft.Vista.pruebabasPago.PuntoVistaCosina" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cocina - Pedidos</title>

    <style>
        body {
            background: #f2f2f2;
            font-family: Arial, Helvetica, sans-serif;
            margin: 0;
            padding: 20px;
        }

        h2 {
            text-align: center;
            color: #333;
            margin-bottom: 25px;
            font-size: 28px;
        }

        /* --- CONTENEDOR --- */
        .contenedor {
            background: #fff;
            padding: 25px;
            border-radius: 12px;
            max-width: 900px;
            margin: auto;
            box-shadow: 0px 4px 15px rgba(0,0,0,0.1);
        }

        /* --- GRIDVIEW --- */
        .gridview {
            width: 100%;
            border-collapse: collapse;
            overflow: hidden;
            border-radius: 10px;
        }

        .gridview th {
            background: #333;
            color: #fff;
            padding: 12px;
            font-size: 15px;
        }

        .gridview td {
            background: #fafafa;
            padding: 10px;
            text-align: center;
            border-bottom: 1px solid #ddd;
        }

        .gridview tr:hover td {
            background: #f0f0f0;
        }

        /* --- BOTONES --- */
        .btn-warning, .btn-success {
            padding: 8px 15px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            color: #fff;
            font-size: 14px;
            margin: 2px;
            transition: 0.2s;
        }

        .btn-warning {
            background: #f0ad4e;
        }

        .btn-warning:hover {
            background: #ed9c28;
        }

        .btn-success {
            background: #5cb85c;
        }

        .btn-success:hover {
            background: #449d44;
        }
    </style>

</head>
<body>

    <form id="form1" runat="server">

        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="contenedor">

            <asp:UpdatePanel ID="upCocina" runat="server">
                <ContentTemplate>

                    <h2>Pedidos en Cocina</h2>

                    <asp:GridView 
                        ID="gvCocina" 
                        runat="server" 
                        AutoGenerateColumns="false" 
                        CssClass="gridview"
                        OnRowCommand="gvCocina_RowCommand">

                        <Columns>

                            <asp:BoundField DataField="Mesa" HeaderText="Mesa" />
                            <asp:BoundField DataField="Plato" HeaderText="Plato" />
                            <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" />
                            <asp:BoundField DataField="Estado" HeaderText="Estado" />

                            <asp:TemplateField HeaderText="Acción">
                                <ItemTemplate>

                                    <asp:Button runat="server" Text="Preparar"
                                        CommandName="Preparar"
                                        CommandArgument='<%# Eval("idDetallePedido") %>'
                                        CssClass="btn-warning" />

                                    <asp:Button runat="server" Text="Listo"
                                        CommandName="Listo"
                                        CommandArgument='<%# Eval("idDetallePedido") %>'
                                        CssClass="btn-success" />

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                    <asp:Timer ID="tmActualizar" runat="server"
                        Interval="5000"
                        OnTick="tmActualizar_Tick" />

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>

    </form>
</body>
</html>
