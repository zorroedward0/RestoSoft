using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClInventarioDetalle
    {
        public int idInventarioDetalle { get; set; }
        public string cantidad { get; set; }
        public int idInventario {  get; set; }
        public int idInsumo { get; set; }
    }
}