using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClPedidoCocina
    {
        public int idPedido { get; set; }
        public int idDetallePedido { get; set; }
        public string Mesa { get; set; }
        public string Plato { get; set; }
        public string Observaciones { get; set; }
        public string Estado { get; set; }
    }
}