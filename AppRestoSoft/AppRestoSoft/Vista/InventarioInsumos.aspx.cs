using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using gestionInventario.Datos;
using gestionInventario.Logica;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace gestionInventario.Vista
{
    public partial class InventarioInsumos : System.Web.UI.Page
    {
        ClInsumoL oInsumoL = new ClInsumoL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                cargarInsumos();

                DataTable dtProveedores = ObtenerProveedores();
                ddlProveedorEntrada.DataSource = dtProveedores;
                ddlProveedorEntrada.DataTextField = "nombre";
                ddlProveedorEntrada.DataValueField = "idProovedor";
                ddlProveedorEntrada.DataBind();

                ddlProveedorEntrada.Items.Insert(0, new ListItem("Seleccione un proveedor", ""));

                DataTable dtProveedoresEditar = ObtenerProveedores();
                ddlInsumoEditar.DataSource = dtProveedoresEditar;
                ddlInsumoEditar.DataTextField = "nombre";
                ddlInsumoEditar.DataValueField = "idProovedor";
                ddlInsumoEditar.DataBind();

                ddlInsumoEditar.Items.Insert(0, new ListItem("Seleccione un proveedor", ""));





            }
        }
        protected string MostrarEstado(object estado)
        {
            if (estado == DBNull.Value) return " Disponible";
            return Convert.ToInt32(estado) == 1 ? "Disponible" : "No disponible";
        }

        private DataTable ObtenerProveedores()
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = "SELECT idProovedor,nombre FROM proovedor";
            SqlDataAdapter da = new SqlDataAdapter(query, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConex.MtCerrarConexion();
            return dt;
        }



        public void cargarInsumos()
        {
            DataTable dt = oInsumoL.MtListarInsumos();

            if (dt != null)
            {
                rptInsumos.DataSource = dt;
                rptInsumos.DataBind();
            }

        }


        protected void btnConfirmarEntrada_Click(object sender, EventArgs e)
        {
            int cantidad = int.Parse(txtCantidadEntrada.Text);
            string nombreInsumo = txtNombreEntrada.Text;
            string UnidadMedida = txtUnidadEntrada.Text;
            bool estado = false;
            bool.TryParse(ddlEstado.SelectedValue, out estado);


            int proveedor = Convert.ToInt32(ddlProveedorEntrada.SelectedValue);
            ClInsumo objInsumo = new ClInsumo();
            objInsumo.cantidadActual = cantidad.ToString();
            objInsumo.unidadMedida = UnidadMedida;
            objInsumo.nombre = nombreInsumo;
            objInsumo.idProovedor = proveedor;
            objInsumo.estado = estado;


            bool resultado = oInsumoL.MtEntrarInsumo(objInsumo);

            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                $"alert('{resultado}');", true);

            cargarInsumos();
        }


        protected void btnConfirmarSalida_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfIdInsumoSalida.Value);

            ClInsumoL obj = new ClInsumoL();

            bool eliminado = obj.MtSacarInsumo(id);

            if (eliminado)
            {

            }

            cargarInsumos();
        }


        protected void btnConfirmarAjuste_Click(object sender, EventArgs e)
        {
            int idInsumo = int.Parse(hfIdInsumoAjuste.Value);
            string nombre = txtNombreAjuste.Text;
            string unidadMedida = txtUnidadAjuste.Text;
            string cantidadActual = txtNuevoStock.Text;
            bool estado = txtEstadoAjuste.SelectedValue == "true";
            int idProovedor = Convert.ToInt32(ddlInsumoEditar.SelectedValue);



            string resultado = oInsumoL.MtAjustarInsumo(idInsumo, nombre, unidadMedida, cantidadActual, estado, idProovedor);

            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                $"alert('{resultado}');", true);

            cargarInsumos();
        }

      
    }
}
