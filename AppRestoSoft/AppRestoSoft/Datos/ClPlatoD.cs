using AppRestoSoft.Modelo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

            cmd.Parameters.AddWithValue("@nombre", plato.nombrePlato);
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


        public List<ClPlato> MtListarPlatos()
        {

            string consulta = $"select p.* from plato as p";
            ClPlato plato = new ClPlato();

            ClConexion oConexion = new ClConexion();
            List<ClPlato> lista = new List<ClPlato>();
            SqlConnection con = oConexion.MtAbrirConexion();

            SqlCommand cmd = new SqlCommand(consulta, con);
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClPlato platos = new ClPlato();
                lista.Add(platos);
                platos.idPlato = dataReader.GetInt32(0);
                platos.nombrePlato = dataReader.GetString(1);
                platos.descripcion = dataReader.GetString(2);
                platos.precio = dataReader.IsDBNull(3) ? 0 : dataReader.GetDecimal(3);
                platos.imagen = dataReader.IsDBNull(4) ? "/Vista/platos/NoImagen.png" : dataReader.GetString(4);
                platos.especial = dataReader.IsDBNull(5) ? false : dataReader.GetBoolean(5);
                platos.disponible = dataReader.IsDBNull(6) ? false : dataReader.GetBoolean(6);

            }

            dataReader.Close();
            oConexion.MtCerrarConexion();
            return lista;
        }

        public List<ClPlato> MtListarPlatosCategorias(int idPlatoCategoria)
        {
            List<ClPlato> listarPlatosCategorias = new List<ClPlato>();

            string consulta = "select * from plato where  idPlatoCategoria = @idPlatoCategoria";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPlatoCategoria", idPlatoCategoria);
            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                ClPlato platos = new ClPlato();
                listarPlatosCategorias.Add(platos);
                platos.idPlato = dataReader.GetInt32(0);
                platos.nombrePlato = dataReader.GetString(1);
                platos.descripcion = dataReader.GetString(2);
                platos.precio = dataReader.IsDBNull(3) ? 0 : dataReader.GetDecimal(3);
                platos.imagen = dataReader.IsDBNull(4) ? "/Vista/platos/NoImagen.png" : dataReader.GetString(4);
                platos.especial = dataReader.IsDBNull(5) ? false : dataReader.GetBoolean(5);
                platos.disponible = dataReader.IsDBNull(6) ? false : dataReader.GetBoolean(6);
            }
            dataReader.Close();
            oconex.MtCerrarConexion();
            return listarPlatosCategorias;
        }



        public List<ClPlato> MtListarPlatosEspeciales()
        {

            string consulta = $"select p.* from plato as p where especial = 1 ";
            ClPlato plato = new ClPlato();

            ClConexion oConexion = new ClConexion();
            List<ClPlato> lista = new List<ClPlato>();
            SqlConnection con = oConexion.MtAbrirConexion();

            SqlCommand cmd = new SqlCommand(consulta, con);
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClPlato platos = new ClPlato();
                lista.Add(platos);
                platos.idPlato = dataReader.GetInt32(0);
                platos.nombrePlato = dataReader.GetString(1);
                platos.descripcion = dataReader.GetString(2);
                platos.precio = dataReader.GetDecimal(3);
                platos.imagen = dataReader.GetString(4);
                platos.especial = dataReader.GetBoolean(5);
                platos.disponible = dataReader.GetBoolean(6);
                //platos.idPlatoCategoria = dataReader.GetInt32(7);

            }

            dataReader.Close();
            oConexion.MtCerrarConexion();
            return lista;
        }


        public int MtEditarPlato(ClPlato plato)
        {
            string consulta = $"update plato set nombre = @nombre,descripcion= @descripcion,precio= @precio,imagen= @imagen,estado= @estado,idPlatoCategoria= idPlatoCategoria,especial=@especial,disponible=@disponible";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", plato.nombrePlato);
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
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@nombre", plato.nombrePlato);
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
