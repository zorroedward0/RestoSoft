using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClFactura
    {
        public DateTime fecha {  get; set; }
        public decimal total { get; set; }
        public string metodoPago { get; set; }
        public string estado { get; set; }
        public int idPedido { get; set; }
    }
}