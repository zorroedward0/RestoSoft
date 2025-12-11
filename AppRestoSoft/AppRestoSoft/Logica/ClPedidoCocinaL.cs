using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClPedidoCocinaL
    {
        ClPedidoCosinaD datos = new ClPedidoCosinaD();

        public List<ClPedidoCocina> ListarPedidos()
        {
            return datos.ListarPedidos();
        }

        public List<ClDetallePedido> ListarDetalles(int idPedido)
        {
            return datos.ListarDetalles(idPedido);
        }
        public void CambiarEstadoPedido(int idPedido, string nuevoEstado)
        {
            ClPedidoCosinaD datos = new ClPedidoCosinaD();
            datos.CambiarEstadoPedido(idPedido, nuevoEstado);
        }
    }
}