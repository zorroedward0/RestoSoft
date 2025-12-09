using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;

namespace gestionInventario.Datos
{
    public class ClInventarioDetalleD
    {
        private readonly ClConexion conexion = new ClConexion();

       
        public bool RegistrarMovimiento(ClInventarioDetalle det)
        {
            try
            {
                using (SqlConnection cn = conexion.MtAbrirConexion())
                {
                    string sql = @"INSERT INTO inventarioDetalle(idInventario, idInsumo, cantidad)
                               VALUES(@idInv, @idIns, @cant)";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@idInv", det.idInventario);
                    cmd.Parameters.AddWithValue("@idIns", det.idInsumo);
                    cmd.Parameters.AddWithValue("@cant", det.cantidad);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

       
        public void MtRegistrarDetalle(SqlConnection cn, SqlTransaction tx, ClInventarioDetalle det)
        {
            string sql = @"INSERT INTO inventarioDetalle(idInventario, idInsumo, cantidad)
                           VALUES(@idInv, @idIns, @cant)";

            using (SqlCommand cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@idInv", det.idInventario);
                cmd.Parameters.AddWithValue("@idIns", det.idInsumo);
                cmd.Parameters.AddWithValue("@cant", det.cantidad);
                cmd.ExecuteNonQuery();
            }
        }
    }
}