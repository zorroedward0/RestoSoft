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
        public int idEmpleado = 1;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idEmpleadoE"] != null)
            {
                idEmpleado = Convert.ToInt32(Session["idEmpleadoE"]);
            }
            if (Session["idEmpleadoE"] == null)
            {
                string redirectUrl = "Principal.aspx";

                string script = @"Swal.fire({icon: 'error',title: 'Error',text: 'No se puede accerder a la pagina si no hay una sesion Activa',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Error", script, true);
            }



        }
        protected void Click_inicioPedido(object sender, EventArgs e)
        {

            Response.Redirect("PedidosMesas.aspx");
        }
        protected void Click_PaginaInicio(object sender, EventArgs e)
        {

            Response.Redirect("CocineroPage.aspx");
        }
    }
}