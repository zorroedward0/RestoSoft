using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class OpcionesMesas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idEmpleadoE"] != null)
            {
                if (!IsPostBack)
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["mesa"]))
                    {
                        hfNumeroMesa.Value = Request.QueryString["mesa"];
                        cargarPedidoMesa();
                    }
                }
            }

        }


        protected void btnPago_Click(object sender, EventArgs e)
        {
            if (int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
            {
                ClMesasD oMesasD = new ClMesasD();
                var mesa = oMesasD.MtInfoEstadoMesas(numeroMesa).FirstOrDefault();

                if (mesa != null)
                {
                    ClPedidoD oPedidoD = new ClPedidoD();
                    int total = oPedidoD.MtObtenerTotalMesa(numeroMesa);

                    int idMesa = mesa.idMesa;

                    DataTable pedidoActivo = oPedidoD.MtObtenerPedidoActivoMesa(idMesa);

                    int idPedido = Convert.ToInt32(pedidoActivo.Rows[0]["idPedido"]);

                    hfTotalPago.Value = total.ToString();



                    Response.Redirect("TipoPagos.aspx?total=" + total + "&mesa=" + numeroMesa + "&idPedido=" + idPedido );
                }
            }
        }


        protected void cargarPedidoMesa()
        {
            if (!int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
                return;

            ClMesasD oMesasD = new ClMesasD();
            ClMesa mesa = oMesasD.MtInfoEstadoMesas(numeroMesa).FirstOrDefault();

            if (mesa == null)
            {
                lblEstadoMesa.Text = "Mesa Nº " + numeroMesa + " (No encontrada)";
                lblEstadoPedido.Text = "Estado: -";
                rptPlatos.DataSource = null;
                rptPlatos.DataBind();
                return;
            }

            int idMesa = mesa.idMesa;

            ClPedidoD oPedidoD = new ClPedidoD();


            DataTable pedidoActivo = oPedidoD.MtObtenerPedidoActivoMesa(idMesa);

            if (pedidoActivo.Rows.Count == 0)
            {
                lblEstadoMesa.Text = "Mesa Nº " + numeroMesa + " (Sin pedidos activos)";
                lblEstadoPedido.Text = "Estado: Sin pedido";
                rptPlatos.DataSource = null;
                rptPlatos.DataBind();
                return;
            }


            int idPedido = Convert.ToInt32(pedidoActivo.Rows[0]["idPedido"]);
            string estado = pedidoActivo.Rows[0]["estadoPedido"].ToString();

            lblEstadoMesa.Text = "Mesa Nº " + pedidoActivo.Rows[0]["numeroMesa"].ToString();
            lblEstadoPedido.Text = "Estado: " + estado;
            hfIdPedido.Value = idPedido.ToString();

            DataTable platosPedido = oPedidoD.MtObtenerPlatosPedido(idPedido);
            rptPlatos.DataSource = platosPedido;
            rptPlatos.DataBind();


            cargarDatosMesa();
        }

        public string noImagen(object img)
        {
            if (img == null || string.IsNullOrWhiteSpace(img.ToString()))
                return "platos/NoImagen.png";

            return img.ToString();
        }


        private void cargarDatosMesa()
        {
            int numeroMesa = Convert.ToInt32(hfNumeroMesa.Value);

            ClPedidoD oPedidoD = new ClPedidoD();
            int total = oPedidoD.MtObtenerTotalMesa(numeroMesa);

            hfTotalPago.Value = total.ToString();
            txtMontoDevolucion.Value = total.ToString();

            txtFechaDevolucion.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txtFechaDevolucion.Attributes["disabled"] = "disabled";
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            cargarDatosMesa();
        }


        protected void btnConfirmarD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
                return;

            int idPedido = Convert.ToInt32(hfIdPedido.Value);

            ClPedidoD oPedidoD = new ClPedidoD();
            int total = oPedidoD.MtObtenerTotalMesa(numeroMesa);

            oPedidoD.devolucionPedido(DateTime.Now, txtMotivoDevolucion.Value, total, idPedido);

            oPedidoD.MtCambiadoEstadoPedido(6, idPedido);

            ClMesasD oMesas = new ClMesasD();
            oMesas.MtEstadoMesas(numeroMesa, 1);

            cargarPedidoMesa();
        }

        protected void btnCambio_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            string arg = btn.CommandArgument;

            string[] valores = arg.Split('|');

            int idDetallePedido = int.Parse(valores[0]);
            int idPlato = int.Parse(valores[1]);
            int idPedido = int.Parse(valores[2]);

            Response.Redirect("CambioPlato.aspx?idDetallePedido=" + idDetallePedido + "&idPlato=" + idPlato + "&idPedido=" + idPedido);

        }

        protected void btnAgregarP_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
                return;

            ClMesasD oMesasD = new ClMesasD();
            ClMesa mesa = oMesasD.MtInfoEstadoMesas(numeroMesa).FirstOrDefault();

            if (mesa == null)
                return;

            int idMesa = mesa.idMesa;

            ClPedidoD oPedidoD = new ClPedidoD();
            DataTable pedidoActivo = oPedidoD.MtObtenerPedidoActivoMesa(idMesa);

            if (pedidoActivo.Rows.Count == 0)
            {

                return;
            }

            int idPedido = Convert.ToInt32(pedidoActivo.Rows[0]["idPedido"]);


            Response.Redirect("AgregarPlato.aspx?idPedido=" + idPedido + "&mesa=" + numeroMesa);
        }

    }
}
