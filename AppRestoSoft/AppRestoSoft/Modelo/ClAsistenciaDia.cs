using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClAsistenciaDia
    {
        public int idAsistenciaDia { get; set; }
        public string dia { get; set; }
        public TimeSpan  horaLlegada { get; set; }
        public TimeSpan horaSalida { get; set; }
        public int idAsistencia { get; set; }
    }
}