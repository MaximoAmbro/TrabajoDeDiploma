using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    // Correo real de verificación (EnviadorSmtp) contra un servidor SMTP falso que abre la propia prueba en 127.0.0.1.
    [TestClass]
    public class PruebasCorreoSmtp
    {
        private const string ClaveDePrueba = "clave-de-prueba-no-real-7Q2";
        private static readonly string[] Variables = { "EVENTAURA_SMTP_HOST", "EVENTAURA_SMTP_PORT", "EVENTAURA_SMTP_USER", "EVENTAURA_SMTP_PASSWORD", "EVENTAURA_SMTP_FROM", "EVENTAURA_SMTP_SSL" };
        private IEnviadorCodigos anterior;

        [TestInitialize]
        public void Preparar() { anterior = SeleccionEnviadorCodigos.Actual; Fake.Limpiar(); }

        [TestCleanup]
        public void Restaurar()
        {
            foreach (string variable in Variables) Environment.SetEnvironmentVariable(variable, null);
            SeleccionEnviadorCodigos.Actual = anterior;
            Fake.Limpiar();
        }

        internal static void ConfigurarSmtp(int puerto)
        {
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_HOST", "127.0.0.1");
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_PORT", puerto.ToString());
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_USER", "remitente@prueba.invalid");
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_PASSWORD", ClaveDePrueba);
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_FROM", "remitente@prueba.invalid");
            Environment.SetEnvironmentVariable("EVENTAURA_SMTP_SSL", "false");
            Assert.IsTrue(Visual.EnviadorSmtp.EstaConfigurado());
            SeleccionEnviadorCodigos.Actual = Visual.EnviadorSmtp.Seleccionar();
            Assert.IsInstanceOfType(SeleccionEnviadorCodigos.Actual, typeof(Visual.EnviadorSmtp));
        }

        internal static int PuertoSinServidor()
        {
            var libre = new TcpListener(IPAddress.Loopback, 0);
            libre.Start();
            int puerto = ((IPEndPoint)libre.LocalEndpoint).Port;
            libre.Stop();
            return puerto;
        }

        private static Entidades.Cliente ClienteSinVerificar()
        {
            var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
            Fake.Ejecutar("UPDATE Usuario SET CorreoVerificado = 0 WHERE ID = @ID", "@ID", cliente.Id);
            return cliente;
        }

        // CP-476 — RF-01, RN-44: el código sale por SMTP (texto y HTML, remitente EventAura) y ese código verifica la cuenta en SQL.
        [TestMethod("CP-476: El código de verificación sale por SMTP real y confirma la cuenta en SQL")]
        public void CP476_CodigoSalePorSmtpYConfirmaLaCuenta()
        {
            var cliente = ClienteSinVerificar();
            using (var servidor = new ServidorSmtpFalso())
            {
                ConfigurarSmtp(servidor.Puerto);
                GestorCodigosCorreo.Instance.EnviarVerificacion(cliente.Id, cliente.Mail);
                string dialogo = servidor.Esperar();
                StringAssert.Contains(dialogo, "EHLO ");
                StringAssert.Contains(dialogo, "AUTH ");
                StringAssert.Contains(dialogo, "MAIL FROM:<remitente@prueba.invalid>");
                StringAssert.Contains(dialogo, "RCPT TO:<" + cliente.Mail + ">");
                Assert.IsFalse(dialogo.Contains(ClaveDePrueba), "La contraseña no viaja en claro en el diálogo (va en base64 dentro de AUTH).");
                string datos = servidor.Datos.Replace("=\r\n", string.Empty);
                StringAssert.Contains(datos, "multipart/alternative");
                StringAssert.Contains(datos, "text/plain");
                StringAssert.Contains(datos, "text/html");
                StringAssert.Matches(datos, new Regex("From: .*EventAura", RegexOptions.IgnoreCase));
                var enTexto = Regex.Match(datos, @"C=C3=B3digo: ([0-9]{6})=0D=0A");
                Assert.IsTrue(enTexto.Success, "La versión de texto trae «Código: » y las seis cifras.\n" + datos);
                string codigo = enTexto.Groups[1].Value;
                Assert.IsTrue(Regex.Matches(datos, ">" + codigo + "<").Count == 1, "La versión HTML muestra el mismo código, destacado.");
                Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID = @ID AND Proposito = 'Verificacion'", "@ID", cliente.Id));
                GestorCodigosCorreo.Instance.ConfirmarVerificacion(cliente.Mail, codigo);
                Assert.IsTrue(Fake.Escalar<bool>("SELECT CorreoVerificado FROM Usuario WHERE ID = @ID", "@ID", cliente.Id),
                    "El código que llegó por correo tiene que verificar la cuenta.");
            }
        }

        // CP-477 — RN-44, T-123: si el servidor no existe, el aviso es claro, no se guarda un código nuevo, el anterior sigue
        // valiendo, el intento no descuenta del límite y errores.log no guarda la contraseña.
        [TestMethod("CP-477: Sin servidor SMTP el envío avisa claro y no consume el código ni el límite")]
        public void CP477_SinServidorAvisaSinConsumirCodigo()
        {
            var cliente = ClienteSinVerificar();
            SeleccionEnviadorCodigos.Actual = new EnviadorSimulado();
            GestorCodigosCorreo.Instance.EnviarVerificacion(cliente.Id, cliente.Mail);
            string codigoAnterior = EnviadorSimulado.Ultimo(cliente.Mail, "Verificacion").Codigo;
            string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EventAura", "errores.log");
            long largoLog = File.Exists(log) ? new FileInfo(log).Length : 0;

            ConfigurarSmtp(PuertoSinServidor());
            var error = Assert.ThrowsException<EnvioCorreoException>(() => GestorCodigosCorreo.Instance.EnviarVerificacion(cliente.Id, cliente.Mail));
            Assert.AreEqual("No pudimos enviar el correo. Revisá tu conexión y reintentá.", error.Message);
            var reenvio = Assert.ThrowsException<EnvioCorreoException>(() => GestorCodigosCorreo.Instance.ReenviarVerificacion(cliente.Mail));
            Assert.AreEqual(error.Message, reenvio.Message, "El reenvío público también avisa que el correo no salió.");
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID = @ID AND Proposito = 'Verificacion'", "@ID", cliente.Id),
                "Un envío fallido no guarda un código ni descuenta del límite por hora (T-123).");

            Assert.IsTrue(File.Exists(log), "El fallo del proveedor queda registrado en errores.log.");
            string agregado;
            using (var lector = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                lector.Seek(largoLog, SeekOrigin.Begin);
                agregado = new StreamReader(lector, Encoding.UTF8).ReadToEnd();
            }
            StringAssert.Contains(agregado, "System.Net.Mail.SmtpException");
            Assert.IsFalse(agregado.Contains(ClaveDePrueba), "errores.log no guarda la contraseña.");

            GestorCodigosCorreo.Instance.ConfirmarVerificacion(cliente.Mail, codigoAnterior);
            Assert.IsTrue(Fake.Escalar<bool>("SELECT CorreoVerificado FROM Usuario WHERE ID = @ID", "@ID", cliente.Id),
                "El código anterior sigue valiendo después de un envío fallido.");
        }

        // CP-488 — T-200, RF-15, RN-44: con correo real, pedir la recuperación para un correo sin cuenta manda a esa dirección
        // un aviso real (sin código); la pantalla responde igual que con una cuenta y SQL no guarda código.
        [TestMethod("CP-488: Recuperar un correo sin cuenta envía un aviso real sin código")]
        public void CP488_RecuperacionSinCuentaAvisaPorCorreo()
        {
            string correo = "sincuenta" + Guid.NewGuid().ToString("N").Substring(0, 8) + "@pruebas.eventaura.com";
            int codigosAntes = Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo");
            using (var servidor = new ServidorSmtpFalso())
            {
                ConfigurarSmtp(servidor.Puerto);
                GestorCodigosCorreo.Instance.SolicitarRecuperacion(correo);
                string dialogo = servidor.Esperar();
                StringAssert.Contains(dialogo, "RCPT TO:<" + correo + ">", "El aviso llega a la dirección escrita.");
                string datos = servidor.Datos.Replace("=\r\n", string.Empty);
                StringAssert.Contains(datos, "ninguna cuenta", "El correo explica que no hay cuenta con esa dirección.");
                Assert.IsFalse(Regex.IsMatch(datos, @"digo: [0-9]{6}"), "El aviso no trae código.");
            }
            Assert.AreEqual(codigosAntes, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo"), "No se guarda código para un correo sin cuenta.");
        }

        // CP-491 — T-205, RF-01, RN-01, RN-43: si el envío del código falla en el alta, la cuenta queda sin verificar y el
        // reintento retoma el alta (código nuevo por SMTP y la contraseña del reintento) en lugar de decir «Ya existe».
        // Al final hay una sola cuenta en SQL y queda verificada con el código que llegó por correo.
        [TestMethod("CP-491: Alta con el envío caído y reintento exitoso: una sola cuenta, verificada")]
        public void CP491_ReintentoDeAltaTrasEnvioFallido()
        {
            string correo = "retoma" + Guid.NewGuid().ToString("N").Substring(0, 10) + "@pruebas.eventaura.com";
            ConfigurarSmtp(PuertoSinServidor());
            var fallo = Assert.ThrowsException<EnvioCorreoException>(() =>
                GestorUsuarios.Instance.RegistrarCliente(correo, "Clave2026Segura!", "Ana", "Primera"));
            Assert.AreEqual("No pudimos enviar el correo. Revisá tu conexión y reintentá.", fallo.Message);
            Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo c JOIN Usuario u ON u.ID=c.UsuarioID WHERE u.Mail=@Mail", "@Mail", correo),
                "El envío fallido no deja código.");

            using (var servidor = new ServidorSmtpFalso())
            {
                ConfigurarSmtp(servidor.Puerto);
                GestorUsuarios.Instance.RegistrarCliente("  " + correo.ToUpperInvariant() + " ", "Reintento2026Seguro!", "ana", "retoma");
                StringAssert.Contains(servidor.Esperar(), "RCPT TO:<", "El reintento envía el código por SMTP.");
                var codigo = Regex.Match(servidor.Datos.Replace("=\r\n", string.Empty), @"C=C3=B3digo: ([0-9]{6})=0D=0A");
                Assert.IsTrue(codigo.Success, "El correo del reintento trae el código.");
                GestorCodigosCorreo.Instance.ConfirmarVerificacion(correo, codigo.Groups[1].Value);
            }
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario WHERE LOWER(LTRIM(RTRIM(Mail)))=LOWER(@Mail)", "@Mail", correo),
                "SQL tiene una sola cuenta con ese correo.");
            Assert.IsTrue(Fake.Escalar<bool>("SELECT CorreoVerificado FROM Usuario WHERE Mail=@Mail", "@Mail", correo), "La cuenta termina verificada.");
            var usuario = Datos.RepositorioUsuarios.Instance.ObtenerPorMail(correo);
            Assert.IsTrue(Seguridad.Verificar("Reintento2026Seguro!", usuario.Contraseña), "Vale la contraseña elegida en el reintento.");
            Assert.AreEqual("Retoma", usuario.Apellido, "El reintento guarda los datos que se escribieron en él.");
        }

        // CP-492 — T-205, RN-01: con la cuenta ya verificada, el alta repetida sigue diciendo «Ya existe una cuenta con ese
        // correo.», no envía nada, no guarda código y no cambia la contraseña. (Regla vigente desde T-201: pasa también sin
        // el arreglo de T-205; protege que el arreglo no la abra.)
        [TestMethod("CP-492: Con la cuenta verificada, el alta repetida avisa y no envía ni cambia nada")]
        public void CP492_AltaRepetidaConCuentaVerificada()
        {
            var cliente = ClienteSinVerificar();
            Fake.Ejecutar("UPDATE Usuario SET CorreoVerificado=1 WHERE ID=@Id", "@Id", cliente.Id);
            string hash = Datos.RepositorioUsuarios.Instance.ObtenerPorMail(cliente.Mail).Contraseña;
            int codigos = Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID=@Id", "@Id", cliente.Id);
            using (var servidor = new ServidorSmtpFalso())
            {
                ConfigurarSmtp(servidor.Puerto);
                var error = Assert.ThrowsException<ReglaNegocioException>(() =>
                    GestorUsuarios.Instance.RegistrarCliente(" " + cliente.Mail.ToUpperInvariant(), "Intruso2026Seguro!", "Otro", "Dueño"));
                Assert.AreEqual("Ya existe una cuenta con ese correo.", error.Message);
                Assert.IsFalse(servidor.Recibio, "No se envía ningún correo.");
            }
            Assert.AreEqual(codigos, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID=@Id", "@Id", cliente.Id), "No se gasta código.");
            Assert.AreEqual(hash, Datos.RepositorioUsuarios.Instance.ObtenerPorMail(cliente.Mail).Contraseña, "La contraseña no cambia.");
        }

        // Servidor SMTP mínimo para una sola conexión: anuncia AUTH, acepta todo y guarda el diálogo y el mensaje.
        // CP-498 — RF-16, RN-45, T-209: cada intento de envío de un código queda en Auditoría (Decorator EnviadorConRegistro),
        // con el destinatario y el propósito, sin el código ni la contraseña; el fallo también queda y el error llega igual.
        [TestMethod("CP-498: Cada envío de código, bien o mal, queda en Auditoría sin el código ni la contraseña")]
        public void CP498_EnvioDeCodigoQuedaEnAuditoria()
        {
            var cliente = ClienteSinVerificar();
            long desde = Fake.Escalar<long>("SELECT ISNULL(MAX(ID), 0) FROM Auditoria");
            const string sqlEnvios = "SELECT COUNT(*) FROM Auditoria WHERE ID > @D AND Accion = @A AND UsuarioMail = @M AND Resultado = @R";
            string codigo;
            using (var servidor = new ServidorSmtpFalso())
            {
                ConfigurarSmtp(servidor.Puerto);
                Assert.IsInstanceOfType(SeleccionEnviadorCodigos.Para("Verificacion"), typeof(EnviadorConRegistro),
                    "El enviador que usa Negocio es el Decorator.");
                Assert.IsInstanceOfType(((EnviadorConRegistro)SeleccionEnviadorCodigos.Para("Verificacion")).Envuelto, typeof(Visual.EnviadorSmtp),
                    "El Decorator envuelve al enviador SMTP real.");
                GestorCodigosCorreo.Instance.EnviarVerificacion(cliente.Id, cliente.Mail);
                servidor.Esperar();
                codigo = Regex.Match(servidor.Datos.Replace("=\r\n", string.Empty), @"C=C3=B3digo: ([0-9]{6})=0D=0A").Groups[1].Value;
                Assert.AreEqual(6, codigo.Length, "El correo trae el código.");
            }
            Assert.AreEqual(1, Fake.Escalar<int>(sqlEnvios, "@D", desde, "@A", EnviadorConRegistro.Accion, "@M", cliente.Mail, "@R", "Enviado: Verificación de correo (correo real)"),
                "SQL: el envío correcto queda registrado una vez, con destinatario y propósito.");

            ConfigurarSmtp(PuertoSinServidor());
            Assert.ThrowsException<EnvioCorreoException>(() => GestorCodigosCorreo.Instance.EnviarVerificacion(cliente.Id, cliente.Mail),
                "El Decorator no se traga el error: la pantalla sigue avisando.");
            Assert.AreEqual(1, Fake.Escalar<int>(sqlEnvios, "@D", desde, "@A", EnviadorConRegistro.Accion, "@M", cliente.Mail, "@R", "No se pudo enviar: Verificación de correo (correo real · servidor de correo sin respuesta)"),
                "SQL: el envío fallido también queda registrado.");

            SeleccionEnviadorCodigos.Actual = new EnviadorSimulado();
            GestorCodigosCorreo.Instance.SolicitarRecuperacion(cliente.Mail);
            Assert.AreEqual(1, Fake.Escalar<int>(sqlEnvios, "@D", desde, "@A", EnviadorConRegistro.Accion, "@M", cliente.Mail, "@R", "Enviado: Recuperación de contraseña (simulado)"),
                "SQL: con el emisor simulado, el Decorator registra igual.");

            Assert.AreEqual(0, Fake.Escalar<int>(
                "SELECT COUNT(*) FROM Auditoria WHERE Resultado LIKE '%' + @C + '%' OR Accion LIKE '%' + @C + '%' OR Resultado LIKE '%' + @K + '%'",
                "@C", codigo, "@K", ClaveDePrueba), "Auditoría nunca guarda el código ni la contraseña del SMTP.");
        }

        internal sealed class ServidorSmtpFalso : IDisposable
        {
            private readonly TcpListener escucha = new TcpListener(IPAddress.Loopback, 0);
            private readonly Thread hilo;
            private readonly StringBuilder dialogo = new StringBuilder();
            private readonly ManualResetEventSlim listo = new ManualResetEventSlim();
            public int Puerto { get; }
            public string Datos { get; private set; } = string.Empty;
            public bool Recibio { get { lock (dialogo) return dialogo.Length > 0; } }

            public ServidorSmtpFalso()
            {
                escucha.Start();
                Puerto = ((IPEndPoint)escucha.LocalEndpoint).Port;
                hilo = new Thread(Atender) { IsBackground = true };
                hilo.Start();
            }

            public string Esperar()
            {
                Assert.IsTrue(listo.Wait(20000), "El servidor SMTP falso no recibió el mensaje.");
                lock (dialogo) return dialogo.ToString();
            }

            private void Atender()
            {
                try
                {
                    using (var cliente = escucha.AcceptTcpClient())
                    using (var flujo = cliente.GetStream())
                    using (var lector = new StreamReader(flujo, new UTF8Encoding(false)))
                    using (var escritor = new StreamWriter(flujo, new UTF8Encoding(false)) { NewLine = "\r\n", AutoFlush = true })
                    {
                        escritor.WriteLine("220 prueba ESMTP");
                        string linea;
                        while ((linea = lector.ReadLine()) != null)
                        {
                            lock (dialogo) dialogo.AppendLine(linea);
                            string orden = linea.ToUpperInvariant();
                            if (orden.StartsWith("EHLO")) escritor.Write("250-prueba\r\n250-AUTH LOGIN PLAIN\r\n250 OK\r\n");
                            else if (orden.StartsWith("AUTH LOGIN"))
                            {
                                if (orden.Trim().Length == "AUTH LOGIN".Length) { escritor.WriteLine("334 VXNlcm5hbWU6"); lector.ReadLine(); }
                                escritor.WriteLine("334 UGFzc3dvcmQ6"); lector.ReadLine();
                                escritor.WriteLine("235 OK");
                            }
                            else if (orden.StartsWith("AUTH")) escritor.WriteLine("235 OK");
                            else if (orden.StartsWith("DATA"))
                            {
                                escritor.WriteLine("354 Fin con <CRLF>.<CRLF>");
                                var cuerpo = new StringBuilder();
                                while ((linea = lector.ReadLine()) != null && linea != ".") cuerpo.Append(linea).Append("\r\n");
                                Datos = cuerpo.ToString();
                                escritor.WriteLine("250 OK");
                            }
                            else if (orden.StartsWith("QUIT")) { escritor.WriteLine("221 Chau"); break; }
                            else escritor.WriteLine("250 OK");
                        }
                    }
                }
                catch (IOException) { }
                catch (SocketException) { }
                catch (ObjectDisposedException) { }
                finally { listo.Set(); }
            }

            public void Dispose()
            {
                escucha.Stop();
                hilo.Join(5000);
                listo.Dispose();
            }
        }
    }
}
