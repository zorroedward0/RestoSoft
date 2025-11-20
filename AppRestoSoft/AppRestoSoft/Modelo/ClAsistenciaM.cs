using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace asistenciaN.Modelo
{
    public class ClAsistenciaM
    {
        public int idAsistencia { get; set; }
        public string fechaInicio { get; set; }
        public string fechaFin { get; set; }
        public int idEmpleado { get; set; }
    }
}