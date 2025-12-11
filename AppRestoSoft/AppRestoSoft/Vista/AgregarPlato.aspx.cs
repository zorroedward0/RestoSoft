using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class AgregarPlato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["idEmpleadoE"] != null)
                {
                    if (Request.QueryString["idPedido"] != null)
                    {
                        hfIdPedido.Value = Request.QueryString["idPedido"];
                    }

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

            int idPedido = int.Parse(hfIdPedido.Value);
            int numeroMesa = int.Parse(hfNumeroMesa.Value);

            ClPedidoD oPedidoD = new ClPedidoD();

            foreach (string key in Request.Form.Keys)
            {
                if (key.StartsWith("id_"))
                {
                    int idPlato = int.Parse(Request.Form[key]);
                    int cantidad = int.Parse(Request.Form["cantidad_" + idPlato]);
                    string nombre = Request.Form["nombre_" + idPlato];
                    string precio = Request.Form["precio_" + idPlato];
                    string subtotal = Request.Form["subtotal_" + idPlato];

                    oPedidoD.agregarPlatoPedido(idPlato, cantidad, idPedido);
                }
            }

            Response.Redirect("OpcionesMesas.aspx?mesa=" + numeroMesa);

        }


    }
}
