using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class PedidosMesas : System.Web.UI.Page
    {
        protected int idEmpleado = 1;


        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["idEmpleadoE"] != null)
            {
                idEmpleado = Convert.ToInt32(Session["idEmpleadoE"]);
            }
            else if (Request.QueryString["idEmpleadoE"] != null)
            {
                int tmp;
                if (int.TryParse(Request.QueryString["idEmpleadoE"], out tmp))
                {
                    idEmpleado = tmp;
                }
            }

            if (!IsPostBack)
            {
                if (Session["idEmpleadoE"] != null)
                {
                    cargarMesas();
                }
            }

        }

        protected void estadoMesas(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                ClMesa mesa = (ClMesa)e.Item.DataItem;

                Button btnEstado = (Button)e.Item.FindControl("btnEstado");
                Label lblEstado = (Label)e.Item.FindControl("lblEstado");

                if (mesa.estado == 1)
                {
                    lblEstado.Text = "DISPONIBLE";
                    btnEstado.Text = "Seleccionar";
                    btnEstado.Enabled = true;
                    lblEstado.CssClass = "EstadoDisponible";
                }
                else
                {
                    lblEstado.Text = "NO DISPONIBLE";
                    btnEstado.Text = "Ocupado";
                    btnEstado.Enabled = false;
                    lblEstado.CssClass = "EstadoNoDisponible";
                }
            }
        }

        protected void cargarMesas()
        {
            ClMesasD oMesas = new ClMesasD();
            List<ClMesa> listaMesas = oMesas.MtCargarMesas();
            RptMesas.DataSource = listaMesas;
            RptMesas.DataBind();
        }

        protected void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            int idPedido = 47;
            int nuevoEstado = 3;

            ClPedidoD oPedidoD = new ClPedidoD();
            if (oPedidoD.MtCambiadoEstadoPedido(nuevoEstado, idPedido))
            {
                var context = GlobalHost.ConnectionManager.GetHubContext<Hubs.MesaHub>();

                context.Clients.Group("emp_" + idEmpleado).nuevoPedido(idPedido, 1);
            }
        }


        [WebMethod]
        public static string GetNotificacionesPendientes(int idEmpleado)
        {

            ClPedidoD oPedidoD = new ClPedidoD();
            DataTable tabla = oPedidoD.MtNotificacionPedido(idEmpleado);

            var lista = new List<object>();
            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new
                {
                    idPedido = Convert.ToInt32(row["idPedido"]),
                    idMesa = Convert.ToInt32(row["idMesa"]),

                });
            }

            var js = new JavaScriptSerializer();
            return js.Serialize(lista);
        }

        protected void Click_btnEstado(object sender, EventArgs e)
        {
            Button btnSeleccinar = (Button)sender;
            int numeroMesa = int.Parse(btnSeleccinar.CommandArgument);
            Response.Redirect("PedidoPlatos.aspx?mesa=" + numeroMesa + "&idEmpleadoE=" + idEmpleado);
        }

        protected void btnExtra_Click(object sender, EventArgs e)
        {
            Button btnEstado = (Button)sender;
            int numeroMesa = int.Parse(btnEstado.CommandArgument);
            Response.Redirect("OpcionesMesas.aspx?mesa=" + numeroMesa + "&idEmpleadoE=" + idEmpleado);
        }

        [WebMethod]
        public static bool CambiarEstadoPedido(int idPedido, int nuevoEstado)
        {
            ClPedidoD oPedidoD = new ClPedidoD();
            return oPedidoD.MtCambiadoEstadoPedido(nuevoEstado, idPedido);
        }

    }
}
