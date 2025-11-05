using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClClienteD
    {
        public ClCliente MtLogin(string user, string pass)
        {
            ClConexion oConexion = new ClConexion();
            ClCliente oCliente = null;

            string consulta = $"select *from cliente as c where c.email = '{user}' and c.contraseña = '{pass}'";


            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oConexion.MtAbrirConexion());

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {
                oCliente = new ClCliente();
                oCliente.idCliente = int.Parse(tblDatos.Rows[0]["idCliente"].ToString());
                oCliente.nombre = tblDatos.Rows[0]["nombre"].ToString();
                oCliente.apellido = tblDatos.Rows[0]["apellido"].ToString();
                oCliente.telefono = tblDatos.Rows[0]["telefono"].ToString();
                oCliente.email = tblDatos.Rows[0]["email"].ToString();
                oCliente.contraseña = tblDatos.Rows[0]["contraseña"].ToString() ;
            }
            return oCliente;
        }
        public bool MtRegistro(ClCliente Registro)
        {
            ClConexion oConexion = new ClConexion();
            SqlConnection conexion = oConexion.MtAbrirConexion();
            string consulta = $"insert into cliente (nombre,apellido,telefono,email,contraseña) values (@nombre,@apellido,@telefono,@email,@contraseña)";

            SqlCommand registroDatos = new SqlCommand(consulta,conexion);
            registroDatos.Parameters.AddWithValue("@nombre", Registro.nombre);
            registroDatos.Parameters.AddWithValue("@apellido", Registro.apellido);
            registroDatos.Parameters.AddWithValue("@telefono", Registro.telefono);
            registroDatos.Parameters.AddWithValue("@email", Registro.email);
            registroDatos.Parameters.AddWithValue("@contraseña", Registro.contraseña);

            int registro = registroDatos.ExecuteNonQuery();

            return registro > 0;
        }
    }
}