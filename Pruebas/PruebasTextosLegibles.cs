using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    // Textos que la persona ve: sin nombres internos del código.
    [TestClass]
    public class PruebasTextosLegibles
    {
        [TestInitialize]
        public void Preparar() { Fake.Limpiar(); }

        [TestCleanup]
        public void Limpiar() { GestorSesion.Instance.Cerrar(); Fake.Limpiar(); }

        // CP-494 — T-207, RF-12: la Auditoría muestra el motivo de un ingreso rechazado en castellano, con espacios y tildes
        // («Rechazado: ya utilizada», «Rechazado: otro evento»), también para los registros ya guardados con el nombre interno.
        [TestMethod("CP-494: La Auditoría muestra los rechazos de ingreso en castellano, sin nombres internos")]
        public void CP494_AuditoriaMuestraRechazosLegibles()
        {
            string marca = "legible" + Guid.NewGuid().ToString("N").Substring(0, 8) + "@pruebas.eventaura.com";
            foreach (string guardado in new[] { "Rechazado: YaUsado", "Rechazado: OtroEvento", "Rechazado: FueraDeHorario", "Rechazado: NoConfirmado" })
                Fake.Ejecutar("INSERT INTO Auditoria (UsuarioMail, Accion, Entidad, Fecha, Resultado) VALUES (@Mail, 'Control de ingreso', 'Evento', GETUTCDATE(), @Resultado)",
                    "@Mail", marca, "@Resultado", guardado);
            Fake.ComoAdministrador();
            var resultados = GestorAuditoria.Instance.Consultar(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(2), null)
                .Where(r => r.UsuarioMail == marca).Select(r => r.Resultado).OrderBy(r => r).ToArray();
            CollectionAssert.AreEqual(new[] { "Rechazado: fuera de horario", "Rechazado: no confirmada", "Rechazado: otro evento", "Rechazado: ya utilizada" },
                resultados, "Se leyó: " + string.Join(" | ", resultados));
            Assert.IsFalse(resultados.Any(r => Regex.IsMatch(r, "[a-z][A-Z]")), "Ningún resultado muestra un nombre interno pegado.");
        }
    }
}
