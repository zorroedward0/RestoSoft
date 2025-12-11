<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReporteFactura.aspx.cs" Inherits="AppRestoSoft.Vista.Informes.Vinfor.ReporteFactura" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms"
    Namespace="Microsoft.Reporting.WebForms"
    TagPrefix="rsweb" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Reporte de Facturas</title>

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
            gap: 10px;
            margin-bottom: 25px;
            background: #eef1f5;
            padding: 15px;
            border-radius: 8px;
        }

        .filter-box label {
            font-weight: bold;
            color: #333;
        }

        .filter-box input[type="text"] {
            padding: 8px 12px;
            border: 1px solid #ccc;
            border-radius: 6px;
            width: 80px;
            font-size: 14px;
        }

        .btn {
            background: #28a745;
            color: #fff;
            padding: 8px 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            transition: 0.2s;
        }

        .btn:hover {
            background: #1e7e34;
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

            <h2>📄 Reporte de Facturas por Día y Mes</h2>

            <div class="filter-box">

                <asp:Label Text="Día:" runat="server" />
                <asp:TextBox ID="txtDia" runat="server"></asp:TextBox>

                <asp:Label Text="Mes:" runat="server" />
                <asp:TextBox ID="txtMes" runat="server"></asp:TextBox>

                <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn"
                    OnClick="btnFiltrar_Click" />

            </div>

            <div class="report-container">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server"
                    Width="100%" Height="700px" />
            </div>

        </div>

    </form>
</body>
</html>