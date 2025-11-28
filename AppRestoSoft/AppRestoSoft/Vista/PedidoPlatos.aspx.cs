using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class EstadoMesa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["mesa"] != null)
                {
                    hfNumeroMesa.Value = Request.QueryString["mesa"];
                }
                cargarCategorias();
            }



        }
        protected void cargarCategorias()
        {
            ClPlatoCategoriaD categorias = new ClPlatoCategoriaD();
            List<ClPlatoCategoria> listCategorias = categorias.MtListarPlatoCategoria();
            RptBotones.DataSource = listCategorias;
            RptBotones.DataBind();
        }

        protected void Click_btnDisponible(object sender, EventArgs e)
        {
            int numeroMesa = int.Parse(hfNumeroMesa.Value);
            ClMesasD oMesas = new ClMesasD();
            ClMesa oEstado = new ClMesa();

            oEstado.numeroMesa = numeroMesa;
            oEstado.estado = 1;

            oMesas.MtEstadoMesas(oEstado);
        }
        protected void Categorias(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "filtrarCategorias")
            {
                int idPlatoCategoria = int.Parse(e.CommandArgument.ToString());

                Panel panel = e.Item.FindControl("Panel1") as Panel;

                if (panel != null)
                {
                    panel.Visible = !panel.Visible;
                }

                ClPlatoD platos = new ClPlatoD();
                List<ClPlato> listarPlatos = platos.MtListarPlatosCategorias(idPlatoCategoria);
                Repeater rpt = e.Item.FindControl("rptPlatos") as Repeater;

                if (rpt != null)
                {
                    rpt.DataSource = listarPlatos;
                    rpt.DataBind();
                }
            }

        }

        protected void btnGenerarPedido_Click(object sender, EventArgs e)
        {

            string totalP = valorTotalCarrito.Text;
            string valorLimpio = totalP.Replace(".", "");

            int idEmpleado = 1;
            int idCliente = 1;

            ClPedidoD oPedidoD = new ClPedidoD();

            int idPedido = oPedidoD.CrearPedido(idEmpleado, idCliente);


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

            }
            else
            {
                
            }



        }


    }
}