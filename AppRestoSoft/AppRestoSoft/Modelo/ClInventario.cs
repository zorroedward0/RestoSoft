using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gestionInventario.Modelo
{
    public class ClInventario
    {
        public int idInventario {  get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
        public string observaciones { get; set; }
    }
}