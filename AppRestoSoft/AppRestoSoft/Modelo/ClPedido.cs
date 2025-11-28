using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClPedido
    {
        public int idPedido { get; set; }
        public string estado { get; set; }
        public string observaciones { get; set; }
        public int idEmpleado { get; set; }
        public int idCliente { get; set; }
        public int idEstadoPedido { get; set; }
        public List<ClDetallePedido> Detalles { get; set; }

    }
}