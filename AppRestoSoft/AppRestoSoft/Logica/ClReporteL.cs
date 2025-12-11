using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

        //Metodos para reporte de asistencia de empleados
        public DataTable ListarHorarios(string nombre)
        {
            return datos.ObtenerHorarios(nombre);
        }
        //Metodos para reporte de facturas
        public DataTable ListarFacturas(int dia, int mes)
        {
            return datos.ObtenerFacturas(dia, mes);
        }
        //Metodo para sacar los insumos
        public DataTable ListarInsumos(string nombre)
        {
            return datos.ObtenerInsumos(nombre);
        }
    }
}