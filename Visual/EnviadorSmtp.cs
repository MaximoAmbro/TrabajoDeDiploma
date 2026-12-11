using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Negocio;

namespace Visual
{
    // Strategy opcional: solo se selecciona cuando las cinco variables están configuradas en el entorno del proceso
    // (tools\IniciarDemostracion.ps1 -CorreoReal las define solo para la aplicación que abre; la contraseña no se guarda).
    public sealed class EnviadorSmtp : IEnviadorCodigos
    {
        private static readonly string[] Variables = { "EVENTAURA_SMTP_HOST", "EVENTAURA_SMTP_PORT", "EVENTAURA_SMTP_USER", "EVENTAURA_SMTP_PASSWORD", "EVENTAURA_SMTP_FROM" };
        private static readonly CultureInfo Argentina = CultureInfo.GetCultureInfo("es-AR");
        internal const int EsperaMaximaMs = 15000;

        public static bool EstaConfigurado()
        {
            return Variables.All(nombre => !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(nombre)));
        }

        public static IEnviadorCodigos Seleccionar()
        {
            return EstaConfigurado() ? (IEnviadorCodigos)new EnviadorSmtp() : new EnviadorSimulado();
        }

        public void Enviar(string correo, string proposito, string codigo, DateTime venceEl)
        {
            if (proposito == "TelefonoOrg")
                throw new InvalidOperationException("El teléfono requiere un canal SMS; el envío SMTP solo admite direcciones de correo.");
            string host = Environment.GetEnvironmentVariable("EVENTAURA_SMTP_HOST");
            string puerto = Environment.GetEnvironmentVariable("EVENTAURA_SMTP_PORT");
            string usuario = Environment.GetEnvironmentVariable("EVENTAURA_SMTP_USER");
            string clave = Environment.GetEnvironmentVariable("EVENTAURA_SMTP_PASSWORD");
            string remitente = Environment.GetEnvironmentVariable("EVENTAURA_SMTP_FROM");
            int numeroPuerto;
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(puerto) ||
                string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave) ||
                string.IsNullOrWhiteSpace(remitente) || !int.TryParse(puerto, out numeroPuerto))
                throw new InvalidOperationException("El envío SMTP no está configurado. Definí EVENTAURA_SMTP_HOST, EVENTAURA_SMTP_PORT, EVENTAURA_SMTP_USER, EVENTAURA_SMTP_PASSWORD y EVENTAURA_SMTP_FROM en el entorno del proceso.");

            try
            {
                using (var mensaje = Armar(remitente, correo, proposito, codigo, venceEl))
                using (var cliente = new SmtpClient(host, numeroPuerto))
                {
                    // STARTTLS en el 587. Solo el servidor falso de la batería, en esta misma PC, puede ir sin TLS.
                    cliente.EnableSsl = !(SinTlsLocal(host));
                    cliente.Timeout = EsperaMaximaMs;
                    cliente.DeliveryMethod = SmtpDeliveryMethod.Network;
                    cliente.UseDefaultCredentials = false;
                    cliente.Credentials = new NetworkCredential(usuario, clave);
                    cliente.Send(mensaje);
                }
            }
            catch (Exception error) when (error is SmtpException || error is System.IO.IOException ||
                error is System.Net.Sockets.SocketException || error is System.Security.Authentication.AuthenticationException ||
                error is InvalidOperationException || error is FormatException)
            {
                // errores.log guarda el tipo y la traza, nunca la contraseña ni el texto del servidor.
                ManejadorErrores.Registrar(error);
                throw new EnvioCorreoException();
            }
        }

        private static bool SinTlsLocal(string host)
        {
            bool local = host == "127.0.0.1" || string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase);
            return local && string.Equals(Environment.GetEnvironmentVariable("EVENTAURA_SMTP_SSL"), "false", StringComparison.OrdinalIgnoreCase);
        }

        internal static MailMessage Armar(string remitente, string correo, string proposito, string codigo, DateTime venceEl)
        {
            string asunto, titulo, motivo;
            if (proposito == "Verificacion")
            {
                asunto = "Tu código para verificar el correo en EventAura: " + codigo;
                titulo = "Verificá tu correo";
                motivo = "Usá este código para terminar de crear tu cuenta en EventAura.";
            }
            else if (proposito == "Recuperacion")
            {
                asunto = "Tu código para restablecer la contraseña de EventAura: " + codigo;
                titulo = "Restablecé tu contraseña";
                motivo = "Pediste restablecer la contraseña de tu cuenta de EventAura. Usá este código para elegir una nueva.";
            }
            else
            {
                asunto = "Tu código de seguridad de EventAura: " + codigo;
                titulo = "Código de seguridad";
                motivo = "Usá este código para continuar en EventAura.";
            }
            string vence = venceEl.ToLocalTime().ToString("dd/MM/yyyy 'a las' HH:mm", Argentina);
            string aviso = "Si no fuiste vos, ignorá este correo: nadie puede usar el código sin tu contraseña.";
            if (proposito == GestorCodigosCorreo.PropositoRecuperacionSinCuenta)
                return Aviso(remitente, correo, "Pediste restablecer la contraseña de EventAura", "No encontramos una cuenta",
                    "Recibimos un pedido para restablecer la contraseña de este correo, pero no hay ninguna cuenta de EventAura " +
                    "registrada con él. Si querés usar EventAura, creá una cuenta desde «Crear cuenta». Si no fuiste vos, ignorá este correo.");

            var mensaje = new MailMessage
            {
                From = new MailAddress(remitente, "EventAura", Encoding.UTF8),
                Subject = asunto,
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8,
                HeadersEncoding = Encoding.UTF8,
                Body = titulo + "\r\n\r\n" + motivo + "\r\n\r\nCódigo: " + codigo + "\r\nVence el " + vence + ".\r\n\r\n" + aviso +
                    "\r\n\r\nEventAura · Entradas y paquetes para espectáculos de Rosario",
                IsBodyHtml = false,
                BodyTransferEncoding = TransferEncoding.QuotedPrintable
            };
            mensaje.To.Add(new MailAddress(correo));
            var html = AlternateView.CreateAlternateViewFromString(Html(titulo, motivo, codigo, vence, aviso), Encoding.UTF8, MediaTypeNames.Text.Html);
            html.TransferEncoding = TransferEncoding.QuotedPrintable;
            mensaje.AlternateViews.Add(html);
            return mensaje;
        }

        private static MailMessage Aviso(string remitente, string correo, string asunto, string titulo, string texto)
        {
            var mensaje = new MailMessage
            {
                From = new MailAddress(remitente, "EventAura", Encoding.UTF8),
                Subject = asunto, SubjectEncoding = Encoding.UTF8, BodyEncoding = Encoding.UTF8, HeadersEncoding = Encoding.UTF8,
                Body = titulo + "\r\n\r\n" + texto + "\r\n\r\nEventAura · Entradas y paquetes para espectáculos de Rosario",
                BodyTransferEncoding = TransferEncoding.QuotedPrintable
            };
            mensaje.To.Add(new MailAddress(correo));
            string c(string t) => WebUtility.HtmlEncode(t);
            var html = AlternateView.CreateAlternateViewFromString("<!DOCTYPE html><html lang=\"es\"><head><meta charset=\"utf-8\">" +
                "<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"></head><body style=\"margin:0;padding:24px 12px;" +
                "background:#f4f2f8;font-family:Segoe UI,Arial,sans-serif;color:#1f1b2d\"><div style=\"max-width:520px;margin:0 auto;background:#fff;" +
                "border-radius:12px\"><div style=\"padding:20px 28px;background:#4b2a8c;border-radius:12px 12px 0 0;color:#fff;font-size:20px;" +
                "font-weight:700\">EventAura</div><div style=\"padding:28px\"><h1 style=\"margin:0 0 12px;font-size:22px\">" + c(titulo) +
                "</h1><p style=\"margin:0;font-size:16px;line-height:1.5\">" + c(texto) + "</p></div></div></body></html>",
                Encoding.UTF8, MediaTypeNames.Text.Html);
            html.TransferEncoding = TransferEncoding.QuotedPrintable;
            mensaje.AlternateViews.Add(html);
            return mensaje;
        }

        private static string Html(string titulo, string motivo, string codigo, string vence, string aviso)
        {
            string c(string texto) => WebUtility.HtmlEncode(texto);
            return "<!DOCTYPE html><html lang=\"es\"><head><meta charset=\"utf-8\">" +
                "<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>" + c(titulo) + "</title></head>" +
                "<body style=\"margin:0;padding:0;background:#f4f2f8;font-family:Segoe UI,Arial,sans-serif;color:#1f1b2d\">" +
                "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"background:#f4f2f8\"><tr><td align=\"center\" style=\"padding:24px 12px\">" +
                "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"max-width:520px;background:#ffffff;border-radius:12px\">" +
                "<tr><td style=\"padding:20px 28px;background:#4b2a8c;border-radius:12px 12px 0 0;color:#ffffff;font-size:20px;font-weight:700\">EventAura</td></tr>" +
                "<tr><td style=\"padding:28px\">" +
                "<h1 style=\"margin:0 0 12px;font-size:22px;line-height:1.3\">" + c(titulo) + "</h1>" +
                "<p style=\"margin:0 0 20px;font-size:16px;line-height:1.5\">" + c(motivo) + "</p>" +
                "<p style=\"margin:0 0 8px;font-size:14px;color:#5a5670\">Tu código</p>" +
                "<p style=\"margin:0 0 20px;font-size:34px;font-weight:700;letter-spacing:8px;font-family:Consolas,Courier New,monospace\">" + c(codigo) + "</p>" +
                "<p style=\"margin:0 0 20px;font-size:15px\">Vence el <strong>" + c(vence) + "</strong>.</p>" +
                "<p style=\"margin:0;font-size:13px;line-height:1.5;color:#5a5670\">" + c(aviso) + "</p>" +
                "</td></tr><tr><td style=\"padding:16px 28px;border-top:1px solid #e6e3ee;font-size:12px;color:#5a5670\">" +
                "EventAura · Entradas y paquetes para espectáculos de Rosario</td></tr></table>" +
                "</td></tr></table></body></html>";
        }
    }
}
