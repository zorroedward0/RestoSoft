using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClPedidoL
    {

        ClPedidoD datos = new ClPedidoD();

        public int CrearPedido(int numeroMesa, string observaciones)
        {
            return datos.CrearPedido(numeroMesa, observaciones);
        }
        public void InsertarDetalle(int idPedido, int idPlato, int cantidad)
        {
            datos.InsertarDetalle(idPedido, idPlato, cantidad);
        }
        public List<ClPedidoCocina> ListarCocina()
        {
            return datos.ListarCocina();
        }
        public bool CambiarEstadoDetalle(int idDetalle, string estado)
        {
            return datos.CambiarEstadoDetalle(idDetalle, estado);
        }
    }
}