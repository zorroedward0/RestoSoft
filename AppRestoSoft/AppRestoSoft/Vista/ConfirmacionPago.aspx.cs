using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using Microsoft.AspNet.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class ConfirmacionPago : System.Web.UI.Page
    {


        public string refPayco = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idEmpleadoE"] != null)
            {
                refPayco = Request.QueryString["ref_payco"];

                if (!IsPostBack)
                {
                    string extra1 = Request.QueryString["extra1"];
                    if (!string.IsNullOrEmpty(extra1))
                    {
                        hfNumeroMesa.Value = extra1;
                    }
                }

                if (!Page.IsPostBack)
                {

                    lblReferencia.Text = refPayco;



                }



                if (!string.IsNullOrEmpty(refPayco))
                {
                    string mensaje = VerificarPago(refPayco);
                    ltMensaje.Text = "<p>" + mensaje + "</p>";

                }
                else
                {
                    ltMensaje.Text = "<p>No se recibió información del pago.</p>";
                }

                if (refPayco == null)
                {
                    return;
                }
                else
                {


                }
            }



        }






        private string VerificarPago(string refPayco)
        {
            try
            {
                using (var client = new System.Net.WebClient())
                {
                    string url = "https://secure.epayco.co/validation/v1/reference/" + refPayco;
                    string respuesta = client.DownloadString(url);

                    dynamic datos = Newtonsoft.Json.JsonConvert.DeserializeObject(respuesta);

                    string numeroMesa = datos.data.x_extra1;
                    hfNumeroMesa.Value = numeroMesa;

                    string estado = datos.data.x_respuesta;



                    if (estado == "Aceptada")
                    {


                        return "✅ Pago aprobado correctamente.";
                    }
                    else if (estado == "Rechazada")
                        return "❌ Pago rechazado.";
                    else
                        return "⏳ Pago en proceso o pendiente de verificación.";
                }


            }
            catch
            {
                return "Error al verificar el estado del pago.";
            }



        }
        private int MtObtnerId(string refPayco)
        {

            {
                using (var client = new System.Net.WebClient())
                {
                    string url = "https://secure.epayco.co/validation/v1/reference/" + refPayco;
                    string respuesta = client.DownloadString(url);

                    dynamic datos = Newtonsoft.Json.JsonConvert.DeserializeObject(respuesta);

                    string idUsuario = datos.data.x_id_invoice;

                    string texto = idUsuario;

                    string resultadot = texto.Substring(0, texto.Length - 3);
                    int resultado = int.Parse(resultadot);
                    return resultado;
                }
            }
        }
        protected void Click_Volver(object sender, EventArgs e)
        {
            if (int.TryParse(hfNumeroMesa.Value, out int numeroMesa))
            {
                ClMesasD oMesas = new ClMesasD();
                ClMesa oEstado = new ClMesa();

                oEstado.numeroMesa = numeroMesa;
                oEstado.estado = 1;

                ClPedidoD oPedidoD = new ClPedidoD();

                oPedidoD.MtCambiarEstadoPedidoPorMesa(numeroMesa, 6);

                oMesas.MtEstadoMesas(numeroMesa,1);
                var context = GlobalHost.ConnectionManager.GetHubContext<Hubs.MesaHub>();
                context.Clients.All.actualizarMesa(numeroMesa, oEstado.estado);
            }

            Response.Redirect("PedidosMesas.aspx");
        }

    }
}