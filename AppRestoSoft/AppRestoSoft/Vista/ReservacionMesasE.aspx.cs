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
    public partial class ReservacionMesasE : System.Web.UI.Page
    {
        private int idMesaE;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                idMesaE = Convert.ToInt32(Request.QueryString["id"]);
                hfMesaSeleccionadaE.Value = Request.QueryString["id"];
                txtFechaE.Text = Request.QueryString["fecha"];
                txtHoraE.Text = Request.QueryString["hora"];
                txtidReserva.Text = Request.QueryString["idReserva"];
                hfIdusuario.Value = Request.QueryString["idUsuario"];
                cargarMesasE();
            }
            if (txtidReserva.Text=="")
            {
                Response.Redirect("Principal.aspx");
            }

        }

        protected void btnSeleccionarM_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int idMesa = int.Parse(btn.CommandArgument);

            idMesaE = idMesa;
            hfMesaSeleccionadaS.Value = idMesa.ToString();

            cargarMesasE(); 
        }
        protected void btnEditarReserva_Click(object sender, EventArgs e)
        {


            string fecha = txtFechaE.Text ?? string.Empty;
            string hora = txtHoraE.Text ?? string.Empty;
            int idMesaS;
            if (hfMesaSeleccionadaS.Value == "")
            {
                idMesaS = Convert.ToInt32(hfMesaSeleccionadaE.Value);
            }
            else
            {
                idMesaS = Convert.ToInt32(hfMesaSeleccionadaS.Value);
            }

            ClReserva reserva = new ClReserva();
            reserva.fecha = fecha;
            reserva.hora = TimeSpan.Parse(hora);
            reserva.idMesa = idMesaS;
            reserva.idReserva = Convert.ToInt32(txtidReserva.Text);

            ClReservaL objReservaL = new ClReservaL();
            int reservado = objReservaL.MtEditarReservaL(reserva);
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
                string redirectUrl = MtRedireccionarAReservas();

                string script = @"Swal.fire({icon: 'error',title: 'Upss',text: 'No se a podido crear su reserva',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Upss", script, true);

            }
            else if (reservado > 0)
            {
                string redirectUrl = MtRedireccionarAReservas();

                string script = @"Swal.fire({icon: 'success',title: 'Felicidades',text: 'Se ha reservado correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
            }


        }
        protected void cargarMesasE()
        {
            ClMesaL oMesas = new ClMesaL();
            List<ClMesa> listaMesas = oMesas.MtListarMesasL();
            rptMesasE.DataSource = listaMesas;
            rptMesasE.DataBind();
        }
        protected void estadoMesas(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                ClMesa mesa = (ClMesa)e.Item.DataItem;
                string cssBase = "btn";
                string cssBaseW = "w-100";

                Button btnEstado = (Button)e.Item.FindControl("btnSeleccionarM");

                if (mesa.numeroMesa == idMesaE)
                {
                    btnEstado.Text = "Seleccionada";
                    btnEstado.CssClass = cssBase + " btn-selecionar-reserva-activo " + cssBaseW;
                }
                else
                {
                    btnEstado.Text = "Seleccionar";
                    btnEstado.CssClass = cssBase + " btn-selecionar-reserva " + cssBaseW;
                }
            }

        }
        protected string MtRedireccionarAReservas()
        {
            ClReservaL oReservaL = new ClReservaL();
            ClCliente oCliente = new ClCliente();
            oCliente = oReservaL.MtTraerClientePorReservaL(Convert.ToInt32(Request.QueryString["idReserva"]));
            string url = "ReservacionMesas.aspx?idUsuario=" + oCliente.idCliente + "&nombreUsuario=" + oCliente.nombre + "&apellidoUsuario=" + oCliente.apellido;
            return url;


        }
    }
}
