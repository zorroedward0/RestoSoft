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
    public partial class ListaReservas : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
                CargarMesas();
                CargarReservas();
            }
        }

        private void CargarReservas()
        {
            ClReservaL objReserva = new ClReservaL();
            List<ClReserva> lista = objReserva.MtListarReservasLa();

            rptReservas.DataSource = lista;
            rptReservas.DataBind();
        }

        private void CargarClientes()
        {
            ClClienteL objCliente = new ClClienteL();
            var lista = objCliente.MtListarClientes();

            ddlCliente.DataSource = lista;
            ddlCliente.DataTextField = "nombreC";
            ddlCliente.DataValueField = "idCliente";
            ddlCliente.DataBind();
        }

        private void CargarMesas()
        {
            ClMesaL oMesas = new ClMesaL();
            List<ClMesa> listaMesas = oMesas.MtListarMesasLa();

            ddlMesa.DataSource = listaMesas;
            ddlMesa.DataTextField = "capacidadA";
            ddlMesa.DataValueField = "idMesa";

            ddlMesa.DataBind();
        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int idReserva = 0;
            int.TryParse(hfIdReserva.Value, out idReserva);

            string fecha = (txtFecha.Text);
            TimeSpan hora = TimeSpan.Parse(txtHora.Text);
            int idCliente = Convert.ToInt32(ddlCliente.SelectedValue);
            int idMesa = Convert.ToInt32(ddlMesa.SelectedValue);
            bool estado = Convert.ToBoolean(ddlEstadoC.SelectedValue);

            ClReserva reserva = new ClReserva();
            reserva.idReserva = idReserva;
            reserva.fecha = fecha;
            reserva.hora = hora;
            reserva.idCliente = idCliente;
            reserva.idMesa = idMesa;
            reserva.estado= estado;


            ClReservaL objReserva = new ClReservaL();

            
            int reservado= objReserva.MtEditarReservaLa(reserva);
            if (reservado == -1)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
                       "Swal.fire({ icon: 'warning', title: 'Upss', text: 'Ya existe una reserva con las mismas caracteristicas', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
            if (reservado == -3)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
                       "Swal.fire({ icon: 'warning', title: 'Upss', text: 'No se puede hacer una reserva con esas condiciones', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }

            else if (reservado == 0)
            {
                string redirectUrl = "ListaReservas.aspx";

                string script = @"Swal.fire({icon: 'error',title: 'Upss',text: 'No se a podido crear su reserva',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Upss", script, true);

            }
            else if (reservado > 0)
            {
                string redirectUrl = "ListaReservas.aspx";

                string script = @"Swal.fire({icon: 'success',title: 'Correcto',text: 'Se ha modificado la reserva correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
            }


            CargarReservas();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int idReserva = 0;
            int.TryParse(hfEliminar.Value, out idReserva);

            ClReservaL objReserva = new ClReservaL();
            int resultado = objReserva.MtEliminarReservaL(idReserva);
            if (resultado == 0)
            {
                string redirectUrl = "ListaReservas.aspx";

                string script = @"Swal.fire({icon: 'error',title: 'error',text: 'No se ha podido eliminar la reserva',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
            }
            else if (resultado>0)
            {
                string redirectUrl = "ListaReservas.aspx";

                string script = @"Swal.fire({icon: 'success',title: 'Correcto',text: 'Se ha eliminado la reserva correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
            }
                CargarReservas();

        }

        protected void btnCambiarE_Click(object sender, EventArgs e)
        {
            Button btnCambiar = (Button)sender;
            int idReserva = Convert.ToInt32(btnCambiar.CommandArgument);
            ClReservaL objReserva = new ClReservaL();
            objReserva.MtCambiarEstadoL(idReserva);

            CargarReservas();
        }
        protected void lkVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminPage.aspx");
        }
    }
}
