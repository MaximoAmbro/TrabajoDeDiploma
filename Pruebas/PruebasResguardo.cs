using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Entidades;
using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    // T-219 — Resguardo y restauración (anexo de Trabajo de Diploma). Todo sobre la base de pruebas de la
    // corrida (termina en _Pruebas); nunca sobre otra instancia ni sobre la base de trabajo.
    [TestClass]
    public class PruebasResguardo
    {
        private static string carpeta;
        private static string servidor;
        private static string baseDePrueba;

        [ClassInitialize]
        public static void PrepararCarpeta(TestContext contexto)
        {
            var cadena = new SqlConnectionStringBuilder(BaseDePrueba.CadenaDePrueba());
            servidor = cadena.DataSource;
            baseDePrueba = cadena.InitialCatalog;
            Assert.IsTrue(baseDePrueba.EndsWith("_Pruebas", StringComparison.OrdinalIgnoreCase), "Solo sobre una base de pruebas.");
            carpeta = Path.Combine(BaseDePrueba.RaizDelRepositorio(), "TestResults", "Resguardos");
            var preparar = Script("Preparar", "-Carpeta", carpeta);
            Assert.AreEqual(0, preparar.Salida, "Preparar la carpeta: " + preparar.Texto);
        }

        [TestInitialize]
        public void Preparar()
        {
            Fake.Limpiar();
            foreach (string f in Directory.GetFiles(carpeta)) File.Delete(f);
        }

        [TestCleanup]
        public void Restaurar()
        {
            GestorSesion.Instance.Cerrar();
            Fake.Limpiar();
            foreach (string f in Directory.GetFiles(carpeta)) File.Delete(f);
        }

        internal static (int Salida, string Texto) Script(string accion, params string[] argumentos)
        {
            var inicio = new ProcessStartInfo("powershell.exe")
            {
                Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(BaseDePrueba.RaizDelRepositorio(), "tools", "Resguardo.ps1") +
                    "\" -Accion " + accion + " -Servidor \"" + servidor + "\" " + string.Join(" ", argumentos.Select(a => a.StartsWith("-") ? a : "\"" + a + "\"")),
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8, StandardErrorEncoding = System.Text.Encoding.UTF8
            };
            using (var proceso = Process.Start(inicio))
            {
                string salida = proceso.StandardOutput.ReadToEnd() + proceso.StandardError.ReadToEnd();
                Assert.IsTrue(proceso.WaitForExit(600000), "El script no terminó.");
                return (proceso.ExitCode, salida);
            }
        }

        private static int BasesConNombre(string nombre) =>
            Fake.Escalar<int>("SELECT COUNT(*) FROM sys.databases WHERE name = @N", "@N", nombre);

        // CP-503 — RNF-04, RN-34, T-219: el Administrador hace un resguardo verificado; el registro de filas coincide con SQL;
        // queda en Auditoría; nadie más puede hacerlo.
        [TestMethod("CP-503: El Administrador hace un resguardo verificado que registra las filas de cada tabla")]
        public void CP503_ResguardoVerificado()
        {
            Fake.ComoCliente(Fake.Cliente(NivelFidelidad.Bronce));
            Assert.AreEqual("RN-34", Assert.ThrowsException<ReglaNegocioException>(() => GestorResguardo.Instance.Respaldar(carpeta, 3)).Regla);
            Assert.AreEqual(0, Directory.GetFiles(carpeta).Length, "Sin permiso no se escribe nada.");

            Fake.ComoAdministrador();
            long usuarios = Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario"), eventos = Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos");
            var r = GestorResguardo.Instance.Respaldar(carpeta, 3);
            Assert.IsTrue(File.Exists(r.Archivo) && new FileInfo(r.Archivo).Length > 0, "El archivo .bak existe.");
            StringAssert.StartsWith(Path.GetFileName(r.Archivo), baseDePrueba + "_");
            var filas = GestorResguardo.LeerFilas(r.Archivo + GestorResguardo.ExtensionFilas);
            Assert.AreEqual(usuarios, filas["[dbo].[Usuario]"], "SQL: el registro tiene las filas de Usuario.");
            Assert.AreEqual(eventos, filas["[dbo].[Eventos]"], "SQL: el registro tiene las filas de Eventos.");
            Assert.AreEqual(Fake.Escalar<int>("SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0"), filas.Count, "Una línea por tabla.");
            Assert.AreEqual(1, Fake.Escalar<int>(
                "SELECT COUNT(*) FROM Auditoria WHERE Accion = 'Resguardo de la base' AND ValorNuevo LIKE @A + '%'", "@A", Path.GetFileName(r.Archivo)),
                "SQL: el resguardo queda en Auditoría con el nombre del archivo.");
        }

        // CP-504 — RNF-04, T-219: restaurar devuelve la base al momento del resguardo. Un cliente creado después no está
        // en la base restaurada y sí en la original; las filas coinciden tabla por tabla con el registro.
        [TestMethod("CP-504: Restaurar un resguardo devuelve las filas del momento en que se hizo")]
        public void CP504_RestaurarDevuelveElMomentoDelResguardo()
        {
            Fake.ComoAdministrador();
            var r = GestorResguardo.Instance.Respaldar(carpeta, 3);
            long usuariosAntes = GestorResguardo.LeerFilas(r.Archivo + GestorResguardo.ExtensionFilas)["[dbo].[Usuario]"];
            var nuevo = Fake.Cliente(NivelFidelidad.Bronce);
            Assert.AreEqual(usuariosAntes + 1, Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario"), "La base sigue cambiando después del resguardo.");

            var verificacion = GestorResguardo.Instance.VerificarRestauracion(r.Archivo);
            Assert.IsTrue(verificacion.Correcta, string.Join("\n", verificacion.Diferencias));
            Assert.AreEqual(0, BasesConNombre(baseDePrueba + "_Verificacion"), "La copia de verificación se borra.");

            string restaurada = baseDePrueba.Substring(0, baseDePrueba.Length - "_Pruebas".Length) + "_Restaurada_Pruebas";
            try
            {
                var salida = Script("Restaurar", "-Base", restaurada, "-Archivo", r.Archivo);
                Assert.AreEqual(0, salida.Salida, salida.Texto);
                StringAssert.Contains(salida.Texto, "correcta");
                var enRestaurada = new SqlConnectionStringBuilder(BaseDePrueba.CadenaDePrueba()) { InitialCatalog = restaurada }.ConnectionString;
                using (var c = new SqlConnection(enRestaurada))
                {
                    c.Open();
                    using (var k = new SqlCommand("SELECT COUNT(*) FROM Usuario", c))
                        Assert.AreEqual(usuariosAntes, Convert.ToInt64(k.ExecuteScalar()), "SQL: la base restaurada tiene las filas del resguardo.");
                    using (var k = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE Mail = @M", c))
                    {
                        k.Parameters.AddWithValue("@M", nuevo.Mail);
                        Assert.AreEqual(0, Convert.ToInt32(k.ExecuteScalar()), "SQL: el cliente creado después no está en la restaurada.");
                    }
                }
                Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario WHERE Mail = @M", "@M", nuevo.Mail), "La base original no se tocó.");
                var sinReemplazar = Script("Restaurar", "-Base", restaurada, "-Archivo", r.Archivo);
                Assert.AreNotEqual(0, sinReemplazar.Salida, "Sobre una base que existe, sin -Reemplazar, no restaura.");
                StringAssert.Contains(sinReemplazar.Texto, "-Reemplazar");
            }
            finally
            {
                SqlConnection.ClearAllPools();
                Fake.Ejecutar("IF DB_ID(@N) IS NOT NULL BEGIN DECLARE @s nvarchar(300) = N'ALTER DATABASE ' + QUOTENAME(@N) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE ' + QUOTENAME(@N); EXEC (@s); END", "@N", restaurada);
            }
        }

        // CP-505 — RNF-04, T-219: un resguardo dañado no se da por bueno: aviso claro, Auditoría y ninguna copia a medias.
        [TestMethod("CP-505: Un resguardo dañado se rechaza con un aviso claro y sin dejar copias")]
        public void CP505_ResguardoDanadoSeRechaza()
        {
            Fake.ComoAdministrador();
            var r = GestorResguardo.Instance.Respaldar(carpeta, 3);
            byte[] datos = File.ReadAllBytes(r.Archivo);
            // Un byte cada 8 KB en la mitad central: cae en páginas de datos, no solo en el relleno del archivo.
            for (int i = datos.Length / 4; i < datos.Length * 3 / 4; i += 8192) datos[i] ^= 0x5A;
            File.WriteAllBytes(r.Archivo, datos);
            var error = Assert.ThrowsException<ReglaNegocioException>(() => GestorResguardo.Instance.VerificarRestauracion(r.Archivo));
            Assert.AreEqual(GestorResguardo.MensajeArchivoDanado, error.Message);
            Assert.AreEqual(0, BasesConNombre(baseDePrueba + "_Verificacion"), "SQL: no queda ninguna copia a medias.");
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE Accion = 'Verificación de resguardo' AND Resultado = 'Falló: archivo dañado'"));
        }

        // CP-506 — RNF-04, T-219: la retención deja solo los resguardos más nuevos de esa base, con su registro de filas.
        [TestMethod("CP-506: La retención conserva solo los resguardos más nuevos")]
        public void CP506_RetencionConservaLosMasNuevos()
        {
            Fake.ComoAdministrador();
            File.WriteAllText(Path.Combine(carpeta, "otra_base_20200101_000000_000.bak"), "ajeno");
            var hechos = Enumerable.Range(0, 4).Select(_ => GestorResguardo.Instance.Respaldar(carpeta, 2)).ToList();
            var quedan = Directory.GetFiles(carpeta, baseDePrueba + "_*.bak").Select(Path.GetFileName).OrderBy(n => n).ToArray();
            CollectionAssert.AreEqual(hechos.Skip(2).Select(h => Path.GetFileName(h.Archivo)).ToArray(), quedan, "Quedan los dos últimos.");
            Assert.AreEqual(2, Directory.GetFiles(carpeta, "*" + GestorResguardo.ExtensionFilas).Length, "Cada uno con su registro de filas.");
            Assert.IsTrue(File.Exists(Path.Combine(carpeta, "otra_base_20200101_000000_000.bak")), "Los archivos de otra base no se tocan.");
        }

        // CP-507 — RNF-04, T-219: el script verifica un resguardo y detecta si no coincide con su registro de filas.
        [TestMethod("CP-507: El script de resguardo respalda, verifica y detecta diferencias de filas")]
        public void CP507_ScriptRespaldaYVerifica()
        {
            var respaldo = Script("Respaldar", "-Base", baseDePrueba, "-Carpeta", carpeta, "-Retener", "3");
            Assert.AreEqual(0, respaldo.Salida, respaldo.Texto);
            string archivo = Directory.GetFiles(carpeta, baseDePrueba + "_*.bak").Single();
            Assert.AreEqual(Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario"),
                (int)GestorResguardo.LeerFilas(archivo + GestorResguardo.ExtensionFilas)["[dbo].[Usuario]"], "SQL: el script registra las mismas filas.");

            var bien = Script("Verificar", "-Base", baseDePrueba, "-Archivo", archivo);
            Assert.AreEqual(0, bien.Salida, bien.Texto);
            StringAssert.Contains(bien.Texto, "Verificación: correcta");

            string registro = archivo + GestorResguardo.ExtensionFilas;
            var filas = GestorResguardo.LeerFilas(registro);
            filas["[dbo].[Usuario]"] += 1;
            GestorResguardo.EscribirFilas(registro, filas);
            var mal = Script("Verificar", "-Base", baseDePrueba, "-Archivo", archivo);
            Assert.AreEqual(1, mal.Salida, "Si falta una fila, la verificación falla.");
            StringAssert.Contains(mal.Texto, "[dbo].[Usuario]");
            Assert.AreEqual(0, BasesConNombre(baseDePrueba + "_Verificacion"), "SQL: la copia se borra también cuando hay diferencias.");
        }
    
        // CP-513 — RNF-04, T-219 (observación de la B3): el script solo trabaja con bases *_Pruebas si no se pide otra cosa de
        // forma explícita. Los nombres usados no existen, así que la prueba nunca toca una base real ni la de demostración.
        [TestMethod("CP-513: Resguardo.ps1 rechaza por defecto una base que no termina en _Pruebas")]
        public void CP513_ScriptExigeBaseDePruebas()
        {
            const string ajena = "BddEventAura_SinGuardaCp513";
            const string demostracion = "BddEventAura_Cp513_Demostracion";
            Assert.AreEqual(0, BasesConNombre(ajena) + BasesConNombre(demostracion), "SQL: las bases de la prueba no existen.");
            string inexistente = Path.Combine(carpeta, "no-existe.bak");
            foreach (var intento in new[] {
                new { Accion = "Respaldar", Args = new[] { "-Base", ajena, "-Carpeta", carpeta } },
                new { Accion = "Verificar", Args = new[] { "-Base", ajena, "-Archivo", inexistente } },
                new { Accion = "Restaurar", Args = new[] { "-Base", ajena, "-Archivo", inexistente, "-Reemplazar" } },
                new { Accion = "Respaldar", Args = new[] { "-Base", demostracion, "-Carpeta", carpeta } },
                new { Accion = "Restaurar", Args = new[] { "-Base", ajena, "-Archivo", inexistente, "-Reemplazar", "-Demostracion" } } })
            {
                var r = Script(intento.Accion, intento.Args);
                Assert.AreEqual(1, r.Salida, intento.Accion + " " + string.Join(" ", intento.Args) + ": " + r.Texto);
                StringAssert.Contains(r.Texto, "Por seguridad, este script solo trabaja con bases terminadas en _Pruebas",
                    "El rechazo lo explica la guarda, antes de tocar nada: " + r.Texto);
            }
            Assert.AreEqual(0, Directory.GetFiles(carpeta, "*.bak").Length, "No se escribió ningún resguardo.");
            // Con el parámetro explícito, la base de demostración pasa la guarda (y falla después solo porque no existe).
            var demo = Script("Respaldar", "-Base", demostracion, "-Carpeta", carpeta, "-Demostracion");
            Assert.AreEqual(1, demo.Salida);
            Assert.IsFalse(demo.Texto.Contains("solo trabaja con bases terminadas en _Pruebas"), "Con -Demostracion la guarda la deja pasar: " + demo.Texto);
            Assert.AreEqual(0, BasesConNombre(ajena) + BasesConNombre(demostracion), "SQL: no se creó ninguna base.");
        }
    
        // CP-515 — RNF-04, RN-34, T-219: si falta la carpeta de resguardos, el Administrador recibe un mensaje claro, con voseo,
        // que dice cómo prepararla, y no se crea ninguna carpeta.
        [TestMethod("CP-515: Sin carpeta de resguardos, el mensaje dice cómo prepararla")]
        public void CP515_SinCarpetaMensajeClaro()
        {
            Fake.ComoAdministrador();
            string faltante = Path.Combine(carpeta, "no-existe-cp515");
            Assert.IsFalse(Directory.Exists(faltante));
            var ex = Assert.ThrowsException<ReglaNegocioException>(() => GestorResguardo.Instance.Respaldar(faltante, 7));
            Assert.AreEqual("La carpeta de resguardos no existe. Preparala con tools\\Resguardo.ps1 -Accion Preparar.", ex.Message);
            Assert.IsFalse(Directory.Exists(faltante), "No se crea la carpeta por su cuenta.");
        }
    }
}
