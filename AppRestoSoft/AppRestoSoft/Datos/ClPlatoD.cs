using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClPlatoD
    {
        public ClConexion oconex = new ClConexion();

        public int MtRegistrarPlato(ClPlato plato)
        {

            string consulta = "insert  into plato (nombre,descripcion,precio,imagen,idPlatoCategoria,disponible,especial) values(@nombre,@descripcion,@precio,@imagen,@idPlatoCategoria,@disponible,@especial)";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", plato.nombre);
            cmd.Parameters.AddWithValue("@descripcion", plato.descripcion);
            cmd.Parameters.AddWithValue("@precio", plato.precio);
            cmd.Parameters.AddWithValue("@imagen", plato.imagen);
            cmd.Parameters.AddWithValue("@idPlatoCategoria", plato.idPlatoCategoria);
            cmd.Parameters.AddWithValue("@disponible", plato.disponible);
            cmd.Parameters.AddWithValue("@especial", plato.especial);

            int resultado = cmd.ExecuteNonQuery();
            oconex.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else 
            {
            return 0;
            }

        }

        public ClPlato MtListarPlatos()
        {

            string consulta = $"select p.* from plato as p";
            ClPlato plato = new ClPlato();


            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oconex.MtAbrirConexion());

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {

                plato.idPlato = int.Parse(tblDatos.Rows[0]["idPlato"].ToString());
                plato.nombre = tblDatos.Rows[0]["nombre"].ToString();
                plato.precio = int.Parse(tblDatos.Rows[0]["precio"].ToString());
                plato.imagen = tblDatos.Rows[0]["imagen"].ToString();
                plato.precio = int.Parse(tblDatos.Rows[0]["precio"].ToString());
                plato.descripcion = tblDatos.Rows[0]["descripcion"].ToString();
                plato.disponible = Convert.ToBoolean(tblDatos.Rows[0]["disponible"].ToString());
                plato.idPlatoCategoria = int.Parse(tblDatos.Rows[0]["idPlatoCategoria"].ToString());
            }
            return plato;
        }



        public ClPlato MtListarPlatosEspeciales()
        {

            string consulta = $"select p.* from plato as p where especial = 1 ";
            ClPlato plato = new ClPlato();


            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oconex.MtAbrirConexion());

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {

                plato.idPlato = int.Parse(tblDatos.Rows[0]["idPlato"].ToString());
                plato.nombre = tblDatos.Rows[0]["nombre"].ToString();
                plato.precio = int.Parse(tblDatos.Rows[0]["precio"].ToString());
                plato.imagen = tblDatos.Rows[0]["imagen"].ToString();
                plato.precio = int.Parse(tblDatos.Rows[0]["precio"].ToString());
                plato.descripcion = tblDatos.Rows[0]["descripcion"].ToString();
                plato.disponible = Convert.ToBoolean(tblDatos.Rows[0]["disponible"].ToString());
                plato.idPlatoCategoria = int.Parse(tblDatos.Rows[0]["idPlatoCategoria"].ToString());
            }
            return plato;
        }


        public int MtEditarPlato(ClPlato plato)
        {
            string consulta = $"update plato set nombre = @nombre,descripcion= @descripcion,precio= @precio,imagen= @imagen,estado= @estado,idPlatoCategoria= idPlatoCategoria,especial=@especial,disponible=@disponible";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", plato.nombre);
            cmd.Parameters.AddWithValue("@descripcion", plato.descripcion);
            cmd.Parameters.AddWithValue("@precio", plato.precio);
            cmd.Parameters.AddWithValue("@imagen", plato.imagen);
            cmd.Parameters.AddWithValue("@estado", plato.estado);
            cmd.Parameters.AddWithValue("@idPlatoCategoria", plato.idPlatoCategoria);
            cmd.Parameters.AddWithValue("@especial", plato.especial);
            cmd.Parameters.AddWithValue("@disponible", plato.disponible);

            int resultado = cmd.ExecuteNonQuery();
            oconex.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }
        }


        public int MtEliminarPlato(ClPlato plato)
        {
            string consulta = $"delete from plato as p where p.nombre=@nombre ";
            SqlCommand cmd= new SqlCommand(consulta,oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@nombre",plato.nombre);
            int resultado = cmd.ExecuteNonQuery();
            oconex.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }
        }
       




    }
}