using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class ReservacionMesas : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                cargarMesas();
                hfIdusuario.Value = Request.QueryString["idUsuario"];
                string nombre = Request.QueryString["nombreUsuario"];
                string apellido = Request.QueryString["apellidoUsuario"];
                txtNombreUsuario.Text = nombre + " " + apellido;

            }
            if (hfIdusuario.Value == "")
            {
                Response.Redirect("Principal.aspx");
            }
            cargarReservas();
        }

        protected void cargarReservas()
        {
            if (hfIdusuario.Value == "" || hfIdusuario.Value == null)
            {
                Response.Redirect("Principal.aspx");
            }
            int idClientec = Convert.ToInt32(hfIdusuario.Value);
            ClReservaL oReserva = new ClReservaL();
            List<ClReserva> listaReservas = oReserva.MtListarReservasL(idClientec);
            rptReservas.DataSource = listaReservas;
            rptReservas.DataBind();
        }
        protected void cargarMesas()
        {
            ClMesaL oMesas = new ClMesaL();
            List<ClMesa> listaMesas = oMesas.MtListarMesasL();
            rptMesas.DataSource = listaMesas;
            rptMesas.DataBind();
        }


      
        protected void btnReservar_Click(object sender, EventArgs e)
        {

            int idCliente = Convert.ToInt32(Request.QueryString["idUsuario"]);
            string fecha = txtFecha.Text ?? string.Empty;
            string hora = txtHora.Text ?? string.Empty;
            int idMesaS;
            if (hfMesaSeleccionada.Value == "")
            {
                idMesaS = Convert.ToInt32(hfMesaSeleccionada.Value);
            }
            else
            {
                idMesaS = Convert.ToInt32(hfMesaSeleccionada.Value);
            }

            ClReserva reserva = new ClReserva();
            reserva.fecha = fecha;
            reserva.hora = TimeSpan.Parse(hora);
            reserva.idMesa = idMesaS;
            reserva.idCliente = idCliente;
            

            ClReservaL objReservaL = new ClReservaL();
            int reservado = objReservaL.MtRegistrarReservaL(reserva);
            if (reservado == -1)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
                       "Swal.fire({ icon: 'warning', title: 'Upss', text: 'Ya existe una reserva con las mismas caracteristicas', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);   
            }

            else if (reservado == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
                       "Swal.fire({ icon: 'error', title: 'Upss', text: 'No se a podido crear su reserva', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
            else if (reservado > 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades",
                        "Swal.fire({ icon: 'success', title: 'Felicidades', text: 'Se ha reservado correctamente', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
            else if(reservado==-3) {ClientScript.RegisterStartupScript(this.GetType(), "Upss",
                        "Swal.fire({ icon: 'warning', title: 'Upss', text: 'No se pude realizar una reserva con esas condiciones.', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
        }
        cargarReservas();

        }



        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            Button btnEliminar = (Button)sender;

            ClReservaL oReserva = new ClReservaL();
            ClMesa oEstado = new ClMesa();

            ScriptManager.RegisterStartupScript(
this,
this.GetType(),
"SwalSuccess",
"Swal.fire({icon:'success', title:'Operación exitosa', text:'informacion actualizada Corectamente', confirmButtonText:'Aceptar'});",
true
);

            int idReserva = 0;
            int.TryParse(hdIdEliminarE.Value, out idReserva);


            oReserva.MtEliminarReservaL(idReserva);

            cargarReservas();

        }
    }
}