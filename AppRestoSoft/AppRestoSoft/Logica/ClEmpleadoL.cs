using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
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
                HttpContext.Current.Session["idEmpleado"] = oDatos.idEmpleado;
                HttpContext.Current.Session["email"] = oDatos.email;
                HttpContext.Current.Session["idRol"] = oDatos.idRol; 
                HttpContext.Current.Session["estado"] = oDatos.estado; 
                HttpContext.Current.Session["telefono"] = oDatos.telefono; 

            }
            return ingreso;

        }
        public List<ClRol> MtListarRol()
        {
            ClEmpleadoD oEmpleado = new ClEmpleadoD();
            return oEmpleado.MtListarRol();

        }
        public List<ClEmpleado> MtListarEmpleadoL(ClEmpleado empleado)
        {

            ClEmpleadoD objEmpleadoD = new ClEmpleadoD();
            List<ClEmpleado> listaEmpleado = objEmpleadoD.MtListarEmpleado();

            return listaEmpleado;


        }
        public bool MtRegistro (ClEmpleado objEmpleado)
        {
            ClEmpleadoD oEmpleadoD = new ClEmpleadoD(); 
            return oEmpleadoD.MtRegistro(objEmpleado);
        }
        public void MtEliminarEmpleadoL(ClEmpleado empleado)
        {
            ClEmpleado objEmpleado = new ClEmpleado();
            objEmpleado = empleado;
            ClEmpleadoD oEmpleadoD = new ClEmpleadoD();
            oEmpleadoD.MtEliminarEmpleado(objEmpleado);
        }
        public void MtEditarEmpleadoL(ClEmpleado empleado)
        {
            ClEmpleado objEmpleado = new ClEmpleado();
            objEmpleado = empleado;
            ClEmpleadoD oEpleadoD = new ClEmpleadoD();
            oEpleadoD.MtEditarEmpleado(objEmpleado);
        }

    }
}

