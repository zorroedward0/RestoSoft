using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gestionInventario.Modelo
{
    public class ClInventarioDetalle
    {
        public int idInventarioDetalle {  get; set; }
        public decimal cantidad { get; set; }
        public string tipoMovimiento { get; set; }
        public int idInventario {  get; set; }
        public int idInsumo { get; set; }
    }
}