using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    // T-201: un correo, una cuenta. El alta repetida avisa con claridad y la base no admite dos filas con el mismo correo.
    [TestClass]
    public class PruebasUnicidadCorreo
    {
        private const string MensajeDuplicado = "Ya existe una cuenta con ese correo.";

        [TestInitialize]
        public void Preparar() { GestorSesion.Instance.Cerrar(); Fake.Limpiar(); SeleccionEnviadorCodigos.Actual = new EnviadorSimulado(); }

        [TestCleanup]
        public void Limpiar() { GestorSesion.Instance.Cerrar(); Fake.Limpiar(); }

        private static string CorreoNuevo() => "unico" + Guid.NewGuid().ToString("N").Substring(0, 10) + "@pruebas.eventaura.com";

        private static int Cuentas(string correo) =>
            Fake.Escalar<int>("SELECT COUNT(*) FROM Usuario WHERE LOWER(LTRIM(RTRIM(Mail))) = LOWER(@Mail)", "@Mail", correo);

        // CP-485 — T-201, RF-01, RN-01: la segunda alta con el mismo correo (igual, en mayúsculas o con espacios) se rechaza
        // con un mensaje claro y SQL sigue teniendo una sola cuenta.
        [DataTestMethod]
        [DataRow("igual", DisplayName = "CP-485: Alta repetida con el mismo correo")]
        [DataRow("mayusculas", DisplayName = "CP-485: Alta repetida con el correo en mayúsculas")]
        [DataRow("espacios", DisplayName = "CP-485: Alta repetida con espacios al principio y al final")]
        public void CP485_AltaRepetidaSeRechaza(string variante)
        {
            string correo = CorreoNuevo();
            GestorUsuarios.Instance.RegistrarCliente(correo, "Clave2026Segura", "Ana", "Prueba");
            Assert.AreEqual(1, Cuentas(correo));
            string otra = variante == "mayusculas" ? correo.ToUpperInvariant() : variante == "espacios" ? "  " + correo + "  " : correo;
            var error = Assert.ThrowsException<ReglaNegocioException>(() =>
                GestorUsuarios.Instance.RegistrarCliente(otra, "OtraClave2026", "Otra", "Persona"));
            Assert.AreEqual(MensajeDuplicado, error.Message);
            Assert.AreEqual("RN-01", error.Regla);
            Assert.AreEqual(1, Cuentas(correo), "SQL conserva una sola cuenta con ese correo.");
        }

        // CP-486 — T-201, RN-01: dos altas casi simultáneas con el mismo correo: entra una sola y la otra recibe el aviso.
        [TestMethod("CP-486: Dos altas simultáneas con el mismo correo crean una sola cuenta")]
        public void CP486_AltasSimultaneasCreanUnaSola()
        {
            for (int vuelta = 0; vuelta < 3; vuelta++)
            {
                string correo = CorreoNuevo();
                using (var largada = new ManualResetEventSlim())
                {
                    var tareas = Enumerable.Range(0, 2).Select(i => Task.Run(() =>
                    {
                        largada.Wait();
                        try { GestorUsuarios.Instance.RegistrarCliente(i == 0 ? correo : correo.ToUpperInvariant(), "Clave2026Segura", "Ana", "Prueba"); return (string)null; }
                        catch (ReglaNegocioException ex) { return ex.Message; }
                    })).ToArray();
                    largada.Set();
                    Task.WaitAll(tareas);
                    var resultados = tareas.Select(t => t.Result).ToArray();
                    Assert.AreEqual(1, resultados.Count(r => r == null), "Entra una sola alta.");
                    Assert.AreEqual(1, resultados.Count(r => r == MensajeDuplicado), "La otra recibe el aviso claro.");
                    Assert.AreEqual(1, Cuentas(correo));
                }
            }
        }

        // CP-487 — T-201, RN-01: la base misma rechaza un segundo correo igual, aun en mayúsculas (UQ_Usuario_Mail).
        [TestMethod("CP-487: La base rechaza dos cuentas con el mismo correo")]
        public void CP487_LaBaseRechazaElDuplicado()
        {
            string correo = CorreoNuevo();
            GestorUsuarios.Instance.RegistrarCliente(correo, "Clave2026Segura", "Ana", "Prueba");
            foreach (string otra in new[] { correo, correo.ToUpperInvariant(), correo + "   " })
            {
                var error = Assert.ThrowsException<Microsoft.Data.SqlClient.SqlException>(() => Fake.Ejecutar(
                    "INSERT INTO Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel) VALUES ('X','Y',@Mail,'x','Cliente','Bronce')",
                    "@Mail", otra));
                Assert.IsTrue(error.Number == 2627 || error.Number == 2601, "Viola la restricción única: " + error.Number);
            }
            Assert.AreEqual(1, Cuentas(correo));
        }
    }
}
