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
            Response.Redirect("/Vista/Cosina/PlatoVistaCosina.aspx");
        }

        protected void btnEnviarInventario_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Vista/InventarioInsumos.aspx");
        }
    }
}