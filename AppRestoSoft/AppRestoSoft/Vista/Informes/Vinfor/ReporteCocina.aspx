<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReporteCocina.aspx.cs" Inherits="AppRestoSoft.Vista.Informes.Vinfor.ReporteCocina" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Reporte</title>

    <style>
        body {
            background: #f4f6f9;
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }

        .container {
            width: 95%;
            max-width: 1100px;
            margin: 30px auto;
            background: #fff;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 3px 10px rgba(0,0,0,0.1);
        }

        h2 {
            text-align: center;
            color: #333;
            margin-bottom: 25px;
        }

        .filter-box {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 25px;
            background: #eef1f5;
            padding: 15px;
            border-radius: 8px;
        }

        label {
            font-weight: bold;
            color: #333;
        }

        .filter-box select {
            padding: 8px 12px;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 14px;
        }

        .btn {
            background: #007bff;
            color: #fff;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            transition: 0.2s;
        }

        .btn:hover {
            background: #0056b3;
        }

        .report-container {
            margin-top: 20px;
        }
    </style>

</head>
<body>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="container">

            <h2>📊 Reporte General</h2>

            <div class="filter-box">

                <asp:Label ID="Label1" runat="server" Text="Filtro:" />

                <asp:DropDownList ID="ddlClientes" runat="server"></asp:DropDownList>

                <asp:Button ID="btnFiltrar" runat="server"
                            Text="Filtrar"
                            CssClass="btn"
                            OnClick="btnFiltrar_Click" />

            </div>

            <div class="report-container">
                <rsweb:ReportViewer
                    ID="ReportViewer1"
                    runat="server"
                    Width="100%"
                    Height="800px">
                </rsweb:ReportViewer>
            </div>

        </div>

    </form>

</body>
</html>
