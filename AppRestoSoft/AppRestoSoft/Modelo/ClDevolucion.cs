using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClDevolucion
    {
        public DateTime fecha { get; set; }
        public string motivo { get; set; }
        public decimal montoDevolucion { get; set; }
        public int idPedido { get; set; }
    }
}