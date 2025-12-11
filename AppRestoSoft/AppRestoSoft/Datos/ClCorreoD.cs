using System.Net;
using System.Net.Mail;

namespace AppRestoSoft.Datos
{
    public class ClCorreoD
    {
        //public static void EnviarCorreo(string destino, string asunto, string cuerpo)
        //{
        //    MailMessage msg = new MailMessage();
        //    msg.To.Add(destino);
        //    msg.Subject = asunto;
        //    msg.Body = cuerpo;
        //    msg.IsBodyHtml = false;

        //    msg.From = new MailAddress("LaGuaca@gmail.com");

        //    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        //    smtp.Credentials = new NetworkCredential("zorroedward0@gmail.com", "liuj ucxr sesd zcod");
        //    smtp.EnableSsl = true;

        //    smtp.Send(msg);
        //}

        public static void EnviarCorreo(string destino, string asunto, string cuerpo)
        {
            MailMessage msg = new MailMessage();
            msg.To.Add(destino);
            msg.Subject = asunto;
            msg.Body = cuerpo;
            msg.IsBodyHtml = true; // 🔥 Activar HTML

            msg.From = new MailAddress("zorroedward0@gmail.com", "La Guaca Soporte");


            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("zorroedward0@gmail.com", "liuj ucxr sesd zcod");
            smtp.EnableSsl = true;

            smtp.Send(msg);
        }
    }
}