using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClReserva
    {
        public int idReserva { get; set; }
        public string fecha { get; set; }
        public TimeSpan hora { get; set; }
        public int idCliente { get; set; }
        public int idMesa { get; set; }
        public int capacidad { get; set; }
        public string nombreC {  get; set; }
        public int numeroM {  get; set; }
        public bool estado {  get; set; }
        public string estadoA { get; set; }

    }
}