using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace asistenciaN.Modelo
{
    public class ClAsistenciaM
    {
        public int idAsistencia { get; set; }
        public string dia { get; set; }
        public TimeSpan horaLlegada { get; set; }
        public TimeSpan? horaSalida { get; set; }
        public int idEmpleado { get; set; }
    }
}