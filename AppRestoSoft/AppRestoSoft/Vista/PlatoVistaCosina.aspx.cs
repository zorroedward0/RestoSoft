using AppRestoSoft.Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class PlatoVistaCosina : System.Web.UI.Page
    {
        ClPedidoCocinaL logica = new ClPedidoCocinaL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                rpPedidos.DataSource = logica.ListarPedidos();
                rpPedidos.DataBind();
            }
        }

        protected void rpPedidos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Detalles")
            {
                int idPedido = Convert.ToInt32(e.CommandArgument);
                rpDetalles.DataSource = logica.ListarDetalles(idPedido);
                rpDetalles.DataBind();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "abrir", "abrirModalDetalles();", true);
            }

            if (e.CommandName == "Preparar")
            {
                int idPedido = Convert.ToInt32(e.CommandArgument);

                logica.CambiarEstadoPedido(idPedido, "PREPARANDO");
                rpPedidos.DataSource = logica.ListarPedidos();
                rpPedidos.DataBind();
            }
            if (e.CommandName == "Recoger")
            {
                int idPedido = Convert.ToInt32(e.CommandArgument);

                logica.CambiarEstadoPedido(idPedido, "RECOGER");

                rpPedidos.DataSource = logica.ListarPedidos();
                rpPedidos.DataBind();
            }
        }
    }
}