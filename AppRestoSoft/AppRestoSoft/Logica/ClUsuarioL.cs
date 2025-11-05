using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClUsuarioL
    {
        public void MtVacio()
        {
            int num = 0;
            int num1 = num;
        }
        //se crea esta clase unicamente para que git detecte esta carpeta no usar 

        public bool MtLogin(string usuario, string contraseña)
        {
            ClClienteD oUsuarioD = new ClClienteD();
            ClCliente oDatos = oUsuarioD.MtLogin(usuario, contraseña);

            bool Ingreso = false;

            if (oDatos != null)
            {
                Ingreso = true;
                HttpContext.Current.Session["UsuarioLogueado"] = oDatos;
                HttpContext.Current.Session["nombre"] = oDatos.nombre;
                HttpContext.Current.Session["apellido"] = oDatos.apellido;
                HttpContext.Current.Session["idUsuario"] = oDatos.idCliente;
                HttpContext.Current.Session["correo"] = oDatos.email;
                HttpContext.Current.Session["contraseña"] = oDatos.contraseña;
            }
            return Ingreso;
        }
    }
}