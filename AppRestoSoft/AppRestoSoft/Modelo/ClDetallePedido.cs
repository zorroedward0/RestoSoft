using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClDetallePedido
    {
        public int idDetallePedido { get; set; }
        public int idPedido { get; set; }
        public int idPlato { get; set; }
        public int cantidad { get; set; }
        public string nombrePlato { get; set; }



    }
}