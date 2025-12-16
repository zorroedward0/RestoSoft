using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClMesa
    {
        public int idMesa {  get; set; }
        public int numeroMesa {  get; set; }
        public int capacidad { get; set; }
        public int estado {  get; set; }
        public string capacidadA { get; set; }
       

    }
}