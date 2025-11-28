<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reporte.aspx.cs" Inherits="AppRestoSoft.Vista.Cosina.Reporte" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div>
            <asp:Label ID="Label1" runat="server" Text="Filtro"></asp:Label>

            <asp:DropDownList ID="ddlClientes" runat="server"></asp:DropDownList>

            <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" />
        </div>

        <br />

        <rsweb:ReportViewer
            ID="ReportViewer1"
            runat="server"
            Width="100%"
            Height="800px">
        </rsweb:ReportViewer>
    </form>
</body>
</html>
