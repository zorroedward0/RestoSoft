using Microsoft.AspNet.SignalR;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;


namespace AppRestoSoft.Hubs
{
    public class MesaHub : Hub
    {
        public override Task OnConnected()
        {
            var qs = Context.QueryString;
            var idEmpleado = qs["idEmpleado"];
            if (!string.IsNullOrEmpty(idEmpleado))
            {
                Groups.Add(Context.ConnectionId, "emp_" + idEmpleado);
            }
            return base.OnConnected();
        }

        public void ActualizarMesa(int numeroMesa, int estado)
        {
            Clients.All.actualizarMesa(numeroMesa, estado);
        }

        public void NuevoPedido(int idPedido, int idMesa, string idEmpleado)
        {
            // si quieres notificar a todo el mundo
            Clients.All.nuevoPedido(idPedido, idMesa);
        }
    }
}
