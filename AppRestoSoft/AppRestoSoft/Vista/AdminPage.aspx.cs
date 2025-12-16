using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class AdminPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnModificarMenu_Click(object sender, EventArgs e)
        {
            Response.Redirect("MenuPlatos.aspx");
        }

        protected void btnMesas_Click(object sender, EventArgs e)
        {
            Response.Redirect("PedidosMesas.aspx");

        }

        protected void btnAsistencia_Click(object sender, EventArgs e)
        {
            Response.Redirect("asistencia.aspx");
        }

        protected void btnEnviarCocina_Click(object sender, EventArgs e)
        {
            Response.Redirect("PlatoVistaCosina.aspx");
        }

        protected void btnEnviarInventario_Click(object sender, EventArgs e)
        {
            Response.Redirect("InventarioInsumos.aspx");
        }

        protected void btnRegitro_Click(object sender, EventArgs e)
        {
            Response.Redirect("registroEmpleado.aspx");

        }

        protected void btnMenuProovedores_Click(object sender, EventArgs e)
        {
            Response.Redirect("MenuProveedores.aspx");

        }

        protected void btnMenuInsumos_Click(object sender, EventArgs e)
        {
            Response.Redirect("InventarioInsumos.aspx");

        }

        protected void btnEditarEmpleado_Click(object sender, EventArgs e)
        {
            Response.Redirect("editarEmpleado.aspx");
        }

        protected void btnReporteCocina_Click(object sender, EventArgs e)
        {
            Response.Redirect("Informes/Vinfor/ReporteCocina.aspx");
        }

        protected void btnReporteFactura_Click(object sender, EventArgs e)
        {
            Response.Redirect("Informes/Vinfor/ReporteFactura.aspx");
        }

        protected void btnReporteAsistencia_Click(object sender, EventArgs e)
        {
            Response.Redirect("Informes/Vinfor/ReporteHora.aspx");
        }

        protected void btnReporteInsumos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Informes/Vinfor/ReporteInsumos.aspx");
        }

        protected void btnListaReservas_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListaReservas.aspx");
        }
    }
}