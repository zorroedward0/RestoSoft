<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReporteInsumos.aspx.cs" Inherits="AppRestoSoft.Vista.Informes.Vinfor.ReporteInsumos" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Reporte de Insumos</title>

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
            width: 250px;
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

            <h2>📋 Reporte de Insumos</h2>

            <div class="filter-box">
                <asp:Label ID="Label1" runat="server" Text="Filtrar por nombre de insumo:"></asp:Label>

                <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>

                <asp:Button ID="btnGenerar" runat="server" Text="Generar Reporte"
                    CssClass="btn" OnClick="btnGenerar_Click" />
            </div>

            <div class="report-container">
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="600px">
                </rsweb:ReportViewer>
            </div>

        </div>

    </form>
</body>
</h