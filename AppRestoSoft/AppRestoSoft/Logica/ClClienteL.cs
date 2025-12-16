using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClClienteL
    {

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
        public List<ClCliente> MtListarClientes()
        {
            ClClienteD oUsuarioD = new ClClienteD();
            List<ClCliente> listaCliente = oUsuarioD.MtListarClientes();

        
            return listaCliente;
        }
    }
}