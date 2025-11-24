using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista.pruebabasPago
{
    public partial class PuntoVistaCosina : System.Web.UI.Page
    {
        ClPedidoL logica = new ClPedidoL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarPedidos();
        }

        void CargarPedidos()
        {
            gvCocina.DataSource = logica.ListarCocina();
            gvCocina.DataBind();
        }

        protected void tmActualizar_Tick(object sender, EventArgs e)
        {
            CargarPedidos();
        }

        protected void gvCocina_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int idDetalle = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Preparar")
                logica.CambiarEstadoDetalle(idDetalle, "PREPARANDO");

            if (e.CommandName == "Listo")
                logica.CambiarEstadoDetalle(idDetalle, "LISTO");

            CargarPedidos();
        }
    }

}