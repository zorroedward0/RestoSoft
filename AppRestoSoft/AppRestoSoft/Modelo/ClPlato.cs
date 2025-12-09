using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClPlato
    {
        public int idPlato { get; set; }
        public string nombrePlato { get; set; }
        public string descripcion { get; set; }
        public int precio { get; set; }
        public string imagen { get; set; }
        public string estado { get; set; }
        public int idPlatoCategoria { get; set; }
        public bool especial { get; set; }
        public bool disponible { get; set; }
        public string platoCategoria { get; set; }

    }
}