using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Datos;

namespace Negocio
{
    public sealed class GestorCodigosCorreo
    {
        private const int EsperaMinimaRecuperacionMs = 1000;
        private const int MaximoEmisionesPorHora = 5;
        private static readonly GestorCodigosCorreo Instancia = new GestorCodigosCorreo();
        public static GestorCodigosCorreo Instance { get { return Instancia; } }
        private GestorCodigosCorreo() { }

        public void EnviarVerificacion(int idUsuario, string correo)
        {
            Emitir(idUsuario, correo, "Verificacion");
        }

        public void ReenviarVerificacion(string correo)
        {
            var reloj = Stopwatch.StartNew();
            try
            {
                string destino = (correo ?? string.Empty).Trim();
                var usuario = destino.Length == 0 ? null : RepositorioUsuarios.Instance.ObtenerPorMail(destino);
                if (usuario != null && !RepositorioUsuarios.Instance.CorreoVerificado(usuario.Id))
                    Emitir(usuario.Id, usuario.Mail, "Verificacion");
            }
            catch (EnvioCorreoException) { throw; }
            catch (Exception error)
            {
                // La respuesta pública tampoco distingue otros fallos. Si el correo no salió, la persona tiene que saberlo para
                // reintentar: el código no se guardó y el intento no descuenta del límite (T-123).
                Trace.TraceError("Error al reenviar verificación: " + error.GetType().FullName);
            }
            finally { CompletarEsperaPublica(reloj); }
        }

        public void SolicitarRecuperacion(string correo)
        {
            var reloj = Stopwatch.StartNew();
            try
            {
                string destino = (correo ?? string.Empty).Trim();
                var usuario = string.IsNullOrWhiteSpace(destino) ? null : RepositorioUsuarios.Instance.ObtenerPorMail(destino);
                if (usuario != null)
                    Emitir(usuario.Id, usuario.Mail, "Recuperacion");
                else if (!(SeleccionEnviadorCodigos.Actual is EnviadorSimulado))
                {
                    // T-200: con correo real, la dirección sin cuenta recibe un aviso real (sin código). La pantalla responde
                    // igual que con una cuenta, así no revela cuáles existen.
                    if (PareceCorreo(destino))
                        SeleccionEnviadorCodigos.Para(PropositoRecuperacionSinCuenta).Enviar(destino, PropositoRecuperacionSinCuenta, null, DateTime.UtcNow);
                }
                else
                {
                    // El archivo señuelo conserva la respuesta uniforme, pero no crea un código utilizable.
                    int minutos = GestorParametros.Instance.ObtenerEntero("CORREO_CODIGO_MIN");
                    SeleccionEnviadorCodigos.Para("Recuperacion").Enviar(destino, "Recuperacion", NuevoCodigo(), DateTime.UtcNow.AddMinutes(minutos));
                }
                GestorAuditoria.Instance.Registrar("Código de recuperación emitido", "Usuario", usuario?.Id,
                    usuario == null ? "Señuelo sin cuenta asociada" : "Correcto", usuario?.Id, destino);
            }
            finally { CompletarEsperaPublica(reloj); }
        }

        public const string PropositoRecuperacionSinCuenta = "RecuperacionSinCuenta";

        private static bool PareceCorreo(string texto)
        {
            int arroba = texto.IndexOf('@');
            return arroba > 0 && arroba == texto.LastIndexOf('@') && texto.IndexOf('.', arroba) > arroba + 1 &&
                !texto.Any(char.IsWhiteSpace) && texto.Length <= 150;
        }

        private static void CompletarEsperaPublica(Stopwatch reloj)
        {
            int restante = EsperaMinimaRecuperacionMs - (int)reloj.ElapsedMilliseconds;
            if (restante > 0) Thread.Sleep(restante);
        }

        public void ConfirmarVerificacion(string correo, string codigo)
        {
            Confirmar(correo, codigo, "Verificacion", null);
        }

        // RN-51: el teléfono verificado reutiliza el mismo emisor, hash, vencimiento y contador.
        public const string PropositoTelefonoOrganizador = "TelefonoOrg";

        public void EnviarCodigoTelefono(int idUsuario, string telefono)
        {
            GestorSesion.Instance.RequerirUsuario(idUsuario);
            if (string.IsNullOrWhiteSpace(telefono)) throw new ReglaNegocioException("RN-51", "Ingresá un teléfono válido.");
            Emitir(idUsuario, telefono.Trim(), PropositoTelefonoOrganizador);
        }

