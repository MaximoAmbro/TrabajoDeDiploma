using System;
using System.IO;
using System.Linq;
using Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    // T-218 — Auditoría del anexo de Trabajo de Diploma: inicio y cierre de sesión, valor anterior y nuevo
    // en cada modificación, y consulta por usuario, fecha y acción con nombres legibles.
    [TestClass]
    public class PruebasAuditoriaCambios
    {
        [TestInitialize]
        public void Preparar() { Fake.Limpiar(); }

        [TestCleanup]
        public void Restaurar() { GestorSesion.Instance.Cerrar(); Fake.Limpiar(); }

        private static long UltimoId() => Fake.Escalar<long>("SELECT ISNULL(MAX(ID), 0) FROM Auditoria");

        // CP-499 — RF-16, RN-45, T-218: el cierre de sesión queda en Auditoría con la persona que salió; cerrar sin sesión no registra nada.
        [TestMethod("CP-499: El cierre de sesión queda en Auditoría con quién salió")]
        public void CP499_CierreDeSesionQuedaRegistrado()
        {
            var cliente = Fake.Cliente(NivelFidelidad.Bronce);
            Fake.ComoCliente(cliente);
            long desde = UltimoId();
            GestorSesion.Instance.Cerrar();
            Assert.IsFalse(GestorSesion.Instance.HaySesion);
            Assert.AreEqual(1, Fake.Escalar<int>(
                "SELECT COUNT(*) FROM Auditoria WHERE ID > @D AND Accion = 'Cierre de sesión' AND UsuarioID = @U AND UsuarioMail = @M AND Resultado = 'Correcto'",
                "@D", desde, "@U", cliente.Id, "@M", cliente.Mail), "SQL: el cierre de sesión queda con el usuario y su correo.");
            GestorSesion.Instance.Cerrar();
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE ID > @D", "@D", desde),
                "Cerrar sin sesión abierta no agrega un registro.");
        }

        // CP-500 — RF-16, RN-45, RN-06, RN-11, RN-39, T-218: cada modificación de un evento guarda el valor anterior y el nuevo.
        [TestMethod("CP-500: Modificar un evento guarda en Auditoría el valor anterior y el nuevo")]
        public void CP500_ModificacionGuardaAnteriorYNuevo()
        {
            var organizador = Fake.Organizador();
            var evento = Fake.EventoPublicadoPara(organizador, 1000m, 50);
            Fake.ComoOrganizador(organizador);
            long desde = UltimoId();
            string otra = GestorEventos.Categorias.First(c => c != "Concierto");
            GestorEventos.Instance.CambiarCategoria(evento.Id, otra);
            DateTime fin = DateTime.Today.AddDays(5).AddHours(10);
            GestorEventos.Instance.CambiarPreventa(evento.Id, fin);
            GestorEventos.Instance.Suspender(evento.Id);

            const string sql = "SELECT CONCAT(ValorAnterior, ' -> ', ValorNuevo) FROM Auditoria WHERE ID > @D AND Accion = @A AND EntidadID = @E";
            Assert.AreEqual("Categoría: Concierto -> Categoría: " + otra,
                Fake.Escalar<string>(sql, "@D", desde, "@A", "Gestión de eventos: categoría", "@E", evento.Id));
            Assert.AreEqual("Sin preventa -> Preventa hasta " + fin.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                Fake.Escalar<string>(sql, "@D", desde, "@A", "Gestión de eventos: preventa", "@E", evento.Id));
            Assert.AreEqual("Estado: Publicado -> Estado: Suspendido",
                Fake.Escalar<string>(sql, "@D", desde, "@A", "Gestión de eventos: suspender", "@E", evento.Id));
            Assert.AreEqual(otra, Fake.Escalar<string>("SELECT Categoria FROM Eventos WHERE ID = @E", "@E", evento.Id),
                "SQL: el valor nuevo registrado es el que quedó guardado.");
            Assert.AreEqual(organizador.Id, Fake.Escalar<int>(
                "SELECT MIN(UsuarioID) FROM Auditoria WHERE ID > @D AND EntidadID = @E", "@D", desde, "@E", evento.Id),
                "Cada cambio queda a nombre de quien lo hizo.");
        }

        // CP-501 — RF-16, RN-45, T-218: el administrador consulta por usuario, fecha y acción, con nombres legibles;
        // el filtro de usuario no interpreta comodines y nadie más puede consultar.
        [TestMethod("CP-501: La consulta de Auditoría filtra por usuario, fecha y acción con nombres legibles")]
        public void CP501_ConsultaFiltraPorUsuarioFechaYAccion()
        {
            var organizador = Fake.Organizador();
            var evento = Fake.EventoPublicadoPara(organizador, 1000m, 50);
            Fake.ComoOrganizador(organizador);
            GestorEventos.Instance.Suspender(evento.Id);
            var cliente = Fake.Cliente(NivelFidelidad.Bronce);
            Fake.ComoCliente(cliente);
            GestorSesion.Instance.Cerrar();

            DateTime desde = DateTime.Today.AddDays(-1), hasta = DateTime.Today.AddDays(1);
            Assert.AreEqual("RN-45", Assert.ThrowsException<ReglaNegocioException>(
                () => GestorAuditoria.Instance.Consultar(desde, hasta, null, organizador.Mail)).Regla, "Sin sesión no se consulta.");
            Fake.ComoOrganizador(organizador);
            Assert.AreEqual("RN-45", Assert.ThrowsException<ReglaNegocioException>(
                () => GestorAuditoria.Instance.Consultar(desde, hasta, null, organizador.Mail)).Regla, "Un organizador no consulta Auditoría.");
            Fake.ComoAdministrador();

            string parte = organizador.Mail.Substring(0, organizador.Mail.IndexOf('@')).ToUpperInvariant();
            var delOrganizador = GestorAuditoria.Instance.Consultar(desde, hasta, null, parte);
            Assert.IsTrue(delOrganizador.Count > 0);
            Assert.IsTrue(delOrganizador.All(r => (r.UsuarioMail ?? "").IndexOf(parte, StringComparison.OrdinalIgnoreCase) >= 0
                || (r.UsuarioNombre ?? "").IndexOf(parte, StringComparison.OrdinalIgnoreCase) >= 0),
                "Solo vuelven registros de ese usuario (por correo o nombre, sin distinguir mayúsculas).");
            var suspension = delOrganizador.Single(r => r.Accion == "Gestión de eventos: suspender" && r.EntidadId == evento.Id);
            Assert.AreEqual(evento.Nombre, suspension.EntidadNombre, "El evento se ve por su nombre, no solo por el número.");
            Assert.AreEqual(Fake.Escalar<string>("SELECT CONCAT(Nombre, ' ', Apellido) FROM Usuario WHERE ID = @U", "@U", organizador.Id),
                suspension.UsuarioNombre, "La persona se ve por su nombre.");
            Assert.AreEqual("Estado: Publicado", suspension.ValorAnterior);
            Assert.AreEqual("Estado: Suspendido", suspension.ValorNuevo);

            var cierres = GestorAuditoria.Instance.Consultar(desde, hasta, "Cierre de sesión", cliente.Mail);
            Assert.AreEqual(1, cierres.Count, "Usuario y acción combinados: el único cierre de sesión de ese cliente.");
            Assert.AreEqual(Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE Accion = 'Cierre de sesión' AND UsuarioMail = @M", "@M", cliente.Mail),
                cierres.Count, "SQL: la pantalla muestra lo mismo que la tabla.");
            Assert.AreEqual(0, GestorAuditoria.Instance.Consultar(desde.AddDays(-30), desde, null, cliente.Mail).Count,
                "Fuera del período no vuelve nada.");
            Assert.AreEqual(0, GestorAuditoria.Instance.Consultar(desde, hasta, null, "%").Count,
                "Un «%» se busca literal: no trae todos los registros.");
        }

        // CP-509 — RF-16, RN-29, RN-45, T-218: la devolución guarda cuántas entradas estaban confirmadas y cuántas se
        // devolvieron, con el reembolso; coincide con lo que quedó en la base.
        [TestMethod("CP-509: La devolución guarda en Auditoría las entradas y el reembolso, antes y después")]
        public void CP509_DevolucionGuardaAnteriorYNuevo()
        {
            var cliente = Fake.Cliente(NivelFidelidad.Bronce);
            var evento = Fake.EventoPublicado(1000m, 50);
            var compra = Fake.CompraConfirmada(cliente, evento, 2, true);
            Fake.ComoCliente(cliente);
            long desde = UltimoId();
            var entradas = GestorCompras.Instance.EntradasDe(compra);
            decimal monto = GestorCompras.Instance.Reembolsar(entradas.Take(1).ToList());
            string valores = Fake.Escalar<string>(
                "SELECT CONCAT(ValorAnterior, ' -> ', ValorNuevo) FROM Auditoria WHERE ID > @D AND Accion = 'Devolución' AND EntidadID = @C AND UsuarioID = @U",
                "@D", desde, "@C", compra.Id, "@U", cliente.Id);
            Assert.AreEqual("2 entradas confirmadas -> 1 entrada devuelta · reembolso $ " + monto.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-AR")), valores);
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Entradas WHERE ID_Compra = @C AND Estado = 'Confirmada'", "@C", compra.Id),
                "SQL: queda una entrada confirmada, como dice el después.");
        }

        // CP-516 — RF-16, RN-45, T-218: cifras del tramo opcional «Auditoría y Resguardo» del guion. Aprobar el primer evento de
        // un organizador deja una fila con el evento por su nombre, la administradora por su nombre y «En revisión → Publicado»;
        // la semilla del guion tiene 20 tablas, a Ana Administradora y el evento en revisión que aprueba el guion.
        [TestMethod("CP-516: El tramo «Auditoría y Resguardo» del guion se sostiene con SQL")]
        public void CP516_TramoAuditoriaYResguardo()
        {
            var organizador = Fake.Organizador();
            var evento = Fake.EventoPublicadoPara(organizador, 1000m, 50);
            Fake.CambiarEstadoDeEvento(evento.Id, GestorEventos.EstadoEnRevision);
            Fake.ComoAdministrador();
            long desde = UltimoId();
            GestorEventos.Instance.AprobarPrimerEvento(evento.Id);
            var filas = GestorAuditoria.Instance.Consultar(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), "Gestión de eventos: aprobar primer evento")
                .Where(r => r.Id > desde).ToList();
            Assert.AreEqual(1, filas.Count, "Una fila por la aprobación.");
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE ID > @D AND Accion = 'Gestión de eventos: aprobar primer evento' AND EntidadID = @E", "@D", desde, "@E", evento.Id));
            Assert.AreEqual("Estado: En revisión", filas[0].ValorAnterior);
            Assert.AreEqual("Estado: Publicado", filas[0].ValorNuevo);
            Assert.AreEqual(Fake.Escalar<string>("SELECT Nombre FROM Eventos WHERE ID = @E", "@E", evento.Id), filas[0].EntidadNombre);
            Assert.AreEqual(Fake.Escalar<string>("SELECT CONCAT(Nombre, ' ', Apellido) FROM Usuario WHERE ID = @U", "@U", filas[0].UsuarioId), filas[0].UsuarioNombre);

            string cadena = BaseDePrueba.PrepararBaseGuion();
            using (var c = new Microsoft.Data.SqlClient.SqlConnection(cadena))
            {
                c.Open();
                Func<string, object> uno = sql => { using (var k = new Microsoft.Data.SqlClient.SqlCommand(sql, c)) return k.ExecuteScalar(); };
                Assert.AreEqual(20, Convert.ToInt32(uno("SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0")), "El guion dice «20 tablas».");
                Assert.AreEqual("Ana Administradora", Convert.ToString(uno("SELECT CONCAT(Nombre, ' ', Apellido) FROM Usuario WHERE Mail = 'admin@eventaura.com'")));
                Assert.AreEqual(1, Convert.ToInt32(uno("SELECT COUNT(*) FROM Eventos WHERE Nombre = 'Ciclo de cantautoras del río' AND Estado = 'EnRevision'")));
                Assert.AreEqual(0, Convert.ToInt32(uno("SELECT COUNT(*) FROM Auditoria")), "La semilla arranca sin movimientos: todo lo que se ve lo hizo la demostración.");
            }
        }

        // CP-502 — RF-16, RNF-05, T-218: la migración 18 se puede correr de nuevo sobre una base que ya la tiene, sin errores ni cambios.
        [TestMethod("CP-502: La migración de valores de Auditoría es idempotente")]
        public void CP502_MigracionIdempotente()
        {
            string script = Path.Combine(BaseDePrueba.RaizDelRepositorio(), "BaseDatos", "18-auditoria-valores.sql");
            int filas = Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria");
            BaseDePrueba.EjecutarScript(BaseDePrueba.CadenaDePrueba(), script);
            BaseDePrueba.EjecutarScript(BaseDePrueba.CadenaDePrueba(), script);
            Assert.AreEqual(2, Fake.Escalar<int>("SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Auditoria') AND name IN ('ValorAnterior','ValorNuevo')"));
            Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Auditoria') AND name = 'IX_Auditoria_UsuarioMail'"));
            Assert.AreEqual(filas, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria"), "La migración no toca los registros.");
        }
    }
}
