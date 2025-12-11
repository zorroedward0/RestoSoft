using Microsoft.AspNetCore.Identity;
using System;
using System.Data;
using System.Data.SqlClient;

namespace AppRestoSoft.Datos
{
    public class ClRecuperacionD
    {

        //public bool GenerarToken(string correo, string dominio)
        //{
        //    ClConexion con = new ClConexion();
        //    SqlConnection cn = con.MtAbrirConexion();


        //    string consulta = "SELECT idCliente FROM cliente WHERE email = @correo";
        //    SqlCommand cmd = new SqlCommand(consulta, cn);
        //    cmd.Parameters.AddWithValue("@correo", correo);

        //    object result = cmd.ExecuteScalar();

        //    if (result == null)
        //    {
        //        con.MtCerrarConexion();
        //        return false;
        //    }

        //    int idCliente = Convert.ToInt32(result);

        //    string token = Guid.NewGuid().ToString();
        //    DateTime expiracion = DateTime.Now.AddMinutes(30);

        //    string update = @"UPDATE cliente 
        //                      SET tokenRecuperacion = @token,
        //                          tokenExpiracion = @exp 
        //                      WHERE idCliente = @id";

        //    SqlCommand cmd2 = new SqlCommand(update, cn);
        //    cmd2.Parameters.AddWithValue("@token", token);
        //    cmd2.Parameters.AddWithValue("@exp", expiracion);
        //    cmd2.Parameters.AddWithValue("@id", idCliente);

        //    cmd2.ExecuteNonQuery();
        //    con.MtCerrarConexion();


        //    string enlace = dominio + "/Vista/CambiarContraseña.aspx?token=" + token;

        //    ClCorreoD.EnviarCorreo(correo, "Recuperar contraseña",
        //        "Haz clic en el siguiente enlace para restablecer tu contraseña:\n\n" + enlace);

        //    return true;
        //}




        public bool GenerarToken(string correo, string dominio)
        {
            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();

            string consulta = "SELECT idCliente FROM cliente WHERE email = @correo";
            SqlCommand cmd = new SqlCommand(consulta, cn);
            cmd.Parameters.AddWithValue("@correo", correo);

            object result = cmd.ExecuteScalar();

            if (result == null)
            {
                con.MtCerrarConexion();
                return false;
            }

            int idCliente = Convert.ToInt32(result);

            string token = Guid.NewGuid().ToString();
            DateTime expiracion = DateTime.Now.AddMinutes(30);

            string update = @"UPDATE cliente 
                      SET tokenRecuperacion = @token,
                          tokenExpiracion = @exp 
                      WHERE idCliente = @id";

            SqlCommand cmd2 = new SqlCommand(update, cn);
            cmd2.Parameters.AddWithValue("@token", token);
            cmd2.Parameters.AddWithValue("@exp", expiracion);
            cmd2.Parameters.AddWithValue("@id", idCliente);

            cmd2.ExecuteNonQuery();
            con.MtCerrarConexion();

            string enlace = dominio + "/Vista/CambiarContraseña.aspx?token=" + token;

         
            string cuerpoHtml = @"
    <html>
    <body style='background-color:#000; color:#fff; font-family:Arial, sans-serif;'>
        <table style='width:100%;'>
            <tr>
                <td style='width:150px; vertical-align:top;'>
                    <img src='https://png.pngtree.com/png-vector/20190801/ourlarge/pngtree-vector-lock-icon-png-image_1638372.jpg' alt='Logo' style='width:150px; height:150px;' />
                </td>
                <td style='padding:20px;'>
                    <h2 style='color:#fff;'>Recuperar contraseña</h2>
                    <p>Hola, haz clic en el siguiente enlace para restablecer tu contraseña:</p>
                    <p><a href='" + enlace + @"' style='color:#1abc9c;'>Restablecer contraseña</a></p>
                    <p>Este enlace expirará en 30 minutos.</p>
                </td>
            </tr>
        </table>
    </body>
    </html>";

            ClCorreoD.EnviarCorreo(correo, "Recuperar contraseña", cuerpoHtml);

            return true;
        }




        public int ValidarToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return -1;

            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();

            string consulta = @"SELECT idCliente 
                                FROM cliente 
                                WHERE tokenRecuperacion = @token
                                  AND tokenExpiracion > GETDATE()";

            SqlCommand cmd = new SqlCommand(consulta, cn);
            cmd.Parameters.AddWithValue("@token", token);

            object result = cmd.ExecuteScalar();
            con.MtCerrarConexion();

            if (result == null)
                return -1;

            return Convert.ToInt32(result);
        }

        public int CambiarContraseña(int idCliente, string nuevaPass)
        {

            var hasher = new PasswordHasher<string>();
            string hash = hasher.HashPassword(null, nuevaPass);

            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();

            string update = @"UPDATE cliente
                              SET contraseña = @pass,
                                  tokenRecuperacion = NULL,
                                  tokenExpiracion = NULL
                              WHERE idCliente = @id";

            SqlCommand cmd = new SqlCommand(update, cn);
            cmd.Parameters.AddWithValue("@pass", hash);
            cmd.Parameters.AddWithValue("@id", idCliente);

            int filas = cmd.ExecuteNonQuery();
            if (filas > 0)
            {
                return 1;
            }
            else if (filas == 0 || filas < 0)
            {
                return 0;
            }

                con.MtCerrarConexion();

            return filas;
        }
    }
}