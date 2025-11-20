using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class PedidoMesa : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Click_inicioPedido(object sender,EventArgs e)
        {
            Response.Redirect("PedidosMesas.aspx");
        }
    }
}