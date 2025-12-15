using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using gestionInventario.Logica;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    
    public partial class MenuProveedores : System.Web.UI.Page
    {
        ClProveedorD oListarProveedor = new ClProveedorD();
        protected void Page_Load(object sender, EventArgs e)
        {
            cargarProveedores();
            if (!IsPostBack) 
            {


            }

            traerProovedor();

        }



        protected void btnGuardarProveedor_Click(object sender, EventArgs e)
        {
            ClProveedorL oProveedorL = new ClProveedorL();
            string nombre = txtProveedorNombre.Text.Trim();
            string telefono = txtProveedorTelefono.Text.Trim();
            string email = txtProveedorEmail.Text.Trim();

            ClProovedor objProveedor = new ClProovedor();
            objProveedor.nombre = nombre;
            objProveedor.telefono = telefono;
            objProveedor.email = email;

            bool resultado = oProveedorL.MtRegistrarProveedor(objProveedor);

            ClientScript.RegisterStartupScript(this.GetType(), "msg",
                $"alert('Proveedor registrado: {resultado}');", true);
            if (resultado == true)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Hecho",
                     "Swal.fire({ icon: 'success', title: 'Hecho', text: 'Se ha registrado el proveedor', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
            else if (resultado == false)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Hecho",
     "Swal.fire({ icon: 'error', title: 'Error', text: 'No se ha registrado el proveedor', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }

            txtProveedorNombre.Text = "";
            txtProveedorTelefono.Text = "";
            txtProveedorEmail.Text = "";

            cargarProveedores();
        }


        protected void traerProovedor()
        {
            ClProveedorD oProovedorD = new ClProveedorD();

            List<ClProovedor> listaProovedor = oProovedorD.MtTraerProveedor();

        }

        protected void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdProovedorO.Text))
            {
                return;
            }

            int idProveedor;
            if (!int.TryParse(txtIdProovedorO.Text, out idProveedor))
            {
                return;
            }

            btnEditar_Click(sender, e);
            btnEliminar_Click(sender, e);

        }


        protected void btnEditar_Click(object sender, EventArgs e)
        {
            int idProveedor = Convert.ToInt32(txtIdProovedorO.Text);
            traerProovedor();
            ClProveedorD oProveedor = new ClProveedorD();
            ClProovedor ListaProveedorId = oProveedor.MtObtenerProveedorPorId(idProveedor);



            hfIdProveedorEditar.Value = (ListaProveedorId.idProovedor).ToString();
            txtEditarNombre.Text = ListaProveedorId.nombre;
            txtEditarTelefono.Text = ListaProveedorId.telefono;
            txtEditarEmail.Text = ListaProveedorId.email;
            cargarProveedores();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdProovedorO.Text))
            {
                lblMensaje.Text = "Debe ingresar un ID de proveedor.";
                return;
            }

            int idProveedor;
            if (!int.TryParse(txtIdProovedorO.Text, out idProveedor))
            {
                lblMensaje.Text = "El ID ingresado no es válido.";
                return;
            }

            ClProveedorD oProveedor = new ClProveedorD();
            ClProovedor proveedor = oProveedor.MtObtenerProveedorPorId(idProveedor);

            if (proveedor == null)
            {
                lblMensaje.Text = "No existe un proveedor con ese ID.";
                return;
            }

            hfIdProveedorEliminar.Value = proveedor.idProovedor.ToString();

            lblNombreProveedorEliminar.Text = proveedor.nombre;

            ScriptManager.RegisterStartupScript(this, GetType(), "Pop", "abrirModalEliminar();", true);
            cargarProveedores();
        }


        protected void btnActualizarProveedor_Click(object sender, EventArgs e)
        {

            int idProovedorEditar = Convert.ToInt32(hfIdProveedorEditar.Value);

            string nombreE = txtEditarNombre.Text;
            string telefonoE = txtEditarTelefono.Text;
            string emailE = txtEditarEmail.Text;

            ClProovedor oProveedor = new ClProovedor();
            oProveedor.idProovedor = idProovedorEditar;
            oProveedor.nombre = nombreE;
            oProveedor.telefono = telefonoE;
            oProveedor.email = emailE;

            ClProveedorD oProveedorD = new ClProveedorD();
            oProveedorD.MtEditarProveedor(oProveedor);
            cargarProveedores();
        }

        protected void btnEliminarProveedor_Click(object sender, EventArgs e)
        {
            int idProovedorELiminar = Convert.ToInt32(hfIdProveedorEliminar.Value);

            ClProveedorD oProveedorD = new ClProveedorD();
            oProveedorD.MtEliminarProveedor(idProovedorELiminar);
        }

        public void cargarProveedores()
        {
            DataTable dt = oListarProveedor.MtListarProveedores();

            if (dt != null)
            {
                rptProveedores.DataSource = dt;
                rptProveedores.DataBind();
            }

        }
        
    }
}