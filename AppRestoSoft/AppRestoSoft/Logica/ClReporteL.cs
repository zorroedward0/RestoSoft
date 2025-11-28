using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClReporteL
    {
        ClReporteD datos = new ClReporteD();

        public DataTable ListarMesas()
        {
            return datos.ObtenerMesas();
        }

        public DataTable ListarVentas(int idMesa)
        {
            return datos.ObtenerVentas(idMesa);
        }
    }
}