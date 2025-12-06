using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gestionInventario.Modelo
{
    public class ClInsumo
    {
        public int idInsumo {  get; set; }
        public string nombre { get; set; }
        public string unidadMedida { get; set; }
        public string cantidadActual { get; set; }
        public bool estado { get; set; }
        public int idProovedor { get; set; }
        public string nombreProovedor { get; set; }
        public string estadoTexto { get; set; }
    }
}