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
            {
                CargarPedidosCocina();  
            }
        }

        protected void gvCocina_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            ClPedidoD pedidoD = new ClPedidoD();

            int idDetalle = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Preparar")
            {
                pedidoD.CambiarEstadoDetalle(idDetalle, "PREPARANDO");
            }
            else if (e.CommandName == "Listo")
            {
                pedidoD.CambiarEstadoDetalle(idDetalle, "LISTO");
            }

            CargarPedidosCocina(); 
        }
        private void CargarPedidosCocina()
        {
            ClPedidoD pedidoD = new ClPedidoD();
            gvCocina.DataSource = pedidoD.ListarCocina();
            gvCocina.DataBind();
        }

        protected void btnPreparar_Click(object sender, EventArgs e)
        {

        }

        protected void btnInforme_Click(object sender, EventArgs e)
        {
            Response.Redirect("Vista/Cosina/Reporte.aspx");
        }
    }

}