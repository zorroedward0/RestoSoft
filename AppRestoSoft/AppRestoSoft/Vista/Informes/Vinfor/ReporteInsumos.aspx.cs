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
    public partial class ReporteInsumos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReporte("");
            }
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            string filtro = txtNombre.Text.Trim();
            CargarReporte(filtro);
        }

        private void CargarReporte(string nombre)
        {
            ClReporteL reporte = new ClReporteL();
            DataTable dt = reporte.ListarInsumos(nombre);

            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Vista/Informes/Diseñador/ImSumos.rdlc");

            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("DataSet1", dt));

            ReportViewer1.LocalReport.Refresh();
        }
    }
}