using asistenciaN.Datos;
using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClEmpleadoL
    {
        public bool MtLogin (string empelado, string contraseña)
        {
            ClEmpleadoD oEmpleadoD = new ClEmpleadoD();
            ClEmpleado oDatos = oEmpleadoD.MtLogin(empelado, contraseña); 

            bool ingreso = false;

            if(oDatos != null)
            {
                ingreso = true;

                HttpContext.Current.Session["UsuarioLogueado"] = oDatos;
                HttpContext.Current.Session["nombre"] = oDatos.nombre;
                HttpContext.Current.Session["apellido"] = oDatos.apellido;
                HttpContext.Current.Session["documento"] = oDatos.documento;
                HttpContext.Current.Session["idEmpelado"] = oDatos.idEmpleado;
                HttpContext.Current.Session["email"] = oDatos.email;

            }
            return ingreso;

        }

    }
}