using AppRestoSoft.Modelo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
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

            string consulta = "insert  into plato (nombrePlato,descripcion,precio,imagen,disponible,especial,idPlatoCategoria) values(@nombrePlato,@descripcion,@precio,@imagen,@disponible,@especial,@idPlatoCategoria)";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@nombrePlato", plato.nombrePlato);
            cmd.Parameters.AddWithValue("@descripcion", plato.descripcion);
            cmd.Parameters.AddWithValue("@precio", plato.precio);
            cmd.Parameters.AddWithValue("@imagen", plato.imagen);
            cmd.Parameters.AddWithValue("@disponible", plato.disponible);
            cmd.Parameters.AddWithValue("@especial", plato.especial);
            cmd.Parameters.AddWithValue("@idPlatoCategoria", plato.idPlatoCategoria);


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

            string consulta = $"select p.*,pc.platoCategoria from plato as p inner join platoCategoria as pc on p.idPlatoCategoria = pc.idPlatoCategoria ";
            ClPlato plato = new ClPlato();

            ClConexion oConexion = new ClConexion();
            List<ClPlato> lista = new List<ClPlato>();


            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClPlato platos = new ClPlato();
                lista.Add(platos);
                if (dataReader.IsDBNull(0))
                {
                    platos.idPlato = 0;
                }
                else
                {
                    platos.idPlato = dataReader.GetInt32(0);
                }

                if (dataReader.IsDBNull(1))
                {
                    platos.nombrePlato = "sin nombre";
                }
                else
                {
                    platos.nombrePlato = dataReader.GetString(1);
                }

                if (dataReader.IsDBNull(2))
                {
                    platos.descripcion = "sin descripcion";
                }
                else
                {
                    platos.descripcion = dataReader.GetString(2);
                }
                if (dataReader.IsDBNull(3))
                {
                    platos.precio = 0;
                }
                else
                {
                    platos.precio = dataReader.GetInt32(3);
                }
                if (dataReader.IsDBNull(4))
                {
                    platos.imagen = "/Vista/platos/NoImagen.png";
                }
                else
                {
                    platos.imagen = dataReader.GetString(4);
                }
                if (dataReader.IsDBNull(5))
                {
                    platos.especial = false;
                }
                else
                {
                    platos.especial = dataReader.GetBoolean(5);
                }
                if (dataReader.IsDBNull(6))
                {
                    platos.disponible = true;
                }
                else
                {
                    platos.disponible = dataReader.GetBoolean(6);
                }
                if (dataReader.IsDBNull(7))
                {
                    platos.idPlatoCategoria = 0;
                }
                else
                {
                    platos.idPlatoCategoria = dataReader.GetInt32(7);
                }
                if (dataReader.IsDBNull(8))
                {
                    platos.platoCategoria = "";
                }
                else
                {
                    platos.platoCategoria = dataReader.GetString(8);
                }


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
                platos.descripcion = dataReader.IsDBNull(2) ? "" : dataReader.GetString(2);
                platos.precio = dataReader.IsDBNull(3) ? 0 : dataReader.GetInt32(3);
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
                if (dataReader.IsDBNull(0))
                {
                    platos.idPlato = 0;
                }
                else
                {
                    platos.idPlato = dataReader.GetInt32(0);
                }

                if (dataReader.IsDBNull(1))
                {
                    platos.nombrePlato = "sin nombre";
                }
                else
                {
                    platos.nombrePlato = dataReader.GetString(1);
                }

                if (dataReader.IsDBNull(2))
                {
                    platos.descripcion = "sin descripcion";
                }
                else
                {
                    platos.descripcion = dataReader.GetString(2);
                }
                if (dataReader.IsDBNull(3))
                {
                    platos.precio = 10;
                }
                else
                {
                    platos.precio = dataReader.GetInt32(3);
                }
                if (dataReader.IsDBNull(4))
                {
                    platos.imagen = "/Vista/platos/NoImagen.png";
                }
                else
                {
                    platos.imagen = dataReader.GetString(4);
                }
                if (dataReader.IsDBNull(5))
                {
                    platos.especial = false;
                }
                else
                {
                    platos.especial = dataReader.GetBoolean(5);
                }
                if (dataReader.IsDBNull(6))
                {
                    platos.disponible = true;
                }
                else
                {
                    platos.disponible = dataReader.GetBoolean(6);
                }

            }

            dataReader.Close();
            oConexion.MtCerrarConexion();
            return lista;
        }


        public int MtEditarPlato(ClPlato plato)
        {
            string consulta = $"update plato set nombrePlato = @nombre,descripcion= @descripcion,precio= @precio,imagen= @imagen,especial=@especial,disponible=@disponible,idPlatoCategoria=@idPlatoCategoria where idplato= @idPlato";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPlato", plato.idPlato);
            cmd.Parameters.AddWithValue("@nombre", plato.nombrePlato);
            cmd.Parameters.AddWithValue("@descripcion", plato.descripcion);
            cmd.Parameters.AddWithValue("@precio", plato.precio);
            cmd.Parameters.AddWithValue("@imagen", plato.imagen);
            //cmd.Parameters.AddWithValue("@estado", plato.estado);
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
            string consulta = $"delete from plato where plato.idPlato=@idPlato ";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPlato", plato.idPlato);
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
