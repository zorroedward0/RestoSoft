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
    public partial class ReporteHora : System.Web.UI.Page
    {
        ClReporteL oNegocio = new ClReporteL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReporte("");
            }
        }

        protected void btnFiltrarHorarios_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            CargarReporte(nombre);
        }

        private void CargarReporte(string nombre)
        {
            DataTable tabla = oNegocio.ListarHorarios(nombre);

            ReportViewer1.Reset();
            ReportViewer1.ProcessingMode = ProcessingMode.Local;

            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Vista/Informes/Diseñador/ReporteHorari.rdlc");

            ReportDataSource rds = new ReportDataSource("DataSet1", tabla);

            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(rds);

            ReportViewer1.LocalReport.Refresh();
        }
    }
}