        public void ConfirmarCodigoTelefono(int idUsuario, string telefono, string codigo)
        {
            GestorSesion.Instance.RequerirUsuario(idUsuario);
            var ultimo = RepositorioCodigosCorreo.Instance.Ultimo(idUsuario, PropositoTelefonoOrganizador);
            if (ultimo == null || !string.Equals(ultimo.Destinatario, telefono == null ? null : telefono.Trim(), StringComparison.Ordinal))
                throw CodigoVencido();
            ConfirmarCodigo(ultimo, idUsuario, PropositoTelefonoOrganizador, codigo, null);
        }

        public void RecuperarContrasena(string correo, string codigo, string nueva)
        {
            string destino = (correo ?? string.Empty).Trim();
            var usuario = string.IsNullOrWhiteSpace(destino) ? null : RepositorioUsuarios.Instance.ObtenerPorMail(destino);
            try
            {
                GestorUsuarios.Instance.ValidarContrasena(nueva);
                Confirmar(destino, codigo, "Recuperacion", Seguridad.Hash(nueva));
                GestorAuditoria.Instance.Registrar("Cambio de contraseña", "Usuario", usuario?.Id,
                    "Recuperación por código", usuario?.Id, destino);
            }
            catch (ReglaNegocioException ex)
            {
                GestorAuditoria.Instance.Registrar("Restablecimiento de contraseña rechazado", "Usuario", usuario?.Id,
                    "Rechazado: " + ex.Regla, usuario?.Id, destino);
                throw;
            }
        }

        private static void Emitir(int idUsuario, string correo, string proposito)
        {
            string codigo = NuevoCodigo();
            var sal = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(sal);
            int minutos = GestorParametros.Instance.ObtenerEntero("CORREO_CODIGO_MIN");
            byte[] hash = CalcularHash(sal, proposito, codigo);
            bool emitido = RepositorioCodigosCorreo.Instance.EmitirSiHayCupo(idUsuario, proposito, sal, hash, minutos,
                correo, MaximoEmisionesPorHora,
                () => SeleccionEnviadorCodigos.Para(proposito).Enviar(correo, proposito, codigo, DateTime.UtcNow.AddMinutes(minutos)));
            if (!emitido) return;
            GestorAuditoria.Instance.Registrar("Código emitido: " + GestorAuditoria.PropositoLegible(proposito), "Usuario", idUsuario,
                "Correcto", idUsuario, correo);
        }

        private static string NuevoCodigo()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                rng.GetBytes(bytes);
                uint numero = BitConverter.ToUInt32(bytes, 0) % 900000U + 100000U;
                return numero.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        private static void Confirmar(string correo, string codigo, string proposito, string nuevaContrasenaHash)
        {
            var usuario = string.IsNullOrWhiteSpace(correo) ? null : RepositorioUsuarios.Instance.ObtenerPorMail(correo.Trim());
            if (usuario == null) throw CodigoVencido();
            var ultimo = RepositorioCodigosCorreo.Instance.Ultimo(usuario.Id, proposito);
            ConfirmarCodigo(ultimo, usuario.Id, proposito, codigo, nuevaContrasenaHash);
        }

        private static void ConfirmarCodigo(CodigoCorreo ultimo, int usuarioId, string proposito, string codigo, string nuevaContrasenaHash)
        {
            if (ultimo == null || ultimo.Usado || ultimo.VenceEl <= DateTime.UtcNow)
                throw CodigoVencido();

            int maximo = GestorParametros.Instance.ObtenerEntero("CORREO_CODIGO_INTENTOS_MAX");
            if (ultimo.Intentos >= maximo) throw CodigoVencido();
            byte[] propuesto = CalcularHash(ultimo.Sal, proposito, codigo ?? string.Empty);
            if (!Iguales(ultimo.Hash, propuesto))
            {
                RepositorioCodigosCorreo.Instance.RegistrarIntento(ultimo.Id, maximo);
                throw CodigoVencido();
            }

            if (!RepositorioCodigosCorreo.Instance.Consumir(ultimo.Id, usuarioId, proposito, maximo, nuevaContrasenaHash))
                throw CodigoVencido();
        }

        private static byte[] CalcularHash(byte[] sal, string proposito, string codigo)
        {
            byte[] dato = Encoding.UTF8.GetBytes(proposito + "\0" + codigo);
            var combinado = new byte[sal.Length + dato.Length];
            Buffer.BlockCopy(sal, 0, combinado, 0, sal.Length);
            Buffer.BlockCopy(dato, 0, combinado, sal.Length, dato.Length);
            using (var sha = SHA256.Create()) return sha.ComputeHash(combinado);
        }

        private static bool Iguales(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diferencia = 0;
            for (int i = 0; i < a.Length; i++) diferencia |= a[i] ^ b[i];
            return diferencia == 0;
        }

        private static ReglaNegocioException CodigoVencido()
        {
            return new ReglaNegocioException("RN-44", "El código no es válido o venció. Solicitá uno nuevo.");
        }
    }
}
