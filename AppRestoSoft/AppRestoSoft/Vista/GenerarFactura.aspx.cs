using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class GenerarFactura : System.Web.UI.Page
    {
        protected int idFactura;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["idFactura"] != null)
                {
                    idFactura = int.Parse(Request.QueryString["idFactura"]);
                    CargarFactura(idFactura);
                }
            }
        }


        private void CargarFactura(int idFactura)
        {
            ClFacturaD facturaDatos = new ClFacturaD();
            DataTable dt = facturaDatos.MtListarFactura(idFactura);

            if (dt.Rows.Count > 0)
            {

                lblIdPedido.Text = dt.Rows[0]["idPedido"].ToString();
                lblFecha.Text = dt.Rows[0]["fecha"].ToString();
                lblMetodoPago.Text = dt.Rows[0]["metodoPago"].ToString();
                lblEstado.Text = dt.Rows[0]["estado"].ToString();
                lblSubTotal.Text = dt.Rows[0]["total"].ToString();
                lblIva.Text = "Iva del 19%";

                double iva = 0.19;
                double subtotal = double.Parse(lblSubTotal.Text);

                double totales = subtotal * iva;
                double totalCompra = totales + subtotal;

                lblTotal.Text = totalCompra.ToString();





                rptPlatos.DataSource = dt;
                rptPlatos.DataBind();
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("PedidosMesas.aspx");
        }
    }
}