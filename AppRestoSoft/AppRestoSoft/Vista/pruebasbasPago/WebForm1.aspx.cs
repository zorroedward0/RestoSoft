using AppRestoSoft.Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista.pruebabasPago
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void btnPago_Click(object sender, EventArgs e)
        {
            string metodoP = ddlMetodo.SelectedValue; ;
            string monto = txtMonto.Text;

            Pagocs  Logica = new Pagocs();
            string resultado = Logica.RegistroPago(metodoP, monto);

            Response.Write($"<script>alert('{resultado}');</script>");

        }
        protected void btnPlato_Click(object sender, EventArgs e)
        {
            string plato = ddlPlato.SelectedValue;
            string cantidad = txtCantidad.Text;

            if (string.IsNullOrEmpty(plato) || string.IsNullOrEmpty(cantidad))
            {
                Response.Write("<script>alert('Debe seleccionar un plato y una cantidad.');</script>");
                return;
            }

            Response.Redirect($"PlatoVistaCosina.aspx?plato={plato}&cantidad={cantidad}");
        }
        protected void btnActualizar_Click(object sender, EventArgs e)
        {

        }
    }
}