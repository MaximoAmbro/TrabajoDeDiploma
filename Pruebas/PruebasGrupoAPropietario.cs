using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;
using static Pruebas.InterfazGrupoA;

namespace Pruebas
{
    [TestClass]
    public class PruebasGrupoAPropietario
    {
        // CP-400 — T-71: la selección del filtro es neutra y la grilla no conserva el violeta de acción.
        [TestMethod("CP-400: Listas de espera usa selección neutra en combo y grilla")]
        public void CP400_ListasDeEsperaSeleccionNeutra()
        {
            EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.Organizador();
                Fake.ComoOrganizador(organizador);
                using (var form = new Visual.frmListasEspera { IDUsuario = organizador.Id })
                {
                    Mostrar(form);
                    var combo = ControlDe<ComboBox>(form, "cmbEventos");
                    var grilla = ControlDe<DataGridView>(form, "dgvLista");
                    Assert.AreEqual(DrawMode.OwnerDrawFixed, combo.DrawMode, "El combo debe dibujar su selección con el tema.");
                    Assert.AreEqual(Visual.Tema.Fondo, grilla.DefaultCellStyle.SelectionBackColor,
                        "La selección de la lista no debe usar el violeta reservado a acciones.");
                    Assert.AreEqual(Visual.Tema.Texto, grilla.DefaultCellStyle.SelectionForeColor);
                }
            });
        }

        // CP-402 — T-68: el evento sin sectores ofrece una sola acción para agregarlos.
        [TestMethod("CP-402: Administrar evento no duplica Agregar sector en el estado vacío")]
        public void CP402_AccionUnicaAlAgregarPrimerSector()
        {
            EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.Organizador();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores();
                using (var form = new Visual.Vendedor.frmAdministrarEvento
                {
                    IDUsuario = organizador.Id, IDlocal = evento.IdLocal, IDEvento = evento.Id, NombreEvento = evento.Nombre
                })
                {
                    MostrarRespaldo(form, "administrarEventoWeb");
                    Assert.IsTrue(ControlDe<Visual.Componentes.EstadoVacio>(form, "estadoSinSectores").Visible);
                    Assert.IsFalse(ControlDe<Button>(form, "btnAgregarSector").Visible,
                        "El botón inferior debe ocultarse mientras el estado vacío ofrece Agregar sector.");
                    Assert.IsFalse(ControlDe<Button>(form, "btnEliminarSector").Visible);
                }
            });
        }

        // CP-394 — T-61: Mis locales ocupa el alto disponible y marca la tarjeta elegida.
        [TestMethod("CP-394: Mis locales usa el alto libre y diferencia la selección")]
        public void CP394_MisLocalesUsaAltoDisponible()
        {
            EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.Organizador();
                Fake.ComoOrganizador(organizador);
                foreach (string nombre in new[] { "Local Norte", "Local Sur" })
                    Negocio.GestorLocales.Instance.Registrar(new Entidades.Local { Nombre = nombre, Direccion = "Rosario", Capacidad = 300, IdPropietario = organizador.Id });
                using (var form = new Visual.frmMisLocales { IDUsuario = organizador.Id, ClientSize = new Size(1100, 720) })
                {
                    Mostrar(form);
                    var web = ControlDe<Visual.Web.PanelWeb>(form, "localesWeb");
                    var espera = System.Diagnostics.Stopwatch.StartNew();
                    while (!web.InicializacionTerminada && espera.Elapsed < TimeSpan.FromSeconds(20)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(web.Preparado && web.Visible, "Mis locales debe usar la vista web.");
                    Assert.IsTrue(web.Height >= 400, "La lista debe crecer hasta la fila de acciones inferior.");
                    var script = web.EjecutarScriptAsync("!!document.querySelector('#app .tarjeta.activa')");
                    var esperaScript = System.Diagnostics.Stopwatch.StartNew();
                    while (!script.IsCompleted && esperaScript.Elapsed < TimeSpan.FromSeconds(5)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(script.IsCompleted, "WebView2 debe responder la comprobación de selección.");
                    Assert.AreEqual("true", (script.GetAwaiter().GetResult() ?? string.Empty).Trim('"'),
                        "La tarjeta inicial elegida debe distinguirse en la grilla.");
                }
            });
        }

        // CP-395 — T-62: la grilla de eventos del local llega hasta las acciones inferiores.
        [TestMethod("CP-395: Eventos del local muestra estados completos en toda la grilla")]
        public void CP395_EventosDelLocalSinCorteInferior()
        {
            EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.Organizador();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                using (var form = new Visual.Vendedor.frmEventosLocal
                {
                    IDUsuario = organizador.Id, IDlocal = evento.IdLocal, NombreUsuario = organizador.Mail,
                    NombreLocal = "Local de eventos", ClientSize = new Size(1100, 720)
                })
                {
                    Mostrar(form);
                    var web = ControlDe<Visual.Web.PanelWeb>(form, "eventosLocalWeb");
                    var espera = System.Diagnostics.Stopwatch.StartNew();
                    while (!web.InicializacionTerminada && espera.Elapsed < TimeSpan.FromSeconds(20)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(web.Preparado && web.Visible, "Eventos del local debe usar la vista web.");
                    Assert.IsTrue(web.Height >= 400, "La grilla debe extenderse hasta las acciones inferiores.");
                    Assert.IsFalse(ControlDe<Button>(form, "btnAgregarEvento").Visible, "La fila de acciones WinForms no debe duplicarse debajo de las tarjetas web.");
                    var script = web.EjecutarScriptAsync("(()=>{const e=document.querySelector('.eventos-local .etiqueta');return !!e&&e.textContent==='Publicado'&&!!document.querySelector('.acciones-gestion')&&e.getBoundingClientRect().bottom<=document.querySelector('#app').getBoundingClientRect().bottom})()");
                    var esperaScript = System.Diagnostics.Stopwatch.StartNew();
                    while (!script.IsCompleted && esperaScript.Elapsed < TimeSpan.FromSeconds(5)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(script.IsCompleted, "WebView2 debe responder la medida de la etiqueta.");
                    Assert.AreEqual("true", (script.GetAwaiter().GetResult() ?? string.Empty).Trim('"'), "La etiqueta de estado debe verse completa en la tarjeta.");
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(form, "B2-EventosDelLocal");
                    var etiquetas = web.EjecutarScriptAsync("(()=>{const tarjeta=document.querySelector('.eventos-local .tarjeta');return getComputedStyle(tarjeta).alignContent})()");
                    var relojCss = System.Diagnostics.Stopwatch.StartNew();
                    while (!etiquetas.IsCompleted && relojCss.ElapsedMilliseconds < 3000) Application.DoEvents();
                    Assert.IsTrue(etiquetas.IsCompleted);
                    Assert.AreEqual("\"start\"", etiquetas.Result, "Las etiquetas no deben estirarse al igualar el alto de las tarjetas.");
                    void Pulsar(string texto, Func<bool> resultado)
                    {
                        string selector = "Array.from(document.querySelectorAll('.acciones-gestion button'))";
                        var clic = web.EjecutarScriptAsync(selector + ".find(b=>b.textContent===" +
                            Newtonsoft.Json.JsonConvert.SerializeObject(texto) + ").click()");
                        var relojAccion = System.Diagnostics.Stopwatch.StartNew();
                        while ((!clic.IsCompleted || !resultado()) && relojAccion.ElapsedMilliseconds < 5000)
                        {
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(10);
                        }
                        Assert.IsTrue(clic.IsCompleted && !clic.IsFaulted && resultado(), texto);
                    }
                    Pulsar("Agregar evento", () => Application.OpenForms.OfType<Visual.Propietario.frmAgregarEvento>().Any(f => f.Visible));
                    Application.OpenForms.OfType<Visual.Propietario.frmAgregarEvento>().Single().Close();
                    void SeleccionarTarjeta()
                    {
                        web.EjecutarScriptAsync("document.querySelector('.eventos-local button').click()");
                        bool AdministrarHabilitado()
                        {
                            var consulta = web.EjecutarScriptAsync("Array.from(document.querySelectorAll('.acciones-gestion button')).some(b=>b.textContent==='Administrar evento'&&!b.disabled)");
                            var reloj = System.Diagnostics.Stopwatch.StartNew();
                            while (!consulta.IsCompleted && reloj.ElapsedMilliseconds < 1000) Application.DoEvents();
                            return consulta.Status == System.Threading.Tasks.TaskStatus.RanToCompletion && consulta.Result == "true";
                        }
                        var relojSeleccion = System.Diagnostics.Stopwatch.StartNew();
                        while (!AdministrarHabilitado() && relojSeleccion.ElapsedMilliseconds < 5000) Application.DoEvents();
                        Assert.IsTrue(AdministrarHabilitado(), "La tarjeta seleccionada debe habilitar las acciones.");
                    }
                    SeleccionarTarjeta();
                    Pulsar("Administrar evento", () => Application.OpenForms.OfType<Visual.Vendedor.frmAdministrarEvento>().Any(f => f.Visible));
                    Application.OpenForms.OfType<Visual.Vendedor.frmAdministrarEvento>().Single().Close();
                    SeleccionarTarjeta();
                    DialogosPrueba.Comprobar(() => Pulsar("Eliminar evento",
                        () => GestorEventos.Instance.ObtenerPorId(evento.Id) == null),
                        new DialogoEsperado { Titulo = "Eliminar evento", Texto = evento.Nombre, Respuesta = DialogResult.Yes });
                    Pulsar("Volver", () => Application.OpenForms.OfType<Visual.frmMisLocales>().Any(f => f.Visible));

                }
            });
        }

        // CP-396 — T-60: Auditoría deja de empezar en una franja sin título.
        [TestMethod("CP-396: Auditoría muestra un título con la jerarquía del sistema")]
        public void CP396_AuditoriaConTituloVisible()
        {
            EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var form = new Visual.frmAuditoria())
                {
                    Mostrar(form);
                    var web = ControlDe<Visual.Web.PanelWeb>(form, "auditoriaWeb");
                    var espera = System.Diagnostics.Stopwatch.StartNew();
                    while (!web.InicializacionTerminada && espera.Elapsed < TimeSpan.FromSeconds(20)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(web.Preparado && web.Visible, "Auditoría debe mostrar su vista web.");
                    var titulo = System.Linq.Enumerable.Single(
                        System.Linq.Enumerable.OfType<Visual.Componentes.EtiquetaTitulo>(form.Controls));
                    Assert.AreEqual("Auditoría", titulo.Text);
                    Assert.IsTrue(titulo.Visible && titulo.Font.SizeInPoints >= 18 && titulo.Bottom <= web.Top,
                        "El título nativo debe destacar y quedar encima del contenido.");
                    var script = web.EjecutarScriptAsync("document.querySelector('#app h2') === null");
                    var esperaScript = System.Diagnostics.Stopwatch.StartNew();
                    while (!script.IsCompleted && esperaScript.Elapsed < TimeSpan.FromSeconds(5)) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
                    Assert.IsTrue(script.IsCompleted, "WebView2 debe responder el tamaño del título.");
                    Assert.AreEqual("true", (script.GetAwaiter().GetResult() ?? string.Empty).Trim('"'), "La vista web no debe duplicar el título.");
                }
            });
        }

        // CP-386 — T-52: cerrar una ventana secundaria devuelve al menú que la abrió.
        [TestMethod("CP-386: X en ventanas secundarias de Administrador y Organizador vuelve al origen")]
        public void CP386_CerrarSecundariaDevuelveAlMenuOrigen()
        {
            EnSta(() =>
            {
                Usuario organizador = Fake.Organizador();
                Fake.ComoOrganizador(organizador);
                using (var menu = new Visual.frmMenuPropietario { IDUsuario = organizador.Id, NombreUsuario = organizador.Mail })
                {
                    Mostrar(menu);
                    ControlDe<Button>(menu, "btnMisLocales").PerformClick();
                    var locales = Application.OpenForms.OfType<Visual.frmMisLocales>().Single(f => f.Visible);
                    Assert.IsFalse(menu.Visible);
                    locales.Close();
                    Assert.IsTrue(menu.Visible, "Cerrar Mis locales debe restaurar el menú del Organizador.");
                }

                Fake.ComoAdministrador();
                using (var menu = new Visual.frmMenuAdministrador { IDUsuario = GestorSesion.Instance.UsuarioActual.Id })
                {
                    Mostrar(menu);
                    ControlDe<Button>(menu, "btnCrearAdministrador").PerformClick();
                    var alta = Application.OpenForms.OfType<Visual.frmCrearUsuario>().Single(f => f.Visible);
                    Assert.IsFalse(menu.Visible);
                    alta.Close();
                    Assert.IsTrue(menu.Visible, "Cerrar Crear administrador debe restaurar el menú del Administrador.");
                }
            });
        }

        // CP-403 ? Reportes globales comparte la ventana con el lateral de plataforma.
        [TestMethod("CP-403: Reportes globales se abre y vuelve dentro del panel")]
        public void CP403_ReporteGlobalIntegrado()
        {
            EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var menu = new Visual.frmMenuAdministrador { IDUsuario = GestorSesion.Instance.UsuarioActual.Id })
                {
                    Mostrar(menu);
                    ControlDe<Button>(menu, "btnReportesGlobales").PerformClick();
                    var reporte = ControlDe<Visual.frmReportes>(menu, "frmReportes");
                    Assert.IsFalse(reporte.TopLevel);
                    Assert.IsTrue(menu.Visible && reporte.Visible);
                    var web = ControlDe<Visual.Web.PanelWeb>(reporte, "reporteWeb");
                    var reloj = System.Diagnostics.Stopwatch.StartNew();
                    while (!web.InicializacionTerminada && reloj.ElapsedMilliseconds < 10000)
                    {
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(10);
                    }
                    Assert.IsTrue(web.Preparado);
                    foreach (var control in new Control[] { ControlDe<Button>(reporte, "btnGenerar"),
                        ControlDe<Button>(reporte, "btnExportar"), ControlDe<DateTimePicker>(reporte, "dtpHasta") })
                        Assert.IsTrue(reporte.ClientRectangle.Contains(control.Bounds), control.Name);
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(menu, "ReportesGlobales");
                    ControlDe<Button>(reporte, "btnVolver").PerformClick();
                    Assert.IsTrue(reporte.IsDisposed && menu.Visible);
                }
            });
        }

        // CP-385 — T-49/RNF-03: las dos ventanas de administración respetan el techo de alto.
        [TestMethod("CP-385: Auditoría y revisión de eventos no superan 790 px")]
        public void CP385_AlturaDePantallasDeAdministracion()
        {
            EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var auditoria = new Visual.frmAuditoria())
                {
                    Mostrar(auditoria);
                    Assert.IsTrue(auditoria.Height <= 790, "Auditoría excede el alto máximo: " + auditoria.Size);
                }
                using (var revision = new Visual.frmRevisarEventos())
                {
                    Mostrar(revision);
                    Assert.IsTrue(revision.Height <= 790, "Revisión de eventos excede el alto máximo: " + revision.Size);
                }
            });
        }

        // CP-69 — RF-12, RNF-03, RN-39; PA-04, C9.1/9.17: selector y acciones accesibles.
        [DataTestMethod]
        [DataRow(1f, DisplayName = "CP-69: Agregar evento conserva selector y acciones al 100 por ciento")]
        [DataRow(1.5f, DisplayName = "CP-69: Agregar evento conserva acciones en notebook al 150 por ciento")]
        public void CP69_SelectorYAcciones(float factor)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                using (var form = new Visual.Propietario.frmAgregarEvento())
                {
                    MostrarRespaldo(form, "agregarEventoWeb");
                    DateTimePicker preventa = ControlDe<DateTimePicker>(form, "dtpFinPreventa");
                    Assert.IsTrue(preventa.ShowCheckBox);
                    Assert.IsFalse(preventa.Checked);
                    Assert.AreEqual(DateTimePickerFormat.Custom, preventa.Format);
                    Assert.AreEqual("dd/MM/yyyy HH:mm", preventa.CustomFormat);
                    var controles = form.Controls.Cast<Control>().Prepend(form).ToArray();
                    var fuentes = controles.Select(c => c.Font).ToArray();
                    form.Scale(new SizeF(factor, factor));
                    for (int i = 0; i < controles.Length; i++)
                        controles[i].Font = new Font(fuentes[i].FontFamily, fuentes[i].SizeInPoints * factor, fuentes[i].Style);
                    form.Size = new Size(Math.Min(form.Width, 1366), Math.Min(form.Height, 728));
                    form.PerformLayout();
                    foreach (string nombre in new[] { "btnRegistrar", "lblVolver" })
                    {
                        Control accion = ControlDe<Control>(form, nombre);
                        Assert.IsTrue(accion.Visible);
                        Assert.IsTrue(form.ClientRectangle.Contains(accion.Bounds), nombre + " fuera del área cliente: " + accion.Bounds +
                            "; cliente=" + form.ClientRectangle + "; ventana=" + form.Size);
                        foreach (Control hermano in accion.Parent.Controls)
                            if (hermano != accion && hermano.Visible && !string.IsNullOrEmpty(hermano.Text))
                                Assert.IsFalse(accion.Bounds.IntersectsWith(hermano.Bounds), nombre + " se superpone con " + hermano.Name);
                    }
                }
            });
        }

        // CP-70 — RF-12; PA-05, 4.6/C.4: Tab y alta/listado de un local desde la interfaz.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-70: Registrar local recorre los campos con Tab")]
        [DataRow(true, DisplayName = "CP-70: Alta de local aparece en la base y en Mis locales")]
        public void CP70_RegistrarLocal(bool registrar)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Usuario propietario = Fake.Organizador();
                Fake.ComoOrganizador();
                using (var form = new Visual.frmRegistrarLocal { IDUsuario = propietario.Id })
                {
                    Mostrar(form);
                    if (!registrar)
                    {
                        ControlDe<TextBox>(form, "txtNombre").Select();
                        foreach (string nombre in new[] { "txtDireccion", "txtAltura", "txtCapacidad", "lblyatengocuen", "btnregistrarse" })
                        {
                            Assert.IsTrue(form.SelectNextControl(form.ActiveControl, true, true, true, false));
                            Assert.AreSame(ControlDe<Control>(form, nombre), form.ActiveControl);
                        }
                        return;
                    }
                    string nombreLocal = "test Local " + Guid.NewGuid().ToString("N");
                    ControlDe<TextBox>(form, "txtNombre").Text = nombreLocal;
                    ControlDe<TextBox>(form, "txtDireccion").Text = "Mitre";
                    ControlDe<TextBox>(form, "txtAltura").Text = "123";
                    ControlDe<TextBox>(form, "txtCapacidad").Text = "500";
                    DialogosPrueba.Comprobar(() => ControlDe<Button>(form, "btnregistrarse").PerformClick(),
                        new DialogoEsperado { Texto = "Local registrado correctamente" });
                    Local local = GestorLocales.Instance.PorPropietario(propietario.Id).Single(l => l.Nombre == nombreLocal);
                    Assert.AreEqual(500, local.Capacidad);
                    Assert.AreEqual("Mitre 123", local.Direccion);
                    using (var listado = new Visual.frmMisLocales { IDUsuario = propietario.Id })
                    {
                        Mostrar(listado);
                        DataGridViewRow fila = ControlDe<DataGridView>(listado, "dgvLocales").Rows.Cast<DataGridViewRow>()
                            .Single(f => Convert.ToString(f.Cells["Nombre"].Value) == nombreLocal);
                        Assert.AreEqual(local.Id, Convert.ToInt32(fila.Cells["ID"].Value));
                        Assert.AreEqual(500, Convert.ToInt32(fila.Cells["Capacidad"].Value));
                    }
                }
            });
        }

        // CP-71 — RF-12, RNF-02; PA-06, C.12/C.13: formato y selección de un local con CurrentCell.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-71: Mis locales aplica las propiedades y el color del tema")]
        [DataRow(true, DisplayName = "CP-71: CurrentCell abre eventos del segundo local")]
        public void CP71_GrillaYSeleccionDelLocal(bool navegar)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Fake.EventoPublicado(1000m, 5);
                Fake.EventoPublicado(1000m, 5);
                Usuario propietario = Fake.Organizador();
                Fake.ComoOrganizador();
                using (var form = new Visual.frmMisLocales { IDUsuario = propietario.Id })
                {
                    Mostrar(form);
                    DataGridView grilla = ControlDe<DataGridView>(form, "dgvLocales");
                    if (!navegar)
                    {
                        Assert.IsFalse(grilla.Columns["ID"].Visible);
                        CollectionAssert.AreEqual(new[] { "Nombre del local", "Dirección", "Capacidad" },
                            grilla.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => c.HeaderText).ToArray());
                        Assert.IsTrue(grilla.ReadOnly);
                        Assert.IsFalse(grilla.AllowUserToAddRows);
                        Assert.AreEqual(DataGridViewSelectionMode.FullRowSelect, grilla.SelectionMode);
                        Assert.AreEqual(DataGridViewAutoSizeColumnsMode.Fill, grilla.AutoSizeColumnsMode);
                        Assert.AreEqual(DataGridViewContentAlignment.MiddleRight, grilla.Columns["Capacidad"].DefaultCellStyle.Alignment);
                        Assert.AreEqual(Visual.Tema.FilaAlterna, grilla.AlternatingRowsDefaultCellStyle.BackColor);
                    }
                    else
                    {
                        Assert.IsTrue(grilla.Rows.Count >= 2);
                        int local = Convert.ToInt32(grilla.Rows[1].Cells["ID"].Value);
                        grilla.CurrentCell = grilla.Rows[1].Cells["Nombre"];
                        DialogosPrueba.Comprobar(() => ControlDe<Button>(form, "btnEventosLocal").PerformClick());
                        Visual.Vendedor.frmEventosLocal eventos = Application.OpenForms.OfType<Visual.Vendedor.frmEventosLocal>().Single(f => f.Visible);
                        Assert.AreEqual(local, eventos.IDlocal);
                        Assert.IsFalse(form.Visible);
                    }
                }
            });
        }

        // CP-72 — RF-12; PA-07, 4.2/C.5: texto del botón y dos separadores decimales.
        [DataTestMethod]
        [DataRow("boton", DisplayName = "CP-72: El botón de sectores dice Agregar sector")]
        [DataRow("12500,50", DisplayName = "CP-72: Sector acepta precio con coma decimal")]
        [DataRow("12500.50", DisplayName = "CP-72: Sector acepta precio con punto decimal")]
        public void CP72_PrecioYBotonDelSector(string precio)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Evento evento = Fake.EventoBorradorSinSectores();
                using (var form = SectorPara(evento))
                {
                    MostrarRespaldo(form, "agregarSectorWeb");
                    Button boton = ControlDe<Button>(form, "btnregistrarse");
                    if (precio == "boton") { Assert.AreEqual("Agregar sector", boton.Text); return; }
                    CompletarSector(form, "Decimal", "10", precio);
                    DialogosPrueba.Comprobar(() => boton.PerformClick(),
                        new DialogoEsperado { Titulo = "Agregar sector", Texto = "Sector agregado correctamente." });
                    Assert.AreEqual(12500.50m, GestorEventos.Instance.Sectores(evento.Id).Single().Precio);
                }
            });
        }

        // CP-73 — RF-12, RN-06; PA-08, C.6/C.7: alta en borrador y categoría obligatoria.
        [DataTestMethod]
        [DataRow(true, DisplayName = "CP-73: Alta de evento guarda y lista un borrador")]
        [DataRow(false, DisplayName = "CP-73: Sin categoría no se inserta el evento")]
        public void CP73_AltaDeEvento(bool categoria)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Evento referencia = Fake.EventoBorradorSinSectores();
                Local local = GestorLocales.Instance.PorId(referencia.IdLocal);
                int antes = GestorEventos.Instance.PorLocal(local.Id).Count;
                string nombre = "test Evento " + Guid.NewGuid().ToString("N");
                using (var form = new Visual.Propietario.frmAgregarEvento { IDlocal = local.Id, IDUsuario = local.IdPropietario })
                {
                    MostrarRespaldo(form, "agregarEventoWeb");
                    var selectorFecha = ControlDe<DateTimePicker>(form, "dtEvento");
                    Assert.AreEqual(DateTimePickerFormat.Custom, selectorFecha.Format);
                    Assert.AreEqual("dd/MM/yyyy HH:mm", selectorFecha.CustomFormat);
                    Assert.AreEqual(0, selectorFecha.Value.Minute);
                    Assert.IsTrue(selectorFecha.Value > DateTime.Now, "El horario sugerido debe ser la próxima hora completa.");
                    ControlDe<TextBox>(form, "txtNombre").Text = nombre;
                    selectorFecha.Value = DateTime.Today.AddDays(30).AddHours(21).AddMinutes(17);
                    var registrar = ControlDe<Button>(form, "btnRegistrar");
                    if (!categoria)
                    {
                        DialogosPrueba.Comprobar(registrar.PerformClick,
                            new DialogoEsperado { Texto = "Seleccioná la categoría del evento." });
                        Assert.AreEqual(antes, GestorEventos.Instance.PorLocal(local.Id).Count);
                        Assert.IsTrue(form.Visible);
                        return;
                    }
                    ControlDe<ComboBox>(form, "cmbCategoria").SelectedIndex = 0;
                    DialogosPrueba.Comprobar(registrar.PerformClick);
                    Evento creado = GestorEventos.Instance.PorLocal(local.Id).Single(e => e.Nombre == nombre);
                    Assert.AreEqual(GestorEventos.EstadoBorrador, creado.Estado);
                    Assert.AreEqual(selectorFecha.Value, creado.Fecha, "Se debe conservar la hora elegida al guardar el evento.");
                    Visual.Vendedor.frmEventosLocal listado = Application.OpenForms.OfType<Visual.Vendedor.frmEventosLocal>().Single(f => f.Visible);
                    listado.Size = listado.MinimumSize;
                    VerificarConfirmacionBorradorNativa(listado);
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(listado, "t165-respaldo-borrador-minimo");
                    listado.WindowState = FormWindowState.Maximized;
                    VerificarConfirmacionBorradorNativa(listado);
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(listado, "t165-respaldo-borrador-maximizado");
                    DataGridViewRow fila = ControlDe<DataGridView>(listado, "dgvEventos").Rows.Cast<DataGridViewRow>()
                        .Single(f => Convert.ToInt32(f.Cells["ID"].Value) == creado.Id);
                    Assert.AreEqual("Borrador", Convert.ToString(fila.Cells["Estado"].Value));
                }
            });
        }

        // CP-384 — T-48: el alta presenta el motivo y no guarda una fecha pasada.
        [TestMethod("CP-384: Alta de evento informa que la fecha debe ser futura")]
        public void CP384_AltaRechazaFechaPasadaConAviso()
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Evento referencia = Fake.EventoBorradorSinSectores();
                Local local = GestorLocales.Instance.PorId(referencia.IdLocal);
                int cantidadAntes = GestorEventos.Instance.PorLocal(local.Id).Count;
                using (var form = new Visual.Propietario.frmAgregarEvento { IDlocal = local.Id, IDUsuario = local.IdPropietario })
                {
                    MostrarRespaldo(form, "agregarEventoWeb");
                    ControlDe<TextBox>(form, "txtNombre").Text = "test Evento con fecha pasada";
                    ControlDe<DateTimePicker>(form, "dtEvento").Value = DateTime.Now.AddDays(-1);
                    ControlDe<ComboBox>(form, "cmbCategoria").SelectedIndex = 0;
                    ControlDe<Button>(form, "btnRegistrar").PerformClick();
                    var fecha = ControlDe<DateTimePicker>(form, "dtEvento");
                    var aviso = ControlDe<Label>(form, "errorInline_dtEvento");
                    Assert.IsTrue(aviso.Visible);
                    Assert.IsTrue(fecha.Focused, "La validación debe devolver el foco a la fecha.");
                    Assert.IsTrue(aviso.Top >= fecha.Bottom && aviso.Bottom <= ControlDe<Label>(form, "lblCategoria").Top,
                        "El error debe verse debajo de la fecha sin tapar el rótulo Categoría.");
                    StringAssert.Contains(aviso.Text, "La fecha del evento debe ser futura.");
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(form, "t165-respaldo-fecha-minimo");
                    form.WindowState = FormWindowState.Maximized;
                    PruebasInteraccionPantallas.CapturarSiSeSolicito(form, "t165-respaldo-fecha-maximizado");
                    Assert.IsTrue(form.Visible, "El alta debe conservar los datos para corregir la fecha.");
                    Assert.AreEqual(cantidadAntes, GestorEventos.Instance.PorLocal(local.Id).Count,
                        "Una fecha pasada no debe crear el borrador.");
                }
            });
        }
        // CP-74 — RF-12, RN-06/RN-54: agregar sectores no publica y el primer evento va a revisión.
        [DataTestMethod]
        [DataRow(0, DisplayName = "CP-74: Sector de capacidad cero conserva Borrador")]
        [DataRow(10, DisplayName = "CP-74: Agregar sector conserva Borrador antes de publicar")]
        public void CP74_PublicacionAlAgregarSector(int capacidad)
        {
            EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                Evento evento = Fake.EventoBorradorSinSectores(organizador);
                Local local = GestorLocales.Instance.PorId(evento.IdLocal);
                using (var administrar = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = local.Id, IDUsuario = local.IdPropietario, NombreEvento = evento.Nombre })
                {
                    MostrarRespaldo(administrar, "administrarEventoWeb");
                    DialogosPrueba.Comprobar(() => ControlDe<Button>(ControlDe<Visual.Componentes.EstadoVacio>(administrar, "estadoSinSectores"), "accionVacio").PerformClick());
                    Application.DoEvents();
                    Visual.Vendedor.frmAgregarSector sector = Application.OpenForms.OfType<Visual.Vendedor.frmAgregarSector>().Single(f => f.Visible);
                    PrepararRespaldo(sector, "agregarSectorWeb");
                    CompletarSector(sector, "Nuevo", capacidad.ToString(), "1000");
                    DialogosPrueba.Comprobar(() => ControlDe<Button>(sector, "btnregistrarse").PerformClick(),
                        new DialogoEsperado { Titulo = "Agregar sector", Texto = "Sector agregado correctamente." });
                    Assert.AreEqual(capacidad, GestorEventos.Instance.Sectores(evento.Id).Single().Capacidad);
                    string estado = GestorEventos.EstadoBorrador;
                    Assert.AreEqual(estado, GestorEventos.Instance.ObtenerPorId(evento.Id).Estado);
                    if (capacidad > 0)
                    {
                        using (var publicar = new Visual.Vendedor.frmAdministrarEvento
                            { IDEvento = evento.Id, IDlocal = local.Id, IDUsuario = local.IdPropietario, NombreEvento = evento.Nombre })
                        {
                            MostrarRespaldo(publicar, "administrarEventoWeb");
                            Assert.IsTrue(ControlDe<Button>(publicar, "btnPublicarEvento").Visible);
                            ControlDe<Button>(publicar, "btnPublicarEvento").PerformClick();
                        }
                        estado = GestorEventos.EstadoEnRevision; // el primer evento del organizador espera revisión.
                        Assert.AreEqual(estado, GestorEventos.Instance.ObtenerPorId(evento.Id).Estado);
                    }
                    using (var listado = new Visual.Vendedor.frmEventosLocal { IDlocal = local.Id, IDUsuario = local.IdPropietario })
                    {
                        Mostrar(listado);
                        DataGridViewRow fila = ControlDe<DataGridView>(listado, "dgvEventos").Rows.Cast<DataGridViewRow>()
                            .Single(f => Convert.ToInt32(f.Cells["ID"].Value) == evento.Id);
                        Assert.AreEqual(estado, Convert.ToString(fila.Cells["Estado"].Value));
                    }
                }
            });
        }

        // CP-75 — RF-12, RN-38/RN-06; PA-10, C.10/C.11: avisos y persistencia tras rechazar.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-75: RN-38 informa capacidad disponible sin insertar")]
        [DataRow(true, DisplayName = "CP-75: RN-06 informa el código y conserva el último sector")]
        public void CP75_ReglasDeCapacidadDesdeLaPantalla(bool eliminar)
        {
            EnSta(() =>
            {
                Fake.ComoOrganizador();
                Evento evento = eliminar ? Fake.EventoPublicado(1000m, 5) : Fake.EventoBorradorSinSectores();
                Local local = GestorLocales.Instance.PorId(evento.IdLocal);
                if (!eliminar)
                {
                    Fake.CambiarCapacidadDeLocal(local.Id, 1000);
                    using (var form = SectorPara(evento))
                    {
                        MostrarRespaldo(form, "agregarSectorWeb");
                        CompletarSector(form, "Excesivo", "1001", "1000");
                        DialogosPrueba.Comprobar(ControlDe<Button>(form, "btnregistrarse").PerformClick);
                        var capacidad = ControlDe<TextBox>(form, "txtCapacidad");
                        var aviso = ControlDe<Label>(form, "errorInline_txtCapacidad");
                        Assert.IsTrue(aviso.Visible && capacidad.Focused);
                        StringAssert.Contains(aviso.Text, "La capacidad del local es 1000; ya asignaste 0; quedan 1000.");
                        Assert.IsTrue(aviso.Top >= capacidad.Bottom && aviso.Bottom <= ControlDe<Label>(form, "label5").Top);
                        Assert.AreEqual(0, GestorEventos.Instance.Sectores(evento.Id).Count);
                        PruebasInteraccionPantallas.CapturarSiSeSolicito(form, "t175-respaldo-minimo");
                        form.WindowState = FormWindowState.Maximized;
                        PruebasInteraccionPantallas.CapturarSiSeSolicito(form, "t175-respaldo-maximizado");
                    }
                    return;
                }
                int idSector = GestorEventos.Instance.Sectores(evento.Id).Single().Id;
                Fake.ComoOrganizador();
                using (var form = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = local.Id, IDUsuario = local.IdPropietario })
                {
                    MostrarRespaldo(form, "administrarEventoWeb");
                    DataGridView grilla = ControlDe<DataGridView>(form, "dgvSectores");
                    grilla.CurrentCell = grilla.Rows[0].Cells["Nombre"];
                    try
                    {
                        DialogosPrueba.Comprobar(() => ControlDe<Button>(form, "btnEliminarSector").PerformClick(),
                            new DialogoEsperado { Texto = "último con capacidad mayor que cero" });
                    }
                    finally
                    {
                        CollectionAssert.AreEqual(new[] { idSector },
                            GestorEventos.Instance.Sectores(evento.Id).Select(s => s.Id).ToArray());
                    }
                }
            });
        }

        private static Visual.Vendedor.frmAgregarSector SectorPara(Evento evento)
        {
            Local local = GestorLocales.Instance.PorId(evento.IdLocal);
            return new Visual.Vendedor.frmAgregarSector
                { IDEvento = evento.Id, IDlocal = local.Id, IDUsuario = local.IdPropietario, NombreEvento = evento.Nombre };
        }

        private static void CompletarSector(Form form, string nombre, string capacidad, string precio)
        {
            ControlDe<TextBox>(form, "txtNombre").Text = nombre;
            ControlDe<TextBox>(form, "txtCapacidad").Text = capacidad;
            ControlDe<TextBox>(form, "txtPrecio").Text = precio;
        }
    }
}
