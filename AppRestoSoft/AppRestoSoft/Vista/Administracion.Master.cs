using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class Administracion : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ClEmpleadoM emp = Session["UsuarioActual"] as ClEmpleadoM;

            if (emp != null)
            {
                lblNameUser.Text = emp.nombre;
                imgUser.ImageUrl = emp.foto;
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }
    }
}