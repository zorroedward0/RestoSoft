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
    public partial class ReporteCocina : System.Web.UI.Page
    {
        ClReporteL logica = new ClReporteL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarMesas();
                MostrarReporte(0);
            }
        }

        private void CargarMesas()
        {
            DataTable dt = logica.ListarMesas();

            ddlClientes.DataSource = dt;
            ddlClientes.DataTextField = "numeroMesa";
            ddlClientes.DataValueField = "idMesa";
            ddlClientes.DataBind();

            ddlClientes.Items.Insert(0, new ListItem("Todas las mesas", "0"));
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            int idMesa = int.Parse(ddlClientes.SelectedValue);
            MostrarReporte(idMesa);
        }

        private void MostrarReporte(int idMesa)
        {
            DataTable dt = logica.ListarVentas(idMesa);

            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Vista/Informes/Diseñador/ReportCocina.rdlc");
            ReportViewer1.LocalReport.Refresh();
        }
    }
}