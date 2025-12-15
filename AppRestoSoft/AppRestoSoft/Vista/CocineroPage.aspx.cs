using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class CocineroPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void btnCocina_Click(object sender, EventArgs e)
        {
            Response.Redirect("PlatoVistaCosina.aspx");

        }
        protected void btnAsistencia_Click(object sender, EventArgs e)
        {
            Response.Redirect("asistencia.aspx");
        }
    }
}