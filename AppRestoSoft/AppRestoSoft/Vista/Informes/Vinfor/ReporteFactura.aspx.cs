using AppRestoSoft.Logica;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista.Informes.Vinfor
{
    public partial class ReporteFactura : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReporte(0, 0);
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            int dia = 0;
            int mes = 0;

            int.TryParse(txtDia.Text, out dia);
            int.TryParse(txtMes.Text, out mes);

            CargarReporte(dia, mes);
        }

        private void CargarReporte(int dia, int mes)
        {
            ClReporteL reporte = new ClReporteL();
            DataTable dt = reporte.ListarFacturas(dia, mes);

            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Vista/Informes/Diseñador/ReporteFact.rdlc");
            ReportViewer1.LocalReport.DataSources.Clear();

            ReportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("DataSet1", dt));

            ReportViewer1.LocalReport.Refresh();
        }
    }
}