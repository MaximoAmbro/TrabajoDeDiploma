using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Datos;
using Entidades;

namespace Negocio
{
    public sealed class GestorUsuarios
    {
        private const int EsperaMinimaAltaClienteMs = 1000;
        private static GestorUsuarios _instance;

        public static GestorUsuarios Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GestorUsuarios();
                }
                return _instance;
            }
        }

        public const string MensajeAccesoRechazado = "Mail o contraseña incorrectos.";
        private static readonly string HashCuentaInexistente = Seguridad.Hash(Guid.NewGuid().ToString("N"));

        private const string TipoCliente = "Cliente";
        private const string TipoOrganizador = "Organizador";
        private const string TipoAdministrador = "Administrador";

        private GestorUsuarios() { }

        // Lectura auxiliar de presentación; no inicia ni autoriza una sesión.
        public bool ExisteUsuarioDeSesion()
        {
            var sesion = GestorSesion.Instance.UsuarioActual;
            if (sesion == null) return false;
            var usuario = RepositorioUsuarios.Instance.ObtenerPorMail(sesion.Mail);
            return usuario != null && usuario.Id == sesion.Id;
        }

        public void ExigirCorreoVerificado(int idUsuario)
        {
            GestorSesion.Instance.RequerirUsuario(idUsuario);
            if (!RepositorioUsuarios.Instance.CorreoVerificado(idUsuario))
                throw new ReglaNegocioException("RN-43", "Verificá tu correo antes de iniciar una compra.");
        }

        // RN-04 conserva el bloqueo, sin revelar si el correo existe, intentos ni plazos.
        public Usuario Autenticar(string mail, string pwd)
        {
            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrEmpty(pwd)) return null;
            try
            {
                Usuario usuario = AutenticarCuenta(mail, pwd, true, false);
                if (usuario == null) throw new ReglaNegocioException("RN-04", MensajeAccesoRechazado);
                GestorAuditoria.Instance.Registrar("Inicio de sesión", "Usuario", usuario.Id, "Correcto");
                return usuario;
            }
            catch (ReglaNegocioException ex) when (ex.Regla == "RN-04")
            {
                GestorAuditoria.Instance.Registrar("Inicio de sesión", "Usuario", null, "Rechazado", null, mail.Trim());
                throw new ReglaNegocioException("RN-04", MensajeAccesoRechazado);
            }
        }

        private Usuario AutenticarCuenta(string mail, string pwd, bool iniciarSesion, bool ocultarCuenta)
        {
            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrEmpty(pwd))
            {
                return null;
            }

            Usuario usuario = RepositorioUsuarios.Instance.ObtenerPorMail(mail.Trim());
            if (usuario == null)
            {
                if (iniciarSesion) Seguridad.Verificar(pwd, HashCuentaInexistente);
                return null;
            }

            DateTime ahora = DateTime.Now;
            if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > ahora)
            {
                if (iniciarSesion) Seguridad.Verificar(pwd, HashCuentaInexistente);
                throw CuentaBloqueada(usuario.BloqueadoHasta.Value, ahora);
            }

            if (!ContrasenaValida(usuario, pwd))
            {
                ReglaNegocioException fallo = RegistrarIntentoFallido(usuario, ahora);
                if (ocultarCuenta && !RepositorioUsuarios.Instance.ObtenerPorMail(usuario.Mail).BloqueadoHasta.HasValue)
                    throw CredencialIncorrecta();
                throw fallo;
            }

            if (!RepositorioUsuarios.Instance.ReiniciarIntentosSinBloqueoActivo(usuario.Id, DateTime.Now))
                throw CredencialIncorrecta();
            usuario.IntentosFallidos = 0;
            usuario.BloqueadoHasta = null;

            usuario.Contraseña = null;   // el hash no sale de esta capa
            if (iniciarSesion) GestorSesion.Instance.Iniciar(usuario);
            return usuario;
        }

        // Alta pública: solo clientes. Los perfiles privilegiados no se autoasignan (RN-05).
        public void RegistrarCliente(string mail, string pwd, string nombre, string apellido)
        {
            var reloj = Stopwatch.StartNew();
            try
            {
                // T-201: un correo ya registrado se rechaza con un aviso claro; antes se reenviaba la verificación en silencio
                // y la pantalla seguía como si hubiera creado otra cuenta.
                int id;
                try { id = Registrar(mail, pwd, nombre, apellido, TipoCliente); }
                catch (ReglaNegocioException ex) when (ex.Regla == "RN-01" && ex.Message == MailDuplicado().Message)
                {
                    // T-205: si el correo pertenece a un cliente que nunca lo verificó (por ejemplo, porque el envío del código
                    // falló), el reintento retoma el alta con los datos y la contraseña nuevos y envía otro código. La
                    // propiedad del correo recién se prueba con el código, así que nadie puede quedarse con un correo ajeno
                    // sin verificarlo. Una cuenta verificada sigue rechazando el alta repetida.
                    id = RepositorioUsuarios.Instance.RetomarAltaSinVerificar(mail.Trim(), NormalizarNombre(nombre),
                        NormalizarNombre(apellido), Seguridad.Hash(pwd));
                    if (id == 0) throw;
                }
                GestorCodigosCorreo.Instance.EnviarVerificacion(id, mail.Trim());
            }
            finally
            {
                int restante = EsperaMinimaAltaClienteMs - (int)reloj.ElapsedMilliseconds;
                if (restante > 0) Thread.Sleep(restante);
            }
        }

        public void CrearAdministrador(string mail, string pwd, string nombre, string apellido)
        {
            GestorSesion.Instance.RequerirAdministrador();
            int id = Registrar(mail, pwd, nombre, apellido, TipoAdministrador);
            GestorAuditoria.Instance.Registrar("Crear administrador", "Usuario", id);
        }

        public static string NormalizarNombre(string valor)
        {
            if (valor == null) return null;
            var cultura = System.Globalization.CultureInfo.GetCultureInfo("es-AR");
            return string.Join(" ", valor.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Select(palabra =>
            {
                string minuscula = palabra.ToLower(cultura);
                switch (minuscula)
                {
                    case "de": case "del": case "la": case "las": case "los": case "el": case "y": case "e":
                        return minuscula;
                    default:
                        return cultura.TextInfo.ToTitleCase(minuscula);
                }
            }));
        }

        public static string NombreCompleto(string nombre, string apellido) =>
            (NormalizarNombre(nombre) + " " + NormalizarNombre(apellido)).Trim();

        internal int Registrar(string mail, string pwd, string nombre, string apellido, string tipoUsuario)
        {
            if (string.IsNullOrWhiteSpace(mail))
            {
                throw new ReglaNegocioException("RN-01", "Ingresá un mail.");
            }
            if (tipoUsuario != TipoCliente && tipoUsuario != TipoOrganizador && tipoUsuario != TipoAdministrador)
            {
                throw new ReglaNegocioException("RN-05",
                    $"El tipo de usuario debe ser {TipoCliente}, {TipoOrganizador} o {TipoAdministrador}.");
            }
            ValidarContrasena(pwd);

            mail = mail.Trim();
            if (RepositorioUsuarios.Instance.ExisteMail(mail))
            {
                throw MailDuplicado();
            }

            var usuario = new Usuario
            {
                Nombre = NormalizarNombre(nombre),
                Apellido = NormalizarNombre(apellido),
                Mail = mail,
                Contraseña = Seguridad.Hash(pwd),
                TipoUsuario = tipoUsuario
            };

            try
            {
                // RN-03: nace en Bronce y sin suscripción (no se inserta nada en Suscripciones).
                return RepositorioUsuarios.Instance.Insertar(usuario, NivelFidelidad.Bronce);
            }
            catch (RegistroDuplicadoException)
            {
                // Otro alta con el mismo mail entró entre ExisteMail e Insertar.
                throw MailDuplicado();
            }
        }

        // RN-40 propuesta: mismo control de credenciales e intentos que el inicio de sesión.
        public void CambiarContrasena(string mail, string actual, string nueva)
        {
            Usuario usuario;
            try { usuario = AutenticarCuenta(mail, actual, false, true); }
            catch (ReglaNegocioException ex) when (ex.Regla == "RN-04") { throw CredencialIncorrecta(); }
            if (usuario == null) throw CredencialIncorrecta();
            ValidarContrasena(nueva);
            if (!RepositorioUsuarios.Instance.ActualizarContrasena(usuario.Mail, Seguridad.Hash(nueva)))
                throw CredencialIncorrecta();
            GestorAuditoria.Instance.Registrar("Cambio de contraseña", "Usuario", usuario.Id);
        }

        private static ReglaNegocioException CredencialIncorrecta()
        {
            return new ReglaNegocioException("RN-04", "Mail o contraseña actual incorrectos.");
        }

        // RN-02: longitud mínima PWD_LONGITUD_MIN, al menos una letra y un dígito.
        public void ValidarContrasena(string pwd)
        {
            int longitudMinima = GestorParametros.Instance.ObtenerEntero("PWD_LONGITUD_MIN");

            if (pwd == null || pwd.Length < longitudMinima || !pwd.Any(char.IsLetter) || !pwd.Any(char.IsDigit))
            {
                throw new ReglaNegocioException("RN-02",
                    $"La contraseña debe tener al menos {longitudMinima} caracteres, " +
                    "con al menos una letra y un dígito.");
            }

            int puntaje = PuntajeFortaleza(pwd);
            int minimoFortaleza = GestorParametros.Instance.ObtenerEntero("PWD_FORTALEZA_MIN");
            if (puntaje < minimoFortaleza)
                throw new ReglaNegocioException("RN-47", "La contraseña no alcanza la fortaleza mínima. Sumá variedad de mayúsculas, minúsculas, números o símbolos.");
        }

        public int PuntajeFortaleza(string pwd)
        {
            if (string.IsNullOrEmpty(pwd)) return 0;
            int longitudMinima = GestorParametros.Instance.ObtenerEntero("PWD_LONGITUD_MIN");
            int puntaje = pwd.Length >= longitudMinima ? 1 : 0;
            if (pwd.Any(char.IsLower)) puntaje++;
            if (pwd.Any(char.IsUpper)) puntaje++;
            if (pwd.Any(char.IsDigit)) puntaje++;
            if (pwd.Any(c => !char.IsLetterOrDigit(c))) puntaje++;
            return puntaje;
        }

        // ------------------------------------- privados -------------------------------------

        private bool ContrasenaValida(Usuario usuario, string pwd)
        {
            if (Seguridad.Verificar(pwd, usuario.Contraseña))
            {
                if (Seguridad.NecesitaActualizar(usuario.Contraseña))
                    RepositorioUsuarios.Instance.ActualizarContrasena(usuario.Mail, Seguridad.Hash(pwd));
                return true;
            }

            // Migración: contraseña heredada en texto plano. Se acepta una vez y se reemplaza por su hash.
            // Solo si lo guardado no es un hash; si no, alguien que conozca el hash podría usarlo como contraseña.
            if (!Seguridad.EsHash(usuario.Contraseña) && usuario.Contraseña == pwd)
            {
                RepositorioUsuarios.Instance.ActualizarContrasena(usuario.Mail, Seguridad.Hash(pwd));
                return true;
            }

            return false;
        }

        // RN-04: tras LOGIN_INTENTOS_MAX fallos consecutivos, bloqueo de LOGIN_BLOQUEO_MIN minutos.
        // Devuelve la excepción a lanzar: intentos restantes, o bloqueo si se llegó al tope.
        private ReglaNegocioException RegistrarIntentoFallido(Usuario usuario, DateTime ahora)
        {
            int intentosMax = GestorParametros.Instance.ObtenerEntero("LOGIN_INTENTOS_MAX");
            int bloqueoMinutos = GestorParametros.Instance.ObtenerEntero("LOGIN_BLOQUEO_MIN");

            var (intentos, bloqueadoHasta) = RepositorioUsuarios.Instance.AcumularIntentoFallido(
                usuario.Id, intentosMax, ahora, ahora.AddMinutes(bloqueoMinutos));

            if (bloqueadoHasta.HasValue)
            {
                return CuentaBloqueada(bloqueadoHasta.Value, ahora);
            }

            int restantes = intentosMax - intentos;
            return new ReglaNegocioException("RN-04",
                $"Mail o contraseña incorrectos. Te quedan {restantes} " +
                (restantes == 1 ? "intento" : "intentos") + " antes de que la cuenta se bloquee.");
        }

        private static ReglaNegocioException CuentaBloqueada(DateTime hasta, DateTime ahora)
        {
            int minutos = Math.Max(1, (int)Math.Ceiling((hasta - ahora).TotalMinutes));
            return new ReglaNegocioException("RN-04",
                $"La cuenta está bloqueada por demasiados intentos fallidos. Volvé a intentar en {minutos} " +
                (minutos == 1 ? "minuto." : "minutos."));
        }

        private static ReglaNegocioException MailDuplicado()
        {
            return new ReglaNegocioException("RN-01", "Ya existe una cuenta con ese correo.");
        }
    }
}
