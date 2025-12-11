using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class TipoPagos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idEmpleadoE"] != null)
            {
                if (!IsPostBack)
                {

                    int numeroMesa;
                    if (int.TryParse(Request.QueryString["mesa"], out numeroMesa))
                    {
                        hfNumeroMesa.Value = numeroMesa.ToString();

                        if (Request.QueryString["total"] != null)
                        {
                            hdnValorTotal.Value = Request.QueryString["total"];
                            Total.Value = Request.QueryString["total"];
                        }

                        if (Request.QueryString["idCliente"] != null)
                        {
                            IdCliente.Value = Request.QueryString["idCliente"];
                        }

                        if (Request.QueryString["idPedido"] != null)
                        {
                            hfIdPedido.Value = Request.QueryString["idPedido"];
                        }
                    }


                    labelTotal.InnerText = hdnValorTotal.Value;
                    LabelTotal2.InnerText = hdnValorTotal.Value;


                }
            }

        }

        protected void btnGenerarFactura_Click(object sender, EventArgs e)
        {

            ClFacturaD oFacturaD = new ClFacturaD();
            ClPedidoD oPedidoD = new ClPedidoD();
            ClMesasD oMesasD = new ClMesasD();
            ClMesa oMesas = new ClMesa();

            DateTime fecha = DateTime.Now;
            int idPedido = Convert.ToInt32(hfIdPedido.Value);
            decimal total = Convert.ToDecimal(Total.Value);
            string metodoPago = "Efectivo";
            string estado = "Cancelado";

            int idFactura = oFacturaD.MtCrearFactura(fecha, total, metodoPago, estado, idPedido);
            int idMesa = Convert.ToInt32(hfNumeroMesa.Value);

            oPedidoD.MtCambiadoEstadoPedido(6, idPedido);

            oMesasD.MtEstadoMesas(idMesa, 1);


            Response.Redirect("GenerarFactura.aspx?idFactura=" + idFactura);
        }


    }
}