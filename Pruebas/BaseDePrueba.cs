using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

// Comparten una base y los singletons de Negocio (Conexion, GestorParametros, GestorSesion):
// dos pruebas a la vez se corrompen entre sí.
[assembly: DoNotParallelize]

namespace Pruebas
{
    // Las pruebas son de INTEGRACIÓN contra SQL Server: GestorParametros lee de la base y no hay
    // punto de inyección. Antes de todas, se borra BddEventAura_Pruebas, se crea de nuevo y se le
    // aplican 01-esquema.sql y 02-semilla.sql. Queda creada al terminar, para poder mirarla si
    // algo falló; la próxima corrida la vuelve a borrar.
    [TestClass]
    public class BaseDePrueba
    {
        // La misma clave que lee Datos/Conexion.cs.
        public const string NombreCadena = "Visual.Properties.Settings.BddEventAura";
        public const string SufijoObligatorio = "_Pruebas";

        // Una línea que, sin espacios, es exactamente GO. Nunca un Split sobre "GO": la semilla
        // tiene «Agotado», y un corte ingenuo deja la base a medio crear sin ningún error.
        private static readonly Regex SeparadorGo =
            new Regex(@"^[ \t]*GO[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        private static readonly Regex NombreValido = new Regex(@"^[A-Za-z0-9_]+$");
        private static bool modoErroresConfigurado;

        // T-212: cada testhost deja un perfil WebView2-Pruebas-<PID> de varios cientos de MB.
        // Nadie los borraba y 777 perfiles llenaron el disco C el 11/12 a media batería. Se
        // borran los de procesos que ya no existen; el de un proceso vivo (otra corrida, un
        // hijo de CP-199 o CP-408) no se toca. Un perfil en uso que falle al borrar se deja.
        internal static void BorrarPerfilesHuerfanos(string carpeta)
        {
            if (!Directory.Exists(carpeta)) return;
            foreach (string dir in Directory.GetDirectories(carpeta, "WebView2-Pruebas-*"))
            {
                int pid;
                if (!int.TryParse(Path.GetFileName(dir).Substring("WebView2-Pruebas-".Length), out pid)) continue;
                bool vivo;
                try { using (Process.GetProcessById(pid)) vivo = true; }
                catch (ArgumentException) { vivo = false; }
                if (vivo) continue;
                try { Directory.Delete(dir, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        [AssemblyInitialize]
        public static void Preparar(TestContext contexto)
        {
            // La batería tiene un perfil de navegador exclusivo del testhost. Un WebView2 manual
            // de Visual.exe nunca comparte el directorio de datos con las pruebas.
            string perfilWeb = Path.Combine(Path.GetTempPath(), "EventAura", "WebView2-Pruebas-" + Process.GetCurrentProcess().Id);
            BorrarPerfilesHuerfanos(Path.GetDirectoryName(perfilWeb));
            Environment.SetEnvironmentVariable("EVENTAURA_WEBVIEW2_USER_DATA", perfilWeb);
            // También para los hilos STA creados por los casos: una excepción hace
            // fallar el caso, nunca abre el diálogo modal del framework.
            ConfigurarErroresDePrueba();
            string cadena = CadenaDePrueba();
            if (Environment.GetEnvironmentVariable("EVENTAURA_CP199_HIJO") == "1" ||
                Environment.GetEnvironmentVariable("EVENTAURA_CP408_SECCION") != null) return;
            EnviadorSimulado.DirectorioBandeja = Path.Combine(RaizDelRepositorio(), "TestResults", "BandejaSimulada");
            EnviadorSimulado.LimpiarBandeja();
            string nombre = new SqlConnectionStringBuilder(cadena).InitialCatalog;

            // La guarda va ANTES de tocar nada: nunca se borra la base de desarrollo.
            if (!nombre.EndsWith(SufijoObligatorio, StringComparison.OrdinalIgnoreCase) || !NombreValido.IsMatch(nombre))
            {
                throw new InvalidOperationException(
                    $"Las pruebas se niegan a correr: el App.config de Pruebas apunta a «{nombre}». " +
                    $"La base de pruebas tiene que terminar en «{SufijoObligatorio}», porque se borra y se " +
                    "crea de nuevo en cada corrida. No se tocó ninguna base.");
            }

            PrepararBase(cadena, nombre, false);
        }

        public static void PrepararDemostracion()
        {
            ConfigurarErroresDePrueba();
            string cadena = CadenaDePrueba();
            string nombre = new SqlConnectionStringBuilder(cadena).InitialCatalog;
            if (nombre != "BddEventAura_Capturas_Demostracion")
                throw new InvalidOperationException("La captura requiere su propia base de demostración.");
            PrepararBase(cadena, nombre, true);
        }

        // T-214: una base aparte, armada con la semilla de demostración, para fijar las cifras que
        // Máximo dice en voz alta. No toca BddEventAura_Pruebas ni la base de la demostración.
        public static string PrepararBaseGuion()
        {
            ConfigurarErroresDePrueba();
            var cadena = new SqlConnectionStringBuilder(CadenaDePrueba()) { InitialCatalog = "BddEventAura_Guion_Demostracion" };
            PrepararBase(cadena.ConnectionString, cadena.InitialCatalog, true);
            return cadena.ConnectionString;
        }

        private static void PrepararBase(string cadena, string nombre, bool demostracion)
        {
            RecrearBase(cadena, nombre);
            string carpeta = Path.Combine(RaizDelRepositorio(), "BaseDatos");
            EjecutarScript(cadena, Path.Combine(carpeta, "01-esquema.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "02-semilla.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "06-prioridad-temporal.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "07-indice-unico-seguros.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "08-seguridad-cuenta-auditoria.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "09-imagenes-eventos.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "11-perfiles-administrador-organizador.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "12-solicitudes-organizador.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "13-revision-primer-evento.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "14-primer-evento-aprobado.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "15-motivo-rechazo-evento.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "16-fk-local-propietario.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "17-descripcion-eventos.sql"));
            EjecutarScript(cadena, Path.Combine(carpeta, "18-auditoria-valores.sql"));

            if (demostracion)
                EjecutarScript(cadena, Path.Combine(carpeta, "semilla-demostracion.sql"));

            // GestorParametros cachea: que lea la tabla recién poblada.
            GestorParametros.Instance.Recargar();
        }

        public static void ConfigurarErroresDePrueba()
        {
            if (modoErroresConfigurado) return;
            System.Windows.Forms.Application.SetUnhandledExceptionMode(
                System.Windows.Forms.UnhandledExceptionMode.ThrowException, false);
            modoErroresConfigurado = true;
        }

        [AssemblyCleanup]
        public static void Terminar()
        {
            // Suelta las conexiones del pool: la próxima corrida puede borrar la base sin esperar.
            SqlConnection.ClearAllPools();
        }

        public static void CargarDatosReporte()
        {
            string cadena = CadenaDePrueba();
            if (!new SqlConnectionStringBuilder(cadena).InitialCatalog.EndsWith(SufijoObligatorio, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Los datos de reporte solo se cargan en la base de pruebas.");
            EjecutarScript(cadena, Path.Combine(RaizDelRepositorio(), "BaseDatos", "03-datos-reporte.sql"));
        }

        public static string CadenaDePrueba()
        {
            ConnectionStringSettings config = ConfigurationManager.ConnectionStrings[NombreCadena];
            if (config == null)
            {
                throw new InvalidOperationException($"Falta la cadena «{NombreCadena}» en el App.config de Pruebas.");
            }
            ValidarServidorLocal(config.ConnectionString, Environment.GetEnvironmentVariable("EVENTAURA_SQL"));
            return config.ConnectionString;
        }

        internal static void ValidarServidorLocal(string cadena, string servidorSolicitado)
        {
            string esperado = string.IsNullOrWhiteSpace(servidorSolicitado) ? @".\SQLEXPRESS" : servidorSolicitado.Trim();
            var sql = new SqlConnectionStringBuilder(cadena);
            bool Local(string servidor) => Regex.IsMatch(servidor,
                @"^(?:\.(?:\\[A-Za-z0-9_]+)?|\(localdb\)\\[A-Za-z0-9_]+)$", RegexOptions.IgnoreCase);
            if (!Local(esperado) || !Local(sql.DataSource) ||
                !string.Equals(sql.DataSource, esperado, StringComparison.OrdinalIgnoreCase) ||
                !string.IsNullOrWhiteSpace(sql.FailoverPartner) || !string.IsNullOrWhiteSpace(sql.AttachDBFilename))
            {
                throw new InvalidOperationException(
                    @"Las pruebas requieren SQL local: .\SQLEXPRESS o una instancia local de EVENTAURA_SQL. " +
                    "La cadena compilada debe coincidir y no puede tener servidor alternativo ni archivo adjunto. " +
                    "Corregi la configuracion con tools/Proyecto.ps1 -Accion Probar. No se abrio ninguna conexion.");
            }
        }

        // Sube desde la carpeta del binario hasta la que contiene SistemaEntradas.sln: no depende
        // de la configuración ni del framework con que se compiló.
        public static string RaizDelRepositorio()
        {
            string raizConfigurada = Environment.GetEnvironmentVariable("EVENTAURA_TEST_ROOT");
            if (!string.IsNullOrWhiteSpace(raizConfigurada) &&
                File.Exists(Path.Combine(raizConfigurada, "SistemaEntradas.sln")))
                return raizConfigurada;
            var carpeta = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (carpeta != null && !File.Exists(Path.Combine(carpeta.FullName, "SistemaEntradas.sln")))
            {
                carpeta = carpeta.Parent;
            }
            if (carpeta == null)
            {
                throw new InvalidOperationException(
                    "No se encontró SistemaEntradas.sln subiendo desde " + AppDomain.CurrentDomain.BaseDirectory);
            }
            return carpeta.FullName;
        }

        // Desde master: la cadena de Conexion apunta a la base que se va a borrar.
        private static void RecrearBase(string cadena, string nombre)
        {
            var master = new SqlConnectionStringBuilder(cadena) { InitialCatalog = "master" };

            // Una conexión del pool de una corrida anterior bloquearía el DROP.
            SqlConnection.ClearAllPools();

            const string consulta =
                "DECLARE @Base SYSNAME = @Nombre; " +
                "DECLARE @Sql NVARCHAR(MAX); " +
                "IF DB_ID(@Base) IS NOT NULL " +
                "BEGIN " +
                "    SET @Sql = N'ALTER DATABASE ' + QUOTENAME(@Base) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; ' + " +
                "               N'DROP DATABASE ' + QUOTENAME(@Base) + N';'; " +
                "    EXEC (@Sql); " +
                "END; " +
                "SET @Sql = N'CREATE DATABASE ' + QUOTENAME(@Base) + N';'; " +
                "EXEC (@Sql);";

            using (var conexion = new SqlConnection(master.ConnectionString))
            using (var comando = new SqlCommand(consulta, conexion))
            {
                comando.Parameters.AddWithValue("@Nombre", nombre);
                comando.CommandTimeout = 120;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        internal static void EjecutarScript(string cadena, string ruta)
        {
            string texto = File.ReadAllText(ruta);
            using (var conexion = new SqlConnection(cadena))
            {
                conexion.Open();
                foreach (string lote in SeparadorGo.Split(texto))
                {
                    if (string.IsNullOrWhiteSpace(lote))
                    {
                        continue;
                    }
                    using (var comando = new SqlCommand(lote, conexion))
                    {
                        comando.CommandTimeout = 120;
                        comando.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
