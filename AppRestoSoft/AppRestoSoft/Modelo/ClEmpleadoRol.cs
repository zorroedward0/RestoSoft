using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClEmpleadoRol
    {
        public int idEmpleadoRol { get; set; }
        public int idRol { get; set; }
        public int idEmpleado { get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFin { get; set; }
    }
}