using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class EstadoMesa : System.Web.UI.Page
    {
        private int idEmpleado = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idEmpleadoE"] != null)
            {
                idEmpleado = Convert.ToInt32(Session["idEmpleadoE"]);

                if (!IsPostBack)
                {
                    if (Request.QueryString["mesa"] != null)
                    {
                        hfNumeroMesa.Value = Request.QueryString["mesa"];
                    }

                    cargarCategorias();
                }
            }


        }

        protected void cargarPlatos(int idCategoria)
        {
            ClPlatoD platos = new ClPlatoD();
            List<ClPlato> lista = platos.MtListarPlatosCategorias(idCategoria);

            Repeater1.DataSource = lista;
            Repeater1.DataBind();
        }

        protected void cargarCategorias()
        {
            ClPlatoCategoriaD categorias = new ClPlatoCategoriaD();
            List<ClPlatoCategoria> lista = categorias.MtListarPlatoCategoria();

            RptBotones.DataSource = lista;
            RptBotones.DataBind();
        }

        protected void Categorias(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "filtrarCategorias")
            {
                int idCategoria = Convert.ToInt32(e.CommandArgument);
                cargarPlatos(idCategoria);
            }
        }



        protected void btnGenerarPedido_Click(object sender, EventArgs e)
        {

            string totalP = valorTotalCarrito.Text;
            string valorLimpio = totalP.Replace(".", "");
 
            int idCliente = 1;

            ClPedidoD oPedidoD = new ClPedidoD();

           
            int idPedido = oPedidoD.CrearPedido(idEmpleado, idCliente, txtDetallePedido.Value);



            if (idPedido > 0)
            {
                ClMesasD oMesasD = new ClMesasD();

                int numeroMesa = int.Parse(hfNumeroMesa.Value);
                List<ClMesa> mesas = oMesasD.MtInfoEstadoMesas(numeroMesa);

                ClMesa mesa = mesas.FirstOrDefault();

                int idMesa = mesa.idMesa;


                oPedidoD.CrearPedidoMesa(idMesa, idPedido);


                foreach (string key in Request.Form.Keys)
                {
                    if (key.StartsWith("id_"))
                    {
                        int idPlato = int.Parse(Request.Form[key]);
                        int cantidad = int.Parse(Request.Form["cantidad_" + idPlato]);
                        string nombre = Request.Form["nombre_" + idPlato];
                        string precio = Request.Form["precio_" + idPlato];
                        string subtotal = Request.Form["subtotal_" + idPlato];

                        oPedidoD.CrearDetallePedido(idPedido, idPlato, cantidad);
                    }
                }
                ClMesasD oMesas = new ClMesasD();
                ClMesa oEstado = new ClMesa();
                oEstado.estado = 0;
                oEstado.numeroMesa = idMesa;
                oMesas.MtEstadoMesas(idMesa,0);
                var context = GlobalHost.ConnectionManager.GetHubContext<Hubs.MesaHub>();
                context.Clients.All.actualizarMesa(numeroMesa, oEstado.estado);

            }
            else
            {

            }



        }


    }
}