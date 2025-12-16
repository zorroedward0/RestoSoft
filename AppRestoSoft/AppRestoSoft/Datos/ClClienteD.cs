using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Identity;

namespace AppRestoSoft.Datos
{
    public class ClClienteD
    {
        public ClConexion oconex = new ClConexion();
        public ClCliente MtLogin(string user, string pass)
        {
            ClConexion oConexion = new ClConexion();
            ClCliente oCliente = null;

            string consulta = $"select *from cliente as c where c.email = @user";

            SqlCommand cmd = new SqlCommand(consulta, oConexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@user", user);

            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {
                string hashDatos = tblDatos.Rows[0]["contraseña"].ToString();
                var hashContraseña = new PasswordHasher<string>();
                var verificacion = hashContraseña.VerifyHashedPassword(null, hashDatos, pass);

                if (verificacion == PasswordVerificationResult.Success)
                {
                    oCliente = new ClCliente();
                    oCliente.idCliente = int.Parse(tblDatos.Rows[0]["idCliente"].ToString());
                    oCliente.nombre = tblDatos.Rows[0]["nombre"].ToString();
                    oCliente.apellido = tblDatos.Rows[0]["apellido"].ToString();
                    oCliente.telefono = tblDatos.Rows[0]["telefono"].ToString();
                    oCliente.email = tblDatos.Rows[0]["email"].ToString();

                    oCliente.contraseña = null;
                }


            }
            return oCliente;
        }
        public List<ClCliente> MtListarClientes()
        {
            List<ClCliente> listaClientes = new List<ClCliente>();


            string consulta = $"select * from cliente";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClCliente cliente = new ClCliente();
                listaClientes.Add(cliente);

                cliente.idCliente = dataReader.IsDBNull(0) ? 0 : dataReader.GetInt32(0);
                cliente.nombreC = $"{dataReader.GetString(1).ToString()} {dataReader.GetString(2).ToString()}";
                cliente.telefono = dataReader.IsDBNull(3) ? "" : dataReader.GetString(3);
               
            }

            dataReader.Close();
            oconex.MtCerrarConexion();

            return listaClientes;
        }

        public bool MtRegistro(ClCliente Registro)
        {
            ClConexion oConexion = new ClConexion();
            SqlConnection conexion = oConexion.MtAbrirConexion();

            var hashDatos = new PasswordHasher<string>();
            string hasContraseña = hashDatos.HashPassword(null, Registro.contraseña);

            string consulta = $"insert into cliente (nombre,apellido,telefono,email,contraseña) values (@nombre,@apellido,@telefono,@email,@contraseña)";

            SqlCommand registroDatos = new SqlCommand(consulta, conexion);
            registroDatos.Parameters.AddWithValue("@nombre", Registro.nombre);
            registroDatos.Parameters.AddWithValue("@apellido", Registro.apellido);
            registroDatos.Parameters.AddWithValue("@telefono", Registro.telefono);
            registroDatos.Parameters.AddWithValue("@email", Registro.email);
            registroDatos.Parameters.AddWithValue("@contraseña", hasContraseña);

            int registro = registroDatos.ExecuteNonQuery();

            return registro > 0;
        }

        public bool MtCambiarContraseña(int idCliente, string actual, string nueva)
        {
            ClConexion oConexion = new ClConexion();
            SqlConnection cn = oConexion.MtAbrirConexion();

            string consulta = "SELECT contraseña FROM cliente WHERE idCliente = @id";
            SqlCommand cmd = new SqlCommand(consulta, cn);
            cmd.Parameters.AddWithValue("@id", idCliente);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tbl = new DataTable();
            da.Fill(tbl);

            if (tbl.Rows.Count == 0)
                return false;

            string hashGuardado = tbl.Rows[0]["contraseña"].ToString();


            var hasher = new PasswordHasher<string>();
            var verificar = hasher.VerifyHashedPassword(null, hashGuardado, actual);

            if (verificar != PasswordVerificationResult.Success)
                return false;


            string nuevoHash = hasher.HashPassword(null, nueva);

            string actualizar = "UPDATE cliente SET contraseña = @nueva WHERE idCliente = @id";
            SqlCommand cmdUp = new SqlCommand(actualizar, cn);
            cmdUp.Parameters.AddWithValue("@nueva", nuevoHash);
            cmdUp.Parameters.AddWithValue("@id", idCliente);

            int filas = cmdUp.ExecuteNonQuery();

            return filas > 0;
        }

    }
}