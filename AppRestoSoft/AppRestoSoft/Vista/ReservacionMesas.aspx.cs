using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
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
                txtNombreUsuario.Text = nombre +" "+ apellido;
            }
            cargarReservas();
        }
        protected void cargarReservas()
        {
            int idClientec = Convert.ToInt32(hfIdusuario.Value);
            ClReservaD oReserva = new ClReservaD();
            List<ClReserva> listaReservas = oReserva.MtListarReservas(idClientec);
            rptReservas.DataSource = listaReservas;
            rptReservas.DataBind();
        }
        protected void cargarMesas()
        {
            ClMesasD oMesas = new ClMesasD();
            List<ClMesa> listaMesas = oMesas.MtCargarMesas();
            rptMesas.DataSource = listaMesas;
            rptMesas.DataBind();
        }

        protected void btnReservar_Click(object sender, EventArgs e)
        {



            int idClientec = Convert.ToInt32(hfIdusuario.Value);
            string fecha = txtFecha.Text;
            string hora = txtHora.Text;
            ClReserva reserva = new ClReserva();
            string mesa = hfMesaSeleccionada.Value;
            reserva.idMesa = Convert.ToInt32(mesa);
            reserva.idCliente = idClientec;
            reserva.fecha = Convert.ToDateTime(fecha);
            reserva.hora = TimeSpan.Parse(hora);

            ClReservaD oReserva = new ClReservaD();
            oReserva.MtRegistrarReserva(reserva);

            string script = @"Swal.fire({
                icon: 'success',
                title: 'Se ha creado la reserva correctamente',
                showConfirmButton: false,
                timer: 1000
                }).then(() => {
                var modal = bootstrap.Modal.getInstance(document.getElementById('login'));
                if (modal) modal.hide();
});";
            ScriptManager.RegisterStartupScript(this, GetType(), "LoginExitoso", script, true);


        }


    }
}