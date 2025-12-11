using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class CambioPlato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idEmpleadoE"] != null)
                {
                    if (Request.QueryString["idDetallePedido"] != null)
                    {
                        hfIdDetallePedido.Value = Request.QueryString["idDetallePedido"];
                    }
                    if (Request.QueryString["idPlato"] != null)
                    {
                        hfIdPlatoAntiguo.Value = Request.QueryString["idPlato"];
                    }
                    if (Request.QueryString["idPedido"] != null)
                    {
                        hfIdPedido.Value = Request.QueryString["idPedido"];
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
            ClPedidoD oPedidoD = new ClPedidoD();

            int idPedido = int.Parse(hfIdPedido.Value);
            int idPlatoAntiguo = int.Parse(hfIdPlatoAntiguo.Value);
            int idDetallePedido = int.Parse(hfIdDetallePedido.Value);



            foreach (string key in Request.Form.Keys)
            {
                if (key.StartsWith("id_"))
                {
                    int idPlatoCambio = int.Parse(Request.Form[key]);
                    int cantidad = int.Parse(Request.Form["cantidad_" + idPlatoCambio]);
                    string nombre = Request.Form["nombre_" + idPlatoCambio];
                    string precio = Request.Form["precio_" + idPlatoCambio];
                    string subtotal = Request.Form["subtotal_" + idPlatoCambio];

                    oPedidoD.cambioPlatoPedido(idDetallePedido, txtMotivoCambio.Value, idPlatoAntiguo, idPlatoCambio);
                    DataTable dt = oPedidoD.MtObtenerPlatoPorDetalle(idDetallePedido);

                    if (dt.Rows.Count > 0)
                    {

                        int cantidadP = Convert.ToInt32(dt.Rows[0]["cantidad"]);


                        if (cantidadP >= 2)
                        {
                            oPedidoD.actualizarCantidadCambio(idDetallePedido);
                            
                        }
                        else if (cantidadP == 1)
                        {

                            oPedidoD.borrarPedidoAntiguo(idDetallePedido);
                        }
                    }
                    else
                    {

                        Response.Write("No se encontró el detalle del pedido.");
                    }
                    oPedidoD.cambioPlatoPedidoT(idPedido, idPlatoCambio);

                }
            }




        }


    }
}
