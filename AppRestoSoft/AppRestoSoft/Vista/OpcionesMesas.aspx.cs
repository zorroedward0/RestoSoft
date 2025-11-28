using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class OpcionesMesas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            hfNumeroMesa.Value = Request.QueryString["mesa"];
            cargarPedidoMesa();

        }

        protected void btnPago_Click(object sender, EventArgs e)
        {
            ClPedidoD oPedidoD = new ClPedidoD();

            int numeroMesa = int.Parse(hfNumeroMesa.Value);
            int total = oPedidoD.MtObtenerTotalMesa(numeroMesa);

            hfTotalPago.Value = total.ToString();
            Response.Redirect("TipoPagos.aspx?total=" + hfTotalPago.Value + "&mesa=" + hfNumeroMesa.Value);
        }

        protected void cargarPedidoMesa()
        {
            int numeroMesa = int.Parse(hfNumeroMesa.Value);

            ClMesasD oMesasD = new ClMesasD();
            ClMesa mesa = oMesasD.MtInfoEstadoMesas(numeroMesa).FirstOrDefault();

            if (mesa == null) return;

            int idMesa = mesa.idMesa;

            ClPedidoD oPedidoD = new ClPedidoD();
            DataTable pedido = oPedidoD.MtObtenerPedidoCompletoPorMesa(idMesa);

            string estadoPedido = pedido.Rows[0]["estadoPedido"].ToString();

            if (estadoPedido == "Finalizado")
            {

            }
            else
            {
                if (pedido.Rows.Count > 0)
                {
                    lblEstadoMesa.Text = "Mesa Nº " + pedido.Rows[0]["numeroMesa"].ToString();

                    lblEstadoPedido.Text = "Estado: " + pedido.Rows[0]["estadoPedido"].ToString();

                    rptPlatos.DataSource = pedido;
                    rptPlatos.DataBind();

                }
            }

            




        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
            {
                ClMesasD oMesas = new ClMesasD();
                ClMesa oEstado = new ClMesa();

                oEstado.numeroMesa = numeroMesa;
                oEstado.estado = 1;

                oMesas.MtEstadoMesas(oEstado);
            }
        }
    }
}