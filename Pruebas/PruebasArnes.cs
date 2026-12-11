using System.Diagnostics;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Pruebas
{
    [TestClass]
    public class PruebasArnes
    {
        // CP-496 — RNF-01 (T-212): los perfiles WebView2 de testhost ya terminados se borran al
        // iniciar la batería; el de un proceso vivo se conserva.
        [TestMethod("CP-496: La batería borra los perfiles WebView2 huérfanos y conserva los vivos")]
        public void CP496_PerfilesHuerfanosSeBorran()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "EventAura-CP496");
            if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true);
            int pidVivo = Process.GetCurrentProcess().Id;
            int pidMuerto = 0;
            for (int candidato = 4000000; candidato < 4000400; candidato += 4)
            {
                try { using (Process.GetProcessById(candidato)) { } }
                catch (System.ArgumentException) { pidMuerto = candidato; break; }
            }
            Assert.AreNotEqual(0, pidMuerto, "No se encontró un PID libre para la prueba.");
            string vivo = Path.Combine(carpeta, "WebView2-Pruebas-" + pidVivo);
            string muerto = Path.Combine(carpeta, "WebView2-Pruebas-" + pidMuerto);
            string ajeno = Path.Combine(carpeta, "OtraCosa-1");
            foreach (string d in new[] { vivo, muerto, ajeno })
            {
                Directory.CreateDirectory(Path.Combine(d, "EBWebView"));
                File.WriteAllText(Path.Combine(d, "EBWebView", "dato.bin"), new string('x', 4096));
            }
            try
            {
                BaseDePrueba.BorrarPerfilesHuerfanos(carpeta);
                Assert.IsFalse(Directory.Exists(muerto), "El perfil de un proceso terminado debe borrarse.");
                Assert.IsTrue(Directory.Exists(vivo), "El perfil de un proceso vivo no se toca.");
                Assert.IsTrue(Directory.Exists(ajeno), "Solo se borran carpetas WebView2-Pruebas-<PID>.");
            }
            finally { Directory.Delete(carpeta, true); }
        }
    }
}
