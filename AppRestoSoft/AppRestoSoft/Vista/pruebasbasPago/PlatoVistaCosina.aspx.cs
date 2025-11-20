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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string plato = Request.QueryString["plato"];
                string cantidad = Request.QueryString["cantidad"];
                if (!string.IsNullOrEmpty(plato) && !string.IsNullOrEmpty(cantidad))
                {
                    lblResumen.Text = $"El plato solicitado es {plato} la cantidad es de <strong>{cantidad}</strong>.";
                }
                else
                {
                    lblResumen.Text = "No se recibió información del pedido.";
                }
            }

        }
    }
}