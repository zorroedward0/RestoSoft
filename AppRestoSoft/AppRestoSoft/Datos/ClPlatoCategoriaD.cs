using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClPlatoCategoriaD
    {
        public ClConexion oconex = new ClConexion();
        public int MtregistrarPlatoCategoria(ClPlatoCategoria platoC)
        {
            string consulta = "insert  into platoCategoria (platoCategoria) values(@platoCategoria)";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@platoCategoria", platoC.platoCategoria);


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

        public int MtEditarPlatoCategoria(ClPlatoCategoria platoC)
        {
            string consulta = $"update plato set platoCategoria = @platoCategoria";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@platoCategoria", platoC.platoCategoria);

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
        public List<ClPlatoCategoria> MtListarPlatoCategoria()
        {
            List<ClPlatoCategoria> listarCategorias = new List<ClPlatoCategoria>();

            string consulta = $"select * from platoCategoria";
            


            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oconex.MtAbrirConexion());

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            foreach (DataRow recorrer in tblDatos.Rows)
            {
                ClPlatoCategoria platoC = new ClPlatoCategoria();
                platoC.idPlatoCategoria = int.Parse(recorrer["idPlatoCategoria"].ToString());
                platoC.platoCategoria = recorrer["platoCategoria"].ToString();

                listarCategorias.Add(platoC);
            }
            return listarCategorias;
        }

        public int MtEliminarPlatoCategoria(ClPlatoCategoria platoC)
        {
            string consulta = $"delete from platoCategoria as pc where pc.platoCategoria=@platoCategoria ";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@platoCategoria", platoC.platoCategoria);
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
