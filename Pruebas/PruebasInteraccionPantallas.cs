using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    [TestClass]
    public sealed class PruebasInteraccionPantallas
    {
        public TestContext TestContext { get; set; }

        // CP-360 — RF-07, RNF-02: un fallo del PDF no revierte ni oculta el pago confirmado.
        [TestMethod("CP-360: Fallo al generar el ticket conserva el pedido y muestra recuperación")]
        public void CP360_FalloDeTicketDejaCompraRecuperable()
        {
            if (Environment.GetEnvironmentVariable("EVENTAURA_CP360_HIJO") == "1")
            {
                ProbarExportacionSinIText();
                return;
            }
            using (var pantalla = new Visual.FrmCompraCliente())
            {
                pantalla.CrearTickets = _ => { throw new IOException("Documentos no permite escritura"); };
                var confirmacion = pantalla.CrearConfirmacion(new Entidades.Compra { Id = 804, TotalPagado = 1200m });
                using (confirmacion)
                {
                    Assert.IsTrue(pantalla.CompraFinalizada, "El pago ya fue confirmado y no debe ofrecerse un segundo cobro.");
                    Assert.AreEqual(0, confirmacion.Rutas.Count);
                    StringAssert.Contains(confirmacion.AvisoTicket, "pedido EA-000804");
                    StringAssert.Contains(confirmacion.AvisoTicket, "Mis entradas");
                    StringAssert.Contains(confirmacion.AvisoTicket, "Documentos");
                }
            }

            string raiz = Path.GetDirectoryName(typeof(PruebasInteraccionPantallas).Assembly.Location);
            string temporal = Path.Combine(Path.GetTempPath(), "EventAura-CP360-" + Guid.NewGuid().ToString("N"));
            CopiarCarpeta(raiz, temporal);
            try
            {
                string[] itext = Directory.GetFiles(temporal, "itext*.dll", SearchOption.AllDirectories);
                Assert.IsTrue(itext.Length > 0, "La copia debe contener las DLL de iText antes de simular la instalación incompleta.");
                foreach (string archivo in itext) File.Delete(archivo);

                string vstest = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Microsoft Visual Studio", "2022", "BuildTools", "Common7", "IDE", "CommonExtensions", "Microsoft", "TestWindow", "vstest.console.exe");
                Assert.IsTrue(File.Exists(vstest), "Se requiere vstest.console.exe para ejecutar la copia aislada sin iText.");
                var inicio = new ProcessStartInfo(vstest,
                    "\"" + Path.Combine(temporal, "Pruebas.dll") + "\" /TestCaseFilter:\"FullyQualifiedName~" + nameof(CP360_FalloDeTicketDejaCompraRecuperable) + "\" /Logger:console;verbosity=normal")
                { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
                inicio.EnvironmentVariables["EVENTAURA_CP360_HIJO"] = "1";
                inicio.EnvironmentVariables["EVENTAURA_TEST_ROOT"] = BaseDePrueba.RaizDelRepositorio();
                using (var proceso = Process.Start(inicio))
                {
                    string salida = proceso.StandardOutput.ReadToEnd();
                    string error = proceso.StandardError.ReadToEnd();
                    Assert.IsTrue(proceso.WaitForExit(120000), "La exportación sin iText debe terminar.");
                    Assert.AreEqual(0, proceso.ExitCode, salida + Environment.NewLine + error);
                    Assert.IsTrue(salida.Contains("CP-360"), salida);
                }
            }
            finally { if (Directory.Exists(temporal)) Directory.Delete(temporal, true); }
        }

        private static void ProbarExportacionSinIText()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                string carpeta = Path.Combine(Path.GetTempPath(), "EventAura-CP360-PDF-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(carpeta);
                try
                {
                    using (var reportes = new Visual.frmReportes { CarpetaExportacion = carpeta })
                    {
                        InterfazGrupoA.Mostrar(reportes);
                        var exportar = InterfazGrupoA.ControlDe<Button>(reportes, "btnExportar");
                        Assert.IsTrue(exportar.Enabled, "El reporte inicial debe quedar listo para exportar.");
                        exportar.PerformClick();
                        var aviso = InterfazGrupoA.ControlDe<Label>(reportes, "avisoSistema");
                        StringAssert.Contains(aviso.Text, "Falta un archivo necesario");
                    }
                }
                finally
                {
                    foreach (string archivo in Directory.GetFiles(carpeta)) File.Delete(archivo);
                    Directory.Delete(carpeta);
                }
            });
        }

        // CP-364 — RF-14, RN-43: el alta verificada avanza al acceso sin reiniciar el registro.
        [TestMethod("CP-364: El alta web completa correo y continúa al acceso sin volver a crear la cuenta")]
        public void CP364_AltaWebCompletaElRecorridoHastaAcceso()
        {
            SeleccionEnviadorCodigos.Actual = new EnviadorSimulado();
            InterfazGrupoA.EnSta(() =>
            {
                string correo = Fake.MailNuevo();
                using (var bienvenida = new Visual.frmBienvenida())
                {
                    InterfazGrupoA.Mostrar(bienvenida);
                    Assert.IsTrue(bienvenida.ClientSize.Width >= 1100 && bienvenida.ClientSize.Height >= 720,
                        "La bienvenida debe abrir al tamaño horizontal de su maqueta.");
                    var panelBienvenida = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(bienvenida, "bienvenidaWeb");
                    Esperar(() => panelBienvenida.Preparado && panelBienvenida.Visible, "La bienvenida debe abrir su vista web.");
                    Ejecutar(panelBienvenida, "document.querySelector('[data-destino=alta]').click()" );

                    var alta = EsperarFormulario<Visual.frmCrearUsuario>("El botón de alta de la bienvenida debe abrir Crear cuenta.");
                    alta.ClientSize = new System.Drawing.Size(1100, 720);
                    Assert.IsTrue(alta.ClientSize.Width >= 1100 && alta.ClientSize.Height >= 720,
                        "El alta debe abrir al tamaño horizontal de su maqueta.");
                    var panelAlta = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "altaCuentaWeb");
                    Esperar(() => panelAlta.Preparado && panelAlta.Visible, "El alta debe mostrar la maqueta web y no el respaldo WinForms.");
                    Assert.IsFalse(alta.Controls.Find("checkbxShowPass", true).Single().Visible,
                        "El checkbox WinForms solo pertenece al respaldo y no debe aparecer encima del alta web.");
                    string opciones = Ejecutar(panelAlta, "document.querySelector('[data-vista=elegir]').innerText");
                    StringAssert.Contains(opciones, "Quiero comprar entradas");
                    StringAssert.Contains(opciones, "Quiero organizar eventos");

                    Ejecutar(panelAlta, "document.getElementById('continuar').click()");
                    Esperar(() => Ejecutar(panelAlta, "!document.querySelector('[data-vista=datos]').classList.contains('oculto')") == "true",
                        "La elección debe avanzar al formulario de datos.");
                    Assert.AreEqual("true", Ejecutar(panelAlta,
                        "(()=>{const v=document.querySelector('.contenido').getBoundingClientRect(),a=document.querySelector('#volver-elegir').getBoundingClientRect(),b=document.querySelector('#crear').getBoundingClientRect();return a.top>=v.top&&a.bottom<=v.bottom&&b.top>=v.top&&b.bottom<=v.bottom})()"),
                        "Volver y Crear cuenta deben quedar enteros visibles en el alta a 1100x720.");
                    ComprobarOjos(panelAlta, 2, "alta");
                    Ejecutar(panelAlta,
                        "(()=>{const v=" + Newtonsoft.Json.JsonConvert.SerializeObject(correo) + ";" +
                        "for(const [id,valor] of Object.entries({nombre:'Prueba',apellido:'Recorrido',mail:v,contrasena:'Cliente123',confirmar:'Cliente123'})){"+
                        "const e=document.getElementById(id);e.value=valor;e.dispatchEvent(new Event('input',{bubbles:true}));}"+
                        "document.getElementById('formulario').requestSubmit();return true;})()");
                    Esperar(() => Ejecutar(panelAlta, "!document.querySelector('[data-vista=correo]').classList.contains('oculto')") == "true",
                        "Crear cuenta debe avanzar a la verificación del correo.");

                    Assert.IsTrue(panelAlta.Visible, "El alta no debe activar el respaldo WinForms al enviar sus datos.");
                    Assert.IsFalse(alta.Controls.Find("txtmail", true).Single().Visible,
                        "El formulario WinForms viejo debe seguir oculto mientras la maqueta web está activa.");
                    var mensaje = EnviadorSimulado.Ultimo(correo, "Verificacion");
                    Assert.IsNotNull(mensaje, "El recorrido real debe emitir el correo simulado de verificación.");
                    Ejecutar(panelAlta, "(()=>{const c=document.getElementById('codigo-correo');c.value=" + Newtonsoft.Json.JsonConvert.SerializeObject(mensaje.Codigo) + ";"+
                        "c.dispatchEvent(new KeyboardEvent('keydown',{key:'Enter',bubbles:true,cancelable:true}));return true;})()");
                    Esperar(() => Ejecutar(panelAlta, "!document.querySelector('[data-vista=listo]').classList.contains('oculto')") == "true",
                        "Un correo confirmado debe avanzar a la pantalla final y no regresar al comienzo del alta.");
                    Assert.IsTrue(panelAlta.Visible, "La verificación exitosa no debe caer al respaldo WinForms.");
                    string final = Ejecutar(panelAlta, "document.querySelector('[data-vista=listo]').innerText");
                    StringAssert.Contains(final, "Tu cuenta está lista");
                    StringAssert.Contains(final, "Ir a iniciar sesión");

                    Ejecutar(panelAlta, "document.querySelector('[data-vista=listo] [data-destino=acceso]').click()");
                    var acceso = EsperarFormulario<Visual.frmInicio>("Después de completar el alta, la acción final debe abrir Acceso.");
                    var panelAcceso = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                    Esperar(() => panelAcceso.Preparado && panelAcceso.Visible, "El destino final del alta debe ser el acceso web.");
                    ComprobarOjos(panelAcceso, 1, "acceso");
                    Assert.IsTrue(acceso.ClientSize.Width >= 1100 && acceso.ClientSize.Height >= 720,
                        "El acceso debe abrir al tamaño horizontal de su maqueta.");
                    Ejecutar(panelAcceso, "document.querySelector('[data-destino=recuperar]').click()");
                    var recuperacion = EsperarFormulario<Visual.frmCambiarContraseña>("El acceso debe abrir la recuperaciÃ³n web.");
                    var panelRecuperacion = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(recuperacion, "recuperacionWeb");
                    Esperar(() => panelRecuperacion.Preparado && panelRecuperacion.Visible, "La recuperaciÃ³n debe mostrar su maqueta web.");
                    Ejecutar(panelRecuperacion,
                        "document.getElementById('mail').value=" + Newtonsoft.Json.JsonConvert.SerializeObject(correo) + ";document.getElementById('enviar').click()");
                    Esperar(() => Ejecutar(panelRecuperacion, "!document.querySelector('[data-paso=codigo]').classList.contains('oculto')") == "true",
                        "La recuperaci\u00f3n debe mostrar los campos de contrase\u00f1a en el paso de c\u00f3digo.");
                    ComprobarOjos(panelRecuperacion, 2, "recuperaci\u00f3n");
                    Assert.IsTrue(recuperacion.ClientSize.Width >= 1100 && recuperacion.ClientSize.Height >= 720,
                        "La recuperaciÃ³n debe abrir al tamaño horizontal de su maqueta.");
                    Assert.IsFalse(alta.Visible, "El formulario de alta no debe reaparecer tras confirmar el correo.");
                    StringAssert.Contains(Ejecutar(panelAcceso, "document.querySelector('h1').innerText"), "Iniciar sesión");
                }
            });
        }

        // CP-365 — RF-05, RN-29: la compra y sus entradas para devolución caben en el historial.
        [TestMethod("CP-365: El historial web muestra una compra y sus devoluciones dentro de la vista")]
        public void CP365_HistorialConCompraCabeEnLaVistaWeb()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var evento = Fake.EventoPublicado(25000m, 100);
                var pedido = Fake.CompraConfirmada(cliente, evento, 2, true);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    historial.ClientSize = new Size(1100, 720);
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "El historial debe abrir su vista web.");
                    string cabe = Ejecutar(panel,
                        "(()=>{const compra=document.querySelector('#app .grilla .tarjeta');const filas=[...document.querySelectorAll('.entrada-ticket')];const alto=document.documentElement.clientHeight;return !!compra&&filas.length===2&&compra.getBoundingClientRect().bottom<=alto&&filas.every(f=>f.getBoundingClientRect().top>=0&&f.getBoundingClientRect().bottom<=alto&&f.querySelector('input').getBoundingClientRect().height>0)})()");
                    Assert.AreEqual("true", cabe,
                        "La compra y las dos casillas Devolver deben entrar en la ventana, sin que cada renglón mida una pantalla.");
                    Assert.AreEqual("true", Ejecutar(panel,
                        "(()=>{const a=document.querySelector('#devolver-entradas');return cantidadEntradas('1')==='1 entrada'&&document.body.innerText.includes('2 entradas ·')&&!!a&&a.textContent==='Devolver'&&a.disabled})()"),
                        "El contador debe concordar en singular y plural; la acción web de devolución queda deshabilitada hasta seleccionar una entrada.");
                    foreach (string seleccion in new[] { "1 entrada", "2 entradas" })
                    {
                        ActivarVentana(historial);
                        Esperar(() => GetForegroundWindow() == historial.Handle, "Mis entradas debe estar en primer plano para seleccionar.");
                        ClicWebReal(panel, ".entrada-ticket input:not(:checked):not(:disabled)");
                        Esperar(() => Ejecutar(panel, "!document.querySelector('#devolver-entradas').disabled") == "true",
                            "Al marcar una entrada con seguro, la acción de devolución web debe habilitarse.");
                        Esperar(() => Ejecutar(panel, "document.querySelector('#devolver-entradas').textContent") ==
                            Newtonsoft.Json.JsonConvert.SerializeObject("Devolver " + seleccion),
                            "El botón debe decir Devolver " + seleccion + ".");
                        CapturarSiSeSolicito(historial, "t179-historial-" + seleccion[0]);
                        var dialogo = new DialogoEsperado
                        {
                            Titulo = "Devolver entradas", Texto = "¿Devolver " + seleccion + "?",
                            Predeterminado = DialogResult.No, Respuesta = DialogResult.No
                        };
                        DialogosPrueba.Comprobar(() =>
                        {
                            ClicWebReal(panel, "#devolver-entradas");
                            Esperar(() => dialogo.TextoObservado != null, "Debe abrir la confirmación de devolución.");
                        }, dialogo);
                        Assert.AreEqual(2, Fake.Escalar<int>("SELECT COUNT(*) FROM Entradas WHERE ID_Compra=@Id AND Estado='Confirmada'",
                            "@Id", pedido.Id));
                        historial.WindowState = FormWindowState.Maximized;
                    }
                }
            });
        }

        // CP-462: cada entrada del pedido permite mostrar el QR del código persistido (RN-18).
        [TestMethod("CP-462: Mis entradas muestra el QR de cada entrada")]
        public void CP462_HistorialMuestraQrDeCadaEntrada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var evento = Fake.EventoPublicado(25000m, 100);
                var compra = Fake.CompraConfirmada(cliente, evento, 2, true);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible &&
                        Ejecutar(panel, "!!document.querySelector('.grilla .principal')") == "true",
                        "Mis entradas debe mostrar el pedido comprado.");
                    ClicWebReal(panel, ".grilla .principal");
                    Assert.AreEqual("2", Ejecutar(panel, "document.querySelectorAll('details.qr-entrada').length"),
                        "Cada entrada confirmada debe permitir mostrar su QR.");
                    var entradas = GestorCompras.Instance.EntradasDe(compra);
                    for (int i = 0; i < entradas.Count; i++)
                    {
                        string selector = "details.qr-entrada[data-entrada='" + entradas[i].Id + "']";
                        ClicWebReal(panel, selector + " summary");
                        string codigo = Fake.Escalar<string>("SELECT CodigoQR FROM Entradas WHERE ID=@Id", "@Id", entradas[i].Id);
                        string imagen = Convert.ToBase64String(GeneradorQR.Instance.Imagen(codigo));
                        Esperar(() => Ejecutar(panel,
                            "(()=>{const d=document.querySelector(\"" + selector + "\");const img=d.querySelector('img');" +
                            "return d.open&&img.naturalWidth>0&&img.src==='data:image/png;base64," + imagen +
                            "'&&d.innerText.includes('" + codigo + "')})()") == "true",
                            "El QR visible y el código de la tarjeta deben corresponder a la misma entrada en SQL.");
                        if (i == 0)
                        {
                            Assert.AreEqual("true", Ejecutar(panel,
                                "document.querySelector('#devolver-entradas').getBoundingClientRect().bottom<=innerHeight&&" +
                                "!document.querySelector('.importe-devuelto')"),
                                "Con el QR abierto para un pedido de dos entradas, las acciones siguen enteras y no se muestra un reintegro en cero.");
                            VerificarTextoRenderizado(panel);
                            CapturarSiSeSolicito(historial, "t169-minimo");
                            historial.WindowState = FormWindowState.Maximized;
                            CapturarSiSeSolicito(historial, "t169-maximizado");
                        }
                    }
                }
            });
        }

        // CP-466 - T-177: identificar el sector de cada entrada en la confirmación.
        // CP-495 — RF-07 (pulido, 11/12): en Compra confirmada el foco inicial va a «Volver a eventos». Antes caía en «Abrir
        // carpeta», y un Enter abría el Explorador encima de la aplicación (lo que el guion pide no tocar).
        [TestMethod("CP-495: Compra confirmada empieza con el foco en Volver a eventos, no en Abrir carpeta")]
        public void CP495_ConfirmacionFocoInicialSeguro()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 25000m, 10);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var paquete = GestorPaquetes.Instance.Nuevo(evento.Id, cliente.Id);
                GestorPaquetes.Instance.AgregarEntradas(paquete, evento.Sectores.Single().Id, 1);
                var compra = GestorCompras.Instance.Iniciar(paquete, cliente);
                Assert.IsTrue(GestorCompras.Instance.Confirmar(compra, Fake.Tarjeta()));
                using (var form = new Visual.frmConfirmacion { Compra = GestorCompras.Instance.ObtenerPorId(compra.Id), Carpeta = Path.GetTempPath() })
                {
                    form.Rutas.Add("uno.pdf");
                    InterfazGrupoA.Mostrar(form);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "confirmacionWeb");
                    Esperar(() => web.Preparado && web.Visible && Ejecutar(web, "!document.querySelector('#abrir-carpeta').classList.contains('oculto')") == "true",
                        "La confirmación debe cargar con «Abrir carpeta» a la vista.");
                    Esperar(() => { ActivarVentana(form); return GetForegroundWindow() == form.Handle; }, "La confirmación debe estar en primer plano.");
                    Esperar(() => Ejecutar(web, "document.hasFocus()&&!!document.activeElement&&document.activeElement.tagName==='BUTTON'") == "true",
                        "Al abrirse, el foco debe quedar en un botón de la confirmación.");
                    Assert.AreEqual("\"aceptar\"", Ejecutar(web, "document.activeElement.id"),
                        "El foco inicial va a «Volver a eventos»: Enter no debe abrir el Explorador.");
                }
            });
        }

        [TestMethod("CP-466: Compra confirmada muestra cada sector")]
        public void CP466_ConfirmacionIdentificaElSectorDeCadaEntrada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 25000m, 10);
                Fake.ComoOrganizador(organizador);
                var pullman = new Entidades.Sector { Nombre = "Pullmán", Capacidad = 10, Precio = 30000m };
                GestorEventos.Instance.AgregarSector(evento.Id, pullman);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var paquete = GestorPaquetes.Instance.Nuevo(evento.Id, cliente.Id);
                GestorPaquetes.Instance.AgregarEntradas(paquete, evento.Sectores.Single().Id, 1);
                GestorPaquetes.Instance.AgregarEntradas(paquete, pullman.Id, 1);
                var compra = GestorCompras.Instance.Iniciar(paquete, cliente);
                Assert.IsTrue(GestorCompras.Instance.Confirmar(compra, Fake.Tarjeta()));
                using (var form = new Visual.frmConfirmacion { Compra = GestorCompras.Instance.ObtenerPorId(compra.Id) })
                {
                    form.Rutas.AddRange(new[] { "uno.pdf", "dos.pdf" });
                    InterfazGrupoA.Mostrar(form);
                    form.Size = form.MinimumSize;
                    ActivarVentana(form);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "confirmacionWeb");
                    Esperar(() => web.Preparado && web.Visible &&
                        Ejecutar(web, "document.querySelectorAll('#tickets li').length") == "2", "Debe renderizar ambas entradas.");
                    string SectorSql(int entrada) => Fake.Escalar<string>(
                        "SELECT s.Nombre FROM Entradas e JOIN Sectores s ON s.ID=e.ID_Sector WHERE e.ID=@Id",
                        "@Id", entrada);
                    var esperados = GestorCompras.Instance.EntradasDe(compra).Select((e, i) =>
                        "Entrada " + (i + 1) + " · " + SectorSql(e.Id)).ToArray();
                    Assert.AreEqual(2, esperados.Length, "La compra de dos sectores debe tener dos entradas en SQL.");
                    string lista = Ejecutar(web, "[...document.querySelectorAll('#tickets li')].map(e=>e.textContent)");
                    CollectionAssert.AreEqual(esperados, Newtonsoft.Json.JsonConvert.DeserializeObject<string[]>(lista), lista);
                    VerificarTextoRenderizado(web);
                    Assert.AreEqual("true", Ejecutar(web,
                        "[document.querySelector('#tickets li:last-child'),document.querySelector('.total')]" +
                        ".every(e=>{const r=e.getBoundingClientRect();return r.top>=0&&r.bottom<=innerHeight})"),
                        "Los dos sectores y el total deben verse completos en la ventana mínima.");
                    CapturarSiSeSolicito(form, "t177-minimo");
                    form.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(form, "t177-maximizado");
                    ClicWebReal(web, "#aceptar");
                    Esperar(() => form.DialogResult == DialogResult.OK, "Volver a eventos debe conservar su acción.");
                }
            });
        }

        // CP-398 — T-66: la ficha del evento usa la vista web y conserva la selección de sector.
        [TestMethod("CP-398: La ficha web conserva el sector elegido al armar el paquete")]
        public void CP398_FichaEventoWebYSectorSeleccionado()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var evento = Fake.EventoPublicado(25000m, 100);
                int sectorEsperado = GestorEventos.Instance.Sectores(evento.Id).First().Id;
                using (var host = new Form { ClientSize = new Size(1100, 720) })
                using (var ficha = new Visual.Componentes.FichaEvento { Dock = DockStyle.Fill })
                {
                    int? sectorComprado = null;
                    ficha.Comprar += (e, sector) => sectorComprado = sector;
                    host.Controls.Add(ficha);
                    ficha.Cargar(evento);
                    InterfazGrupoA.Mostrar(host);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(host, "fichaEventoWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La ficha debe completar su vista web.");
                    Assert.AreEqual("true", Ejecutar(panel,
                        "(()=>document.querySelector('h1')?.textContent==='" + evento.Nombre.Replace("'", "\\'") + "'&&document.querySelectorAll('.sector:not(:disabled)').length===1)()"),
                        "La ficha debe mostrar título y sector con el catálogo.");
                    Ejecutar(panel, "document.querySelector('.sector:not(:disabled)').click();true");
                    Esperar(() => Ejecutar(panel, "document.querySelector('.sector.seleccionado')!==null") == "true",
                        "El sector seleccionado debe quedar visible.");
                    Ejecutar(panel, "document.querySelector('.boton-primario').click();true");
                    Esperar(() => sectorComprado.HasValue, "Armar paquete debe mandar a C# el sector elegido.");
                    Assert.AreEqual(sectorEsperado, sectorComprado.Value);
                    for (int cantidad = 2; cantidad <= 4; cantidad++)
                    {
                        Fake.AgregarSector(evento, 25000m + cantidad, 100);
                        ficha.Cargar(evento);
                        foreach (Size clienteShell in new[] { new Size(1200, 760), new Size(1100, 720) })
                        {
                            // Reserva el lateral y los margenes que deja Mi cuenta al contenido.
                            host.ClientSize = new Size(clienteShell.Width - 304, clienteShell.Height - 176);
                            string geometria = "(()=>{const b=document.querySelector('.boton-primario');" +
                                "const r=b.getBoundingClientRect();return document.querySelectorAll('.sector').length===" +
                                cantidad + "&&r.top>=0&&r.bottom<=innerHeight&&r.right<=innerWidth})()";
                            Esperar(() => Ejecutar(panel, geometria) == "true",
                                clienteShell + " / " + cantidad + " sectores: Armar paquete debe entrar sin desplazar.");
                            PruebasInteraccionPantallas.CapturarSiSeSolicito(host, "Ficha-" + clienteShell.Width + "-" + cantidad);
                        }
                    }
                }
            });
        }

        // CP-399 — T-75: el resultado de ingreso distingue aprobación y rechazo, con volver dentro de la vista.
        [TestMethod("CP-399: Control de ingreso distingue estados y mantiene la acción dentro de la vista web")]
        public void CP399_EstadosControlIngresoEnWeb()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                using (var form = new Visual.frmControlIngreso())
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "controlIngresoWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Control de ingreso debe cargar su vista web.");
                    Ejecutar(panel, "window.eventAuraDibujar({vista:'controlIngreso',eventos:[{id:1,nombre:'Evento'}],seleccionado:1,resultado:'Ingreso válido. Bienvenido.',resultadoValido:true,contador:'Ingresos registrados: 1'})");
                    string estado = Ejecutar(panel,
                        "(()=>{const r=document.querySelector('.resultado');const b=[...document.querySelectorAll('button')].find(x=>x.textContent==='Volver al panel');return (r&&r.className||'sin resultado')+'|'+(b?'boton':'sin boton')+'|'+document.querySelector('#app').innerText})()");
                    Assert.IsTrue(estado.Contains("resultado resultado-ok|boton"),
                        "El acceso válido debe mostrarse con estado positivo y el regreso quedar en la vista: " + estado);
                    Ejecutar(panel, "window.eventAuraDibujar({vista:'controlIngreso',eventos:[{id:1,nombre:'Evento'}],seleccionado:1,resultado:'La entrada corresponde a otro evento.',resultadoValido:false,contador:'Ingresos registrados: 1'})");
                    Assert.AreEqual("true", Ejecutar(panel, "!!document.querySelector('.resultado-rechazo')"),
                        "El rechazo debe verse con estilo distinto al ingreso válido.");
                }
            });
        }

        // CP-404: el puente web entrega Escape a la accion real de cada pantalla.
        [DataTestMethod]
        [DataRow("frmEventosLocal", "eventosLocalWeb")]
        [DataRow("frmControlIngreso", "controlIngresoWeb")]
        [DataRow("frmRevisarEventos", "revisionEventosWeb")]
        [DataRow("frmPago", "pagoWeb")]
        [DataRow("frmMisLocales", "localesWeb")]
        [DataRow("frmHistorialCliente", "historialWeb")]
        [DataRow("FrmCompraCliente", "resumenCompraWeb")]
        public void CP404_EscapeWebCierraPantalla(string nombre, string panelNombre)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var tipo = typeof(Visual.FormularioEventAura).Assembly.GetTypes().Single(t => t.Name == nombre);
                PrepararSesion(tipo);
                if (nombre == "frmControlIngreso")
                {
                    var organizador = Fake.Organizador();
                    Fake.ComoOrganizador(organizador);
                    var evento = Fake.EventoPublicadoPara(organizador, 1000m, 10);
                    Fake.CambiarFechaEvento(evento.Id, DateTime.Now.AddMinutes(-1));
                    Assert.IsTrue(GestorIngresos.Instance.EventosConIngresoAbierto().Any(e => e.Id == evento.Id));
                }
                using (var origen = new Form())
                using (var formulario = (Visual.FormularioEventAura)Activator.CreateInstance(tipo))
                {
                    PrepararContextoSeleccionado(formulario);
                    formulario.Retorno = origen;
                    Form destinoCatalogo = null;
                    if (nombre == "FrmCompraCliente")
                        formulario.FormClosed += (s, e) => destinoCatalogo = Application.OpenForms.OfType<Visual.frmEventosCliente>().FirstOrDefault();

                    InterfazGrupoA.Mostrar(formulario);
                    ActivarVentana(formulario);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(formulario, panelNombre);
                    Esperar(() => panel.Preparado, "La vista debe recibir Escape desde el DOM.");
                    Esperar(() => Ejecutar(panel, "document.hasFocus()") == "true",
                        nombre + " debe entregar el foco al documento sin clic previo.");
                    if (nombre == "frmPago" || nombre == "frmControlIngreso")
                    {
                        string campo = nombre == "frmPago" ? "#titular" : "#app input";
                        Assert.AreEqual("true", Ejecutar(panel, "!!document.querySelector('" + campo + "')"), "La vista debe tener el campo de la prueba.");
                        Esperar(() => Ejecutar(panel, "document.activeElement.matches('" + campo + "')") == "true",
                            nombre + " debe enfocar el campo principal.");
                        EnviarTeclaReal(0x58); // X, como un caracter del lector o del teclado.
                        Esperar(() => Ejecutar(panel, "document.querySelector('" + campo +
                            "')?.value.toLowerCase()==='x'") == "true", nombre + " debe recibir lo tecleado en el campo visible.");
                    }
                    if (nombre == "frmControlIngreso")
                    {
                        ClicWebReal(panel, "button[type=submit]");
                        Esperar(() => Ejecutar(panel, "document.querySelector('#app input').value===''") == "true",
                            "El clic debe tramitar el codigo ingresado.");
                        EnviarTeclaReal(0x58);
                        Esperar(() => Ejecutar(panel, "document.querySelector('#app input').value.toLowerCase()==='x'") == "true",
                            "El siguiente escaneo debe quedar en el campo del codigo.");
                    }
                    EnviarTeclaReal(0x1B);
                    Esperar(() => formulario.IsDisposed || !formulario.Visible || destinoCatalogo != null ||
                        (formulario is Visual.frmPago && formulario.DialogResult == DialogResult.Cancel), nombre + " debe cerrarse con Escape web.");
                }
            });
        }

        [TestMethod("CP-410: Un envio vacio limpia el resultado y admite el siguiente escaneo")]
        public void CP410_EscanearDespuesDeEnviarVacio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.Organizador();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 10);
                Fake.ComoCliente(cliente);
                var compra = Fake.CompraConfirmada(cliente, evento, 2, false);
                var codigos = GestorCompras.Instance.EntradasDe(compra).Select(e => e.CodigoQR).ToArray();
                Fake.CambiarFechaEvento(evento.Id, DateTime.Now.AddMinutes(-1));
                Fake.ComoOrganizador(organizador);
                using (var formulario = new Visual.frmControlIngreso())
                {
                    InterfazGrupoA.Mostrar(formulario);
                    ActivarVentana(formulario);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(formulario, "controlIngresoWeb");
                    Esperar(() => panel.Preparado && Ejecutar(panel, "document.hasFocus() && document.activeElement.matches('#app input')") == "true",
                        "El campo de escaneo debe recibir el foco inicial.");
                    void Escanear(string codigo)
                    {
                        foreach (char letra in codigo) EnviarTeclaReal((short)letra, unicode: true);
                        Esperar(() => Ejecutar(panel, "document.querySelector('#app input').value === " +
                            Newtonsoft.Json.JsonConvert.SerializeObject(codigo)) == "true", "El QR debe llegar entero por teclado.");
                        EnviarTeclaReal(0x0D);
                    }
                    Escanear(codigos[0]);
                    Esperar(() => GestorIngresos.Instance.Contar(evento.Id) == 1 &&
                        Ejecutar(panel, "!!document.querySelector('.resultado-ok')") == "true",
                        "El primer escaneo debe registrarse y mostrar el resultado.");
                    ClicWebReal(panel, "button[type=submit]");
                    Esperar(() => Ejecutar(panel,
                        "document.activeElement.matches('#app input') && !document.querySelector('.resultado-ok')") == "true",
                        "Registrar vacio debe limpiar el resultado anterior y reenfocar el codigo.");
                    Assert.AreEqual(1, GestorIngresos.Instance.Contar(evento.Id));
                    Escanear(codigos[1]);
                    Esperar(() => GestorIngresos.Instance.Contar(evento.Id) == 2,
                        "El segundo escaneo debe quedar registrado en SQL.");
                }
            });
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint count, IntPtr input, int size);

        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();

        internal static void ExigirVentanaEventAura(Form objetivo = null)
        {
            // Si otra aplicación retiene el primer plano, se pide para la ventana de EventAura; la exigencia no cambia.
            var candidata = objetivo ?? Application.OpenForms.Cast<Form>().LastOrDefault(f =>
                (f is Visual.FormularioEventAura || f is Visual.DialogoEventAura) && f.TopLevel && f.Visible && f.IsHandleCreated);
            if (candidata != null && candidata.IsHandleCreated && GetForegroundWindow() != candidata.Handle &&
                !Application.OpenForms.Cast<Form>().Any(f => f.IsHandleCreated && f.Handle == GetForegroundWindow()))
                InterfazGrupoA.TraerAlFrente(candidata);
            IntPtr activa = GetForegroundWindow();
            bool propia = objetivo != null
                ? objetivo.IsHandleCreated && objetivo.Handle == activa
                : Application.OpenForms.Cast<Form>().Any(f =>
                    (f is Visual.FormularioEventAura || f is Visual.DialogoEventAura) &&
                    f.TopLevel && f.IsHandleCreated && f.Handle == activa);
            Assert.IsTrue(propia, "Primer plano ajeno a EventAura. No se envio ninguna entrada.");
        }

        private static void EnviarTeclaWinForms(string tecla)
        {
            ExigirVentanaEventAura();
            SendKeys.SendWait(tecla);
        }

        internal static void EnviarTeclaReal(short tecla, bool unicode = false, bool shift = false, IntPtr dialogoArchivo = default, bool control = false)
        {
            int size = IntPtr.Size == 8 ? 40 : 28;
            int union = IntPtr.Size == 8 ? 8 : 4;
            bool modificada = shift || control;
            short modificadora = control ? (short)0x11 : (short)0x10;
            int cantidad = modificada ? 4 : 2;
            IntPtr entrada = Marshal.AllocHGlobal(size * cantidad);
            try
            {
                Marshal.Copy(new byte[size * cantidad], 0, entrada, size * cantidad);
                void Tecla(int indice, short codigo, bool soltar, bool texto)
                {
                    int offset = indice * size;
                    Marshal.WriteInt32(entrada, offset, 1);
                    Marshal.WriteInt16(entrada, offset + union + (texto ? 2 : 0), codigo);
                    Marshal.WriteInt32(entrada, offset + union + 4, (texto ? 4 : 0) | (soltar ? 2 : 0));
                }
                if (modificada) Tecla(0, modificadora, false, false);
                Tecla(modificada ? 1 : 0, tecla, false, unicode);
                Tecla(modificada ? 2 : 1, tecla, true, unicode);
                if (modificada) Tecla(3, modificadora, true, false);
                if (dialogoArchivo == IntPtr.Zero) ExigirVentanaEventAura();
                else Assert.AreEqual(dialogoArchivo, GetForegroundWindow(), "El selector de EventAura debe conservar el primer plano.");
                Assert.AreEqual((uint)cantidad, SendInput((uint)cantidad, entrada, size));
            }
            finally { Marshal.FreeHGlobal(entrada); }
        }

        // CP-431: la salida de Pago conserva el motivo RN-09 en el catálogo.
        [TestMethod("CP-431: Al suspender el evento, el aviso explica la causa del pago cancelado")]
        public void CP431_PagoSuspendidoMuestraCausaAlVolver()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 25000m, 12);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.AbrirDesdeMenu(new Visual.frmEventosCliente { IDUsuario = cliente.Id });
                    menu.NavegarDesdePantalla(new Visual.FrmCompraCliente { IDUsuario = cliente.Id, IDEvento = evento.Id });
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(menu, "resumenCompraWeb");
                    Esperar(() => web.Visible && web.Preparado, "No cargó el armador.");
                    ActivarVentana(menu);
                    ClicWebReal(web, ".mas");
                    Esperar(() => Ejecutar(web, "!document.querySelector('#continuar').disabled") == "true", "La entrada no se agregó.");
                    ClicWebReal(web, "#continuar");
                    Esperar(() => Ejecutar(web, "!!document.querySelector('#seguir-sin-seguro').getClientRects().length") == "true",
                        "Debe aparecer la opción de seguir sin seguro.");
                    ClicWebReal(web, "#seguir-sin-seguro");
                    Visual.frmPago pago = null;
                    Esperar(() => (pago = Descendientes(menu).OfType<Visual.frmPago>().FirstOrDefault(f => f.Visible)) != null,
                        "No se abrió el pago.");
                    var pagoWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(pago, "pagoWeb");
                    Esperar(() => pagoWeb.Visible && pagoWeb.Preparado, "No se cargó el pago.");
                    Fake.ComoOrganizador(organizador);
                    GestorEventos.Instance.Suspender(evento.Id);
                    Fake.ComoCliente(cliente);
                    ActivarVentana(menu);
                    var tarjeta = Fake.Tarjeta();
                    void Escribir(string selector, string texto)
                    {
                        ClicWebReal(pagoWeb, selector);
                        foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                    }
                    Escribir("#titular", tarjeta.Titular);
                    Escribir("#numero", tarjeta.Numero);
                    Escribir("#vencimiento", tarjeta.Vencimiento);
                    Escribir("#cvv", tarjeta.Cvv);
                    ClicWebReal(pagoWeb, "#pagar");
                    Esperar(() => pago.IsDisposed || !pago.Visible, "El pago debe regresar al catálogo.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Pagos WHERE ID_Compra=@Id", "@Id", pago.Compra.Id));
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT CantidadReservada FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                    var aviso = InterfazGrupoA.ControlDe<Panel>(menu, "avisoClienteEnLinea");
                    var mensaje = aviso.Controls.OfType<Label>().Single(l => l.Visible);
                    StringAssert.Contains(mensaje.Text, "suspendido");
                }
            });
        }

        // CP-405: Escape real en alta vuelve a la ventana desde la que se abrio.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-405: Esc en alta web vuelve al acceso")]
        [DataRow(true, DisplayName = "CP-405: Esc en respaldo de alta vuelve al acceso")]
        public void CP405_EscapeAltaRestituyeAcceso(bool respaldo)
        {
            InterfazGrupoA.EnSta(() =>
            {
                using (var acceso = new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(acceso);
                    typeof(Visual.frmInicio).GetMethod("lblcrearcuenta_Click", BindingFlags.Instance | BindingFlags.NonPublic)
                        .Invoke(acceso, new object[] { acceso, EventArgs.Empty });
                    var alta = Application.OpenForms.OfType<Visual.frmCrearUsuario>().Single();
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "altaCuentaWeb");
                    Esperar(() => panel.InicializacionTerminada, "El alta debe completar la carga.");
                    if (respaldo)
                    {
                        panel.SimularFallaPosteriorALaCarga();
                        var nombre = InterfazGrupoA.ControlDe<TextBox>(alta, "txtNombre");
                        Esperar(() => nombre.Visible && nombre.Focused, "El respaldo debe recuperar el foco nativo.");
                    }
                    else Esperar(() => Ejecutar(panel, "document.hasFocus()") == "true",
                        "El alta web debe recibir teclado.");
                    ExigirVentanaEventAura(alta);
                    EnviarTeclaReal(0x1B);
                    Esperar(() => alta.IsDisposed && acceso.Visible, "Esc debe devolver al mismo acceso.");
                }
            });
        }

        [DllImport("user32.dll")] private static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(Point punto);
        [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr ventana, uint tipo);

        internal static void ClicWebReal(Visual.Web.PanelWeb panel, string selector)
        {
            string coordenadas = Ejecutar(panel, "(()=>{const b=document.querySelector(" +
                Newtonsoft.Json.JsonConvert.SerializeObject(selector) +
                ");b.scrollIntoView({block:'nearest'});const r=b.getBoundingClientRect();return [r.x+r.width/2,r.y+r.height/2].join(',')})()");
            var partes = coordenadas.Trim('"').Split(',')
                .Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            double escala = GetDpiForWindow(panel.Handle) / 96d;
            ClicReal(panel.PointToScreen(new Point((int)(partes[0] * escala), (int)(partes[1] * escala))));
        }

        internal static void ClicReal(Point punto, IntPtr dialogoArchivo = default)
        {
            void ExigirPrimerPlano()
            {
                if (dialogoArchivo == IntPtr.Zero) ExigirVentanaEventAura();
                else Assert.AreEqual(dialogoArchivo, GetForegroundWindow(), "El selector de EventAura debe seguir al frente.");
            }

            ExigirPrimerPlano();
            Assert.AreEqual(GetForegroundWindow(), GetAncestor(WindowFromPoint(punto), 2u),
                "El punto del clic debe pertenecer a la ventana en primer plano.");
            Assert.IsTrue(SetCursorPos(punto.X, punto.Y));
            ExigirPrimerPlano();
            int size = IntPtr.Size == 8 ? 40 : 28;
            int union = IntPtr.Size == 8 ? 8 : 4;
            IntPtr entradas = Marshal.AllocHGlobal(size * 2);
            try
            {
                Marshal.Copy(new byte[size * 2], 0, entradas, size * 2);
                Marshal.WriteInt32(entradas, union + 12, 2); // MOUSEEVENTF_LEFTDOWN
                Marshal.WriteInt32(entradas, size + union + 12, 4); // MOUSEEVENTF_LEFTUP
                ExigirPrimerPlano();
                Assert.AreEqual(GetForegroundWindow(), GetAncestor(WindowFromPoint(punto), 2u));
                Assert.AreEqual(2u, SendInput(2, entradas, size));
            }
            finally { Marshal.FreeHGlobal(entradas); }
        }

        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr ventana, out Rectangle bordes);

        [TestMethod("CP-408: Cerrar Mi cuenta desde cualquier seccion termina el proceso")]
        public void CP408_CerrarMiCuentaTerminaProceso()
        {
            const string variable = "EVENTAURA_CP408_SECCION";
            string seccion = Environment.GetEnvironmentVariable(variable);
            if (seccion != null)
            {
                InterfazGrupoA.EnSta(() =>
                {
                    var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.ComoCliente(cliente);
                    using (var raiz = new Form())
                    using (var espera = new System.Windows.Forms.Timer { Interval = 50 })
                    {
                        var reloj = Stopwatch.StartNew();
                        Visual.frmMenuCliente menu = null;
                        bool clic = false;
                        Exception error = null;
                        bool enCurso = false;
                        espera.Tick += (s, e) =>
                        {
                            // T-203: pedir el primer plano bombea mensajes (Application.DoEvents) y podía despachar otro tick
                            // dentro de este; el tick anidado cerraba el menú y el de afuera tocaba un formulario desechado.
                            if (enCurso) return;
                            enCurso = true;
                            try
                            {
                                if (menu == null)
                                {
                                    menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id };
                                    menu.Show();
                                    raiz.Hide();
                                    if (seccion != "btnInicio")
                                        InterfazGrupoA.ControlDe<Button>(menu, seccion).PerformClick();
                                    return;
                                }
                                if (!clic && menu.IsHandleCreated && reloj.ElapsedMilliseconds > 800 &&
                                    Descendientes(menu).OfType<Visual.Web.PanelWeb>().All(p => !p.Cargando))
                                {
                                    ExigirVentanaEventAura();
                                    Assert.IsTrue(GetWindowRect(menu.Handle, out Rectangle bordes));
                                    ClicReal(new Point(bordes.Width - 24, bordes.Y + 21));
                                    clic = true;
                                }
                                if (reloj.ElapsedMilliseconds > 7000)
                                    throw new AssertFailedException("El proceso quedo sin terminar desde " + seccion);
                            }
                            catch (Exception ex) { error = ex; Application.ExitThread(); }
                            finally { enCurso = false; }
                        };
                        espera.Start();
                        Application.Run(raiz);
                        Assert.IsNull(error, error?.ToString());
                        Assert.IsTrue(clic && menu.IsDisposed, seccion);
                    }
                });
                return;
            }

            string vstest = RequerirVstest(BuscarVstest());
            foreach (string boton in new[] { "btnInicio", "btnEventos", "btnHistorial", "btnSuscripcion", "btnCambiarContrasena" })
            {
                var inicio = new ProcessStartInfo(vstest, "\"" + typeof(BaseDePrueba).Assembly.Location +
                    "\" /TestCaseFilter:FullyQualifiedName~CP408 /Logger:console;verbosity=normal")
                    { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
                inicio.EnvironmentVariables[variable] = boton;
                using (var hijo = Process.Start(inicio))
                {
                    var salida = hijo.StandardOutput.ReadToEndAsync();
                    var error = hijo.StandardError.ReadToEndAsync();
                    if (!hijo.WaitForExit(25000))
                    {
                        hijo.Kill();
                        Assert.Fail("No termino el proceso de " + boton);
                    }
                    Assert.AreEqual(0, hijo.ExitCode, boton + Environment.NewLine + salida.Result + error.Result);
                }
            }
        }

        private static IEnumerable<string> BuscarVstest()
        {
            foreach (string carpeta in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
                if (!string.IsNullOrWhiteSpace(carpeta)) yield return Path.Combine(carpeta.Trim('"'), "vstest.console.exe");

            string vswhere = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                "Microsoft Visual Studio", "Installer", "vswhere.exe");
            if (!File.Exists(vswhere)) yield break;
            var inicio = new ProcessStartInfo(vswhere,
                @"-prerelease -products * -requires Microsoft.Component.MSBuild -find **\vstest.console.exe")
                { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true };
            using (var busqueda = Process.Start(inicio))
            {
                var salida = busqueda.StandardOutput.ReadToEndAsync();
                if (!busqueda.WaitForExit(8000))
                {
                    busqueda.Kill();
                    busqueda.WaitForExit();
                    yield break;
                }
                if (busqueda.ExitCode == 0)
                    foreach (string ruta in salida.Result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                        yield return ruta.Trim();
            }
        }

        private static string RequerirVstest(IEnumerable<string> candidatos)
        {
            string vstest = candidatos.FirstOrDefault(File.Exists);
            if (vstest == null)
                Assert.Inconclusive("CP-408 necesita vstest.console.exe en PATH o en una instalacion de Visual Studio con MSBuild. No se encontro un ejecutor compatible.");
            return vstest;
        }

        [TestMethod("CP-411: Sin ejecutor disponible CP-408 queda no concluyente")]
        public void CP411_FaltaVstestEsNoConcluyente()
        {
            Assert.ThrowsException<AssertInconclusiveException>(() => RequerirVstest(Array.Empty<string>()));
        }

        // CP-401 — T-70: el alta de administrador reemplaza la casilla por ojos accesibles.
        [TestMethod("CP-401: Crear administrador usa ojos de contraseña accesibles")]
        public void CP401_OjosEnAltaAdministrador()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var form = new Visual.frmCrearUsuario(true) { ClientSize = new Size(1100, 720) })
                {
                    InterfazGrupoA.Mostrar(form);
                    Assert.IsFalse(InterfazGrupoA.ControlDe<CheckBox>(form, "checkbxShowPass").Visible,
                        "La casilla Mostrar contraseña no debe aparecer en Crear administrador.");
                    foreach (string nombre in new[] { "TxtPassword", "TxtConfirmpassword" })
                    {
                        var ojo = InterfazGrupoA.ControlDe<Button>(form, nombre + "Ojo");
                        var campo = InterfazGrupoA.ControlDe<TextBox>(form, nombre);
                        Assert.IsTrue(ojo.Visible && ojo.TabStop && ojo.AccessibleRole == AccessibleRole.PushButton);
                        Assert.AreEqual("Mostrar contraseña", ojo.AccessibleName);
                        ojo.PerformClick();
                        Assert.IsFalse(campo.UseSystemPasswordChar, "El ojo debe mostrar el campo correspondiente.");
                        Assert.AreEqual("Ocultar contraseña", ojo.AccessibleName);
                        Assert.IsTrue(ojo.Visible, "El ojo debe seguir visible mientras se muestra la contraseña.");
                    }
                }
            });
        }

        // CP-517 — RF-11, RNF-03, T-224 (B3): en Crear administrador, los dos botones de mostrar contraseña dibujan su ícono en
        // pantalla (antes el relleno del tema dejaba el cuadro vacío), a 1100×720 y maximizado; el clic real alterna el ícono y
        // el campo, y el segundo rótulo dice «Confirmar contraseña», sin mayúscula en el medio.
        [TestMethod("CP-517: Crear administrador muestra el ícono de los ojos de contraseña en todos los tamaños")]
        public void CP517_OjosDeAdministradorConIcono()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var form = new Visual.frmCrearUsuario(true))
                {
                    InterfazGrupoA.Mostrar(form);
                    Assert.AreEqual("Confirmar contraseña", InterfazGrupoA.ControlDe<Label>(form, "label4").Text);
                    foreach (var estado in new[] { FormWindowState.Normal, FormWindowState.Maximized })
                    {
                        form.WindowState = estado;
                        Application.DoEvents();
                        InterfazGrupoA.TraerAlFrente(form);
                        foreach (string nombre in new[] { "TxtPassword", "TxtConfirmpassword" })
                        {
                            var ojo = InterfazGrupoA.ControlDe<Button>(form, nombre + "Ojo");
                            var campo = InterfazGrupoA.ControlDe<TextBox>(form, nombre);
                            Assert.IsTrue(form.ClientRectangle.Contains(form.RectangleToClient(ojo.RectangleToScreen(ojo.ClientRectangle))),
                                estado + ": el ojo de " + nombre + " debe quedar entero dentro de la ventana.");
                            Assert.IsTrue(ojo.Left >= campo.Right, estado + ": el ojo no debe tapar el campo.");
                            int antes = PixelesDeIcono(form, ojo);
                            Assert.IsTrue(antes >= 12, estado + ": el ojo de " + nombre + " se ve vacío (" + antes + " píxeles de ícono).");
                            bool oculto = campo.UseSystemPasswordChar;
                            ClicReal(ojo.PointToScreen(new Point(ojo.Width / 2, ojo.Height / 2)));
                            Esperar(() => campo.UseSystemPasswordChar != oculto, "El clic real en el ojo debe alternar el campo.");
                            Assert.IsTrue(PixelesDeIcono(form, ojo) >= 12, estado + ": el ojo pulsado de " + nombre + " se ve vacío.");
                            ClicReal(ojo.PointToScreen(new Point(ojo.Width / 2, ojo.Height / 2)));
                            Esperar(() => campo.UseSystemPasswordChar == oculto, "El segundo clic debe volver a ocultar.");
                        }
                    }
                    CapturarSiSeSolicito(form, "cp517-crear-administrador");
                }
            });
        }

        // CP-520 — RNF-03, T-226 (barrido): los rótulos nativos de Crear cuenta / Crear administrador y de Cambiar o recuperar
        // contraseña van en mayúscula solo al principio («Confirmar contraseña», «Nueva contraseña»), como el resto de la aplicación.
        [TestMethod("CP-520: Los rótulos de contraseña van con mayúscula solo al principio")]
        public void CP520_RotulosDeContrasenaEnMinuscula()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                var malos = new List<string>();
                foreach (Func<Form> crear in new Func<Form>[] { () => new Visual.frmCrearUsuario(true), () => new Visual.frmCambiarContraseña(),
                                                                () => new Visual.frmCambiarContraseña(true) })
                    using (var form = crear())
                        foreach (var rotulo in Descendientes(form).OfType<Label>())
                            if (System.Text.RegularExpressions.Regex.IsMatch(rotulo.Text ?? "", @"^\p{Lu}\p{Ll}+ (\p{Lu}\p{Ll}+)$") &&
                                rotulo.Text.EndsWith("Contraseña")) malos.Add(form.GetType().Name + ": «" + rotulo.Text + "»");
                Assert.AreEqual("", string.Join("; ", malos));
            });
        }

        // CP-521 — RF-07, RN-18, T-239: en Mis entradas, con dos pedidos (2 y 3 entradas), elegir el otro pedido de «Compras recientes»
        // con un clic real en cualquier parte de su tarjeta, o con Tab y Enter reales, muestra las entradas y los QR de ese pedido.
        // Se contrasta con SQL: los códigos visibles son exactamente los de Entradas.ID_Compra de ese pedido.
        [TestMethod("CP-521: Mis entradas cambia de pedido con clic en la tarjeta y con teclado")]
        public void CP521_MisEntradasCambiaDePedido()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var evento = Fake.EventoPublicado(1000m, 20);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var primera = Fake.CompraConfirmada(cliente, evento, 2, false);
                var segunda = Fake.CompraConfirmada(cliente, evento, 3, false);
                Fake.ComoCliente(cliente);
                Func<int, string> codigosSql = id => Fake.Escalar<string>(
                    "SELECT STRING_AGG(CodigoQR,'|') WITHIN GROUP (ORDER BY CodigoQR) FROM Entradas WHERE ID_Compra=@C", "@C", id);
                Assert.AreEqual(2, codigosSql(primera.Id).Split('|').Length);
                Assert.AreEqual(3, codigosSql(segunda.Id).Split('|').Length);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe cargar la vista web.");
                    Esperar(() => { ActivarVentana(historial); return GetForegroundWindow() == historial.Handle; }, "Mis entradas debe estar en primer plano.");
                    Func<string> visibles = () => Ejecutar(panel,
                        "[...document.querySelectorAll('.qr-entrada .codigo')].map(e=>e.textContent).sort().join('|')").Trim('"');
                    Func<int, string> tarjeta = id => "#app .grilla .tarjeta:nth-of-type(" + (id == segunda.Id ? 1 : 2) + ")";
                    // Abre con el pedido más reciente (el de 3 entradas).
                    Esperar(() => visibles() == codigosSql(segunda.Id), "Al abrir se ven las 3 entradas del último pedido: «" + visibles() + "».");
                    // Mouse: clic real sobre el renglón «Pedido … · fecha · estado» de la otra tarjeta, no sobre el nombre del evento.
                    ClicWebReal(panel, tarjeta(primera.Id) + " .secundario");
                    Esperar(() => visibles() == codigosSql(primera.Id),
                        "Clic en la tarjeta del primer pedido: tienen que verse sus 2 entradas (SQL «" + codigosSql(primera.Id) + "»), se ve «" + visibles() + "».");
                    Assert.AreEqual(2, int.Parse(Ejecutar(panel, "document.querySelectorAll('.qr-entrada img').length")), "Cada entrada con su QR.");
                    ClicWebReal(panel, tarjeta(segunda.Id) + " .importes-compra");
                    Esperar(() => visibles() == codigosSql(segunda.Id), "Clic en la otra tarjeta vuelve a las 3 entradas: «" + visibles() + "».");
                    // Teclado: el foco en el último pedido, Tab real hasta el otro pedido y Enter real.
                    Ejecutar(panel, "document.querySelector('" + tarjeta(segunda.Id) + " .principal').focus();true");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Ejecutar(panel, "document.activeElement===document.querySelector('" + tarjeta(primera.Id) + " .principal')") == "true",
                        "Tab pasa al otro pedido.");
                    EnviarTeclaReal(0x0D);
                    Esperar(() => visibles() == codigosSql(primera.Id), "Enter en el otro pedido muestra sus 2 entradas: «" + visibles() + "».");
                    Assert.AreEqual("true", Ejecutar(panel, "document.querySelector('" + tarjeta(primera.Id) + "').classList.contains('activa')"),
                        "La tarjeta elegida queda marcada.");
                }
            });
        }

        // CP-522 — RF-02, RNF-03, T-229: en Iniciar sesión, Tab va de Mail a Contraseña; Mail, Tab, contraseña y Enter
        // inicia sesión (no abre «Recuperar contraseña»). «¿La olvidaste?» sigue en su lugar, arriba a la derecha del campo,
        // y se alcanza con Tab después de la contraseña.
        [TestMethod("CP-522: En Iniciar sesión, Tab pasa de Mail a Contraseña y Enter inicia sesión")]
        public void CP522_TabDeMailAContrasena()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                GestorSesion.Instance.Cerrar();
                using (var acceso = new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(acceso);
                    ActivarVentana(acceso);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                    Esperar(() => web.Preparado && web.Visible, "Debe cargar Acceso.");
                    Esperar(() => { ActivarVentana(acceso); return GetForegroundWindow() == acceso.Handle; }, "Acceso debe estar en primer plano.");
                    string Activo() => Ejecutar(web, "document.activeElement.id||document.activeElement.dataset.destino||document.activeElement.className").Trim('"');
                    // El enlace queda arriba a la derecha del campo, como antes.
                    Assert.AreEqual("true", Ejecutar(web, "(()=>{const l=document.querySelector('[data-destino=recuperar]').getBoundingClientRect();" +
                        "const c=document.getElementById('contrasena').getBoundingClientRect();return l.bottom<=c.top&&Math.abs(l.right-c.right)<=2})()"),
                        "«¿La olvidaste?» tiene que seguir arriba a la derecha del campo Contraseña.");
                    // Y nada se corre: el renglón del rótulo conserva el alto del enlace, como cuando el enlace estaba adentro.
                    Assert.AreEqual("true", Ejecutar(web, "(()=>{const f=document.querySelector('.campo-con-enlace .fila-extremos').getBoundingClientRect();" +
                        "const l=document.querySelector('[data-destino=recuperar]').getBoundingClientRect();return Math.abs(f.height-l.height)<0.5&&Math.abs(f.top-l.top)<0.5})()"),
                        "El renglón de «Contraseña» tiene que medir lo mismo que el enlace, para que el campo no suba: renglón " +
                        Ejecutar(web, "document.querySelector('.campo-con-enlace .fila-extremos').getBoundingClientRect().height") + ", enlace " +
                        Ejecutar(web, "document.querySelector('[data-destino=recuperar]').getBoundingClientRect().height") + ".");
                    ClicWebReal(web, "#mail");
                    foreach (char c in cliente.Mail) EnviarTeclaReal((short)c, unicode: true);
                    Esperar(() => Ejecutar(web, "document.getElementById('mail').value") == Newtonsoft.Json.JsonConvert.SerializeObject(cliente.Mail),
                        "Mail tiene que recibir lo escrito.");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Activo() != "mail", "Tab tiene que sacar el foco de Mail.");
                    Assert.AreEqual("contrasena", Activo(), "Tab desde Mail tiene que ir a Contraseña.");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Activo() != "contrasena", "Tab tiene que sacar el foco de Contraseña.");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Activo() != "ojo-contrasena", "Tab tiene que sacar el foco del ojo.");
                    Assert.AreEqual("recuperar", Activo(), "Después de la contraseña y el ojo, Tab llega a «¿La olvidaste?».");
                    ClicWebReal(web, "#contrasena");
                    foreach (char c in "Cliente123") EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x0D);
                    using (var menu = EsperarFormulario<Visual.frmMenuCliente>("Mail, contraseña y Enter tienen que iniciar sesión."))
                        Assert.AreEqual(cliente.Id, Fake.Escalar<int>(
                            "SELECT TOP 1 UsuarioID FROM Auditoria WHERE Accion='Inicio de sesión' AND Resultado='Correcto' ORDER BY ID DESC"),
                            "SQL: el último inicio de sesión correcto es el del cliente.");
                }
            });
        }

        // Píxeles oscuros dentro del botón (sin el borde de 2 px), tomados de la pantalla real.
        private static int PixelesDeIcono(Form form, Control ojo)
        {
            form.Refresh();
            Application.DoEvents();
            DwmFlush();
            var interior = ojo.RectangleToScreen(ojo.ClientRectangle);
            interior.Inflate(-3, -3);
            using (var imagen = new Bitmap(interior.Width, interior.Height))
            {
                using (var g = Graphics.FromImage(imagen)) g.CopyFromScreen(interior.Location, Point.Empty, imagen.Size);
                int oscuros = 0;
                for (int y = 0; y < imagen.Height; y++)
                    for (int x = 0; x < imagen.Width; x++)
                        if (imagen.GetPixel(x, y).GetBrightness() < 0.6f) oscuros++;
                return oscuros;
            }
        }

        // CP-512 — RF-16, T-220 (B3): la pantalla de Auditoría nunca muestra nombres internos. Envíos reales por el Decorator
        // (bien y con el servidor caído), códigos emitidos y registros con el formato viejo, ya guardados: la tabla los muestra
        // en castellano, con tildes, y un barrido de Acción y Resultado no encuentra palabras pegadas ni nombres de clases.
        [TestMethod("CP-512: Auditoría muestra envíos y códigos con nombres legibles, sin nombres internos")]
        public void CP512_AuditoriaSinNombresInternos()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                long desde = Fake.Escalar<long>("SELECT COALESCE(MAX(ID), 0) FROM Auditoria");
                new EnviadorConRegistro(new EnviadorSimulado()).Enviar(cliente.Mail, "Recuperacion", "123456", DateTime.UtcNow.AddMinutes(10));
                try { new EnviadorConRegistro(new EnviadorQueFalla()).Enviar(cliente.Mail, "Verificacion", "123456", DateTime.UtcNow.AddMinutes(10)); }
                catch (EnvioCorreoException) { }
                GestorCodigosCorreo.Instance.SolicitarRecuperacion(cliente.Mail);
                foreach (var viejo in new[] { new[] { "Envío de correo", "Falló: Recuperacion (correo real, EnvioCorreoException)" },
                                              new[] { "Código emitido: TelefonoOrg", "Correcto" },
                                              new[] { "Resguardo de la base", "Falló: SqlException" } })
                    Fake.Ejecutar("INSERT INTO Auditoria (UsuarioID, UsuarioMail, Accion, Entidad, Fecha, Resultado) VALUES (@U, @M, @A, 'Correo', SYSUTCDATETIME(), @R)",
                        "@U", cliente.Id, "@M", cliente.Mail, "@A", viejo[0], "@R", viejo[1]);
                int enSql = Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE ID > @D AND UsuarioMail = @M", "@D", desde, "@M", cliente.Mail);
                Assert.IsTrue(enSql >= 6, "SQL: hay envíos, códigos y registros viejos del cliente.");
                Fake.ComoAdministrador();
                using (var ventana = new Visual.frmAuditoria())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "auditoriaWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó la auditoría.");
                    ActivarVentana(ventana);
                    var campo = InterfazGrupoA.ControlDe<TextBox>(ventana, "filtroUsuarioAuditoria");
                    ClicReal(campo.PointToScreen(new Point(campo.Width / 2, campo.Height / 2)));
                    Esperar(() => campo.Focused, "El clic deja el foco en el filtro de usuario.");
                    foreach (char c in cliente.Mail) EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x0D);
                    Esperar(() => Ejecutar(panel, "document.querySelectorAll('#app tbody tr').length").Trim('"') ==
                        Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE UsuarioMail = @M AND Fecha >= @F", "@M", cliente.Mail, "@F", DateTime.Today.AddDays(-30).ToUniversalTime()).ToString(),
                        "La tabla muestra las filas de SQL de ese cliente.");
                    string texto = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(Ejecutar(panel,
                        "[...document.querySelectorAll('#app tbody tr')].map(r => r.cells[2].textContent + ' | ' + r.cells[5].textContent).join('\\n')"));
                    CapturarSiSeSolicito(ventana, "t220-auditoria");
                    foreach (string esperado in new[] { "Enviado: Recuperación de contraseña (simulado)",
                        "No se pudo enviar: Verificación de correo (correo real · servidor de correo sin respuesta)",
                        "No se pudo enviar: Recuperación de contraseña (correo real · servidor de correo sin respuesta)",
                        "Código emitido: Recuperación de contraseña", "Código emitido: Código por SMS", "Falló: error de la base de datos" })
                        StringAssert.Contains(texto, esperado, "La pantalla debe decir «" + esperado + "».");
                    var internos = System.Text.RegularExpressions.Regex.Matches(texto,
                        @"\b\w*[a-z][A-Z]\w*\b|\b\w*Exception\b|\b(Recuperacion|Verificacion|TelefonoOrg|SinCuenta)\b");
                    Assert.AreEqual("", string.Join(", ", internos.Cast<System.Text.RegularExpressions.Match>().Select(m => m.Value).Distinct()),
                        "Acción y Resultado no muestran nombres internos:\n" + texto);
                }
            });
        }

        // CP-514 — RF-16, RNF-03, T-218: la pantalla de Auditoría a 1200×790, al mínimo y maximizada: los filtros no se
        // pisan ni se cortan, la tabla no se desborda a lo ancho (con un antes → después largo), el estado vacío lo explica
        // y un período invertido muestra un aviso claro en castellano, sin error técnico.
        [TestMethod("CP-514: Auditoría se ve entera a 1200×790, al mínimo y maximizada, con estado vacío y período inválido")]
        public void CP514_AuditoriaEnTresTamanos()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.Organizador();
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 50);
                Fake.ComoOrganizador(organizador);
                GestorEventos.Instance.CambiarPreventa(evento.Id, DateTime.Now.AddDays(5));
                GestorEventos.Instance.Suspender(evento.Id);
                Fake.ComoAdministrador();
                using (var ventana = new Visual.frmAuditoria())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "auditoriaWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó la auditoría.");
                    var filtros = new Control[] { InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "desdeAuditoria"),
                        InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "hastaAuditoria"), InterfazGrupoA.ControlDe<TextBox>(ventana, "filtroUsuarioAuditoria"),
                        InterfazGrupoA.ControlDe<ComboBox>(ventana, "filtroAccion"), InterfazGrupoA.ControlDe<Button>(ventana, "buscarAuditoria") };
                    foreach (var tamano in new[] { "1200x790", "minimo", "maximizado" })
                    {
                        ventana.WindowState = tamano == "maximizado" ? FormWindowState.Maximized : FormWindowState.Normal;
                        if (tamano == "1200x790") ventana.ClientSize = new Size(1200, 790);
                        if (tamano == "minimo") ventana.Size = ventana.MinimumSize;
                        for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                        CapturarSiSeSolicito(ventana, "t218-auditoria-" + tamano);
                        var problemas = new List<string>();
                        foreach (var c in filtros)
                        {
                            if (!c.Visible || c.Right > ventana.ClientSize.Width || c.Width < 80) problemas.Add(c.Name + " " + c.Bounds);
                            foreach (var otro in filtros.Where(o => o != c && o.Bounds.IntersectsWith(c.Bounds))) problemas.Add(c.Name + " pisa " + otro.Name);
                        }
                        foreach (var rotulo in Descendientes(ventana).OfType<Label>().Where(l => l.Visible && l.Parent == ventana && !string.IsNullOrEmpty(l.Text)))
                            if (TextRenderer.MeasureText(rotulo.Text, rotulo.Font).Width > rotulo.Width + 1 && !rotulo.AutoSize) problemas.Add("rótulo cortado: " + rotulo.Text);
                        string desborde = Ejecutar(panel, "(() => { const t = document.querySelector('#app table'); return t ? (t.scrollWidth > document.documentElement.clientWidth + 1 ? 'ancho ' + t.scrollWidth + ' > ' + document.documentElement.clientWidth : '') : 'sin tabla'; })()").Trim('"');
                        if (desborde != "") problemas.Add("tabla: " + desborde);
                        // El correo solo puede partirse después de la «@» (el dominio va entero) y la fecha y hora va en un renglón.
                        string cortes = Ejecutar(panel, @"(() => { const lineas = (nodo, desde, hasta) => { const r = document.createRange();
                            r.setStart(nodo, desde); r.setEnd(nodo, hasta); return new Set([...r.getClientRects()].map(x => Math.round(x.top))).size; };
                            const mal = [];
                            document.querySelectorAll('#app .celda-detalle').forEach(s => { const texto = s.textContent, arroba = texto.indexOf('@');
                              const nodos = [...s.childNodes].filter(n => n.nodeType === 3); const dominio = nodos[nodos.length - 1];
                              if (lineas(dominio, 0, dominio.length) > 1 || (nodos.length === 1 && lineas(nodos[0], 0, arroba + 1) > 1)) mal.push('correo partido: ' + texto); });
                            document.querySelectorAll('#app tbody tr td:first-child').forEach(td => { if (lineas(td.firstChild, 0, td.firstChild.length) > 1) mal.push('fecha en dos renglones: ' + td.textContent); });
                            return [...new Set(mal)].join('; '); })()").Trim('"');
                        if (cortes != "") problemas.Add(cortes);
                        StringAssert.Contains(VerificarTextoRenderizado(panel), "Estado: Suspendido", "Se ve el antes → después.");
                        Assert.AreEqual("", string.Join("; ", problemas), "A " + tamano + " (" + ventana.ClientSize + ").");
                    }
                    ventana.WindowState = FormWindowState.Normal;
                    ventana.ClientSize = new Size(1200, 790);
                    var campo = InterfazGrupoA.ControlDe<TextBox>(ventana, "filtroUsuarioAuditoria");
                    campo.Text = "nadie-con-este-correo-cp514";
                    InterfazGrupoA.ControlDe<Button>(ventana, "buscarAuditoria").PerformClick();
                    Esperar(() => VerificarTextoRenderizado(panel).Contains("No hay movimientos con estos filtros"), "Sin resultados se ve el estado vacío.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE UsuarioMail LIKE '%nadie-con-este-correo-cp514%'"), "SQL: no hay filas para ese filtro.");
                    StringAssert.Contains(VerificarTextoRenderizado(panel), "Probá", "El estado vacío dice qué hacer.");
                    campo.Text = "";
                    InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "desdeAuditoria").Value = DateTime.Today;
                    InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "hastaAuditoria").Value = DateTime.Today.AddDays(-3);
                    var aviso = new DialogoEsperado { Titulo = "Auditoría", Texto = "posterior", Respuesta = DialogResult.OK };
                    string visto = null;
                    try
                    {
                        InterfazGrupoA.ControlDe<Button>(ventana, "buscarAuditoria").PerformClick();
                        for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                        visto = string.Join(" | ", Descendientes(ventana).Where(c => c.Visible && c.Name == "avisoSistema").Select(c => c.Text));
                    }
                    catch (Exception ex) { Assert.Fail("Un período invertido no debe terminar en un error no controlado: " + ex.GetType().Name); }
                    StringAssert.Contains(visto ?? "", "«Hasta» no puede ser anterior a «Desde»", "Aviso claro del período invertido.");
                }
            });
        }

        // CP-518 — RF-16, RN-29, T-225 (B3): en Auditoría, el «antes → después» de una devolución real nunca separa el «$» de su
        // importe: en lo que se ve en pantalla el «$» va pegado al número por un espacio que no corta, y a 1200×790, al mínimo
        // y maximizada el «$» y el importe quedan en el mismo renglón. El importe es el reembolso que guardó SQL.
        [TestMethod("CP-518: Auditoría no separa el «$» del importe en el antes → después")]
        public void CP518_AuditoriaPesosSinCorte()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var compra = Fake.CompraConfirmada(cliente, Fake.EventoPublicado(11000m, 50), 1, true);
                Fake.ComoCliente(cliente);
                decimal monto = GestorCompras.Instance.Reembolsar(GestorCompras.Instance.EntradasDe(compra));
                string guardado = Fake.Escalar<string>("SELECT TOP 1 ValorNuevo FROM Auditoria WHERE Accion = 'Devolución' AND EntidadID = @C ORDER BY ID DESC", "@C", compra.Id);
                string importe = monto.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-AR"));
                StringAssert.Contains(guardado, importe, "SQL guarda el reembolso de la devolución.");
                Fake.ComoAdministrador();
                using (var ventana = new Visual.frmAuditoria())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "auditoriaWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó la auditoría.");
                    var campo = InterfazGrupoA.ControlDe<TextBox>(ventana, "filtroUsuarioAuditoria");
                    campo.Text = cliente.Mail;
                    InterfazGrupoA.ControlDe<Button>(ventana, "buscarAuditoria").PerformClick();
                    Esperar(() => VerificarTextoRenderizado(panel).Contains(importe), "Se ve el reembolso " + importe + ".");
                    foreach (var tamano in new[] { "1200x790", "minimo", "maximizado" })
                    {
                        ventana.WindowState = tamano == "maximizado" ? FormWindowState.Maximized : FormWindowState.Normal;
                        if (tamano == "1200x790") ventana.ClientSize = new Size(1200, 790);
                        if (tamano == "minimo") ventana.Size = ventana.MinimumSize;
                        for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                        CapturarSiSeSolicito(ventana, "t225-auditoria-" + tamano);
                        string cortes = Ejecutar(panel, @"(() => { const mal = []; const w = document.createTreeWalker(document.querySelector('#app'), NodeFilter.SHOW_TEXT);
                            for (let n = w.nextNode(); n; n = w.nextNode()) { const t = n.textContent; let i = t.indexOf('$');
                              while (i >= 0) { const m = /^\$[\s\u00a0]*[\d.,]+/.exec(t.substring(i));
                                if (m) { if (/^\$ /.test(m[0])) mal.push('espacio que corta: ' + m[0]);
                                  const r = document.createRange(); r.setStart(n, i); r.setEnd(n, i + m[0].length);
                                  if (new Set([...r.getClientRects()].map(x => Math.round(x.top))).size > 1) mal.push('en dos renglones: ' + m[0]); }
                                i = t.indexOf('$', i + 1); } }
                            return [...new Set(mal)].join('; '); })()").Trim('"');
                        Assert.AreEqual("", cortes, "A " + tamano + " (" + ventana.ClientSize + ").");
                    }
                }
            });
        }

        // CP-519 — RF-10, RNF-03, T-223 (B3): Reportes (Organizador) y Reportes globales (Administrador) se achican de
        // maximizado al mínimo; en la pantalla real no queda ningún marco de campo pintado fuera de un control (antes asomaba
        // una caja vacía junto a «Categoría» y otra pegada a «Hasta»), y los selectores entran enteros en la ventana.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-519: Reportes al mínimo no deja marcos sueltos junto a Hasta y Categoría")]
        [DataRow(true, DisplayName = "CP-519: Reportes globales al mínimo no deja marcos sueltos junto a Hasta y Categoría")]
        public void CP519_ReportesAlMinimoSinMarcosSueltos(bool global)
        {
            InterfazGrupoA.EnSta(() =>
            {
                Form ventana;
                if (global)
                {
                    Fake.ComoAdministrador();
                    ventana = new Visual.frmMenuAdministrador();
                }
                else
                {
                    Fake.ComoOrganizador(Fake.Organizador());
                    ventana = new Visual.frmReportes();
                }
                using (ventana)
                {
                    InterfazGrupoA.Mostrar(ventana);
                    if (global)
                    {
                        ActivarVentana(ventana);
                        var item = InterfazGrupoA.ControlDe<Button>(ventana, "btnReportesGlobales");
                        ClicReal(item.PointToScreen(new Point(item.Width / 2, item.Height / 2)));
                    }
                    Esperar(() => Descendientes(ventana).OfType<Visual.frmReportes>().Any(r => r.Visible) || ventana is Visual.frmReportes, "No se abrió Reportes.");
                    var reportes = ventana as Visual.frmReportes ?? Descendientes(ventana).OfType<Visual.frmReportes>().Single(r => r.Visible);
                    var panel = Descendientes(reportes).OfType<Visual.Web.PanelWeb>().Single();
                    Esperar(() => panel.Preparado, "No cargó el reporte.");
                    ventana.WindowState = FormWindowState.Maximized;
                    for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                    ventana.WindowState = FormWindowState.Normal;
                    ventana.Size = ventana.MinimumSize;
                    for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                    InterfazGrupoA.TraerAlFrente(ventana);
                    DwmFlush();
                    CapturarSiSeSolicito(ventana, "t223-reportes-" + (global ? "globales" : "organizador") + "-minimo");
                    var hasta = InterfazGrupoA.ControlDe<DateTimePicker>(reportes, "dtpHasta");
                    var generar = InterfazGrupoA.ControlDe<Button>(reportes, "btnGenerar");
                    Assert.IsTrue(hasta.Right <= reportes.ClientSize.Width && hasta.Width >= 120, "«Hasta» entra entero: " + hasta.Bounds + " en " + reportes.ClientSize);
                    var controles = Descendientes(reportes).Where(c => c.Visible && c.Parent == reportes).Select(c => Rectangle.Inflate(c.Bounds, 3, 3)).ToList();
                    var franja = Rectangle.FromLTRB(0, InterfazGrupoA.ControlDe<ComboBox>(reportes, "cmbReporte").Top - 3, reportes.ClientSize.Width, generar.Bottom + 3);
                    var sueltos = new List<Point>();
                    using (var imagen = new Bitmap(franja.Width, franja.Height))
                    {
                        using (var g = Graphics.FromImage(imagen)) g.CopyFromScreen(reportes.PointToScreen(franja.Location), Point.Empty, imagen.Size);
                        int borde = Visual.Tema.BordeControl.ToArgb();
                        for (int y = 0; y < imagen.Height; y++)
                            for (int x = 0; x < imagen.Width; x++)
                            {
                                var punto = new Point(franja.Left + x, franja.Top + y);
                                if (imagen.GetPixel(x, y).ToArgb() == borde && !controles.Any(r => r.Contains(punto))) sueltos.Add(punto);
                            }
                    }
                    Assert.AreEqual(0, sueltos.Count, "Marcos de campo sueltos en " + reportes.ClientSize + ", por ejemplo en " +
                        string.Join(", ", sueltos.Take(5)) + ".");
                }
            });
        }

        private sealed class EnviadorQueFalla : IEnviadorCodigos
        {
            public void Enviar(string correo, string proposito, string codigo, DateTime venceEl) =>
                throw new EnvioCorreoException();
        }

        // CP-508 — RF-16, RN-45, T-218: en la pantalla de Auditoría, el administrador escribe parte de un correo con el
        // teclado y Enter; la tabla muestra solo esa persona, por su nombre, con el evento por su nombre y el
        // «antes → después», y la cantidad coincide con SQL.
        [TestMethod("CP-508: Auditoría filtra por usuario con teclado real y muestra antes y después")]
        public void CP508_AuditoriaFiltraPorUsuarioYMuestraCambio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.Organizador();
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 50);
                Fake.ComoOrganizador(organizador);
                GestorEventos.Instance.Suspender(evento.Id);
                var otro = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var compraOtro = Fake.CompraConfirmada(otro, Fake.EventoPublicado(1000m, 50), 1, true);
                Fake.ComoCliente(otro);
                GestorCompras.Instance.Reembolsar(GestorCompras.Instance.EntradasDe(compraOtro));
                Fake.ComoAdministrador();
                string parte = organizador.Mail.Substring(0, organizador.Mail.IndexOf('@'));
                int enSql = Fake.Escalar<int>(
                    "SELECT COUNT(*) FROM (SELECT TOP (500) a.ID FROM Auditoria a LEFT JOIN Usuario u ON u.ID = a.UsuarioID " +
                    "WHERE a.Fecha >= @D AND (a.UsuarioMail LIKE '%' + @P + '%' OR CONCAT(u.Nombre, ' ', u.Apellido) LIKE '%' + @P + '%')) x",
                    "@D", DateTime.Today.AddDays(-30).ToUniversalTime(), "@P", parte);
                using (var ventana = new Visual.frmAuditoria())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "auditoriaWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó la auditoría.");
                    ActivarVentana(ventana);
                    var campo = InterfazGrupoA.ControlDe<TextBox>(ventana, "filtroUsuarioAuditoria");
                    Assert.IsTrue(campo.Visible && campo.Width > 80, "El filtro de usuario se ve.");
                    ClicReal(campo.PointToScreen(new Point(campo.Width / 2, campo.Height / 2)));
                    Esperar(() => campo.Focused, "El clic tiene que dejar el foco en el filtro de usuario.");
                    foreach (char c in parte.ToUpperInvariant()) EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x0D);
                    Esperar(() => Ejecutar(panel, "document.querySelectorAll('#app tbody tr').length").Trim('"') == enSql.ToString(),
                        "La tabla tiene que mostrar las " + enSql + " filas de SQL.");
                    Assert.AreEqual("0", Ejecutar(panel, "[...document.querySelectorAll('#app tbody tr')].filter(r => !r.cells[1].textContent.toLowerCase().includes(" +
                        Newtonsoft.Json.JsonConvert.SerializeObject(parte.ToLowerInvariant()) + ")).length").Trim('"'),
                        "Cada fila tiene que ser de ese usuario (su correo contiene lo escrito).");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE UsuarioID = @O AND UsuarioMail LIKE '%' + @P + '%'", "@O", otro.Id, "@P", parte),
                        "El otro usuario no comparte la parte del correo escrita.");
                    Assert.IsTrue(Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE UsuarioID = @O AND Fecha >= @D", "@O", otro.Id, "@D", DateTime.Today.AddDays(-30).ToUniversalTime()) > 0,
                        "SQL: hay movimientos de otro usuario que el filtro tiene que descartar.");
                    string encabezados = Ejecutar(panel, "[...document.querySelectorAll('#app thead th')].map(t => t.textContent).join('|')").Trim('"');
                    Assert.AreEqual("Fecha y hora|Usuario|Acción|Qué se modificó|Antes → después|Resultado", encabezados);
                    string fila = Ejecutar(panel, "(() => { const f = [...document.querySelectorAll('#app tbody tr')].find(r => r.cells[3].textContent.includes(" +
                        Newtonsoft.Json.JsonConvert.SerializeObject(evento.Nombre) + ") && r.cells[2].textContent === 'Gestión de eventos: suspender'); " +
                        "return f ? [...f.cells].map(c => c.innerText.replace(/\\n/g, ' / ')).join('|') : ''; })()").Trim('"');
                    string nombre = Fake.Escalar<string>("SELECT CONCAT(Nombre, ' ', Apellido) FROM Usuario WHERE ID = @U", "@U", organizador.Id);
                    StringAssert.Contains(fila, nombre + " / " + organizador.Mail, "La persona por su nombre y, debajo, su correo.");
                    StringAssert.Contains(fila, "Evento: " + evento.Nombre, "El evento por su nombre.");
                    StringAssert.Contains(fila, "Estado: Publicado → Estado: Suspendido", "El antes y el después.");
                }
            });
        }

        internal static void Esperar(Func<bool> condicion, string mensaje)
        {
            var reloj = Stopwatch.StartNew();
            while (reloj.Elapsed < TimeSpan.FromSeconds(20))
            {
                Application.DoEvents();
                if (condicion()) return;
                Thread.Sleep(15);
            }
            Assert.Fail(mensaje);
        }

        private static string Ejecutar(Visual.Web.PanelWeb panel, string script)
        {
            string resultado = EjecutarSinAuditoria(panel, script);
            if (panel.Visible && panel.Preparado && Environment.GetEnvironmentVariable("EVENTAURA_AUDITAR_TEXTO_WEB") == "1")
                VerificarTextoRenderizado(panel, permitirCierre: true);
            return resultado;
        }

        private static string EjecutarSinAuditoria(Visual.Web.PanelWeb panel, string script)
        {
            Task<string> tarea = panel.EjecutarScriptAsync(script);
            var reloj = Stopwatch.StartNew();
            while (!tarea.IsCompleted && reloj.Elapsed < TimeSpan.FromSeconds(10))
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            Assert.IsTrue(tarea.IsCompleted, "WebView2 debe responder al guion del recorrido.");
            return tarea.GetAwaiter().GetResult();
        }

        private static string VerificarTextoRenderizado(Visual.Web.PanelWeb panel, bool permitirCierre = false)
        {
            string json = EjecutarSinAuditoria(panel, @"(() => {
                const accesibles = [...document.querySelectorAll('[aria-label],[placeholder],[title],img[alt]')]
                    .filter(e => e.getClientRects().length && getComputedStyle(e).visibility === 'visible')
                    .flatMap(e => ['aria-label','placeholder','title','alt'].map(a => e.getAttribute(a)).filter(Boolean));
                return [document.title, document.body.innerText, ...accesibles].join('\n');
            })()");
            if (json == null && permitirCierre) return null;
            Assert.IsNotNull(json, panel.Name + " debe responder con el texto renderizado.");
            string texto = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(json);
            Assert.IsFalse(string.IsNullOrWhiteSpace(texto), panel.Name + " debe tener contenido visible.");
            var corrupcion = System.Text.RegularExpressions.Regex.Match(texto, @"\uFFFD|\p{L}\?\p{L}");
            Assert.IsFalse(corrupcion.Success, panel.Name + " tiene caracteres sustituidos: " + corrupcion.Value);
            return texto;
        }

        // CP-459 - RF-18: la barra identifica el entorno sin exponer la cadena de conexión.
        [TestMethod("CP-459: La etiqueta de entorno se obtiene del catálogo configurado")]
        [DataRow("Data Source=.\\SQLEXPRESS;Initial Catalog=EventAura_Demostracion", "Demostración")]
        [DataRow("Data Source=PC;Database=BddEventAura_Pruebas", "Pruebas")]
        [DataRow("Data Source=PC;Initial Catalog=BddEventAura", "Trabajo")]
        [DataRow("Data Source=PC", null)]
        [DataRow("mal configurada", null)]
        public void CP459_EtiquetaDeBaseConfigurada(string cadena, string etiqueta)
        {
            Assert.AreEqual(etiqueta, Visual.FormularioEventAura.EtiquetaDeBase(cadena));
        }

        // CP-458 - RF-14: normalización de nombres en el alta real.
        [TestMethod("CP-458: El alta guarda nombres y apellidos con espacios y mayúsculas normalizados")]
        public void CP458_NombreNormalizadoEnAlta()
        {
            InterfazGrupoA.EnSta(() =>
            {
                string mail = "test_nombre_" + Guid.NewGuid().ToString("N") + "@example.test";
                using (var alta = new Visual.frmCrearUsuario())
                {
                    InterfazGrupoA.Mostrar(alta);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "altaCuentaWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir el alta web.");
                    ActivarVentana(alta);
                    ClicWebReal(web, "#continuar");
                    Esperar(() => Ejecutar(web, "document.querySelector('#nombre').offsetParent!==null") == "true", "Debe abrir el paso de datos.");
                    foreach (var dato in new[] {
                        new { Selector = "#nombre", Texto = "  juan  cruz  " },
                        new { Selector = "#apellido", Texto = "  riggio  " },
                        new { Selector = "#mail", Texto = mail },
                        new { Selector = "#contrasena", Texto = "EventAura2026!Alta" },
                        new { Selector = "#confirmar", Texto = "EventAura2026!Alta" }
                    })
                    {
                        ClicWebReal(web, dato.Selector);
                        foreach (char caracter in dato.Texto) EnviarTeclaReal((short)caracter, unicode: true);
                    }
                    ClicWebReal(web, "#crear");
                    Esperar(() => Ejecutar(web, "!document.querySelector('[data-vista=correo]').classList.contains('oculto')") == "true",
                        "El alta debe persistir la cuenta y pasar al código de correo.");
                    Assert.AreEqual("Juan Cruz Riggio", Fake.Escalar<string>("SELECT Nombre+' '+Apellido FROM Usuario WHERE Mail=@Mail", "@Mail", mail));
                    Assert.AreEqual("María de la Cruz", GestorUsuarios.NombreCompleto(" maría ", " DE   la cruz "));
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(alta, "nombre-alta");
                }
            });
        }

        // CP-457 - RF-03, RF-07: la barra de título indica la vista activa del shell.
        [TestMethod("CP-457: La barra de título del cliente sigue la navegación")]
        public void CP457_TituloNativoDeLaPantallaActiva()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(2000m, 20);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    ActivarVentana(menu);
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu, "btnEventos"));
                    Esperar(() => TituloNativo(menu) == "Eventos disponibles · Pruebas",
                        "La barra debe indicar Eventos disponibles y el entorno Pruebas.");
                    Visual.Web.PanelWeb web = null;
                    Esperar(() => (web = Descendientes(menu).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(p => p.Name == "catalogoWeb" && p.Visible && p.Preparado)) != null, "Debe abrir el catálogo.");
                    ClicWebReal(web, $"[data-evento=\"{evento.Id}\"] .accion");
                    Visual.Web.PanelWeb ficha = null;
                    Esperar(() => (ficha = Descendientes(menu).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(p => p.Name == "fichaEventoWeb" && p.Visible && p.Preparado)) != null
                        && TituloNativo(menu) == "Ficha del evento · Pruebas", "La ficha debe tener su propio título.");
                    ClicWebReal(ficha, ".acciones .boton-primario");
                    Esperar(() => TituloNativo(menu) == "Armar paquete · Pruebas", "El armador debe tener su propio título.");
                    foreach (var destino in new[] {
                        new { Boton = "btnHistorial", Titulo = "Mis entradas" },
                        new { Boton = "btnSuscripcion", Titulo = "Mi suscripción" },
                        new { Boton = "btnCambiarContrasena", Titulo = "Cambiar contraseña" },
                        new { Boton = "btnInicio", Titulo = "Mi cuenta" }
                    })
                    {
                        PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu, destino.Boton));
                        Esperar(() => TituloNativo(menu) == destino.Titulo + " · Pruebas",
                            "La barra debe indicar la pantalla y el entorno Pruebas: " + destino.Titulo + ".");
                    }
                }
            });
        }

        // CP-456 - RF-04, RF-11: portadas reales o un icono, incluso antes de elegir archivo.
        [TestMethod("CP-456: Las portadas muestran la foto de SQL o el icono de la categoría")]
        public void CP456_PortadasSinIniciales()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoPublicadoPara(organizador, 2000m, 20);
                using (var alta = new Visual.Propietario.frmAgregarEvento { IDlocal = evento.IdLocal, IDUsuario = organizador.Id })
                {
                    InterfazGrupoA.Mostrar(alta);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir el alta.");
                    ActivarVentana(alta);
                    ElegirCategoriaReal(web, "categoria", "Teatro");
                    CapturarSiSeSolicito(alta, "t154-agregar-evento");
                    Assert.AreEqual("true", Ejecutar(web, "!!document.querySelector('.portada-previa svg') && !document.querySelector('.portada-previa').textContent.trim()"));
                }

                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                string foto = Directory.GetFiles(Path.Combine(BaseDePrueba.RaizDelRepositorio(), "BaseDatos", "portadas"), "*.jpg")
                    .OrderBy(archivo => archivo, StringComparer.Ordinal).First();
                byte[] datos = File.ReadAllBytes(foto);
                foreach (bool conFoto in new[] { false, true })
                {
                    if (conFoto)
                        Fake.Ejecutar("UPDATE Eventos SET ImagenPortada=@Imagen WHERE ID=@Id", "@Imagen", datos, "@Id", evento.Id);
                    Assert.AreEqual(conFoto ? datos.Length : 0, Fake.Escalar<int>("SELECT COALESCE(DATALENGTH(ImagenPortada),0) FROM Eventos WHERE ID=@Id", "@Id", evento.Id));
                    Fake.ComoCliente(cliente);
                    using (var compra = new Visual.FrmCompraCliente { IDEvento = evento.Id, IDUsuario = cliente.Id })
                    {
                        InterfazGrupoA.Mostrar(compra);
                        var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(compra, "resumenCompraWeb");
                        Esperar(() => web.Visible && web.Preparado, "Debe abrir el armador.");
                        CapturarSiSeSolicito(compra, conFoto ? "t154-armador-foto" : "t154-armador-icono");
                        Assert.AreEqual("true", Ejecutar(web, "!!document.querySelector('#evento-portada svg') && !document.querySelector('#evento-portada').textContent.trim()"));
                        if (conFoto)
                            Esperar(() => Ejecutar(web, "document.querySelector('#evento-portada img')?.naturalWidth>0") == "true",
                                "Debe decodificar la foto guardada.");
                        VerificarTextoRenderizado(web);
                    }
                }
            });
        }

        // CP-463: el filtro de texto no distingue tildes ni mayúsculas.
        [TestMethod("CP-463: El catálogo encuentra nombres y direcciones sin escribir las tildes")]
        public void CP463_BuscarCatalogoSinTildes()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(2500m, 20);
                string sufijo = Guid.NewGuid().ToString("N").Substring(0, 8);
                string nombre = "Raíces " + sufijo;
                string direccion = "Av. Córdoba " + sufijo;
                Fake.Ejecutar("UPDATE Eventos SET Nombre=@Nombre, Categoria='Teatro' WHERE ID=@Id", "@Nombre", nombre, "@Id", evento.Id);
                Fake.Ejecutar("UPDATE Locales SET Nombre=@Nombre, Direccion=@Direccion WHERE ID=@Id",
                    "@Nombre", "Canción " + sufijo, "@Direccion", direccion, "@Id", evento.IdLocal);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.AbrirDesdeMenu(ventana);
                    menu.Size = menu.MinimumSize;
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => web.Preparado && web.Visible &&
                        Ejecutar(web, "!!document.querySelector('button[data-categoria=Teatro]')") == "true",
                        "El catálogo tiene que mostrar Teatro antes de buscar.");
                    ActivarVentana(menu);
                    var buscar = InterfazGrupoA.ControlDe<TextBox>(ventana, "txtBuscar");
                    var boton = InterfazGrupoA.ControlDe<Button>(ventana, "btnBuscar");
                    foreach (string consulta in new[] { "RAICES ", "cordoba ", "CANCION " })
                    {
                        EscribirReal(buscar, consulta + sufijo);
                        PulsarBotonReal(boton);
                        Esperar(() => VerificarTextoRenderizado(web).Contains(nombre) &&
                            Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") == "\"1\"",
                            "La búsqueda sin tilde debe devolver el nombre original: " + consulta);
                    }
                    Assert.AreEqual(direccion, Fake.Escalar<string>("SELECT Direccion FROM Locales WHERE ID=@Id", "@Id", evento.IdLocal));
                    CapturarSiSeSolicito(menu, "t167-minimo");
                    EscribirReal(buscar, "zzzz" + sufijo);
                    PulsarBotonReal(boton);
                    Esperar(() => VerificarTextoRenderizado(web).Contains("otro nombre"),
                        "La ayuda del catálogo vacío debe mencionar la búsqueda por nombre.");
                    Assert.AreEqual("true", Ejecutar(web, "!!document.querySelector('button[data-categoria=Teatro]')"));
                    menu.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(menu, "t167-maximizado");
                }
            });
        }

        // CP-483 — T-195: con el Pago abierto (se redibuja cada segundo por la cuenta regresiva), errores.log anota la
        // etapa «dom» de la carga una sola vez y no una línea por segundo.
        [TestMethod("CP-483: El Pago abierto no llena errores.log con una línea por segundo")]
        public void CP483_PagoAbiertoNoLlenaElRegistro()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EventAura", "errores.log");
                long largo = File.Exists(log) ? new FileInfo(log).Length : 0;
                using (var pago = new Visual.frmPago())
                {
                    pago.Compra = CrearCompraPendiente();
                    Assert.AreEqual("Pendiente", Fake.Escalar<string>("SELECT Estado FROM Compras WHERE ID=@Id", "@Id", pago.Compra.Id));
                    InterfazGrupoA.Mostrar(pago);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(pago, "pagoWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "El Pago debe abrir su vista web.");
                    for (int i = 0; i < 100; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                }
                string agregado = string.Empty;
                if (File.Exists(log))
                    using (var lector = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        lector.Seek(largo, SeekOrigin.Begin);
                        agregado = new StreamReader(lector).ReadToEnd();
                    }
                int lineas = agregado.Split('\n').Count(l => l.Contains("pantalla=pago etapa=dom"));
                Assert.IsTrue(lineas <= 1, "En 5 s de Pago abierto, errores.log anotó " + lineas + " líneas «pantalla=pago etapa=dom».");
            });
        }

        // CP-482 — T-196: los estados se leen en castellano: «con seguro»/«sin seguro» en Mis entradas y «En revisión» al publicar.
        [TestMethod("CP-482: Mis entradas y Administrar evento muestran el seguro y el estado en castellano")]
        public void CP482_TextosDeEstadoEnCastellano()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                Fake.Ejecutar("UPDATE Propietario SET PrimerEventoAprobado=0 WHERE ID=@Id", "@Id", organizador.Id);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Campo", Capacidad = 10, Precio = 1000 });
                using (var ventana = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "administrarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir la pantalla web.");
                    ActivarVentana(ventana);
                    Esperar(() => GetForegroundWindow() == ventana.Handle, "Publicar requiere la ventana de EventAura en primer plano.");
                    ClicWebReal(web, "#publicar");
                    Esperar(() => Fake.Escalar<string>("SELECT Estado FROM Eventos WHERE ID=@Id", "@Id", evento.Id) == GestorEventos.EstadoEnRevision,
                        "Sin un primer evento aprobado, publicar lo manda a revisión.");
                    Esperar(() => Ejecutar(web, "document.getElementById('estado').textContent.includes('En revisión')") == "true",
                        "El estado se lee «En revisión» y no «" + Ejecutar(web, "document.getElementById('estado').textContent") + "».");
                }
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var publicado = Fake.EventoPublicado(1000m, 10);
                Fake.CompraConfirmada(cliente, publicado, 1, true);
                Fake.CompraConfirmada(cliente, publicado, 1, false);
                Assert.AreEqual(2, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@U", "@U", cliente.Id));
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe cargar la vista web.");
                    ActivarVentana(historial);
                    var compras = Ejecutar(panel, "[...document.querySelectorAll('#app .grilla .tarjeta')].length");
                    Assert.AreNotEqual("0", compras, "Mis entradas muestra las compras.");
                    foreach (string selector in new[] { "#app .grilla .tarjeta:nth-of-type(1)", "#app .grilla .tarjeta:nth-of-type(2)" })
                    {
                        ClicWebReal(panel, selector);
                        Esperar(() => Ejecutar(panel, "document.querySelectorAll('.entrada-ticket').length>0") == "true", "Se ven las entradas del pedido.");
                        string texto = Ejecutar(panel, "[...document.querySelectorAll('.entrada-ticket')].map(e=>e.textContent).join('|')");
                        Assert.IsFalse(texto.Contains("seguro Sí") || texto.Contains("seguro No"), "«seguro Sí/No» no se entiende: " + texto);
                        Assert.IsTrue(texto.Contains("con seguro") || texto.Contains("sin seguro"), "Dice «con seguro» o «sin seguro»: " + texto);
                    }
                }
            });
        }

        // CP-480 — T-198, RN-10: con entradas previas, el contador del armador entra en un renglón aun en la ventana mínima.
        [TestMethod("CP-480: El contador de entradas del armador no se parte en renglones")]
        public void CP480_ContadorDelArmadorEnUnRenglon()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var evento = Fake.EventoPublicado(2500m, 50);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                Fake.CompraConfirmada(cliente, evento, 1, false);
                Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@U AND Estado='Confirmada'", "@U", cliente.Id));
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.Size = menu.MinimumSize;
                    menu.AbrirDesdeMenu(new Visual.frmEventosCliente { IDUsuario = cliente.Id });
                    menu.NavegarDesdePantalla(new Visual.FrmCompraCliente { IDUsuario = cliente.Id, IDEvento = evento.Id });
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(menu, "resumenCompraWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir el armador dentro del menú, con la barra lateral.");
                    Esperar(() => Ejecutar(web, "document.getElementById('entradas-previas').textContent.includes('ya tenés 1')") == "true",
                        "El armador avisa las entradas que ya tiene.");
                    for (int i = 0; i < 10; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                    Assert.AreEqual("true", Ejecutar(web,
                        "(()=>{const c=document.getElementById('cupo');const r=document.createRange();r.selectNodeContents(c);" +
                        "const tops=new Set([...r.getClientRects()].map(x=>Math.round(x.top)));return tops.size===1})()"),
                        "«0 de N» va en un solo renglón: " + Ejecutar(web, "document.getElementById('cupo').getBoundingClientRect().height"));
                }
            });
        }

        // CP-461 - T-163: vacío de texto y de filtros, resultado único y limpieza con clics reales.
        [TestMethod("CP-461: El catálogo web nunca ofrece Comprar sobre una lista vacía")]
        public void CP461_CatalogoVacioSinCompraNativa()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(2500m, 20);
                string nombre = "test cartelera " + Guid.NewGuid().ToString("N");
                Fake.Ejecutar("UPDATE Eventos SET Nombre=@Nombre, Categoria='Teatro' WHERE ID=@Id", "@Nombre", nombre, "@Id", evento.Id);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.AbrirDesdeMenu(ventana);
                    menu.Size = menu.MinimumSize;
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => web.Preparado && web.Visible, "Debe abrir el catálogo web.");
                    ActivarVentana(menu);
                    var buscar = InterfazGrupoA.ControlDe<TextBox>(ventana, "txtBuscar");
                    var buscarBoton = InterfazGrupoA.ControlDe<Button>(ventana, "btnBuscar");
                    var comprar = InterfazGrupoA.ControlDe<Button>(ventana, "btnComprar");
                    void Buscar(string texto, string total)
                    {
                        EscribirReal(buscar, texto);
                        PulsarBotonReal(buscarBoton);
                        Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") ==
                            Newtonsoft.Json.JsonConvert.SerializeObject(total), "Debe verse el nuevo total.");
                    }

                    Buscar("zzzz" + nombre, "0");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre LIKE '%zzzz%' AND Estado='Publicado'"));
                    CapturarSiSeSolicito(menu, "t163-vacio-minimo");
                    Assert.IsFalse(comprar.Visible, "Comprar de Windows Forms no debe aparecer sin resultados.");
                    Assert.AreEqual("true", Ejecutar(web, "document.querySelector('#restablecer').offsetParent!==null"));
                    ClicWebReal(web, "#restablecer");
                    Esperar(() => buscar.Text == "", "Limpiar filtros debe limpiar también la búsqueda.");
                    Buscar(nombre, "1");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre=@Nombre AND Estado='Publicado'", "@Nombre", nombre));
                    Assert.IsFalse(comprar.Visible, "La tarjeta es la acción del resultado único.");
                    Assert.AreEqual("1", Ejecutar(web, "document.querySelectorAll('#catalogo .accion').length"));

                    menu.WindowState = FormWindowState.Maximized;
                    ClicWebReal(web, "button[data-categoria=Teatro]");
                    ClicWebReal(web, "details summary");
                    ClicWebReal(web, "#precio-maximo");
                    EnviarTeclaReal(0x31);
                    Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") == "\"0\"",
                        "Chips y precio deben poder producir un estado vacío.");
                    Assert.IsFalse(comprar.Visible);
                    Assert.AreEqual("true", Ejecutar(web, "document.querySelector('#restablecer').offsetParent!==null"));
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(menu, "t163-vacio-maximizado");
                }
            });
        }

        // CP-455 - RF-03: un solo conjunto de filtros y respaldo nativo al retirar WebView2.
        [TestMethod("CP-455: El catálogo no duplica filtros ni corta la barra de búsqueda")]
        public void CP455_CatalogoSinFiltrosDuplicados()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var concierto = Fake.EventoPublicado(1500m, 20);
                var teatro = Fake.EventoPublicado(2000m, 20);
                string prefijo = "Agenda" + Guid.NewGuid().ToString("N").Substring(0, 8);
                Fake.Ejecutar("UPDATE Eventos SET Nombre=@Nombre WHERE ID=@Id; UPDATE Eventos SET Nombre=@Otro, Categoria='Teatro' WHERE ID=@IdOtro",
                    "@Nombre", prefijo + " concierto", "@Id", concierto.Id, "@Otro", prefijo + " teatro", "@IdOtro", teatro.Id);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                using (var eventos = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.AbrirDesdeMenu(eventos);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(eventos, "catalogoWeb");
                    Esperar(() => web.Preparado && web.Visible, "Debe abrir el catálogo web.");
                    ActivarVentana(menu);
                    var controles = InterfazGrupoA.ControlDe<Panel>(eventos, "pnlBusqueda");
                    var marco = InterfazGrupoA.ControlDe<Panel>(eventos, "marcoBusqueda");
                    var buscar = InterfazGrupoA.ControlDe<Button>(eventos, "btnBuscar");
                    var categoria = InterfazGrupoA.ControlDe<ComboBox>(eventos, "cmbCategoria");
                    var fecha = InterfazGrupoA.ControlDe<DateTimePicker>(eventos, "dtpDesde");
                    foreach (FormWindowState estado in new[] { FormWindowState.Normal, FormWindowState.Maximized })
                    {
                        menu.WindowState = estado;
                        if (estado == FormWindowState.Normal) menu.Size = menu.MinimumSize;
                        Application.DoEvents();
                        CapturarSiSeSolicito(menu, "t153-" + estado);
                        Assert.IsFalse(categoria.Visible || fecha.Visible, "Los filtros antiguos no deben verse junto con el catálogo web.");
                        Assert.IsTrue(controles.ClientRectangle.Contains(marco.Bounds) && controles.ClientRectangle.Contains(buscar.Bounds)
                            && !marco.Bounds.IntersectsWith(buscar.Bounds), "El buscador y Buscar deben caber en su fila.");
                        Assert.IsTrue(controles.PointToScreen(new Point(0, controles.Height)).Y <= web.PointToScreen(Point.Empty).Y,
                            "WebView2 empieza después de la barra nativa.");
                    }
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(eventos, "txtBuscar"), prefijo);
                    PulsarBotonReal(buscar);
                    Esperar(() => Ejecutar(web, "Number(document.querySelector('#cuenta-resultados').dataset.total)") == "2", "La búsqueda debe encontrar dos eventos.");
                    Assert.AreEqual(2, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre LIKE @Prefijo", "@Prefijo", prefijo + "%"));
                    CollectionAssert.AreEquivalent(new[] { "Concierto", "Teatro" },
                        Newtonsoft.Json.JsonConvert.DeserializeObject<string[]>(Ejecutar(web,
                            "[...document.querySelectorAll('button[data-categoria]')].map(b=>b.dataset.categoria).filter(Boolean)")),
                        "Solo los dos eventos visibles aportan chips de categoría.");
                    CapturarSiSeSolicito(menu, "catalogo-dos-eventos");
                    ClicWebReal(web, "button[data-categoria=Teatro]");
                    var tabla = InterfazGrupoA.ControlDe<DataGridView>(eventos, "dgveventos");
                    Esperar(() => tabla.Rows.Count == 1, "La tabla debe recibir el filtro de categoría de la vista web.");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(eventos, "btnVista"));
                    Esperar(() => tabla.Visible && !fecha.Visible && !categoria.Visible, "La tabla conserva el filtro sin volver a mostrar controles duplicados.");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(eventos, "btnVista"));
                    Esperar(() => web.Visible, "Debe volver a las tarjetas antes de verificar el respaldo.");
                    InterfazGrupoA.PrepararRespaldo(eventos, "catalogoWeb");
                    Assert.IsTrue(categoria.Visible && fecha.Visible, "El respaldo recupera sus filtros nativos.");
                    CapturarSiSeSolicito(menu, "t153-respaldo");
                }
            });
        }

        // CP-451 - RF-03, RF-12: alta real con cada categoria usada en demostracion.
        [TestMethod]
        [DataRow("Concierto")]
        [DataRow("Teatro")]
        [DataRow("Stand-up")]
        [DataRow("Deportivo")]
        [DataRow("Festival")]
        [DataRow("Infantil")]
        [DataRow("Danza")]
        [DataRow("Gastronomía")]
        [DataRow("Cultural")]
        public void CP451_AltaConCategoriasDeLaSemilla(string categoria)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var muestra = Fake.EventoBorradorSinSectores(organizador);
                string nombre = "test Categoria " + categoria;
                using (var origen = new Visual.Vendedor.frmEventosLocal { IDlocal = muestra.IdLocal, IDUsuario = organizador.Id })
                using (var alta = new Visual.Propietario.frmAgregarEvento { IDlocal = muestra.IdLocal, IDUsuario = organizador.Id, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(alta);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir el alta web.");
                    ActivarVentana(alta);
                    ElegirCategoriaReal(web, "categoria", categoria);
                    ClicWebReal(web, "#nombre");
                    foreach (char c in nombre) EnviarTeclaReal((short)c, unicode: true);
                    ClicWebReal(web, "#guardar");
                    Esperar(() => alta.IsDisposed && origen.Visible, "El alta debe volver al listado.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE LocalID=@Id AND Nombre=@Nombre AND Categoria=@Categoria AND Estado='Borrador'",
                        "@Id", muestra.IdLocal, "@Nombre", nombre, "@Categoria", categoria));
                }
            });
        }

        // CP-452 - RF-03, RF-11, RF-12: editar y reportar las categorias nuevas.
        [TestMethod]
        [DataRow("Stand-up", "Gastronomía")]
        [DataRow("Gastronomía", "Stand-up")]
        public void CP452_EditarCategoriaYReportarla(string anterior, string nueva)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 5000m, 30);
                Fake.Ejecutar("UPDATE Eventos SET Categoria=@Categoria WHERE ID=@Id", "@Categoria", anterior, "@Id", evento.Id);
                Fake.ComoOrganizador(organizador);
                using (var editar = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(editar);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(editar, "administrarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir la edicion web.");
                    ActivarVentana(editar);
                    ElegirCategoriaReal(web, "categoria-evento", nueva);
                    ClicWebReal(web, "#editar-categoria button");
                    Esperar(() => Fake.Escalar<string>("SELECT Categoria FROM Eventos WHERE ID=@Id", "@Id", evento.Id) == nueva,
                        "La categoria editada debe quedar persistida.");
                    VerificarTextoRenderizado(web);

                    InterfazGrupoA.PrepararRespaldo(editar, "administrarEventoWeb");
                    var respaldo = InterfazGrupoA.ControlDe<ComboBox>(editar, "cmbCategoriaEvento");
                    Assert.IsTrue(respaldo.Visible);
                    Assert.AreEqual(nueva, respaldo.SelectedItem);
                    CollectionAssert.AreEqual(GestorEventos.Categorias.ToArray(), respaldo.Items.Cast<string>().ToArray());
                }

                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.CompraConfirmada(cliente, evento, 1, false);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir el catalogo.");
                    ActivarVentana(ventana);
                    ClicWebReal(web, $"button[data-categoria=\"{nueva}\"]");
                    Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") == "\"1\"", "El chip debe encontrar el evento de la categoria nueva.");
                    VerificarTextoRenderizado(web);
                }

                Fake.ComoAdministrador();
                var reporte = (ReporteVentasPorEvento)GestorReportes.Instance.Crear(ReporteVentasPorEvento.CodigoReporte,
                    evento.Fecha.Date, evento.Fecha.Date.AddDays(1));
                reporte.Categoria = nueva;
                var fila = GestorReportes.Instance.Ejecutar(reporte).Rows.Cast<System.Data.DataRow>().Single(r => (string)r["Evento"] == evento.Nombre);
                Assert.AreEqual(1, Convert.ToInt32(fila["Entradas"]));
            });
        }

        private static void ElegirCategoriaReal(Visual.Web.PanelWeb web, string id, string categoria)
        {
            string indice = Ejecutar(web, $"[...document.getElementById('{id}')?.options || []].findIndex(o => o.value === " +
                Newtonsoft.Json.JsonConvert.SerializeObject(categoria) + ")");
            Assert.IsTrue(int.TryParse(indice, out int opcion) && opcion >= 0, "La vista debe ofrecer " + categoria + ".");
            ClicWebReal(web, "#" + id);
            EnviarTeclaReal(0x24);
            for (int i = 0; i < opcion; i++) EnviarTeclaReal(0x28);
            EnviarTeclaReal(0x0D);
            Esperar(() => Ejecutar(web, $"document.getElementById('{id}').value") == Newtonsoft.Json.JsonConvert.SerializeObject(categoria),
                "El teclado debe elegir " + categoria + ".");
        }

        // CP-453 - RF-04: la ficha muestra la descripción guardada sin perder caracteres ni cortar palabras.
        [TestMethod("CP-453: Descripción de un evento en la ficha")]
        public void CP453_DescripcionEnFicha()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(2700m, 100);
                string descripcion = "Música en vivo — ¡Entrá temprano!\n" + new string('X', 300);
                Fake.Ejecutar("UPDATE Eventos SET Descripcion=@Descripcion WHERE ID=@Id", "@Descripcion", descripcion, "@Id", evento.Id);
                Assert.AreEqual(descripcion, Fake.Escalar<string>("SELECT Descripcion FROM Eventos WHERE ID=@Id", "@Id", evento.Id));
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var catalogo = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => catalogo.Visible && catalogo.Preparado, "Debe aparecer el catálogo.");
                    ActivarVentana(ventana);
                    ClicWebReal(catalogo, $"[data-evento=\"{evento.Id}\"] .accion");
                    Visual.Web.PanelWeb ficha = null;
                    Esperar(() => (ficha = Descendientes(ventana).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(p => p.Name == "fichaEventoWeb" && p.Preparado && p.Visible)) != null, "Debe aparecer la ficha.");
                    VerificarTextoRenderizado(ficha);
                    Assert.AreEqual(descripcion, Newtonsoft.Json.JsonConvert.DeserializeObject<string>(Ejecutar(ficha,
                        "document.querySelector('.descripcion-evento p')?.textContent")));
                    Assert.AreEqual("true", Ejecutar(ficha, "(()=>{const p=document.querySelector('.descripcion-evento p');return p.scrollWidth<=p.clientWidth})()"));
                    CapturarSiSeSolicito(ventana, "ficha-descripcion");
                }
            });
        }

        // CP-454 - RF-03, RF-04: ejemplos de bienvenida y armador usan el evento ficticio.
        [TestMethod("CP-454: Bienvenida y armador muestran el ejemplo de Brisa Norte")]
        public void CP454_EjemploDeEventoFicticio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                using (var bienvenida = new Visual.frmBienvenida())
                {
                    InterfazGrupoA.Mostrar(bienvenida);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(bienvenida, "bienvenidaWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir la bienvenida.");
                    Assert.AreEqual("\"Brisa Norte en Rosario\"", Ejecutar(web, "document.querySelector('.muro .portada').dataset.evento"));
                    Assert.AreEqual("true", Ejecutar(web, "!!document.querySelector('.muro .portada svg') && !document.querySelector('.muro .portada').textContent.trim()"));
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(bienvenida, "t154-bienvenida");
                }
                using (var ventana = new Form { Text = "EventAura", ClientSize = new Size(1100, 720) })
                using (var web = new Visual.Web.PanelWeb { Dock = DockStyle.Fill })
                {
                    ventana.Controls.Add(web);
                    InterfazGrupoA.Mostrar(ventana);
                    web.Cargar("armador-paquete.html");
                    Esperar(() => web.Preparado, "Debe cargar el ejemplo del armador.");
                    Assert.AreEqual("\"Brisa Norte en Rosario\"", Ejecutar(web, "document.querySelector('#evento-nombre').textContent"));
                    VerificarTextoRenderizado(web);
                }
            });
        }

        // CP-450 - RF-04: Ficha ampliada: descripcion persistida, relacionados por ciudad y estado publicado.
        [TestMethod("CP-450: La ficha lee la descripcion y navega a una sugerencia de la misma ciudad")]
        public void CP450_FichaConInformacionYRelacionados()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var principal = Fake.EventoPublicado(2700m, 100);
                var sugerido = Fake.EventoPublicado(3900m, 50);
                var suspendido = Fake.EventoPublicado(1900m, 50);
                const string descripcion = "Música y proyecciones en vivo — Ciudad de Funes. ¡Entrá temprano!";
                Fake.Ejecutar("UPDATE Eventos SET Descripcion=@Descripcion WHERE ID=@Id", "@Descripcion", descripcion, "@Id", principal.Id);
                Fake.Ejecutar("UPDATE Eventos SET Categoria='Teatro' WHERE ID=@Id; UPDATE Eventos SET Estado='Suspendido' WHERE ID=@Oculto",
                    "@Id", sugerido.Id, "@Oculto", suspendido.Id);
                foreach (int local in new[] { principal.IdLocal, sugerido.IdLocal, suspendido.IdLocal })
                    Fake.Ejecutar("UPDATE Locales SET Direccion='Calle del Lago 123, Funes' WHERE ID=@Id", "@Id", local);
                Assert.AreEqual(descripcion, Fake.Escalar<string>("SELECT Descripcion FROM Eventos WHERE ID=@Id", "@Id", principal.Id));
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var catalogo = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => catalogo.Visible && catalogo.Preparado, "Debe aparecer el catalogo.");
                    ActivarVentana(ventana);
                    ClicWebReal(catalogo, $"[data-evento=\"{principal.Id}\"] .accion");
                    Visual.Web.PanelWeb ficha = null;
                    Esperar(() => (ficha = Descendientes(ventana).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(p => p.Name == "fichaEventoWeb" && p.Preparado && p.Visible)) != null, "Debe aparecer la ficha.");
                    string texto = VerificarTextoRenderizado(ficha);
                    StringAssert.Contains(texto, descripcion);
                    StringAssert.Contains(texto, "Calle del Lago 123, Funes");
                    Assert.AreEqual("false", Ejecutar(ficha, $"!!document.querySelector('[data-relacionado=\"{suspendido.Id}\"]')"));
                    Assert.AreEqual("true", Ejecutar(ficha, $"!!document.querySelector('[data-relacionado=\"{sugerido.Id}\"]')"),
                        "Debe aparecer el evento publicado de la misma ciudad.");
                    Assert.AreEqual("true", Ejecutar(ficha,
                        "[...document.querySelectorAll('.relacionado')].every(b=>b.lastElementChild.getBoundingClientRect().bottom<=b.getBoundingClientRect().bottom)"),
                        "La fecha del evento relacionado debe quedar dentro de su tarjeta.");
                    CapturarSiSeSolicito(ventana, "ficha-ampliada");
                    ClicWebReal(ficha, $"[data-relacionado=\"{sugerido.Id}\"]");
                    Esperar(() => Descendientes(ventana).OfType<Visual.Web.PanelWeb>().Any(p => p != ficha
                        && p.Name == "fichaEventoWeb" && p.Preparado && p.Visible &&
                        Ejecutar(p, "document.querySelector('h1').textContent") == Newtonsoft.Json.JsonConvert.SerializeObject(sugerido.Nombre)),
                        "El clic debe abrir la ficha relacionada, dentro del catalogo.");
                }
            });
        }

        // CP-447 - RF-04, RF-05, RN-12, RN-55: Tope acumulado por evento: regla, selector real y ausencia de reservas rechazadas.
        [TestMethod]
        [DataRow(0, 7, DisplayName = "CP-447: Siete entradas no crean compra ni reserva")]
        [DataRow(4, 3, DisplayName = "CP-447: Cuatro confirmadas mas tres no pasan el tope")]
        public void CP447_TopeAcumuladoEnArmador(int previas, int intento)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(9000m, 100);
                int sector = evento.Sectores.Single().Id;
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                if (previas > 0) Fake.CompraConfirmada(cliente, evento, previas, false);
                int antes = Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@Id", "@Id", cliente.Id);
                // Construir el pedido directamente permite probar el limite de Iniciar aunque el selector ya lo impida.
                var pedido = new Entidades.Paquete { IdEvento = evento.Id };
                pedido.Entradas.Add(new Entidades.Entrada { IdEvento = evento.Id, IdSector = sector, CantidadVendida = intento });
                var error = Assert.ThrowsException<ReglaNegocioException>(() => GestorCompras.Instance.Iniciar(pedido, cliente));
                Assert.AreEqual("RN-55", error.Regla);
                StringAssert.Contains(error.Message, "ya tenés " + previas);
                Assert.AreEqual(antes, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@Id", "@Id", cliente.Id));
                Assert.AreEqual(0, Fake.Escalar<int>("SELECT CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", sector));

                using (var ventana = new Visual.FrmCompraCliente { IDUsuario = cliente.Id, IDEvento = evento.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "resumenCompraWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe cargar el armador.");
                    ActivarVentana(ventana);
                    for (int i = 1; i <= 6 - previas; i++)
                    {
                        ClicWebReal(web, ".sector .mas");
                        Esperar(() => Ejecutar(web, "document.querySelector('.sector output').textContent") == "\"" + i + "\"",
                            "El selector real debe sumar una entrada por clic hasta el tope.");
                    }
                    Assert.AreEqual("true", Ejecutar(web, "document.querySelector('.sector .mas').disabled"));
                    Assert.AreEqual(antes, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@Id", "@Id", cliente.Id));
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", sector));
                    VerificarTextoRenderizado(web);
                }
            });
        }

        // CP-446 - RF-04, RN-08: Ficha: mapa orientativo, sectores agotados y seleccion sincronizada.
        [TestMethod("CP-446: El mapa de sectores sincroniza teclado, resumen y armado")]
        public void CP446_MapaDeSectoresDesdeFicha()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(9000m, 100);
                int campo = evento.Sectores.Single().Id;
                int vip = Fake.Escalar<int>("INSERT INTO Sectores (EventoID,Nombre,Precio,Capacidad) OUTPUT INSERTED.ID "
                    + "VALUES (@Id,'VIP',19000,1)", "@Id", evento.Id);
                int platea = Fake.Escalar<int>("INSERT INTO Sectores (EventoID,Nombre,Precio,Capacidad,CantidadReservada) OUTPUT INSERTED.ID "
                    + "VALUES (@Id,'Platea',14000,20,20)", "@Id", evento.Id);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var catalogo = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => catalogo.Preparado && catalogo.Visible, "Debe aparecer el catalogo.");
                    ActivarVentana(ventana);
                    ClicWebReal(catalogo, $"[data-evento=\"{evento.Id}\"] .accion");
                    Visual.Web.PanelWeb web = null;
                    Esperar(() => (web = Descendientes(ventana).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(v => v.Name == "fichaEventoWeb" && v.Visible && v.Preparado)) != null, "Debe aparecer la ficha.");
                    Assert.AreEqual("true", Ejecutar(web, "!!document.querySelector('.escenario-sector')"), "Debe existir el escenario orientativo.");
                    Assert.AreEqual($"\"{vip},{platea},{campo}\"", Ejecutar(web, "[...document.querySelectorAll('.sector')].map(b=>b.dataset.sectorId).join(',')"));
                    Assert.AreEqual("true", Ejecutar(web, $"document.querySelector('[data-sector-id=\"{platea}\"]').disabled"));
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT Capacidad-CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", platea));
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT Capacidad-CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", vip));
                    StringAssert.Contains(Ejecutar(web, "document.querySelector('.cupo-sector').textContent"), "\"1 disponible\"");
                    ClicWebReal(web, $"[data-sector-id=\"{vip}\"]");
                    Esperar(() => Ejecutar(web, "document.querySelector('#sector-elegido')?.textContent") == "\"VIP\"", "El clic debe actualizar el resumen.");
                    StringAssert.Contains(Ejecutar(web, "document.querySelector('#resumen-sector').innerText"), "1 entrada disponible");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Ejecutar(web, "document.activeElement.dataset.sectorId") == $"\"{campo}\"", "Tab debe saltar el sector agotado.");
                    EnviarTeclaReal(0x0D);
                    Esperar(() => Ejecutar(web, "document.querySelector('#sector-elegido')?.textContent") == "\"Campo\"", "Enter debe seleccionar Campo.");
                    StringAssert.Contains(Ejecutar(web, "document.querySelector('#resumen-sector').innerText"), "100");
                    CapturarSiSeSolicito(ventana, "ficha-mapa");
                    VerificarTextoRenderizado(web);
                    ClicWebReal(web, ".acciones .boton-primario");
                    var paquete = EsperarFormulario<Visual.FrmCompraCliente>("Debe abrir Armar paquete.");
                    Assert.AreEqual((int?)campo, paquete.SectorInicial);
                }
            });
        }

        // CP-445 - RF-03: Catalogo: filtros, orden y paginacion conservan la vista de tabla.
        [TestMethod("CP-445: Filtrar, ver mas y cambiar a tabla conservan los resultados")]
        public void CP445_FiltrosCatalogo()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var ids = new List<int>();
                for (int i = 0; i < 16; i++)
                {
                    var evento = Fake.EventoPublicadoPara(organizador, 2000 + i * 100, 100);
                    ids.Add(evento.Id);
                    Fake.Ejecutar("UPDATE Eventos SET Nombre='test Catalogo445', Fecha=@Fecha, Categoria=@Categoria WHERE ID=@Id",
                        "@Fecha", DateTime.Today.AddDays(i + 1), "@Categoria", i % 2 == 0 ? "Concierto" : "Teatro", "@Id", evento.Id);
                    Fake.Ejecutar("UPDATE Locales SET Direccion=@Direccion WHERE ID=@Id",
                        "@Direccion", i % 2 == 0 ? "Calle 123, Rosario" : "Calle 456, Funes", "@Id", evento.IdLocal);
                }
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe cargar el catalogo.");
                    ActivarVentana(ventana);
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(ventana, "txtBuscar"), "test Catalogo445");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(ventana, "btnBuscar"));
                    Assert.AreEqual(16, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre='test Catalogo445'"));
                    Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados')?.dataset.total") == "\"16\"", "Debe informar los 16 resultados.");
                    Assert.AreEqual("12", Ejecutar(web, "document.querySelectorAll('#catalogo .evento').length"));
                    ClicWebReal(web, "#ver-mas");
                    Esperar(() => Ejecutar(web, "document.querySelectorAll('#catalogo .evento').length") == "16", "Ver mas debe sumar las tarjetas restantes.");
                    ClicWebReal(web, "button[data-categoria=Teatro]");
                    Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") == "\"8\"", "El chip Teatro debe filtrar a ocho.");
                    ClicWebReal(web, "#filtros summary");
                    ClicWebReal(web, "#precio-maximo");
                    foreach (char c in "2150") EnviarTeclaReal((short)c, unicode: true);
                    Esperar(() => Ejecutar(web, "document.querySelector('#cuenta-resultados').dataset.total") == "\"1\"", "El precio debe dejar solo un Teatro.");
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(ventana, "catalogo-filtros");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(ventana, "btnVista"));
                    var tabla = InterfazGrupoA.ControlDe<DataGridView>(ventana, "dgveventos");
                    Esperar(() => tabla.Visible && tabla.Rows.Count == 1, "La tabla debe conservar los filtros.");
                    Assert.AreEqual(ids[1], Convert.ToInt32(tabla.Rows[0].Cells["ID"].Value));
                }
            });
        }

        // CP-444 - RF-03: Catalogo: foto diferida, fallback grafico y 40 eventos sin perder la navegacion.
        [TestMethod("CP-444: El catalogo con 40 eventos usa fotos diferidas y fallback por categoria")]
        public void CP444_CatalogoConPortadas()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var muestra = new List<Entidades.Evento>();
                byte[] fotografia;
                using (var bitmap = new Bitmap(640, 360))
                using (var grafico = Graphics.FromImage(bitmap))
                using (var memoria = new MemoryStream())
                {
                    grafico.Clear(Color.MidnightBlue);
                    grafico.FillEllipse(Brushes.Salmon, 170, 45, 300, 270);
                    bitmap.Save(memoria, System.Drawing.Imaging.ImageFormat.Jpeg);
                    fotografia = memoria.ToArray();
                }

                for (int i = 0; i < 40; i++)
                {
                    var evento = Fake.EventoPublicadoPara(organizador, 1200 + i, 100);
                    muestra.Add(evento);
                    Fake.Ejecutar("UPDATE Eventos SET Nombre=@Nombre, ImagenPortada=CONVERT(varbinary(max),@Portada), Fecha=@Fecha WHERE ID=@Id",
                        "@Nombre", "test Catalogo444 " + i.ToString("00"), "@Portada", i == 1 ? (object)DBNull.Value : fotografia,
                        "@Fecha", DateTime.Today.AddDays(3 + i), "@Id", evento.Id);
                }

                Fake.Ejecutar("UPDATE Sectores SET CantidadReservada=90 WHERE EventoID=@Id", "@Id", muestra[0].Id);
                Fake.Ejecutar("UPDATE Locales SET Direccion='Calle de prueba 123, Rosario' WHERE ID=@Id", "@Id", muestra[0].IdLocal);
                Fake.ComoOrganizador(organizador);
                GestorAuditoria.Instance.Registrar("Gestión de eventos: publicar", "Evento", muestra[0].Id);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var ventana = new Visual.frmEventosCliente { IDUsuario = cliente.Id })
                {
                    var reloj = Stopwatch.StartNew();
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "catalogoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe cargar el catalogo con portadas.");
                    TestContext?.WriteLine("Catálogo inicial: " + reloj.ElapsedMilliseconds + " ms");
                    ActivarVentana(ventana);
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(ventana, "txtBuscar"), "test Catalogo444");
                    reloj.Restart();
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(ventana, "btnBuscar"));
                    int primera = muestra[0].Id;
                    int segunda = muestra[1].Id;
                    Esperar(() => Ejecutar(web, $"!!document.querySelector('[data-evento=\"{primera}\"] img')") == "true",
                        "La tarjeta debe recibir la foto guardada.");
                    TestContext?.WriteLine("Catálogo filtrado hasta asignar foto: " + reloj.ElapsedMilliseconds + " ms");
                    int fotoEnSql = Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE ID=@Id AND DATALENGTH(ImagenPortada)>0", "@Id", primera);
                    Assert.AreEqual(1, fotoEnSql);
                    string tarjeta = Ejecutar(web, $"document.querySelector('[data-evento=\"{primera}\"]').innerText");
                    StringAssert.Contains(tarjeta, "Últimas entradas");
                    StringAssert.Contains(tarjeta, "Nuevo");
                    StringAssert.Contains(tarjeta, "Rosario");
                    Assert.AreEqual("true", Ejecutar(web, $"(() => {{const p=document.querySelector('[data-evento=\"{primera}\"] .portada'),r=p.getBoundingClientRect();" +
                        "return p.querySelector('img').loading==='lazy' && Math.abs(r.width/r.height-16/9)<0.02})()"));
                    Assert.AreEqual("true", Ejecutar(web, $"!!document.querySelector('[data-evento=\"{segunda}\"] .portada svg') && !document.querySelector('[data-evento=\"{segunda}\"] .inicial')"));
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(ventana, "catalogo-40");
                    ClicWebReal(web, $"[data-evento=\"{primera}\"] .accion");
                    Esperar(() => Descendientes(ventana).Any(c => c.Name == "fichaEventoWeb" && c.Visible), "La tarjeta debe abrir la ficha.");
                }
            });
        }

        // CP-442 - T-147: el aviso de publicación deja accionable Cambiar portada.
        [TestMethod("CP-442: El aviso de publicar no cubre Cambiar portada y se descarta solo")]
        public void CP442_PublicarNoTapaPortada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                Fake.Ejecutar("UPDATE Propietario SET PrimerEventoAprobado=1 WHERE ID=@Id", "@Id", organizador.Id);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Campo", Capacidad = 10, Precio = 1000 });
                using (var ventana = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "administrarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir la pantalla web.");
                    ActivarVentana(ventana);
                    Esperar(() => GetForegroundWindow() == ventana.Handle, "Publicar requiere la ventana de EventAura en primer plano.");
                    ClicWebReal(web, "#publicar");
                    const string aparece = "!!document.querySelector('#aviso-publicacion:not(.oculto)')";
                    Control avisoNativo = null;
                    Esperar(() => (avisoNativo = ventana.Controls["avisoSistema"])?.Visible == true ||
                        Ejecutar(web, aparece) == "true", "Publicar debe informar el resultado.");
                    Stopwatch relojAviso = Stopwatch.StartNew();
                    Assert.AreEqual("Publicado", Fake.Escalar<string>("SELECT Estado FROM Eventos WHERE ID=@Id", "@Id", evento.Id));
                    CapturarAvisoEnPrimerPlano(ventana);

                    if (avisoNativo != null)
                    {
                        var coordenadas = Newtonsoft.Json.JsonConvert.DeserializeObject<double[]>(Ejecutar(web,
                            "(() => {const r=document.querySelector('#portada').getBoundingClientRect();return [r.x,r.y,r.width,r.height]})()"));
                        double escala = web.DeviceDpi / 96d;
                        var punto = web.PointToScreen(new Point((int)(coordenadas[0] * escala), (int)(coordenadas[1] * escala)));
                        var portada = new Rectangle(punto, new Size((int)(coordenadas[2] * escala), (int)(coordenadas[3] * escala)));
                        Assert.IsFalse(avisoNativo.RectangleToScreen(avisoNativo.ClientRectangle).IntersectsWith(portada),
                            "El aviso nativo se solapa con Cambiar portada.");
                    }
                    else
                    {
                        StringAssert.Contains(Ejecutar(web, "document.querySelector('#aviso-publicacion').innerText"),
                            "El evento ya está publicado");
                        Assert.AreEqual("true", Ejecutar(web, @"(() => {
                            const aviso=document.querySelector('#aviso-publicacion').getBoundingClientRect();
                            const controles=[...document.querySelectorAll('button,input')].filter(e=>e.getClientRects().length);
                            return controles.every(e => {
                                const r=e.getBoundingClientRect();
                                return r.bottom<=aviso.top || r.top>=aviso.bottom || r.right<=aviso.left || r.left>=aviso.right;
                            });
                        })()"), "El aviso no debe cubrir controles.");
                    }

                    bool selectorAbierto = false;
                    using (var timer = new System.Windows.Forms.Timer { Interval = 40 })
                    {
                        timer.Tick += (s, e) =>
                        {
                            IntPtr modal = GetForegroundWindow();
                            var titulo = new System.Text.StringBuilder(100);
                            if (modal == IntPtr.Zero || GetWindow(modal, 4) != ventana.Handle
                                || GetWindowText(modal, titulo, titulo.Capacity) == 0 || titulo.ToString() != "Elegí una portada") return;
                            timer.Stop();
                            selectorAbierto = true;
                            Assert.IsTrue(PostMessage(modal, 0x0010, IntPtr.Zero, IntPtr.Zero), "Debe cerrar el selector abierto por la prueba.");
                        };
                        timer.Start();
                        Assert.AreEqual("true", Ejecutar(web, aparece), "El aviso debe seguir visible antes del clic.");
                        ClicWebReal(web, "#portada");
                        Esperar(() => selectorAbierto && GetForegroundWindow() == ventana.Handle,
                            "El clic real sobre Cambiar portada debe abrir su selector.");
                    }
                    Esperar(() => Ejecutar(web, aparece) == "false", "El aviso debe desaparecer automáticamente.");
                    Assert.IsTrue(relojAviso.Elapsed < TimeSpan.FromSeconds(10), "El aviso no debe quedar retenido tras publicar.");
                }
            });
        }

        private static void CapturarAvisoEnPrimerPlano(Form ventana)
        {
            string carpeta = Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI");
            if (string.IsNullOrWhiteSpace(carpeta)) return;
            Assert.AreEqual(96u, GetDpiForWindow(ventana.Handle));
            ExigirVentanaEventAura(ventana);
            Assert.IsTrue(Screen.FromControl(ventana).Bounds.Contains(ventana.Bounds));
            Directory.CreateDirectory(carpeta);
            using (var imagen = new Bitmap(ventana.ClientSize.Width, ventana.ClientSize.Height))
            using (var lienzo = Graphics.FromImage(imagen))
            {
                lienzo.CopyFromScreen(ventana.PointToScreen(Point.Empty), Point.Empty, imagen.Size);
                imagen.Save(Path.Combine(carpeta, "T147-aviso-publicacion.png"));
            }
        }

        // CP-441 — T-146: el estado vacío conserva los caracteres en la vista web y su respaldo.
        [TestMethod("CP-441: El aviso sin sectores conserva las tildes en WebView2 y WinForms")]
        public void CP441_TextoDelEventoSinSectores()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                const string aviso = "Este evento todavía no tiene sectores. Agregá uno para ofrecer entradas.";
                Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                using (var ventana = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "administrarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrir Administrar evento en WebView2.");
                    CapturarSiSeSolicito(ventana, "T146-evento-sin-sectores");
                    string texto = VerificarTextoRenderizado(web);
                    StringAssert.Contains(texto, aviso);
                    Assert.AreEqual("1", Ejecutar(web, "document.querySelectorAll('[data-accion=agregar]').length"));

                    InterfazGrupoA.PrepararRespaldo(ventana, "administrarEventoWeb");
                    var vacio = InterfazGrupoA.ControlDe<Visual.Componentes.EstadoVacio>(ventana, "estadoSinSectores");
                    Assert.IsTrue(vacio.Visible);
                    Assert.IsTrue(Descendientes(vacio).Any(c => c.Visible && c.Text == aviso));
                }
            });
        }

        // CP-432: el rótulo Precio no se solapa al informar un error de capacidad.
        [TestMethod("CP-432: Agregar sector reserva lugar para el error de capacidad")]
        public void CP432_AvisoCapacidadNoCubrePrecio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                using (var form = new Visual.Vendedor.frmAgregarSector { IDEvento = evento.Id,
                    IDlocal = evento.IdLocal, IDUsuario = organizador.Id })
                {
                    InterfazGrupoA.MostrarRespaldo(form, "agregarSectorWeb");
                    ActivarVentana(form);
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(form, "txtNombre"), "Campo");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(form, "txtCapacidad"), "error");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(form, "txtPrecio"), "1000");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(form, "btnregistrarse"));
                    Esperar(() => form.Controls["errorInline_txtCapacidad"]?.Visible == true, "Debe aparecer el error de capacidad.");
                    var aviso = form.Controls["errorInline_txtCapacidad"];
                    var precio = form.Controls.OfType<Label>().Single(l => l.Text == "Precio");
                    Assert.IsFalse(aviso.Bounds.IntersectsWith(precio.Bounds), "El aviso de capacidad tapa el rótulo Precio.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                }
            });
        }

        // CP-412: las tres animaciones aprobadas respetan la preferencia de movimiento.
        [TestMethod("CP-412: Aviso, modal y compra confirmada respetan el movimiento reducido")]
        public void CP412_AnimacionesConPreferenciaEmulada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                MedirAnimacion("acceso.html",
                    "const el=document.createElement('p'); el.className='aviso'; document.body.append(el);",
                    "aviso-aparece", 160);
                MedirAnimacion("suscripcion.html",
                    "const el=document.querySelector('#confirmacion'); el.showModal();",
                    "modal-entrada", 180);
                MedirAnimacion("confirmacion.html", "const el=document.querySelector('.marca-exito');", "exito", 240);
            });
        }

        private static void MedirAnimacion(string archivo, string preparar, string nombre, int milisegundos)
        {
            using (var form = new Visual.FormularioEventAura { Width = 900, Height = 680 })
            using (var web = new Visual.Web.PanelWeb { Dock = DockStyle.Fill })
            {
                form.Controls.Add(web);
                InterfazGrupoA.Mostrar(form);
                web.Cargar(archivo);
                Esperar(() => web.Preparado, "WebView2 no cargó " + archivo);
                const System.Reflection.BindingFlags privado = System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance;
                object motor = typeof(Visual.Web.PanelWeb).GetField("motor", privado).GetValue(web);
                object navegador = motor.GetType().GetField("navegador", privado).GetValue(motor);
                object core = navegador.GetType().GetProperty("CoreWebView2").GetValue(navegador);
                var devTools = core.GetType().GetMethod("CallDevToolsProtocolMethodAsync");
                Action<string> emular = caracteristicas =>
                {
                    var tarea = (Task<string>)devTools.Invoke(core, new object[] {
                        "Emulation.setEmulatedMedia", "{\"features\":" + caracteristicas + "}" });
                    Esperar(() => tarea.IsCompleted, "WebView2 no aplicó la preferencia de movimiento.");
                    tarea.GetAwaiter().GetResult();
                };
                const string rasgo = "[{\"name\":\"prefers-reduced-motion\",\"value\":\"";
                try
                {
                    emular(rasgo + "no-preference\"}]");
                    string medir = "const css=getComputedStyle(el);return css.animationName+':'+" +
                        "Math.round(parseFloat(css.animationDuration)*1000);";
                    Assert.AreEqual("\"" + nombre + ":" + milisegundos + "\"",
                        Ejecutar(web, "(()=>{" + preparar + "el.id='medicion-movimiento';" + medir + "})()"), archivo);
                    emular(rasgo + "reduce\"}]");
                    Assert.AreEqual("\"none:0\"", Ejecutar(web,
                        "(()=>{const el=document.querySelector('#medicion-movimiento');" + medir + "})()"), archivo);
                }
                finally { emular("[]"); }
            }
        }

        // CP-420: Tab puede recorrer filtros nativos, entrar al documento y seguir el ciclo.
        [DataTestMethod]
        [DataRow(false, false, DisplayName = "CP-420: Tab entra al gráfico en Reportes")]
        [DataRow(true, false, DisplayName = "CP-420: Tab entra a la tabla de Auditoría")]
        [DataRow(true, true, DisplayName = "CP-420: Tab entra al estado vacío de Auditoría")]
        public void CP420_TabEntraAlDocumentoDesdeFiltros(bool auditoria, bool sinFilas)
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                GestorAuditoria.Instance.Registrar("Movimiento CP-420", "Prueba", null);
                using (Form ventana = auditoria ? (Form)new Visual.frmAuditoria() : new Visual.frmReportes())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = Descendientes(ventana).OfType<Visual.Web.PanelWeb>().Single();
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó el documento.");
                    ActivarVentana(ventana);
                    Esperar(() => GetForegroundWindow() == ventana.Handle, "El documento no tomó el primer plano.");
                    if (sinFilas)
                    {
                        InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "hastaAuditoria").Value = DateTime.Today.AddDays(21);
                        InterfazGrupoA.ControlDe<DateTimePicker>(ventana, "desdeAuditoria").Value = DateTime.Today.AddDays(20);
                        var buscar = InterfazGrupoA.ControlDe<Button>(ventana, "buscarAuditoria");
                        ClicReal(buscar.PointToScreen(new Point(buscar.Width / 2, buscar.Height / 2)));
                        Esperar(() => Ejecutar(panel, "!!document.querySelector('.vacio')") == "true",
                            "El período debe quedar sin movimientos.");
                    }
                    bool desdeNativo = false;
                    int reingresos = 0;
                    for (int i = 0; i < 52 && reingresos < 2; i++)
                    {
                        if (!panel.ContainsFocus) desdeNativo = true;
                        EnviarTeclaReal(0x09);
                        Thread.Sleep(25);
                        Application.DoEvents();
                        string objetivo = sinFilas ? ".vacio" : auditoria ? "table" : "button";
                        if (desdeNativo && Ejecutar(panel,
                            "document.hasFocus() && document.activeElement.matches('" + objetivo + "')") == "true")
                        {
                            reingresos++;
                            desdeNativo = false;
                        }
                    }
                    Assert.AreEqual(2, reingresos, "Tab debe entrar y volver al contenido web desde WinForms.");
                }
            });
        }

        // CP-413: RN-46 con WebView2 y el bucle principal real de WinForms.
        [DataTestMethod]
        [DataRow(true, DisplayName = "CP-413: Mouse y teclado en WebView2 mantienen la sesión")]
        [DataRow(false, DisplayName = "CP-413: La inactividad vuelve al acceso y conserva el bucle principal")]
        public void CP413_SesionInactivaEnAplicacion(bool usarWeb)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var sesion = GestorSesion.Instance;
                Exception error = null;
                bool termino = false;
                using (var bienvenida = new Visual.frmBienvenida())
                {
                    var control = Activator.CreateInstance(typeof(Visual.ControlSesionInactiva), true);
                    var reloj = (System.Windows.Forms.Timer)typeof(Visual.ControlSesionInactiva)
                        .GetField("reloj", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(control);
                    bienvenida.Shown += (s, e) => bienvenida.BeginInvoke((Action)(() =>
                    {
                        try
                        {
                            var inicioWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(bienvenida, "bienvenidaWeb");
                            Esperar(() => inicioWeb.Visible && inicioWeb.Preparado, "No cargó la bienvenida.");
                            bienvenida.Activate();
                            Esperar(() => GetForegroundWindow() == bienvenida.Handle, "La bienvenida no tomó el primer plano.");
                            ClicWebReal(inicioWeb, "[data-destino=acceso]");
                            Esperar(() => Application.OpenForms.OfType<Visual.frmInicio>().Any(f => f.Visible),
                                "La bienvenida no abrió el acceso.");
                            var acceso = Application.OpenForms.OfType<Visual.frmInicio>().Single(f =>
                                f.Visible && ReferenceEquals(f.Retorno, bienvenida));
                            var accesoWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                            Esperar(() => accesoWeb.Visible && accesoWeb.Preparado, "No cargó el acceso.");
                            // Preparar una sesión real. Las teclas de esta prueba se destinan a RN-46.
                            var usuario = GestorUsuarios.Instance.Autenticar(cliente.Mail, "Cliente123");
                            typeof(Visual.frmInicio).GetMethod("AbrirMenu", BindingFlags.Instance | BindingFlags.NonPublic)
                                .Invoke(acceso, new object[] { usuario });
                            Esperar(() => Application.OpenForms.OfType<Visual.frmMenuCliente>().Any(f => f.Visible),
                                "El acceso no abrió la cuenta de Cliente.");
                            var menu = Application.OpenForms.OfType<Visual.frmMenuCliente>().Single(f => f.Visible);
                            Assert.AreEqual(cliente.Id, sesion.UsuarioActual.Id);
                            ActivarVentana(menu);
                            Esperar(() => GetForegroundWindow() == menu.Handle, "Mi cuenta no tomó el primer plano.");
                            var eventos = InterfazGrupoA.ControlDe<Button>(menu, "btnEventos");
                            ClicReal(eventos.PointToScreen(new Point(eventos.Width / 2, eventos.Height / 2)));
                            Esperar(() => Descendientes(menu).OfType<Visual.Web.PanelWeb>()
                                .Any(p => p.Name == "catalogoWeb" && p.Visible && p.Preparado), "No cargó el catálogo.");
                            var catalogo = Descendientes(menu).OfType<Visual.Web.PanelWeb>().Single(p => p.Name == "catalogoWeb");
                            var tiempo = Stopwatch.StartNew();
                            Esperar(() => tiempo.ElapsedMilliseconds > 1200, "No se asentó el último input.");
                            int minutos = GestorParametros.Instance.ObtenerEntero("SESION_INACTIVIDAD_MIN");
                            if (usarWeb)
                            {
                                ActivarVentana(menu);
                                Esperar(() => GetForegroundWindow() == menu.Handle, "El catálogo no tomó el primer plano.");
                                Ejecutar(catalogo, @"(() => {
                                    window.entradaRealPrueba = { clic: false, tab: false };
                                    addEventListener('pointerdown', e => { if (e.isTrusted) entradaRealPrueba.clic = true; }, true);
                                    addEventListener('keydown', e => { if (e.isTrusted && e.key === 'Tab') entradaRealPrueba.tab = true; }, true);
                                })()");
                                DateTime anterior = DateTime.Now.AddMinutes(-minutos).AddSeconds(3);
                                sesion.RegistrarActividad(anterior);
                                ClicWebReal(catalogo, "#catalogo .portada");
                                Esperar(() => sesion.UltimaActividadEl > anterior || !sesion.HaySesion,
                                    "No se observó el clic real dentro de WebView2.");
                                Assert.IsTrue(sesion.HaySesion, "El clic dentro del catálogo debe conservar la sesión.");
                                anterior = sesion.UltimaActividadEl.Value;
                                Esperar(() => Ejecutar(catalogo, "entradaRealPrueba.clic && document.hasFocus()") == "true",
                                    "El clic físico debe llegar a WebView2.");
                                EnviarTeclaReal(0x09); // Tab dentro de WebView2.
                                Esperar(() => Ejecutar(catalogo, "entradaRealPrueba.tab") == "true" &&
                                    sesion.UltimaActividadEl > anterior, "Tab dentro del catálogo debe reiniciar el plazo.");
                            }
                            else
                            {
                                sesion.RegistrarActividad(DateTime.Now.AddMinutes(-minutos).AddSeconds(-1));
                                Esperar(() => !sesion.HaySesion || bienvenida.IsDisposed, "No se cerró la sesión vencida.");
                                Assert.IsFalse(bienvenida.IsDisposed, "Cerrar la bienvenida termina Application.Run.");
                                Assert.IsTrue(Application.MessageLoop && !Process.GetCurrentProcess().HasExited,
                                    "El proceso y su bucle principal deben seguir vivos.");
                                Assert.IsFalse(sesion.HaySesion);
                                var nuevoAcceso = Application.OpenForms.OfType<Visual.frmInicio>().SingleOrDefault(f => f.Visible);
                                Assert.IsTrue(nuevoAcceso != null && acceso.IsDisposed && menu.IsDisposed,
                                    "Debe quedar visible solo un acceso limpio.");
                                Assert.IsTrue(Descendientes(nuevoAcceso).Any(c => c.Visible && c.Text.Contains("por inactividad")),
                                    "El acceso debe mostrar el motivo del cierre.");
                            }
                            termino = true;
                        }
                        catch (Exception ex) { error = ex; }
                        finally { Application.ExitThread(); }
                    }));
                    try { Application.Run(bienvenida); }
                    finally
                    {
                        reloj.Stop();
                        reloj.Dispose();
                        sesion.Cerrar();
                    }
                }
                if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
                Assert.IsTrue(termino, "El bucle terminó antes de completar el recorrido.");
            });
        }

        // CP-414: el tope se respeta al registrar un local desde la interfaz y desde Negocio.
        [TestMethod("CP-414: Una capacidad extrema no se persiste al registrar un local")]
        public void CP414_TopeCapacidadAlRegistrar()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                string nombre = "Local " + Guid.NewGuid().ToString("N");
                using (var local = new Visual.frmRegistrarLocal { IDUsuario = organizador.Id })
                {
                    InterfazGrupoA.Mostrar(local);
                    ActivarVentana(local);
                    Esperar(() => GetForegroundWindow() == local.Handle, "Registrar local debe quedar en primer plano.");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(local, "txtNombre"), nombre);
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(local, "txtDireccion"), "Calle");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(local, "txtAltura"), "123");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(local, "txtCapacidad"), "2147483647");
                    var registrar = InterfazGrupoA.ControlDe<Button>(local, "btnregistrarse");
                    ClicReal(registrar.PointToScreen(new Point(registrar.Width / 2, registrar.Height / 2)));
                    Application.DoEvents();
                    try
                    {
                        Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Locales WHERE PropietarioID=@Id",
                            "@Id", organizador.Id), "La interfaz no debe guardar una capacidad fuera del tope.");
                        Assert.ThrowsException<ArgumentException>(() => GestorLocales.Instance.Registrar(
                            new Entidades.Local { Nombre = nombre, Direccion = "Calle 123", Capacidad = int.MaxValue }));
                        Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Locales WHERE PropietarioID=@Id",
                            "@Id", organizador.Id), "Negocio tampoco debe guardar el local.");
                    }
                    finally
                    {
                        foreach (var menu in Application.OpenForms.OfType<Visual.frmMenuPropietario>().ToArray()) menu.Close();
                        Fake.Ejecutar("DELETE FROM Locales WHERE PropietarioID=@Id", "@Id", organizador.Id);
                    }
                }
            });
        }

        private static void EscribirReal(TextBox campo, string texto)
        {
            ClicReal(campo.PointToScreen(new Point(campo.Width / 2, campo.Height / 2)));
            Esperar(() => campo.Focused, "El clic debe enfocar " + campo.Name);
            campo.SelectAll();
            foreach (char letra in texto) EnviarTeclaReal((short)letra, unicode: true);
            Esperar(() => campo.Text == texto, "El campo debe recibir el texto escrito: " + campo.Name);
        }

        // CP-415: RN-38 en un local antiguo y reportes con capacidades históricas superiores a int.
        [DataTestMethod]
        [DataRow(false, DisplayName = "CP-415: Un local antiguo no permite superar su capacidad total")]
        [DataRow(true, DisplayName = "CP-415: El panel y RPT-01 admiten sectores históricos de gran capacidad")]
        public void CP415_CapacidadesHistoricas(bool reporte)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                Fake.CambiarCapacidadDeLocal(evento.IdLocal, int.MaxValue);
                try
                {
                    Fake.Ejecutar("INSERT INTO Sectores (EventoID, Nombre, Precio, Capacidad) VALUES (@Id, 'Campo', 1000, 950000)",
                        "@Id", evento.Id);
                    if (!reporte)
                    {
                        Fake.Ejecutar("UPDATE Sectores SET Capacidad=2147000000 WHERE EventoID=@Id", "@Id", evento.Id);
                        var error = Assert.ThrowsException<ReglaNegocioException>(() => GestorEventos.Instance.AgregarSector(
                            evento.Id, new Entidades.Sector { Nombre = "Platea", Precio = 1000m, Capacidad = 950000 }));
                        StringAssert.Contains(error.Message, "capacidad");
                        Assert.AreEqual(2147000000L, Fake.Escalar<long>(
                            "SELECT SUM(CONVERT(bigint, Capacidad)) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                        return;
                    }

                    Fake.Ejecutar("UPDATE Sectores SET Capacidad=2000000000 WHERE EventoID=@Id; " +
                        "INSERT INTO Sectores (EventoID, Nombre, Precio, Capacidad) VALUES (@Id, 'Platea', 1000, 2000000000)",
                        "@Id", evento.Id);
                    Assert.AreEqual(4000000000L, Fake.Escalar<long>(
                        "SELECT SUM(CONVERT(bigint, Capacidad)) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                    Fake.ComoAdministrador();
                    var gestor = GestorReportes.Instance;
                    var datos = gestor.Ejecutar(gestor.Crear("RPT-01", evento.Fecha.AddDays(-1), evento.Fecha.AddDays(1)));
                    Assert.IsTrue(datos.Rows.Cast<System.Data.DataRow>().Any(f => Convert.ToString(f[0]) == evento.Nombre));
                    using (var menu = new Visual.frmMenuAdministrador())
                    {
                        InterfazGrupoA.Mostrar(menu);
                        var web = Descendientes(menu).OfType<Visual.Web.PanelWeb>().Single(p => p.Name == "panelAdministradorWeb");
                        Esperar(() => web.Visible && web.Preparado, "El panel debe renderizar con las filas antiguas.");
                        Assert.AreEqual("true", Ejecutar(web, "document.body.innerText.includes('Entradas vendidas')"));
                    }
                }
                finally
                {
                    Fake.Ejecutar("DELETE FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id);
                    Fake.CambiarCapacidadDeLocal(evento.IdLocal, 100000);
                    GestorSesion.Instance.Cerrar();
                }
            });
        }

        [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr ventana, uint relacion);
        [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr ventana, uint mensaje, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr ventana, System.Text.StringBuilder texto, int capacidad);

        private static string TituloNativo(Form ventana)
        {
            var texto = new System.Text.StringBuilder(256);
            GetWindowText(ventana.Handle, texto, texto.Capacity);
            return texto.ToString();
        }

        private delegate bool EnumerarControlNativo(IntPtr ventana, IntPtr datos);
        [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr ventana, EnumerarControlNativo callback, IntPtr datos);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr ventana);
        [DllImport("user32.dll")] private static extern IntPtr GetFocus();

        private static IntPtr CampoNombreArchivo(IntPtr dialogo)
        {
            GetWindowRect(dialogo, out Rectangle marco);
            int mitad = marco.Y + (marco.Height - marco.Y) / 2;
            var candidatos = new List<IntPtr>();
            EnumChildWindows(dialogo, (ventana, _) =>
            {
                var clase = new System.Text.StringBuilder(32);
                GetClassName(ventana, clase, clase.Capacity);
                if (clase.ToString() == "Edit" && IsWindowVisible(ventana) &&
                    GetWindowRect(ventana, out Rectangle limites) && limites.Y > mitad && limites.Width - limites.X > 100)
                    candidatos.Add(ventana);
                return true;
            }, IntPtr.Zero);
            return candidatos.Count == 1 ? candidatos[0] : IntPtr.Zero;
        }

        private static void AdjuntarImagenReal(Form solicitud, Visual.Web.PanelWeb web, string ruta)
        {
            IntPtr propietaria = solicitud.Handle;
            Exception error = null;
            int intentos = 0;
            int caracteresLeidos = 0;
            long siguienteIntento = 0;
            bool enviado = false;
            Stopwatch reloj = Stopwatch.StartNew();
            using (var timer = new System.Windows.Forms.Timer { Interval = 50 })
            {
                timer.Tick += (s, e) =>
                {
                    IntPtr modal = GetForegroundWindow();
                    var titulo = new System.Text.StringBuilder(100);
                    if (modal == IntPtr.Zero || GetWindow(modal, 4) != propietaria ||
                        GetWindowText(modal, titulo, titulo.Capacity) == 0 || titulo.ToString() != "Elegí la documentación") return;
                    try
                    {
                        if (reloj.ElapsedMilliseconds > 15000)
                            throw new AssertFailedException(enviado ? "El selector no aceptó la ruta de prueba." :
                                $"Nombre de archivo no recibió la ruta completa ({caracteresLeidos}/{ruta.Length} caracteres, {intentos} intentos).");
                        if (enviado) return;

                        IntPtr campo = CampoNombreArchivo(modal);
                        if (campo == IntPtr.Zero) return;
                        if (GetFocus() != campo)
                        {
                            Assert.IsTrue(GetWindowRect(campo, out Rectangle bordes));
                            ClicReal(new Point((bordes.X + bordes.Width) / 2, (bordes.Y + bordes.Height) / 2), modal);
                            return;
                        }

                        var contenidoArchivo = new System.Text.StringBuilder(ruta.Length + 2);
                        caracteresLeidos = GetWindowText(campo, contenidoArchivo, contenidoArchivo.Capacity);
                        if (contenidoArchivo.ToString() == ruta)
                        {
                            EnviarTeclaReal(0x0D, dialogoArchivo: modal);
                            enviado = true;
                            return;
                        }

                        // El selector puede cambiar el foco mientras carga Explorer. Solo confirmamos
                        // la ruta completa, reintentando la escritura si el control no la recibió.
                        if (intentos == 3 || reloj.ElapsedMilliseconds < siguienteIntento) return;
                        EnviarTeclaReal(0x41, dialogoArchivo: modal, control: true);
                        foreach (char c in ruta) EnviarTeclaReal((short)c, unicode: true, dialogoArchivo: modal);
                        intentos++;
                        siguienteIntento = reloj.ElapsedMilliseconds + 300;
                    }
                    catch (Exception ex)
                    {
                        timer.Stop();
                        error = ex;
                        PostMessage(modal, 0x0010, IntPtr.Zero, IntPtr.Zero); // WM_CLOSE del selector propio.
                    }
                };
                timer.Start();
                ClicWebReal(web, "#adjuntar");
                Esperar(() => error != null || Ejecutar(web, "document.querySelector('#archivo').textContent.startsWith('Documentaci')") == "true",
                    "El selector real debe adjuntar la imagen elegida.");
                if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
            }
        }

        // CP-440 - T-73: CUIT, verificación telefónica, archivo y envío desde el diálogo web.
        [TestMethod]
        [DataRow(false, DisplayName = "CP-440: Esc cierra solo la solicitud web")]
        [DataRow(true, DisplayName = "CP-440: Solicitud web valida CUIT y persiste una solicitud pendiente")]
        public void CP440_SolicitudOrganizadorWeb(bool enviar)
        {
            var anterior = SeleccionEnviadorCodigos.Actual;
            string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");
            SeleccionEnviadorCodigos.Actual = new EnviadorSimulado();
            try
            {
                using (var bitmap = new Bitmap(48, 48)) bitmap.Save(ruta, System.Drawing.Imaging.ImageFormat.Png);
                InterfazGrupoA.EnSta(() =>
                {
                    var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.ComoCliente(cliente);
                    using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                    using (var solicitud = new Visual.frmSolicitudOrganizador())
                    {
                        InterfazGrupoA.Mostrar(menu);
                        Exception error = null;
                        solicitud.Shown += (s, e) => solicitud.BeginInvoke((Action)(() =>
                        {
                            try
                            {
                                var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(solicitud, "solicitudOrganizadorWeb");
                                Esperar(() => web.Visible && web.Preparado, "No cargó la solicitud web.");
                                ActivarVentana(solicitud);
                                Esperar(() => GetForegroundWindow() == solicitud.Handle, "La solicitud modal debe tomar el primer plano.");
                                Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"responsable\"", "Responsable debe recibir el foco inicial.");
                                EnviarTeclaReal(0x09);
                                Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"cuit\"", "Tab debe llegar al CUIT.");
                                EnviarTeclaReal(0x09, shift: true);
                                Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"responsable\"", "Shift+Tab debe volver a Responsable.");
                                CapturarSiSeSolicito(solicitud, "solicitud-organizador");
                                if (!enviar)
                                {
                                    EnviarTeclaReal(0x1B);
                                    Esperar(() => solicitud.DialogResult == DialogResult.Cancel, "Escape debe cancelar solo el diálogo.");
                                    return;
                                }

                                void Escribir(string selector, string texto)
                                {
                                    ClicWebReal(web, selector);
                                    foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                                    Esperar(() => Ejecutar(web, "document.querySelector('" + selector + "').value")
                                        == Newtonsoft.Json.JsonConvert.SerializeObject(texto), "No se recibieron las teclas reales en " + selector);
                                }
                                Escribir("#responsable", "Persona de prueba");
                                Escribir("#cuit", "20123456785");
                                ClicWebReal(web, "#guardar");
                                Esperar(() => Ejecutar(web, "document.activeElement.id==='cuit' && document.querySelector('#estado-cuit').textContent.includes('verificador')") == "true",
                                    "El CUIT inválido debe informar el motivo y recuperar el foco.");
                                Assert.AreEqual("true", Ejecutar(web, "document.querySelector('#estado-cuit').getBoundingClientRect().bottom<=document.querySelector('label[for=codigo]').getBoundingClientRect().top"));
                                Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM SolicitudesOrganizador WHERE UsuarioID=@Id", "@Id", cliente.Id));
                                foreach (char c in "20123456786") EnviarTeclaReal((short)c, unicode: true);
                                Esperar(() => Ejecutar(web, "document.querySelector('#cuit').value") == "\"20123456786\"", "Debe permitir corregir el CUIT.");
                                string telefono = "+549341" + new Random(cliente.Id).Next(2000000, 9999999).ToString();
                                Escribir("#telefono", telefono);
                                ClicWebReal(web, "#enviar");
                                Esperar(() => EnviadorSimulado.Ultimo(telefono, GestorCodigosCorreo.PropositoTelefonoOrganizador) != null,
                                    "Enviar código debe registrar el SMS simulado.");
                                var sms = EnviadorSimulado.Ultimo(telefono, GestorCodigosCorreo.PropositoTelefonoOrganizador);
                                Escribir("#codigo", sms.Codigo);
                                ClicWebReal(web, "#confirmar");
                                Esperar(() => Ejecutar(web, "document.querySelector('#estado-telefono').textContent.includes('verificado')") == "true",
                                    "Confirmar debe mostrar que el teléfono quedó verificado.");
                                Escribir("#local", "Sala de prueba");
                                Escribir("#direccion", "Calle 123");
                                Escribir("#cbu", new string('0', 22));
                                AdjuntarImagenReal(solicitud, web, ruta);
                                ClicWebReal(web, "#guardar");
                                Esperar(() => solicitud.DialogResult == DialogResult.OK ||
                                    Ejecutar(web, "!!document.querySelector('#estado-acepto-perfil')?.textContent") == "true",
                                    "Enviar sin confirmar debe explicar la consecuencia del cambio de perfil.");
                                Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM SolicitudesOrganizador WHERE UsuarioID=@Id", "@Id", cliente.Id),
                                    "Una solicitud válida sin consentimiento no debe persistirse.");
                                Assert.AreEqual("\"acepto-perfil\"", Ejecutar(web, "document.activeElement.id"));
                                string aviso = VerificarTextoRenderizado(web);
                                StringAssert.Contains(aviso, "suscripción");
                                StringAssert.Contains(aviso, "entradas");
                                StringAssert.Contains(aviso, "Entiendo y quiero continuar");
                                Assert.AreEqual("true", Ejecutar(web,
                                    "(()=>{const r=document.querySelector('#guardar').getBoundingClientRect();return r.top>=0&&r.bottom<=innerHeight})()"),
                                    "El botón Enviar solicitud queda entero en la ventana mínima.");
                                CapturarSiSeSolicito(solicitud, "t164-minimo");
                                solicitud.WindowState = FormWindowState.Maximized;
                                CapturarSiSeSolicito(solicitud, "t164-maximizado");
                                ClicWebReal(web, "#acepto-perfil");
                                Esperar(() => Ejecutar(web, "document.querySelector('#acepto-perfil').checked") == "true",
                                    "El consentimiento tiene que ser explícito.");
                                ClicWebReal(web, "#guardar");
                                Esperar(() => solicitud.DialogResult == DialogResult.OK, "La solicitud guardada debe confirmar el diálogo.");
                                Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM SolicitudesOrganizador WHERE UsuarioID=@Id "
                                    + "AND Estado='Pendiente' AND TelefonoVerificado=1 AND DATALENGTH(Documentacion)>0", "@Id", cliente.Id));
                                Assert.AreEqual("Cliente", Fake.Escalar<string>("SELECT TipoUsuario FROM Usuario WHERE ID=@Id", "@Id", cliente.Id));
                            }
                            catch (Exception ex)
                            {
                                error = ex;
                                solicitud.Close();
                            }
                        }));
                        DialogResult resultado = solicitud.ShowDialog(menu);
                        if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
                        Assert.AreEqual(enviar ? DialogResult.OK : DialogResult.Cancel, resultado);
                        Assert.IsTrue(menu.Visible && menu.Enabled);
                    }
                });
            }
            finally
            {
                SeleccionEnviadorCodigos.Actual = anterior;
                if (File.Exists(ruta)) File.Delete(ruta);
            }
        }

        // CP-439 - T-69: el sector web muestra el aviso de capacidad y persiste el precio decimal.
        [TestMethod("CP-439: Agregar sector web valida y conserva capacidad y precio")]
        public void CP439_AgregarSectorWeb()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                using (var origen = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                using (var alta = new Visual.Vendedor.frmAgregarSector
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(alta);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarSectorWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == alta.Handle, "No cargó Agregar sector.");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"nombre\"", "El foco inicial va en Nombre.");
                    foreach (char c in "Campo") EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x09);
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"capacidad\"", "Tab debe llegar a Capacidad.");
                    EnviarTeclaReal(0x09, shift: true);
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"nombre\"", "Shift+Tab debe volver a Nombre.");
                    EnviarTeclaReal(0x09);
                    foreach (char c in "error") EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x09);
                    foreach (char c in "12500,50") EnviarTeclaReal((short)c, unicode: true);
                    EnviarTeclaReal(0x0D);
                    Esperar(() => Ejecutar(web, "document.activeElement.id === 'capacidad' && document.querySelector('#estado-capacidad').textContent.length > 0") == "true",
                        "El error debe enfocar Capacidad y mostrar su aviso.");
                    Assert.AreEqual("true", Ejecutar(web,
                        "(() => {const a=document.querySelector('#estado-capacidad'),p=document.querySelector('label[for=precio]');" +
                        "return a.textContent.length>0 && a.getBoundingClientRect().bottom<=p.getBoundingClientRect().top;})()"));
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                    foreach (char c in "10") EnviarTeclaReal((short)c, unicode: true);
                    Esperar(() => Ejecutar(web, "document.querySelector('#capacidad').value") == "\"10\"",
                        "La corrección real debe sustituir el texto inválido.");
                    EnviarTeclaReal(0x0D);
                    Esperar(() => Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE EventoID=@Id AND Nombre='Campo' "
                        + "AND Capacidad=10 AND Precio=12500.50", "@Id", evento.Id) == 1, "El sector debe persistir ambos valores.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE ID=@Id AND Estado='Borrador'", "@Id", evento.Id));
                    Esperar(() => Ejecutar(web, "document.querySelector('#nombre').value === ''") == "true", "El formulario debe limpiarse al guardar.");
                    EnviarTeclaReal(0x1B);
                    Esperar(() => alta.IsDisposed && origen.Visible, "Escape debe volver a Administrar evento.");
                }
            });
        }

        // CP-470 - T-181: el rango inicial de Demanda abarca todo el historial del Organizador.
        [TestMethod("CP-470: RPT-05 incluye eventos pasados y futuros y permite acotar fechas")]
        public void CP470_DemandaArrancaConTodoElHistorial()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var pasado = Fake.EventoPublicadoPara(organizador, 2500m, 1);
                var futuro = Fake.EventoPublicadoPara(organizador, 2500m, 1);
                foreach (var evento in new[] { pasado, futuro })
                {
                    var comprador = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.CompraConfirmada(comprador, evento, 1, false);
                    var interesado = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.ComoCliente(interesado);
                    GestorListaEspera.Instance.Inscribir(evento.Id, interesado.Id);
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM ListaEspera WHERE ID_Evento=@Id", "@Id", evento.Id));
                }
                DateTime fechaPasada = DateTime.Today.AddMonths(-8).AddHours(21);
                DateTime fechaFutura = DateTime.Today.AddMonths(4).AddHours(21);
                Fake.CambiarFechaEvento(pasado.Id, fechaPasada);
                Fake.CambiarFechaEvento(futuro.Id, fechaFutura);
                Fake.ComoOrganizador(organizador);
                using (var form = new Visual.frmReportes())
                {
                    InterfazGrupoA.Mostrar(form);
                    form.Size = form.MinimumSize;
                    ActivarVentana(form);
                    var combo = InterfazGrupoA.ControlDe<ComboBox>(form, "cmbReporte");
                    ClicReal(combo.PointToScreen(new Point(combo.Width / 2, combo.Height / 2)));
                    EnviarTeclaReal(0x23);
                    EnviarTeclaReal(0x0D);
                    Esperar(() => combo.SelectedIndex == 4, "Debe seleccionarse RPT-05.");
                    var desde = InterfazGrupoA.ControlDe<DateTimePicker>(form, "dtpDesde");
                    var hasta = InterfazGrupoA.ControlDe<DateTimePicker>(form, "dtpHasta");
                    Assert.AreEqual(fechaPasada.Date, desde.Value.Date, "Desde debe incluir el evento histórico.");
                    Assert.AreEqual(fechaFutura.Date, hasta.Value.Date, "Hasta debe incluir el evento futuro.");
                    var generar = InterfazGrupoA.ControlDe<Button>(form, "btnGenerar");
                    var tabla = InterfazGrupoA.ControlDe<DataGridView>(form, "dgvReporte");
                    bool Tiene(string nombre) => tabla.Rows.Cast<DataGridViewRow>().Any(r => Convert.ToString(r.Cells[0].Value) == nombre);
                    PulsarBotonReal(generar);
                    Esperar(() => Tiene(pasado.Nombre) && Tiene(futuro.Nombre), "El período completo debe mostrar ambas listas.");
                    CapturarSiSeSolicito(form, "t181-minimo");
                    form.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(form, "t181-maximizado");
                    ClicReal(hasta.PointToScreen(new Point(12, hasta.Height / 2)));
                    EnviarTeclaReal(0x28);
                    Esperar(() => hasta.Value.Date < fechaFutura.Date && hasta.Value.Date >= fechaPasada.Date,
                        "Editar Hasta con el teclado debe acotar el período.");
                    PulsarBotonReal(generar);
                    Esperar(() => Tiene(pasado.Nombre) && !Tiene(futuro.Nombre), "Acotar el período debe excluir el evento futuro.");
                }
            });
        }

        // CP-469 - T-176: el aviso real del ingreso permanece hasta cerrar o navegar.
        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void CP469_AvisoListaEsperaPermaneceEnInicio(bool navegar)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 25000m, 1);
                var comprador = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.CompraConfirmada(comprador, evento, 1, false);
                var interesado = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(interesado);
                GestorListaEspera.Instance.Inscribir(evento.Id, interesado.Id);
                Fake.ComoOrganizador(organizador);
                GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector
                    { Nombre = "Gradas", Capacidad = 10, Precio = 2500m });
                GestorSesion.Instance.Cerrar();
                using (var acceso = new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(acceso);
                    ActivarVentana(acceso);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                    Esperar(() => web.Preparado && web.Visible, "Debe cargar Acceso.");
                    void Escribir(string selector, string texto)
                    {
                        ClicWebReal(web, selector);
                        foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                        Esperar(() => Ejecutar(web, "document.querySelector('" + selector + "').value") ==
                            Newtonsoft.Json.JsonConvert.SerializeObject(texto), "Acceso debe recibir el texto ingresado.");
                    }
                    Escribir("#mail", interesado.Mail);
                    Escribir("#contrasena", "Cliente123");
                    ClicWebReal(web, "#entrar");
                    using (var menu = EsperarFormulario<Visual.frmMenuCliente>("Acceso debe abrir Mi cuenta."))
                    {
                        bool AvisoVisible() => Descendientes(menu).OfType<Label>().Any(e =>
                            e.Visible && e.Text.Contains("Hay lugares disponibles en " + evento.Nombre));
                        Esperar(AvisoVisible, "El inicio de sesión debe avisar sobre el nuevo lugar.");
                        var reloj = Stopwatch.StartNew();
                        Esperar(() => reloj.ElapsedMilliseconds >= 7100, "Dejá pasar la duración anterior del aviso.");
                        Assert.IsTrue(AvisoVisible(), "El aviso no debe vencer después de seis segundos.");

                        // Enviar un mensaje por el canal temporal comprueba que sus relojes son independientes.
                        Assert.IsTrue(menu.MostrarAvisoEnLinea("La reserva venció o cambió.", false, 300));
                        Assert.IsTrue(AvisoVisible(), "Un aviso temporal no reemplaza el de disponibilidad.");
                        var temporal = InterfazGrupoA.ControlDe<Panel>(menu, "avisoClienteEnLinea");
                        Esperar(() => !temporal.Visible, "Debe vencer el aviso temporal.");
                        Assert.IsTrue(AvisoVisible(), "El reloj del aviso temporal no oculta la disponibilidad.");

                        menu.Size = menu.MinimumSize;
                        CapturarSiSeSolicito(menu, "t176-minimo");
                        menu.WindowState = FormWindowState.Maximized;
                        CapturarSiSeSolicito(menu, "t176-maximizado");
                        ActivarVentana(menu);
                        PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu,
                            navegar ? "btnEventos" : "btnCerrarDisponibilidad"));
                        Esperar(() => !AvisoVisible(), "Cerrar el aviso o salir de Inicio debe descartarlo.");
                        if (navegar)
                        {
                            PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu, "btnInicio"));
                            Esperar(() => menu.Text.Contains("Mi cuenta"), "Debe regresar a Inicio.");
                            Assert.IsFalse(AvisoVisible(), "El aviso descartado no reaparece al volver.");
                        }
                        Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM ListaEspera WHERE ID_Evento=@Evento AND ID_Usuario=@Usuario",
                            "@Evento", evento.Id, "@Usuario", interesado.Id));
                    }
                }
            });
        }

        // CP-468 - T-180: habilitar preventa sin fecha enfoca el campo y explica el error.
        [TestMethod("CP-468: Preventa sin fecha muestra la ayuda propia")]
        public void CP468_PreventaWebRequiereFechaConAvisoPropio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                using (var form = new Visual.Vendedor.frmAdministrarEvento
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(form);
                    form.Size = form.MinimumSize;
                    ActivarVentana(form);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "administrarEventoWeb");
                    Esperar(() => web.Preparado && web.Visible, "Administrar evento debe estar en WebView2.");
                    foreach (FormWindowState estado in new[] { FormWindowState.Normal, FormWindowState.Maximized })
                    {
                        form.WindowState = estado;
                        ClicWebReal(web, "#habilitada");
                        Esperar(() => Ejecutar(web, "document.querySelector('#habilitada').checked") == "true",
                            "Debe quedar habilitada la preventa.");
                        ClicWebReal(web, "#preventa button[type=submit]");
                        Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE ID=@Id AND FinPreventa IS NULL",
                            "@Id", evento.Id));
                        Esperar(() => Ejecutar(web, "document.activeElement.id==='fin' && " +
                            "document.querySelector('#error-fin')?.textContent.includes('Ingresá la fecha y hora')") == "true",
                            "La aplicación debe explicar qué falta, junto a la fecha.");
                        VerificarTextoRenderizado(web);
                        CapturarSiSeSolicito(form, estado == FormWindowState.Normal ? "t180-minimo" : "t180-maximizado");
                        Esperar(() => Ejecutar(web,
                            "(()=>{const caja=document.querySelector('.contenido-edicion').getBoundingClientRect();" +
                            "return document.querySelector('#fin').getBoundingClientRect().top>=caja.top&&" +
                            "document.querySelector('#preventa button').getBoundingClientRect().bottom<=caja.bottom+1})()") == "true",
                            "El campo, su error y Guardar quedan visibles juntos.");
                        ClicWebReal(web, "#habilitada");
                        Esperar(() => Ejecutar(web, "document.querySelector('#fin').disabled && !document.querySelector('#error-fin').textContent") == "true",
                            "Al deshabilitar no corresponde mantener el error de fecha.");
                    }
                }
            });
        }

        // CP-467 - T-178: al regresar del alta se actualiza el mismo inicio del Organizador.
        [TestMethod("CP-467: Inicio del Organizador actualiza locales y próximos eventos")]
        public void CP467_OrganizadorActualizaInicioAlVolver()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var referencia = Fake.EventoBorradorSinSectores(organizador);
                string nombre = "Noche de prueba " + Guid.NewGuid().ToString("N").Substring(0, 8);
                using (var menu = new Visual.frmMenuPropietario { IDUsuario = organizador.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    menu.Size = menu.MinimumSize;
                    ActivarVentana(menu);
                    var tarjetasLocal = InterfazGrupoA.ControlDe<FlowLayoutPanel>(menu, "tarjetasLocales");
                    var tarjetasEvento = InterfazGrupoA.ControlDe<FlowLayoutPanel>(menu, "tarjetasEventosOrganizador");
                    StringAssert.Contains(tarjetasLocal.Controls.Cast<Control>().Single().AccessibleName, "1 evento");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu, "btnMisLocales"));
                    var locales = EsperarFormulario<Visual.frmMisLocales>("El menú debe abrir Mis locales.");
                    var localesWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(locales, "localesWeb");
                    Esperar(() => localesWeb.Preparado && localesWeb.Visible &&
                        Ejecutar(localesWeb, "!!document.querySelector('.tarjeta.seleccionable')") == "true", "Debe verse el local.");
                    ClicWebReal(localesWeb, ".tarjeta.seleccionable");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(locales, "btnEventosLocal"));
                    var eventos = EsperarFormulario<Visual.Vendedor.frmEventosLocal>("Debe abrir Eventos del local.");
                    var eventosWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(eventos, "eventosLocalWeb");
                    Esperar(() => eventosWeb.Preparado && eventosWeb.Visible &&
                        Ejecutar(eventosWeb, "!!document.querySelector('.acciones-gestion button:last-child')") == "true", "Debe verse Agregar evento.");
                    ClicWebReal(eventosWeb, ".acciones-gestion button:last-child");
                    var alta = EsperarFormulario<Visual.Propietario.frmAgregarEvento>("Debe abrir Agregar evento.");
                    var altaWeb = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => altaWeb.Preparado && altaWeb.Visible, "Debe cargar el alta.");
                    ElegirCategoriaReal(altaWeb, "categoria", "Teatro");
                    ClicWebReal(altaWeb, "#nombre");
                    foreach (char c in nombre) EnviarTeclaReal((short)c, unicode: true);
                    Esperar(() => Ejecutar(altaWeb, "document.querySelector('#nombre').value") ==
                        Newtonsoft.Json.JsonConvert.SerializeObject(nombre), "Debe completarse el nombre del evento.");
                    ClicWebReal(altaWeb, "#guardar");
                    Esperar(() => alta.IsDisposed && eventos.Visible, "Guardar debe devolver al listado.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE LocalID=@Local AND Nombre=@Nombre AND Estado='Borrador'",
                        "@Local", referencia.IdLocal, "@Nombre", nombre));
                    ClicWebReal(eventosWeb, ".acciones-gestion button:first-child");
                    Esperar(() => eventos.IsDisposed && locales.Visible, "Volver debe devolver a Mis locales.");
                    PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(locales, "btnVolver"));
                    Esperar(() => locales.IsDisposed && menu.Visible, "Debe recuperarse la misma ventana de inicio.");
                    StringAssert.Contains(tarjetasLocal.Controls.Cast<Control>().Single().AccessibleName, "2 eventos");
                    Assert.AreEqual(1, tarjetasEvento.Controls.Cast<Control>().Count(c => c.Visible &&
                        (c.AccessibleName ?? "").StartsWith(nombre + ":", StringComparison.Ordinal)));
                    CapturarSiSeSolicito(menu, "t178-minimo");
                    menu.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(menu, "t178-maximizado");
                }
            });
        }

        // CP-465 - T-175, RN-38: el exceso de capacidad se explica junto al campo.
        [TestMethod("CP-465: Agregar sector informa capacidad asignada y disponible")]
        public void CP465_AgregarSectorInformaCapacidadDisponible()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                Fake.Ejecutar("UPDATE Locales SET Capacidad=3000 WHERE ID=@Id", "@Id", evento.IdLocal);
                GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Campo", Capacidad = 100, Precio = 2500m });
                using (var alta = new Visual.Vendedor.frmAgregarSector
                    { IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre })
                {
                    InterfazGrupoA.Mostrar(alta);
                    alta.Size = alta.MinimumSize;
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarSectorWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == alta.Handle, "Debe cargar Agregar sector.");
                    void Escribir(string selector, string texto)
                    {
                        ClicWebReal(web, selector);
                        EnviarTeclaReal(0x41, control: true);
                        foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                        Esperar(() => Ejecutar(web, "document.querySelector('" + selector + "').value") ==
                            Newtonsoft.Json.JsonConvert.SerializeObject(texto), "El campo debe recibir todo el texto tecleado.");
                    }
                    Escribir("#nombre", "Pullman");
                    Escribir("#precio", "2500");
                    int Sectores() => Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id);
                    foreach (string exceso in new[] { "2950", "5000" })
                    {
                        Escribir("#capacidad", exceso);
                        ClicWebReal(web, "#guardar");
                        Assert.AreEqual(1, Sectores(), "El rechazo debe conservar solo Campo.");
                        Esperar(() => Ejecutar(web, "document.activeElement.id==='capacidad' && " +
                            "document.querySelector('#estado-capacidad').innerText.includes('ya asignaste 100; quedan 2900')") == "true",
                            "Debe verse el cupo total, asignado y libre junto a Capacidad.");
                        CapturarSiSeSolicito(alta, exceso == "2950" ? "t175-minimo" : "t175-maximizado");
                        Esperar(() => Ejecutar(web,
                            "(()=>{const a=document.querySelector('#estado-capacidad').getBoundingClientRect();" +
                            "const p=document.querySelector('label[for=precio]').getBoundingClientRect();" +
                            "return a.height>0&&a.bottom<=p.top&&document.querySelector('#guardar').getBoundingClientRect().bottom<=innerHeight})()") == "true",
                            "El aviso y las acciones deben entrar enteros después del ajuste de la ventana.");
                        Assert.AreEqual(1, Sectores());
                        VerificarTextoRenderizado(web);
                        alta.WindowState = FormWindowState.Maximized;
                    }
                    var error = Assert.ThrowsException<ReglaNegocioException>(() => GestorEventos.Instance.AgregarSector(evento.Id,
                        new Entidades.Sector { Nombre = "Pullman", Capacidad = 2950, Precio = 2500m }));
                    Assert.AreEqual("RN-38", error.Regla);
                    StringAssert.Contains(error.Message, "La capacidad del local es 3000; ya asignaste 100; quedan 2900.");
                    Assert.AreEqual(1, Sectores());
                    Escribir("#capacidad", "2900");
                    ClicWebReal(web, "#guardar");
                    Esperar(() => Sectores() == 2, "El cupo restante exacto debe poder guardarse.");
                    Assert.AreEqual(3000, Fake.Escalar<int>("SELECT SUM(Capacidad) FROM Sectores WHERE EventoID=@Id", "@Id", evento.Id));
                }
            });
        }

        // CP-460 - T-165, RN-09: fecha pasada rechazada en su campo y borrador confirmado al regresar.
        [TestMethod("CP-460: La fecha pasada muestra validación y el alta futura confirma el borrador")]
        public void CP460_AltaInformaFechaYBorrador()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var referencia = Fake.EventoBorradorSinSectores(organizador);
                string nombre = "test T165 " + Guid.NewGuid().ToString("N");
                using (var origen = new Visual.Vendedor.frmEventosLocal { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id })
                using (var alta = new Visual.Propietario.frmAgregarEvento { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(alta);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe cargar el alta.");
                    ActivarVentana(alta);
                    ElegirCategoriaReal(web, "categoria", "Teatro");
                    ClicWebReal(web, "#nombre");
                    foreach (char c in nombre) EnviarTeclaReal((short)c, unicode: true);
                    string fechaInicial = Ejecutar(web, "document.querySelector('#fecha').value");
                    void MoverAnio(short flecha)
                    {
                        ClicWebReal(web, "#nombre");
                        EnviarTeclaReal(0x09);
                        Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"fecha\"", "Tab debe entrar en la fecha.");
                        EnviarTeclaReal(0x27);
                        EnviarTeclaReal(0x27);
                        EnviarTeclaReal(flecha);
                        EnviarTeclaReal(flecha);
                    }
                    MoverAnio(0x28);
                    Esperar(() => Ejecutar(web, "new Date(document.querySelector('#fecha').value).getTime()<Date.now()") == "true",
                        "El teclado debe dejar una fecha pasada.");
                    ClicWebReal(web, "#guardar");
                    var errorNegocio = Assert.ThrowsException<ReglaNegocioException>(() => GestorEventos.Instance.Crear(new Entidades.Evento
                    {
                        IdLocal = referencia.IdLocal, Nombre = nombre, Categoria = "Teatro", Fecha = DateTime.Now.AddDays(-1)
                    }));
                    Assert.AreEqual("RN-09", errorNegocio.Regla);
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre=@Nombre", "@Nombre", nombre));
                    CapturarSiSeSolicito(alta, "t165-fecha-minimo");
                    Esperar(() => Ejecutar(web, "document.activeElement.id==='fecha' && document.querySelector('#estado-fecha').textContent.includes('futura')") == "true",
                        "El mensaje de fecha debe verse junto al campo y devolverle el foco.");
                    VerificarTextoRenderizado(web);
                    Assert.AreEqual("true", Ejecutar(web, "document.querySelector('#guardar').getBoundingClientRect().bottom<=innerHeight"),
                        "Registrar debe seguir entero en la ventana mínima con el error visible.");
                    alta.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(alta, "t165-fecha-maximizado");
                    MoverAnio(0x26);
                    Esperar(() => Ejecutar(web, "document.querySelector('#fecha').value") == fechaInicial, "La fecha corregida debe ser futura.");
                    ClicWebReal(web, "#guardar");
                    Esperar(() => alta.IsDisposed && origen.Visible, "Debe volver al listado.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE Nombre=@Nombre AND Estado='Borrador' AND Fecha>GETDATE()", "@Nombre", nombre));
                    var listado = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(origen, "eventosLocalWeb");
                    Esperar(() => listado.Visible && listado.Preparado, "Debe volver al listado web.");
                    Esperar(() => Ejecutar(listado, "document.querySelector('#aviso-borrador')?.textContent.includes('Evento guardado como borrador')") == "true",
                        "El listado debe mostrar la confirmación del borrador.");
                    void RevisarAvisoBorrador(string captura)
                    {
                        Assert.AreEqual("true", Ejecutar(listado,
                            "(()=>{const a=document.querySelector('#aviso-borrador').getBoundingClientRect();" +
                            "const t=document.querySelector('.eventos-local .tarjeta').getBoundingClientRect();" +
                            "return a.height>0&&a.top>=0&&a.bottom<=innerHeight&&a.bottom<=t.top})()"),
                            "La confirmación de borrador va en su propia fila visible, sin tapar la primera tarjeta.");
                        CapturarSiSeSolicito(origen, captura);
                    }
                    origen.Size = origen.MinimumSize;
                    RevisarAvisoBorrador("t165-borrador-minimo");
                    origen.WindowState = FormWindowState.Maximized;
                    RevisarAvisoBorrador("t165-borrador-maximizado");
                    VerificarTextoRenderizado(listado);
                }
            });
        }

        // CP-438 - T-69: agregar un evento con teclado y mouse reales persiste el borrador.
        [TestMethod("CP-438: Agregar evento web valida y guarda un borrador desde el teclado")]
        public void CP438_AgregarEventoWeb()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var referencia = Fake.EventoBorradorSinSectores(organizador);
                string nombre = "test Evento " + Guid.NewGuid().ToString("N");
                using (var origen = new Visual.Vendedor.frmEventosLocal { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id })
                using (var alta = new Visual.Propietario.frmAgregarEvento { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(alta);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == alta.Handle, "No carg? Agregar evento.");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"nombre\"", "El nombre debe recibir el foco.");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"fecha\"", "Tab debe llegar a la fecha.");
                    EnviarTeclaReal(0x09, shift: true);
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"nombre\"", "Shift+Tab debe volver al nombre.");
                    foreach (char caracter in nombre) EnviarTeclaReal((short)caracter, unicode: true);
                    ClicWebReal(web, "#guardar");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"categoria\"", "El aviso de categor?a debe llevar al selector.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE LocalID=@Id AND Nombre=@Nombre",
                        "@Id", referencia.IdLocal, "@Nombre", nombre));

                    EnviarTeclaReal(0x28);
                    Esperar(() => Ejecutar(web, "document.querySelector('#categoria').selectedIndex > 0") == "true",
                        "El teclado debe seleccionar una categor?a.");
                    ClicWebReal(web, "#guardar");
                    Esperar(() => alta.IsDisposed && origen.Visible, "El alta debe volver a Eventos del local.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE LocalID=@Id AND Nombre=@Nombre "
                        + "AND Estado='Borrador' AND FinPreventa IS NULL AND Fecha > GETDATE()",
                        "@Id", referencia.IdLocal, "@Nombre", nombre));
                }

                using (var origen = new Visual.Vendedor.frmEventosLocal { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id })
                using (var alta = new Visual.Propietario.frmAgregarEvento { IDlocal = referencia.IdLocal, IDUsuario = organizador.Id, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(alta);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "agregarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == alta.Handle, "No carg? Agregar evento.");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"nombre\"", "El nombre debe recibir el foco.");
                    EnviarTeclaReal(0x1B);
                    Esperar(() => alta.IsDisposed && origen.Visible, "Escape debe volver a Eventos del local.");
                }
            });
        }

        // CP-437 — T-68: las acciones de Administrar evento funcionan en la vista web real.
        [TestMethod("CP-437: Administrar evento conserva preventa, sectores y Escape en la vista web")]
        [DataRow(false)]
        [DataRow(true)]
        public void CP437_AdministrarEventoWeb(bool tresSectores)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoBorradorSinSectores(organizador);
                GestorEventos.Instance.CambiarPreventa(evento.Id, evento.Fecha.AddDays(tresSectores ? -5 : -1));
                GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Campo", Capacidad = 10, Precio = 1000 });
                int idSector = GestorEventos.Instance.Sectores(evento.Id).Single().Id;
                if (tresSectores)
                {
                    GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Platea", Capacidad = 10, Precio = 1100 });
                    GestorEventos.Instance.AgregarSector(evento.Id, new Entidades.Sector { Nombre = "Palco", Capacidad = 10, Precio = 1200 });
                }
                using (var origen = new Visual.Vendedor.frmEventosLocal { IDlocal = evento.IdLocal, IDUsuario = organizador.Id })
                using (var ventana = new Visual.Vendedor.frmAdministrarEvento
                {
                    IDEvento = evento.Id, IDlocal = evento.IdLocal, IDUsuario = organizador.Id, NombreEvento = evento.Nombre, Retorno = origen
                })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(ventana);
                    origen.Hide();
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "administrarEventoWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == ventana.Handle, "No cargó Administrar evento.");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"agregar\"", "Debe enfocar Agregar sector.");
                    EnviarTeclaReal(0x09);
                    Esperar(() => Ejecutar(web, "document.activeElement.name") == "\"sector\"", "Tab debe avanzar al sector visible.");
                    EnviarTeclaReal(0x09, shift: true);
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"agregar\"", "Shift+Tab debe volver a Agregar sector.");
                    Assert.IsFalse(InterfazGrupoA.ControlDe<DataGridView>(ventana, "dgvSectores").Visible);
                    Assert.AreEqual("true", Ejecutar(web, "(() => {const b=document.querySelector('#volver').getBoundingClientRect();return b.bottom <= innerHeight && document.documentElement.scrollWidth <= innerWidth;})()"),
                        "El pie de acciones debe verse sin desplazamiento horizontal.");

                    DateTime? esperado = null;
                    if (tresSectores)
                    {
                        ClicWebReal(web, "#habilitada");
                        Esperar(() => Ejecutar(web, "document.querySelector('#habilitada').checked") == "false", "Debe poder deshabilitarse.");
                        EnviarTeclaReal(0x20);
                        Esperar(() => Ejecutar(web, "document.querySelector('#habilitada').checked") == "true", "Espacio debe habilitar la preventa.");
                        EnviarTeclaReal(0x09);
                        Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"fin\"", "Tab debe llegar al fin de preventa.");
                        string anterior = Ejecutar(web, "document.querySelector('#fin').value");
                        EnviarTeclaReal(0x26);
                        Esperar(() => Ejecutar(web, "document.querySelector('#fin').value") != anterior, "Flecha arriba debe cambiar la fecha.");
                        esperado = DateTime.Parse(Newtonsoft.Json.JsonConvert.DeserializeObject<string>(Ejecutar(web, "document.querySelector('#fin').value")),
                            System.Globalization.CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        ClicWebReal(web, "#habilitada");
                        Esperar(() => Ejecutar(web, "document.querySelector('#habilitada').checked") == "false", "El clic debe desactivar la preventa.");
                    }
                    Assert.AreEqual("true", Ejecutar(web, "(() => { const b=document.querySelector('#preventa button'); b.scrollIntoView({block:'nearest'}); " +
                        "const r=b.getBoundingClientRect(); return b.contains(document.elementFromPoint(r.x+r.width/2,r.y+r.height/2)); })()"),
                        "El pie de acciones no debe tapar Guardar preventa.");
                    ClicWebReal(web, "#preventa button");
                    Func<int> filasGuardadas = () => Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE ID=@Id AND " +
                        (esperado.HasValue ? "FinPreventa = @Fecha" : "FinPreventa IS NULL"), "@Id", evento.Id, "@Fecha", (object)esperado ?? DBNull.Value);
                    Esperar(() => filasGuardadas() == 1, "El clic en Guardar preventa debe persistir el cambio.");
                    if (tresSectores)
                    {
                        Esperar(() => Ejecutar(web, "document.querySelector('#aviso-publicacion').textContent.includes('Preventa para suscriptores hasta')") == "true",
                            "Debe llegar la confirmación de la preventa habilitada.");
                        EnviarTeclaReal(0x23);
                        Esperar(() => Ejecutar(web, "(()=>{const d=document.querySelector('.contenido-edicion');return d.scrollTop>0 && d.scrollTop+d.clientHeight>=d.scrollHeight-1})()") == "true",
                            "End debe desplazar el editor hasta el pie.");
                    }
                    CapturarSiSeSolicito(ventana, tresSectores ? "t162-minimo" : "t159-confirmacion-preventa");
                    Esperar(() => Ejecutar(web, "(() => { const aviso=document.querySelector('#aviso-publicacion:not(.oculto)'); if(!aviso)return false; " +
                        "const r=aviso.getBoundingClientRect(); return r.top>=0 && r.bottom<=innerHeight && aviso.contains(document.elementFromPoint(r.x+r.width/2,r.y+r.height/2)) && aviso.innerText.includes('" + (tresSectores ? "Preventa para suscriptores hasta" : "sin preventa") + "'); })()") == "true",
                        "Guardar preventa debe mostrar el aviso de confirmación sin salir de la vista web.");
                    Assert.AreEqual(1, filasGuardadas());
                    if (tresSectores)
                    {
                        ventana.WindowState = FormWindowState.Maximized;
                        CapturarSiSeSolicito(ventana, "t162-maximizado");
                        ClicWebReal(web, "input[name=sector][value='" + idSector + "']");
                    }
                    ClicWebReal(web, "#eliminar");
                    Esperar(() => Ejecutar(web, "document.querySelectorAll('#sectores tbody tr').length") == (tresSectores ? "2" : "0"),
                        "El sector eliminado debe desaparecer de la tabla.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Sectores WHERE ID=@Id", "@Id", idSector));
                    Assert.AreEqual("1", Ejecutar(web, "document.querySelectorAll('[data-accion=agregar]').length"));
                    EnviarTeclaReal(0x1B);
                    Esperar(() => ventana.IsDisposed && origen.Visible, "Escape debe volver a Eventos del local.");
                }
            });
        }

        // CP-436 — T-144: las primeras teclas llegan al campo sin enfocar con el mouse.
        [TestMethod]
        [DataRow("acceso", DisplayName = "CP-436: Correo enfocado al abrir Acceso")]
        [DataRow("alta", DisplayName = "CP-436: Primer campo enfocado al pasar a los datos del alta")]
        [DataRow("recuperacion", DisplayName = "CP-436: Correo enfocado al abrir Recuperar contraseña")]
        public void CP436_EntradaRealDesdeElFocoInicial(string vista)
        {
            InterfazGrupoA.EnSta(() =>
            {
                using (Form ventana = vista == "alta" ? (Form)new Visual.frmCrearUsuario()
                    : vista == "recuperacion" ? (Form)new Visual.frmCambiarContraseña(true) : new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    string panel = vista == "alta" ? "altaCuentaWeb" : vista == "recuperacion" ? "recuperacionWeb" : "accesoWeb";
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, panel);
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == ventana.Handle,
                        "Debe abrir la vista web en primer plano.");
                    if (vista == "alta")
                    {
                        Assert.AreEqual("\"cliente\"", Ejecutar(web, "document.activeElement.value"),
                            "La elección inicial debe recibir el foco en el perfil Cliente.");
                        ClicWebReal(web, "#continuar");
                        Esperar(() => Ejecutar(web, "document.querySelector('[data-vista=datos]').getClientRects().length > 0") == "true",
                            "El clic real debe abrir el paso de datos.");
                    }

                    string campo = vista == "alta" ? "nombre" : "mail";
                    foreach (char caracter in "abc")
                        EnviarTeclaReal((short)caracter, unicode: true);
                    Esperar(() => Ejecutar(web, "document.getElementById('" + campo + "').value") == "\"abc\"",
                        "Las primeras teclas deben quedar en #" + campo + " de " + vista + ".");
                    Assert.AreEqual("\"" + campo + "\"", Ejecutar(web, "document.activeElement.id"));
                    VerificarTextoRenderizado(web);
                    CapturarSiSeSolicito(ventana, "t154-" + vista);
                }
            });
        }

        // CP-418: el acceso real no usa el historial de formularios del perfil WebView2.
        [TestMethod("CP-418: El correo del acceso no activa autocompletado de otros usuarios")]
        public void CP418_AccesoSinAutocompletado()
        {
            InterfazGrupoA.EnSta(() =>
            {
                using (var acceso = new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(acceso);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                    Esperar(() => web.Visible && web.Preparado, "No cargó el acceso.");
                    ActivarVentana(acceso);
                    Esperar(() => GetForegroundWindow() == acceso.Handle, "El acceso debe quedar en primer plano.");
                    ClicWebReal(web, "#mail");
                    Esperar(() => Ejecutar(web, "document.activeElement.id") == "\"mail\"",
                        "El clic debe enfocar el correo.");
                    EnviarTeclaReal((short)'o', unicode: true);
                    EnviarTeclaReal((short)'r', unicode: true);
                    Esperar(() => Ejecutar(web, "document.querySelector('#mail').value") == "\"or\"",
                        "No se recibieron las teclas reales en el correo.");
                    const BindingFlags privado = BindingFlags.NonPublic | BindingFlags.Instance;
                    object motor = typeof(Visual.Web.PanelWeb).GetField("motor", privado).GetValue(web);
                    object navegador = motor.GetType().GetField("navegador", privado).GetValue(motor);
                    object core = navegador.GetType().GetProperty("CoreWebView2").GetValue(navegador);
                    object ajustes = core.GetType().GetProperty("Settings").GetValue(core);
                    Assert.AreEqual(false, ajustes.GetType().GetProperty("IsGeneralAutofillEnabled").GetValue(ajustes),
                        "WebView2 no debe ofrecer correos que guardó otro usuario.");
                    Assert.AreEqual(false, ajustes.GetType().GetProperty("IsPasswordAutosaveEnabled").GetValue(ajustes));
                }
            });
        }

        // CP-433: una solicitud histórica con adjunto dañado sigue revisable y muestra el estado real.
        [TestMethod("CP-433: Documentación dañada informa que no se pudo abrir")]
        public void CP433_SolicitudConImagenDanada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                string nombre = "Solicitud de prueba " + cliente.Id;
                Fake.Ejecutar("INSERT INTO SolicitudesOrganizador (UsuarioID, Responsable, CUIT, Telefono, TelefonoVerificado, " +
                    "NombreLocal, Direccion, Capacidad, Documentacion, NombreArchivo, CBUAlias) " +
                    "VALUES (@Id, 'Persona de prueba', '20123456786', '+543411234567', 1, @Nombre, 'Calle 123', 12, 0x89504E47, 'adjunto.png', 'alias.prueba')",
                    "@Id", cliente.Id, "@Nombre", nombre);
                Fake.ComoAdministrador();
                using (var form = new Visual.frmRevisarSolicitudesOrganizador())
                {
                    InterfazGrupoA.Mostrar(form);
                    ActivarVentana(form);
                    var pendientes = form.Controls.OfType<ListBox>().Single();
                    int indice = Enumerable.Range(0, pendientes.Items.Count).Single(i => pendientes.GetItemText(pendientes.Items[i]) == nombre);
                    Rectangle item = pendientes.GetItemRectangle(indice);
                    ClicReal(pendientes.PointToScreen(new Point(item.Left + 30, item.Top + item.Height / 2)));
                    Application.DoEvents();
                    Assert.IsTrue(form.Visible && form.Controls.OfType<Label>().Any(l => l.Visible && l.Text.Contains("No se pudo abrir")),
                        "La vista debe avisar que el adjunto no se pudo abrir.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM SolicitudesOrganizador WHERE UsuarioID=@Id AND Estado='Pendiente'",
                        "@Id", cliente.Id));
                }
            });
        }

        // CP-419: la lista de respaldo no recibe Tab cuando la vista web la reemplaza.
        [DataTestMethod]
        [DataRow("localesWeb", "dgvLocales", DisplayName = "CP-419: Tab no pisa la grilla cubierta de Mis locales")]
        [DataRow("eventosLocalWeb", "dgvEventos", DisplayName = "CP-419: Tab no pisa la grilla cubierta y Esc vuelve al origen")]
        public void CP419_TabNoEntraEnGrillaTapada(string nombreWeb, string nombreGrilla)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                using (var origen = new Visual.frmMenuPropietario { IDUsuario = organizador.Id })
                using (Form ventana = nombreGrilla == "dgvLocales"
                    ? (Form)new Visual.frmMisLocales { IDUsuario = organizador.Id, Retorno = origen }
                    : new Visual.Vendedor.frmEventosLocal { IDUsuario = organizador.Id, IDlocal = evento.IdLocal, Retorno = origen })
                {
                    InterfazGrupoA.Mostrar(origen);
                    InterfazGrupoA.Mostrar(ventana);
                    origen.Hide();
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, nombreWeb);
                    var grilla = InterfazGrupoA.ControlDe<DataGridView>(ventana, nombreGrilla);
                    Esperar(() => panel.Visible && panel.Preparado, "No cargó la lista web.");
                    ActivarVentana(ventana);
                    Esperar(() => GetForegroundWindow() == ventana.Handle, "La lista no tomó el primer plano.");
                    for (int i = 0; i < 12; i++)
                    {
                        EnviarTeclaReal(0x09);
                        Application.DoEvents();
                        Ejecutar(panel, "document.activeElement.tagName");
                        Assert.IsFalse(grilla.ContainsFocus, "Tab entró a la grilla que está tapada.");
                    }
                    EnviarTeclaReal(0x1b);
                    Esperar(() => ventana.IsDisposed && origen.Visible, "Esc debe volver al origen.");
                }
            });
        }

        // CP-464: un pago rechazado mantiene el plazo de reintento, con el cupo libre (RN-32).
        [TestMethod("CP-464: El pago rechazado distingue reintento de reserva")]
        public void CP464_PagoRechazadoIndicaPlazoDeReintento()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(25000m, 20);
                int sector = evento.Sectores.Single().Id;
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var compra = GestorCompras.Instance.Iniciar(Fake.Paquete(evento, 2, false), cliente);
                int Reservadas() => Fake.Escalar<int>("SELECT CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", sector);
                using (var pago = new Visual.frmPago { Compra = compra })
                {
                    InterfazGrupoA.Mostrar(pago);
                    pago.Size = pago.MinimumSize;
                    ActivarVentana(pago);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(pago, "pagoWeb");
                    Esperar(() => web.Visible && web.Preparado, "Debe abrirse el pago.");
                    Assert.AreEqual(2, Reservadas());
                    StringAssert.Contains(Ejecutar(web, "document.querySelector('#temporizador').textContent"), "Reserva:");
                    void Escribir(string selector, string texto)
                    {
                        ClicWebReal(web, selector);
                        EnviarTeclaReal(0x41, control: true);
                        foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                    }
                    var tarjeta = Fake.Tarjeta();
                    Escribir("#titular", tarjeta.Titular);
                    Escribir("#numero", "4111111111110000");
                    Escribir("#vencimiento", tarjeta.Vencimiento);
                    Escribir("#cvv", tarjeta.Cvv);
                    ClicWebReal(web, "#pagar");
                    Esperar(() => Ejecutar(web, "document.querySelector('#estado').textContent").Contains("Pago rechazado"),
                        "La pasarela simulada debe rechazar la tarjeta terminada en 0000.");
                    Assert.AreEqual(0, Reservadas());
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID=@Id AND ReservaVence IS NULL", "@Id", compra.Id));
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Pagos WHERE ID_Compra=@Id AND Estado='Rechazado'", "@Id", compra.Id));
                    StringAssert.Contains(Ejecutar(web, "document.querySelector('#temporizador').textContent"), "Reintento:");
                    string aviso = VerificarTextoRenderizado(web);
                    StringAssert.Contains(aviso, "si queda cupo");
                    Assert.IsFalse(aviso.Contains("venza la reserva"));
                    Assert.AreEqual("true", Ejecutar(web,
                        "document.querySelector('#pagar').getBoundingClientRect().bottom<=innerHeight"),
                        "El aviso de rechazo y el botón de reintento deben entrar juntos en la ventana mínima.");
                    CapturarSiSeSolicito(pago, "t168-minimo");
                    pago.WindowState = FormWindowState.Maximized;
                    CapturarSiSeSolicito(pago, "t168-maximizado");
                    Escribir("#numero", tarjeta.Numero);
                    Escribir("#cvv", tarjeta.Cvv);
                    ClicWebReal(web, "#pagar");
                    Esperar(() => pago.DialogResult == DialogResult.OK,
                        "Dentro del plazo se debe poder reintentar y confirmar si existe cupo.");
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Pagos WHERE ID_Compra=@Id AND Estado='Aprobado'", "@Id", compra.Id));
                }
            });
        }

        // CP-427: suspender el evento durante la reserva debe impedir el pago y liberar el cupo.
        [TestMethod("CP-427: Pago de evento suspendido no registra cobro y libera la reserva")]
        public void CP427_ReservaDeEventoSuspendido()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var propietario = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(propietario, 25000m, 12);
                int sector = evento.Sectores.Single().Id;
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var compra = GestorCompras.Instance.Iniciar(Fake.Paquete(evento, 2, false), cliente);
                int Reservadas() => Fake.Escalar<int>("SELECT CantidadReservada FROM Sectores WHERE ID=@Id", "@Id", sector);
                int Pagos() => Fake.Escalar<int>("SELECT COUNT(*) FROM Pagos WHERE ID_Compra=@Id", "@Id", compra.Id);
                using (var pago = new Visual.frmPago { Compra = compra })
                {
                    InterfazGrupoA.Mostrar(pago);
                    ActivarVentana(pago);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(pago, "pagoWeb");
                    Esperar(() => web.Visible && web.Preparado, "No se abrió Pago.");
                    Assert.AreEqual(2, Reservadas());
                    Fake.ComoOrganizador(propietario);
                    GestorEventos.Instance.Suspender(evento.Id);
                    Fake.ComoCliente(cliente);
                    ActivarVentana(pago);
                    Esperar(() => GetForegroundWindow() == pago.Handle, "Pago debe quedar en primer plano.");
                    void Escribir(string selector, string texto)
                    {
                        ClicWebReal(web, selector);
                        foreach (char c in texto) EnviarTeclaReal((short)c, unicode: true);
                    }
                    var tarjeta = Fake.Tarjeta();
                    Escribir("#titular", tarjeta.Titular);
                    Escribir("#numero", tarjeta.Numero);
                    Escribir("#vencimiento", tarjeta.Vencimiento);
                    Escribir("#cvv", tarjeta.Cvv);
                    ClicWebReal(web, "#pagar");
                    Esperar(() => Reservadas() == 0 || Pagos() > 0, "Pago no respondió.");
                    Assert.AreEqual(0, Pagos(), "Un evento suspendido no debe registrar cobros.");
                    Assert.AreEqual(0, Reservadas());
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID=@Id AND ReservaVence IS NULL",
                        "@Id", compra.Id));
                }
            });
        }

        // CP-434: el Armador web no deja paradas en la interfaz WinForms cubierta.
        [TestMethod("CP-434: Tab y Shift+Tab ignoran los controles cubiertos del Armador")]
        public void CP434_ArmadorSinParadasTapadas()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var evento = Fake.EventoPublicado(1000m, 12);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    var armador = new Visual.FrmCompraCliente { IDUsuario = cliente.Id, IDEvento = evento.Id };
                    menu.AbrirDesdeMenu(armador);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(armador, "resumenCompraWeb");
                    Esperar(() => web.Visible && web.Preparado, "No cargó el armador.");
                    ActivarVentana(menu);
                    var cubiertos = new[] { "lnkNiveles", "btnAbrirServicios", "mapaSectores" }
                        .Select(n => InterfazGrupoA.ControlDe<Control>(armador, n)).ToArray();
                    foreach (bool inverso in new[] { false, true })
                    {
                        for (int i = 0; i < 40; i++)
                        {
                            EnviarTeclaReal(0x09, shift: inverso);
                            Thread.Sleep(15);
                            Application.DoEvents();
                            Assert.IsTrue(cubiertos.All(c => !c.ContainsFocus),
                                "Tab entró en un control de respaldo cubierto por el armador.");
                        }
                    }
                }
            });
        }

        // CP-428: Windows debe borrar la identidad anterior cuando cambia de ancho la barra.
        [TestMethod("CP-428: Cambiar el ancho de Organizador no deja dos identidades pintadas")]
        public void CP428_IdentidadNoQuedaPintadaAlAgrandar()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                using (var menu = new Visual.frmMenuPropietario { IDUsuario = organizador.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    Rectangle area = Screen.FromControl(menu).WorkingArea;
                    menu.Location = new Point(area.Left + 16, area.Top + 16);
                    menu.ClientSize = new Size(1000, 720);
                    ActivarVentana(menu);
                    var barra = menu.Controls.OfType<Visual.Componentes.BarraSuperior>().Single();
                    int izquierda = barra.Width - 240;
                    barra.Refresh();
                    menu.ClientSize = new Size(1200, 720);
                    Application.DoEvents();
                    using (var inmediata = CapturarFranjaIdentidad(menu, barra, izquierda))
                    {
                        // Copiar el escritorio antes del próximo cuadro de DWM puede leer la ventana
                        // anterior. Esperar al compositor no vuelve a invalidar la barra.
                        Assert.AreEqual(0, DwmFlush(), "DWM debe presentar el cambio de tamaño.");
                        using (var crecida = CapturarFranjaIdentidad(menu, barra, izquierda))
                        {
                            barra.Refresh();
                            Assert.AreEqual(0, DwmFlush(), "DWM debe presentar el repintado de referencia.");
                            using (var repintada = CapturarFranjaIdentidad(menu, barra, izquierda))
                            {
                                if (!PixelesIguales(inmediata, crecida))
                                    Console.WriteLine("El cuadro inmediato difería del presentado por DWM antes de invalidar.");
                                Assert.IsTrue(PixelesIguales(crecida, repintada),
                                    "La barra conserva píxeles que desaparecen recién al repintarla completa.");
                            }
                        }
                    }
                }
            });
        }

        [DllImport("dwmapi.dll")] private static extern int DwmFlush();

        private static bool PixelesIguales(Bitmap izquierda, Bitmap derecha)
        {
            return Enumerable.Range(0, izquierda.Height).All(y =>
                Enumerable.Range(0, izquierda.Width).All(x => izquierda.GetPixel(x, y) == derecha.GetPixel(x, y)));
        }

        private static Bitmap CapturarFranjaIdentidad(Form menu, Control barra, int izquierda)
        {
            ExigirVentanaEventAura(menu);
            var bitmap = new Bitmap(220, barra.Height);
            using (var grafico = Graphics.FromImage(bitmap))
                grafico.CopyFromScreen(barra.PointToScreen(new Point(izquierda, 0)), Point.Empty, bitmap.Size);
            return bitmap;
        }

        // CP-421: el rótulo nativo reserva el alto de su fuente con descendentes.
        [TestMethod("CP-421: El título Reportes globales cabe entero en el shell")]
        public void CP421_TituloShellSinRecorte()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var menu = new Visual.frmMenuAdministrador())
                {
                    InterfazGrupoA.Mostrar(menu);
                    var item = InterfazGrupoA.ControlDe<Button>(menu, "btnReportesGlobales");
                    ClicReal(item.PointToScreen(new Point(item.Width / 2, item.Height / 2)));
                    var titulo = menu.Controls.OfType<Visual.Componentes.EtiquetaTitulo>().Single();
                    Esperar(() => titulo.Text == "Reportes globales" && TituloNativo(menu) == titulo.Text + " · Pruebas",
                        "La barra de título y el encabezado deben indicar Reportes globales.");
                    Assert.IsTrue(titulo.Height >= titulo.PreferredHeight,
                        $"El título usa {titulo.Height} px y su altura preferida es {titulo.PreferredHeight} px.");
                }
            });
        }

        // CP-473 — T-184, T-186, RNF-02, RNF-03: Reportes globales nombra cada selector y entra entero al mínimo y maximizado.
        [TestMethod("CP-473: Reportes globales con nombres accesibles propios y sin cortes al mínimo y maximizado")]
        public void CP473_ReportesGlobalesNombresYAncho()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                using (var menu = new Visual.frmMenuAdministrador())
                {
                    InterfazGrupoA.Mostrar(menu);
                    Esperar(() => { ActivarVentana(menu); return GetForegroundWindow() == menu.Handle; }, "El panel debe estar en primer plano.");
                    var item = InterfazGrupoA.ControlDe<Button>(menu, "btnReportesGlobales");
                    ClicReal(item.PointToScreen(new Point(item.Width / 2, item.Height / 2)));
                    Esperar(() => menu.Controls.OfType<Visual.frmReportes>().Any(f => f.Visible), "Debe abrir Reportes globales.");
                    var reportes = menu.Controls.OfType<Visual.frmReportes>().Single();
                    var combo = InterfazGrupoA.ControlDe<ComboBox>(reportes, "cmbReporte");
                    combo.SelectedIndex = Enumerable.Range(0, combo.Items.Count).First(i => combo.GetItemText(combo.Items[i]).StartsWith("RPT-05"));
                    Application.DoEvents();
                    var filtro = InterfazGrupoA.ControlDe<ComboBox>(reportes, "cmbFiltro");
                    var etiquetaFiltro = InterfazGrupoA.ControlDe<Label>(reportes, "lblFiltro");
                    var casilla = InterfazGrupoA.ControlDe<CheckBox>(reportes, "chkSoloAgotados");
                    foreach (var estado in new[] { "maximizado", "minimo" })   // achicar desde maximizado es lo que dejaba Reportes más ancho que el panel
                    {
                        if (estado == "minimo") { menu.WindowState = FormWindowState.Normal; menu.Size = menu.MinimumSize; }
                        else menu.WindowState = FormWindowState.Maximized;
                        Application.DoEvents();
                        Assert.IsTrue(reportes.Right <= menu.ClientSize.Width && reportes.Bottom <= menu.ClientSize.Height,
                            $"{estado}: Reportes ({reportes.Bounds}) debe entrar en el panel ({menu.ClientSize}).");
                        foreach (string nombre in new[] { "cmbReporte", "dtpDesde", "dtpHasta", "cmbFiltro", "chkSoloAgotados", "btnGenerar" })
                        {
                            var c = InterfazGrupoA.ControlDe<Control>(reportes, nombre);
                            Assert.IsTrue(c.Visible && c.Left >= 0 && c.Right <= reportes.ClientSize.Width,
                                $"{estado}: {nombre} ({c.Bounds}) debe verse entero en Reportes ({reportes.ClientSize}).");
                        }
                        int necesario = casilla.GetPreferredSize(Size.Empty).Width;   // cuadro, separación y texto, medidos por la propia casilla
                        Assert.IsTrue(necesario <= casilla.Width,
                            $"{estado}: «{casilla.Text}» necesita {necesario} px y tiene {casilla.Width}.");
                        CapturarSiSeSolicito(menu, "t186-" + estado);
                    }
                    Assert.AreEqual("Reporte", combo.AccessibilityObject.Name, "El selector de reporte se anuncia con su rótulo.");
                    Assert.AreEqual("Desde", InterfazGrupoA.ControlDe<DateTimePicker>(reportes, "dtpDesde").AccessibilityObject.Name);
                    Assert.AreEqual("Hasta", InterfazGrupoA.ControlDe<DateTimePicker>(reportes, "dtpHasta").AccessibilityObject.Name);
                    Assert.AreEqual(etiquetaFiltro.Text, filtro.AccessibilityObject.Name, "El filtro se anuncia con su rótulo visible.");
                }
            });
        }

        // CP-424: el actor y el administrador creado quedan identificados en la auditoría.
        [TestMethod("CP-424: Crear administrador desde la pantalla deja una auditoría")]
        public void CP424_AuditoriaDeAltaPrivilegiada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.ComoAdministrador();
                int actor = GestorSesion.Instance.UsuarioActual.Id;
                string mail = Fake.MailNuevo();
                using (var menu = new Visual.frmMenuAdministrador())
                {
                    InterfazGrupoA.Mostrar(menu);
                    var item = InterfazGrupoA.ControlDe<Button>(menu, "btnCrearAdministrador");
                    ClicReal(item.PointToScreen(new Point(item.Width / 2, item.Height / 2)));
                    Esperar(() => Application.OpenForms.OfType<Visual.frmCrearUsuario>().Any(f => f.Visible),
                        "No se abrió el alta de administrador.");
                    using (var alta = Application.OpenForms.OfType<Visual.frmCrearUsuario>().Single(f => f.Visible))
                    {
                        EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtmail"), mail);
                        EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtNombre"), "Caso");
                        EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtApellido"), "Auditoria");
                        EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "TxtPassword"), "ClaveSegura123");
                        EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "TxtConfirmpassword"), "ClaveSegura123");
                        var registrar = InterfazGrupoA.ControlDe<Button>(alta, "btnregistrarse");
                        ClicReal(registrar.PointToScreen(new Point(registrar.Width / 2, registrar.Height / 2)));
                        Esperar(() => menu.Visible, "El alta no volvió al panel.");
                    }
                    int creado = Fake.Escalar<int>("SELECT ID FROM Usuario WHERE Mail=@Mail AND TipoUsuario='Administrador'", "@Mail", mail);
                    Assert.IsTrue(creado > 0);
                    Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM Auditoria WHERE Accion='Crear administrador' " +
                        "AND UsuarioID=@Actor AND Entidad='Usuario' AND EntidadID=@Creado",
                        "@Actor", actor, "@Creado", creado));
                }
            });
        }

        // CP-430: un CUIT incorrecto se corrige dentro del diálogo sin crear una solicitud.
        [DataTestMethod]
        [DataRow("2012345678")]
        [DataRow("20123456786abc")]
        [DataRow("20123456780")]
        public void CP430_CuitInvalidoQuedaVisibleEnDialogo(string numero)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                using (var solicitud = new Visual.frmSolicitudOrganizador())
                {
                    InterfazGrupoA.Mostrar(menu);
                    Exception error = null;
                    solicitud.Shown += (s, e) => solicitud.BeginInvoke((Action)(() =>
                    {
                        try
                        {
                            InterfazGrupoA.PrepararRespaldo(solicitud, "solicitudOrganizadorWeb");
                            ActivarVentana(solicitud);
                            var cuit = InterfazGrupoA.ControlDe<TextBox>(solicitud, "cuit");
                            EscribirReal(InterfazGrupoA.ControlDe<TextBox>(solicitud, "responsable"), "Persona de prueba");
                            EscribirReal(InterfazGrupoA.ControlDe<TextBox>(solicitud, "local"), "Sala de prueba");
                            EscribirReal(InterfazGrupoA.ControlDe<TextBox>(solicitud, "direccion"), "Calle 123");
                            EscribirReal(InterfazGrupoA.ControlDe<TextBox>(solicitud, "telefono"), "3411234567");
                            // Adjunto preseleccionado para llegar a la validación del CUIT.
                            typeof(Visual.frmSolicitudOrganizador).GetField("nombreArchivo",
                                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(solicitud, "documentacion.png");
                            EscribirReal(cuit, numero);
                            PulsarBotonReal(solicitud.Controls.OfType<Button>().Single(b => b.Text == "Enviar solicitud"));
                            Application.DoEvents();
                            Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM SolicitudesOrganizador WHERE UsuarioID=@Id",
                                "@Id", cliente.Id));
                            var aviso = solicitud.Controls.Find("errorInline_cuit", true).OfType<Label>().SingleOrDefault();
                            Assert.IsTrue(solicitud.Visible && aviso?.Visible == true,
                                "Debe aparecer una explicación del CUIT dentro del diálogo abierto.");
                            Assert.IsTrue(cuit.Focused);
                            StringAssert.Contains(aviso.Text, "11 dígitos");
                            StringAssert.Contains(aviso.Text, "verificador");
                            Assert.IsTrue(aviso.Top >= cuit.Bottom && aviso.Left == cuit.Left);
                            Assert.IsTrue(TextRenderer.MeasureText(aviso.Text, aviso.Font).Width <= aviso.Width,
                                "El texto debe entrar completo en la fila.");
                            Assert.IsFalse(solicitud.Controls.Cast<Control>().Any(c => c != aviso && c.Visible &&
                                c.Bounds.IntersectsWith(aviso.Bounds)), "El aviso no debe tapar controles.");
                        }
                        catch (Exception ex) { error = ex; }
                        finally { solicitud.Close(); }
                    }));
                    solicitud.ShowDialog(menu);
                    if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
                }
            });
        }

        // CP-425: un QR rechazado deja el motivo, pero no el código ingresado.
        [TestMethod("CP-425: QR rechazado deja motivo en auditoría sin incluir el código")]
        public void CP425_AuditoriaDeQrRechazado()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 5);
                Fake.CambiarFechaEvento(evento.Id, DateTime.Now.AddMinutes(-1));
                const string codigo = "NO-ES-UN-QR";
                using (var ventana = new Visual.frmControlIngreso())
                {
                    InterfazGrupoA.Mostrar(ventana);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(ventana, "controlIngresoWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "No cargó Control de ingreso.");
                    ClicWebReal(panel, "#app input");
                    Esperar(() => Ejecutar(panel, "document.hasFocus() && document.activeElement.matches('#app input')") == "true",
                        "El clic debe enfocar el escaneo.");
                    foreach (char letra in codigo) EnviarTeclaReal((short)letra, unicode: true);
                    EnviarTeclaReal(0x0d);
                    Esperar(() => Ejecutar(panel, "!!document.querySelector('.resultado-rechazo')") == "true",
                        "El ingreso no mostró el rechazo.");
                    Assert.AreEqual(0, GestorIngresos.Instance.Contar(evento.Id));
                    string resultado = Fake.Escalar<string>("SELECT TOP (1) Resultado FROM Auditoria WHERE " +
                        "UsuarioID=@Actor AND EntidadID=@Id AND Accion='Control de ingreso' ORDER BY ID DESC",
                        "@Actor", organizador.Id, "@Id", evento.Id);
                    StringAssert.Contains(resultado, "Inexistente");
                    Assert.IsFalse(resultado.Contains(codigo));
                }
            });
        }

        // CP-426: el reenvío público no intenta iniciar sesión. Con un correo ya registrado (cambiado por JC el 10/12, T-201)
        // el alta se detiene con «Ya existe una cuenta con ese correo.», sin registrar un fallo ni pasar al paso del correo.
        [DataTestMethod]
        [DataRow(true, DisplayName = "CP-426: El alta con un correo registrado avisa sin registrar un fallo")]
        [DataRow(false, DisplayName = "CP-426: Reenviar en un alta nueva muestra la misma respuesta")]
        public void CP426_ReenvioPublicoUniforme(bool cuentaExistente)
        {
            InterfazGrupoA.EnSta(() =>
            {
                string mail = Fake.MailNuevo();
                if (cuentaExistente)
                {
                    var existente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.Ejecutar("UPDATE Usuario SET CorreoVerificado=1 WHERE ID=@Id", "@Id", existente.Id);
                    mail = existente.Mail;
                }
                using (var alta = new Visual.frmCrearUsuario())
                {
                    InterfazGrupoA.Mostrar(alta);
                    ActivarVentana(alta);
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(alta, "altaCuentaWeb");
                    Esperar(() => web.Visible && web.Preparado && GetForegroundWindow() == alta.Handle,
                        "El alta debe quedar lista en el primer plano.");
                    web.SimularFallaPosteriorALaCarga();
                    var registrar = InterfazGrupoA.ControlDe<Button>(alta, "btnregistrarse");
                    Esperar(() => registrar.Visible, "No se abrió el respaldo de alta.");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtNombre"), "Acceso");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtApellido"), "Uniforme");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "txtmail"), mail);
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "TxtPassword"), "OtraClave123");
                    EscribirReal(InterfazGrupoA.ControlDe<TextBox>(alta, "TxtConfirmpassword"), "OtraClave123");
                    ClicReal(registrar.PointToScreen(new Point(registrar.Width / 2, registrar.Height / 2)));
                    if (cuentaExistente)
                    {
                        Esperar(() => Descendientes(alta).Any(c => c.Visible && c.Text.Contains("Ya existe una cuenta con ese correo.")),
                            "El alta con un correo registrado debe avisarlo.");
                        Assert.IsFalse(Descendientes(alta).Any(c => c.Name == "btnReenviarCorreo" && c.Visible), "No pasa al paso del correo.");
                        Assert.AreEqual(0, Fake.Escalar<int>("SELECT IntentosFallidos FROM Usuario WHERE Mail=@Mail", "@Mail", mail));
                        Assert.IsFalse(GestorSesion.Instance.HaySesion, "El alta repetida no inicia sesión.");
                        return;
                    }
                    Esperar(() => Descendientes(alta).Any(c => c.Name == "btnReenviarCorreo" && c.Visible),
                        "El alta no llegó al paso de correo.");
                    var reenviar = InterfazGrupoA.ControlDe<Button>(alta, "btnReenviarCorreo");
                    var espera = Stopwatch.StartNew();
                    while (espera.Elapsed < TimeSpan.FromSeconds(35) && !reenviar.Enabled)
                    {
                        Application.DoEvents();
                        Thread.Sleep(100);
                    }
                    Assert.IsTrue(reenviar.Enabled, "No terminó la espera de reenvío.");
                    ActivarVentana(alta);
                    ClicReal(reenviar.PointToScreen(new Point(reenviar.Width / 2, reenviar.Height / 2)));
                    var estado = InterfazGrupoA.ControlDe<Label>(alta, "estadoVerificacion");
                    Esperar(() => estado.Text.Length > 0, "El reenvío no respondió.");
                    Assert.AreEqual(0, Fake.Escalar<int>("SELECT IntentosFallidos FROM Usuario WHERE Mail=@Mail", "@Mail", mail));
                    Assert.IsFalse(GestorSesion.Instance.HaySesion, "Un reenvío público no inicia sesión.");
                    Assert.AreEqual("Si la cuenta está pendiente de verificación, vas a recibir un código.", estado.Text);
                }
            });
        }

        // CP-429: Tab atraviesa en ambos sentidos el navegador, los controles nativos y el lateral.
        [DataTestMethod]
        [DataRow("suscripcionWeb")]
        [DataRow("historialWeb")]
        [DataRow("cambioContrasenaWeb")]
        [DataRow("catalogoWeb")]
        [DataRow("fichaEventoWeb")]
        [DataRow("resumenCompraWeb")]
        [DataRow("pagoWeb")]
        [DataRow("confirmacionWeb")]
        [DataRow("altaCuentaWeb")]
        [DataRow("reporteWeb")]
        [DataRow("panelAdministradorWeb")]
        public void CP429_RecorridoEntreWebYLateral(string nombre)
        {
            InterfazGrupoA.EnSta(() =>
            {
                bool administrador = nombre == "reporteWeb" || nombre == "panelAdministradorWeb";
                var cliente = administrador ? null : Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                if (administrador) Fake.ComoAdministrador(); else Fake.ComoCliente(cliente);
                using (Form menu = administrador ? (Form)new Visual.frmMenuAdministrador()
                    : new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(menu);
                    ActivarVentana(menu);
                    if (nombre == "reporteWeb") PulsarBotonReal(InterfazGrupoA.ControlDe<Button>(menu, "btnReportesGlobales"));
                    if (menu is Visual.frmMenuCliente cuenta)
                    {
                        int id = cliente.Id;
                        var evento = Fake.EventoPublicado(1000m, 50);
                        switch (nombre)
                        {
                            case "suscripcionWeb":
                                cuenta.AbrirDesdeMenu(new Visual.frmSuscripcion { IDUsuario = id });
                                break;
                            case "historialWeb":
                                Fake.CompraConfirmada(cliente, evento, 1, false);
                                cuenta.AbrirDesdeMenu(new Visual.frmHistorialCliente { IDUsuario = id });
                                break;
                            case "cambioContrasenaWeb":
                                cuenta.AbrirDesdeMenu(new Visual.frmCambiarContraseña { CorreoInicial = cliente.Mail });
                                break;
                            case "catalogoWeb":
                            case "fichaEventoWeb":
                                var catalogo = new Visual.frmEventosCliente { IDUsuario = id };
                                cuenta.AbrirDesdeMenu(catalogo);
                                if (nombre == "fichaEventoWeb") catalogo.ElegirEvento(evento);
                                break;
                            case "resumenCompraWeb":
                                cuenta.AbrirDesdeMenu(new Visual.FrmCompraCliente { IDUsuario = id, IDEvento = evento.Id });
                                break;
                            case "pagoWeb":
                                var compra = GestorCompras.Instance.Iniciar(Fake.Paquete(evento, 1, false), cliente);
                                cuenta.NavegarDesdePantalla(new Visual.frmPago { Compra = compra });
                                break;
                            case "confirmacionWeb":
                                var confirmada = Fake.CompraConfirmada(cliente, evento, 1, false);
                                cuenta.NavegarDesdePantalla(new Visual.frmConfirmacion { Compra = confirmada });
                                break;
                            case "altaCuentaWeb":
                                Fake.Ejecutar("UPDATE Usuario SET CorreoVerificado=0 WHERE ID=@Id", "@Id", id);
                                cuenta.IniciarVerificacionCorreo();
                                break;
                        }
                    }
                    var lateral = InterfazGrupoA.ControlDe<Panel>(menu, "navegacionLateral");
                    Visual.Web.PanelWeb web = null;
                    Esperar(() => (web = Descendientes(menu).OfType<Visual.Web.PanelWeb>()
                        .FirstOrDefault(p => p.Name == nombre && p.Visible && p.Preparado)) != null, "No cargó " + nombre);
                    ActivarVentana(menu);
                    Esperar(() => GetForegroundWindow() == menu.Handle, "El menú no quedó en primer plano.");
                    bool EnWeb() => Ejecutar(web,
                        "document.hasFocus() && document.activeElement.tabIndex >= 0 && !!document.activeElement.getClientRects().length") == "true";
                    void Recorrer(bool inverso, Func<bool> destino, string mensaje)
                    {
                        for (int i = 0; i < 55; i++)
                        {
                            EnviarTeclaReal(0x09, shift: inverso);
                            Application.DoEvents();
                            Thread.Sleep(15);
                            Application.DoEvents();
                            if (destino()) return;
                        }
                        Assert.Fail(nombre + ": " + mensaje);
                    }
                    if (!EnWeb()) Recorrer(false, EnWeb, "Tab debe entrar desde el menú.");
                    Recorrer(false, () => lateral.ContainsFocus, "Tab desde la vista debe alcanzar el lateral.");
                    Recorrer(false, EnWeb, "Tab desde el lateral debe volver al navegador.");
                    Recorrer(true, () => lateral.ContainsFocus, "Shift+Tab desde la vista debe alcanzar el lateral.");
                    Recorrer(true, EnWeb, "Shift+Tab desde el lateral debe volver al navegador.");
                    Ejecutar(web, "addEventListener('keydown',e=>{if(e.key==='Escape'&&e.isTrusted)window.escapeReal=true},true)");
                    EnviarTeclaReal(0x1b);
                    Esperar(() => web.IsDisposed || !web.Visible || !menu.Visible ||
                        Ejecutar(web, "window.escapeReal === true") == "true", "Escape debe llegar a la vista o ejecutar su salida.");
                    if (nombre == "pagoWeb")
                        Esperar(() => Fake.Escalar<int>(
                            "SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@Id AND Estado='Pendiente' AND ReservaVence IS NULL",
                            "@Id", cliente.Id) == 1, "Escape en Pago libera el cupo.");
                }
            });
        }

        private static void PulsarBotonReal(Button boton) =>
            ClicReal(boton.PointToScreen(new Point(boton.Width / 2, boton.Height / 2)));

        // CP-435: el título web comienza cerca de la barra sin la reserva del modo nativo.
        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void CP435_GestionWebSinHuecoInicial(bool ingreso)
        {
            InterfazGrupoA.EnSta(() =>
            {
                var organizador = Fake.PropietarioSinLocales();
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 10);
                Fake.CambiarFechaEvento(evento.Id, DateTime.Now.AddMinutes(-1));
                Fake.ComoOrganizador(organizador);
                using (var menu = new Visual.frmMenuPropietario { IDUsuario = organizador.Id })
                using (Form ventana = ingreso ? (Form)new Visual.frmControlIngreso { Retorno = menu }
                    : new Visual.frmMisLocales { IDUsuario = organizador.Id, Retorno = menu })
                {
                    InterfazGrupoA.Mostrar(menu);
                    InterfazGrupoA.Mostrar(ventana);
                    menu.Hide();
                    ActivarVentana(ventana);
                    var web = Descendientes(ventana).OfType<Visual.Web.PanelWeb>().Single();
                    Esperar(() => web.Visible && web.Preparado, "No cargó la vista web.");
                    CapturarSiSeSolicito(ventana);
                    var barra = ventana.Controls.OfType<Visual.Componentes.BarraSuperior>().Single();
                    double huecoTitulo = double.Parse(Ejecutar(web, "document.querySelector('#app h2').getBoundingClientRect().top"),
                        System.Globalization.CultureInfo.InvariantCulture) * ventana.DeviceDpi / 96d;
                    int hueco = web.Top - barra.Bottom + (int)Math.Ceiling(huecoTitulo);
                    Assert.IsTrue(hueco >= 0 && hueco <= Visual.Disposicion.Pixeles(ventana, 40),
                        "El título real queda demasiado separado de la barra: " + hueco + " px.");
                    EnviarTeclaReal(0x1b);
                    Esperar(() => !ventana.Visible && menu.Visible, "Escape debe volver al Organizador.");
                }
            });
        }

        // CP-369 - RF-06/RN-30: ayuda de pago y formato MM/AA presentados coinciden con lo que valida Negocio.
        [TestMethod("CP-369: Pago explica los datos de prueba e inserta la barra del vencimiento")]
        public void CP369_AyudaYFormatoDePago()
        {
            using (var pago = new Visual.frmPago())
            {
                var vencimiento = InterfazGrupoA.ControlDe<TextBox>(pago, "txtVencimiento");
                vencimiento.Text = "1229";
                Assert.AreEqual("12/29", vencimiento.Text);
                StringAssert.Contains(InterfazGrupoA.ControlDe<Label>(pago, "ayudaDatosPruebaPago").Text, "13 a 19 dígitos");
                StringAssert.Contains(InterfazGrupoA.ControlDe<Label>(pago, "ayudaDatosPruebaPago").Text, "0000 simula rechazo");
                StringAssert.Contains(InterfazGrupoA.ControlDe<Label>(pago, "lblSeguro").Text, "Prototipo");
            }
        }

        // CP-382 — T-47: Escape del diálogo web no sale de Mi suscripción.
        [TestMethod("CP-382: Escape cierra solo la confirmación de suscripción")]
        public void CP382_EscapeDeSuscripcionNoNavegaAInicio()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var form = new Visual.frmSuscripcion { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "suscripcionWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La suscripción debe cargar en WebView2.");
                    Ejecutar(panel, "document.querySelector('#contratar').click();true");
                    Assert.AreEqual("true", Ejecutar(panel, "document.querySelector('#confirmacion').open"),
                        "Contratar debe abrir el diálogo web.");
                    Ejecutar(panel, "document.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape',bubbles:true,cancelable:true}));true");
                    Esperar(() => Ejecutar(panel, "!document.querySelector('#confirmacion').open") == "true",
                        "Escape debe cerrar el diálogo.");
                    Assert.IsTrue(form.Visible, "Escape no debe disparar la navegación de la pantalla de suscripción.");
                    Assert.IsFalse(Application.OpenForms.OfType<Visual.frmMenuCliente>().Any(f => f.Visible),
                        "Escape del modal no debe abrir ni volver a Inicio.");
                }
            });
        }

        // CP-387 — T-51: Enter en una confirmación destructiva no activa la acción.
        [TestMethod("CP-387: Enter cancela el diálogo de baja sin cancelar la suscripción")]
        public void CP387_EnterNoConfirmaCancelacionSuscripcion()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var form = new Visual.frmSuscripcion { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "suscripcionWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La suscripción debe cargar en WebView2.");
                    Ejecutar(panel,
                        "window.__mensajes=[]; EventAuraPuente.enviar=m=>window.__mensajes.push(m); " +
                        "document.querySelector('#cancelar').classList.remove('oculto'); " +
                        "document.querySelector('#cancelar').click(); " +
                        "({foco:document.activeElement.id, abierto:document.querySelector('#confirmacion').open})");
                    Assert.AreEqual("volver-confirmacion", Newtonsoft.Json.JsonConvert.DeserializeObject<string>(Ejecutar(panel, "document.activeElement.id")),
                        "El foco inicial debe quedar en Volver.");
                    Ejecutar(panel,
                        "document.activeElement.dispatchEvent(new KeyboardEvent('keydown',{key:'Enter',bubbles:true,cancelable:true}));true");
                    Esperar(() => Ejecutar(panel, "!document.querySelector('#confirmacion').open") == "true",
                        "Enter debe cerrar con Volver, sin confirmar la baja.");
                    Assert.AreEqual("0", Ejecutar(panel, "window.__mensajes.length"),
                        "Enter nunca debe enviar cancelarConfirmado al negocio.");
                }
            });
        }

        // CP-390 — El motor WebView2 y el primer plano de carga se comparten entre pantallas.
        [TestMethod("CP-390: Las vistas web comparten entorno y registran su carga")]
        public void CP390_EntornoWebCompartidoYCargaRegistrada()
        {
            InterfazGrupoA.EnSta(() =>
            {
                object entornoBienvenida;
                object motorBienvenida;
                using (var bienvenida = new Visual.frmBienvenida())
                {
                    InterfazGrupoA.Mostrar(bienvenida);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(bienvenida, "bienvenidaWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Bienvenida debe mostrar el contenido después del primer pintado.");
                    entornoBienvenida = EntornoDelPanel(panel);
                    motorBienvenida = MotorDelPanel(panel);
                    Assert.AreEqual(Visual.Tema.Fondo, panel.BackColor, "El marco nativo debe usar el fondo del sistema visual.");
                }
                var pool = typeof(Visual.Web.PanelWebMotor).GetField("motoresEnEspera", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null) as System.Collections.ICollection;
                TestContext?.WriteLine("Controladores en pool después de Bienvenida: {0}.", pool?.Count ?? 0);

                using (var acceso = new Visual.frmInicio())
                {
                    InterfazGrupoA.Mostrar(acceso);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(acceso, "accesoWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Acceso debe mostrar su contenido sin fondo negro.");
                    Assert.AreSame(entornoBienvenida, EntornoDelPanel(panel), "Bienvenida y Acceso deben usar el mismo CoreWebView2Environment.");
                    Assert.AreSame(motorBienvenida, MotorDelPanel(panel), "Acceso debe reutilizar el controlador WebView2 de Bienvenida.");
                }

                string registro = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EventAura", "errores.log");
                string[] lineas = File.Exists(registro) ? File.ReadAllLines(registro) : new string[0];
                string lineaBienvenida = lineas.LastOrDefault(l => l.Contains("[carga] pantalla=bienvenida ms="));
                Assert.IsNotNull(lineaBienvenida,
                    "La primera vista debe registrar su tiempo de carga en errores.log.");
                string lineaAcceso = lineas.LastOrDefault(l => l.Contains("[carga] pantalla=acceso ms="));
                Assert.IsNotNull(lineaAcceso,
                    "Cada vista debe registrar su tiempo de carga en errores.log.");
                int Ms(string linea) => int.Parse(System.Text.RegularExpressions.Regex.Match(linea, "ms=(\\d+)").Groups[1].Value);
                TestContext?.WriteLine("Carga medida: bienvenida={0} ms; acceso con entorno y motor reutilizados={1} ms.", Ms(lineaBienvenida), Ms(lineaAcceso));
                Assert.IsTrue(Ms(lineaAcceso) > 0, "La carga de Acceso debe quedar medida en el registro.");
            });
        }

        private static object EntornoDelPanel(Visual.Web.PanelWeb panel)
        {
            return typeof(Visual.Web.PanelWebMotor).GetField("entorno", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        }

        private static object MotorDelPanel(Visual.Web.PanelWeb panel)
        {
            return typeof(Visual.Web.PanelWeb).GetField("motor", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(panel);
        }

        // CP-474 — T-182, RN-46: un cambio de la página bajo el puntero quieto no cuenta como actividad; mover el puntero sí.
        [TestMethod("CP-474: La sesión inactiva no se renueva cuando la vista cambia sola bajo el puntero")]
        public void CP474_CambioDeVistaNoRenuevaLaSesion()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe cargar la vista web.");
                    Esperar(() => { ActivarVentana(historial); return GetForegroundWindow() == historial.Handle; }, "Mis entradas debe estar en primer plano.");
                    Point centro = panel.PointToScreen(new Point(panel.Width / 2, panel.Height / 2));
                    Assert.IsTrue(SetCursorPos(centro.X, centro.Y));
                    for (int i = 0; i < 20; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                    DateTime antes = DateTime.Now.AddMinutes(-10);
                    GestorSesion.Instance.RegistrarActividad(antes);
                    Ejecutar(panel, "document.body.insertAdjacentHTML('afterbegin','<div id=\"tapa-t182\" style=\"position:fixed;inset:0;background:#fff;z-index:9\"></div>');" +
                        "setTimeout(()=>document.getElementById('tapa-t182').style.background='#eee',300);true");
                    for (int i = 0; i < 40; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                    Assert.AreEqual(antes, GestorSesion.Instance.UltimaActividadEl,
                        "Un cambio de la página bajo el puntero quieto no es actividad del usuario: no puede renovar la sesión.");
                    // Como cuando vence la reserva y la vista vuelve sola: otra vista web aparece debajo del puntero quieto.
                    using (var otra = new Visual.frmHistorialCliente { IDUsuario = cliente.Id, StartPosition = FormStartPosition.Manual })
                    {
                        otra.Location = historial.Location;
                        otra.Size = historial.Size;
                        InterfazGrupoA.Mostrar(otra);
                        var otroPanel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(otra, "historialWeb");
                        Esperar(() => otroPanel.Preparado && otroPanel.Visible, "La vista nueva debe cargar.");
                        for (int i = 0; i < 40; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                        Assert.AreEqual(antes, GestorSesion.Instance.UltimaActividadEl,
                            "Una vista que aparece sola debajo del puntero quieto no es actividad del usuario: no puede renovar la sesión.");
                        Point otroCentro = otroPanel.PointToScreen(new Point(otroPanel.Width / 2, otroPanel.Height / 2));
                        Assert.AreEqual(centro, otroCentro, "La vista nueva tiene que quedar debajo del puntero.");
                        MoverReal(40, 20);
                        Esperar(() => GestorSesion.Instance.UltimaActividadEl > DateTime.Now.AddMinutes(-1),
                            "Mover el puntero de verdad sobre la vista nueva sí es actividad.");
                    }
                    GestorSesion.Instance.RegistrarActividad(antes);
                    MoverReal(-30, -10);
                    Esperar(() => GestorSesion.Instance.UltimaActividadEl > DateTime.Now.AddMinutes(-1),
                        "Mover el puntero de verdad sí es actividad.");
                }
            });
        }

        // CP-475 — T-182, RN-46: la vista ya usada que reaparece sola bajo el puntero quieto (en otro lugar que la última
        // vez) no renueva la sesión; mover el mouse de verdad (SendInput) sí.
        [TestMethod("CP-475: La vista ya usada que reaparece sola no renueva la sesión; el mouse real sí")]
        public void CP475_VistaUsadaQueReapareceNoRenuevaLaSesion()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe cargar la vista web.");
                    Esperar(() => { ActivarVentana(historial); return GetForegroundWindow() == historial.Handle; }, "Mis entradas debe estar en primer plano.");
                    Point centro = panel.PointToScreen(new Point(panel.Width / 2, panel.Height / 2));
                    Assert.IsTrue(SetCursorPos(centro.X, centro.Y));
                    // La persona usa la vista: el documento anota dónde estaba el puntero.
                    MoverReal(30, 15);
                    Esperar(() => GestorSesion.Instance.UltimaActividadEl > DateTime.Now.AddSeconds(-5),
                        "Mover el mouse de verdad sobre la vista es actividad.");
                    // Se va a otra pantalla (como el Pago) y mueve el puntero a otro lugar; después deja de tocar todo.
                    // T-204: desde la actualización de Windows del 11/12 solo el proceso que tiene el primer plano puede mover el
                    // puntero. La otra pantalla es una ventana propia en el mismo lugar, que la prueba trae al frente y espera
                    // tener antes de moverlo. La exigencia no cambia: la vista vuelve con el puntero en otro lugar.
                    using (var otraPantalla = new Form { StartPosition = FormStartPosition.Manual, Bounds = historial.Bounds, Text = "Pago (prueba)" })
                    {
                        historial.Hide();
                        InterfazGrupoA.Mostrar(otraPantalla);
                        Esperar(() => { ActivarVentana(otraPantalla); return GetForegroundWindow() == otraPantalla.Handle; },
                            "La otra pantalla debe tener el primer plano antes de mover el puntero.");
                        Assert.IsTrue(SetCursorPos(centro.X - 60, centro.Y - 40));
                        for (int i = 0; i < 20; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                        otraPantalla.Hide();
                    }
                    for (int i = 0; i < 40; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                    DateTime antes = DateTime.Now.AddMinutes(-10);
                    GestorSesion.Instance.RegistrarActividad(antes);
                    // Vence la reserva y la misma vista vuelve sola debajo del puntero quieto.
                    historial.Show();
                    Esperar(() => { ActivarVentana(historial); return GetForegroundWindow() == historial.Handle; }, "Mis entradas debe volver al frente.");
                    for (int i = 0; i < 60; i++) { Application.DoEvents(); System.Threading.Thread.Sleep(50); }
                    Assert.AreEqual(antes, GestorSesion.Instance.UltimaActividadEl,
                        "La vista ya usada que reaparece sola bajo el puntero quieto no es actividad: no puede renovar la sesión.");
                    MoverReal(-25, 10);
                    Esperar(() => GestorSesion.Instance.UltimaActividadEl > DateTime.Now.AddMinutes(-1),
                        "Mover el mouse de verdad sobre la vista que volvió sí es actividad.");
                }
            });
        }

        // CP-490 — RF-12 (JC-pulido, 11/12): «Mis entradas» de una cuenta sin compras muestra un solo estado vacío con su
        // invitación («Ver eventos») y «Volver»; no repite avisos ni ofrece «Devolver» ni «Elegí un pedido».
        [TestMethod("CP-490: Mis entradas sin compras muestra un solo estado vacío con su invitación")]
        public void CP490_MisEntradasVacioSinRepetir()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM Compras WHERE ID_Usuario=@U", "@U", cliente.Id));
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe cargar la vista web.");
                    Esperar(() => Ejecutar(panel, "!!document.querySelector('#app')&&document.querySelector('#app').textContent.includes('Todavía no compraste')") == "true",
                        "Debe verse el estado vacío.");
                    string texto = Ejecutar(panel, "document.querySelector('#app').innerText");
                    Assert.IsFalse(texto.Contains("Elegí un pedido"), "No hay pedidos para elegir: " + texto);
                    Assert.IsFalse(texto.Contains("Todavía no tenés compras"), "El estado vacío no se repite: " + texto);
                    Assert.AreEqual("false", Ejecutar(panel, "!!document.getElementById('devolver-entradas')"), "Sin compras no se ofrece Devolver.");
                    Assert.AreEqual("true", Ejecutar(panel, "[...document.querySelectorAll('#app button')].some(b=>b.textContent.trim()==='Ver eventos')"));
                    Assert.AreEqual("true", Ejecutar(panel, "[...document.querySelectorAll('#app button')].some(b=>b.textContent.trim()==='Volver')"));
                }
            });
        }

        // CP-484 — T-200, RF-15, RN-44: con correo real, la recuperación de punta a punta por la pantalla: el código sale por
        // SMTP a la dirección de la cuenta, se escribe con el teclado y cambia la contraseña en SQL.
        [TestMethod("CP-484: La recuperación envía el código por SMTP y con él cambia la contraseña")]
        public void CP484_RecuperacionPorSmtpDePuntaAPunta()
        {
            var emisorAnterior = SeleccionEnviadorCodigos.Actual;
            try
            {
                InterfazGrupoA.EnSta(() =>
                {
                    Fake.Limpiar();
                    var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    string hashAntes = Fake.Escalar<string>("SELECT Contraseña FROM Usuario WHERE ID=@Id", "@Id", cliente.Id);
                    using (var servidor = new PruebasCorreoSmtp.ServidorSmtpFalso())
                    using (var recuperacion = new Visual.frmCambiarContraseña(true))
                    {
                        PruebasCorreoSmtp.ConfigurarSmtp(servidor.Puerto);
                        InterfazGrupoA.Mostrar(recuperacion);
                        var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(recuperacion, "recuperacionWeb");
                        Esperar(() => panel.Preparado && panel.Visible, "La recuperación debe mostrar su vista web.");
                        Esperar(() => { ActivarVentana(recuperacion); return GetForegroundWindow() == recuperacion.Handle; }, "La recuperación debe estar al frente.");
                        ClicWebReal(panel, "#mail");
                        foreach (char letra in cliente.Mail.ToUpperInvariant()) EnviarTeclaReal((short)letra, unicode: true);
                        ClicWebReal(panel, "#enviar");
                        Esperar(() => Ejecutar(panel, "!document.querySelector('[data-paso=codigo]').classList.contains('oculto')") == "true",
                            "Después de pedir el código, la pantalla pasa al paso del código.");
                        string dialogo = servidor.Esperar();
                        StringAssert.Contains(dialogo, "RCPT TO:<" + cliente.Mail + ">", "El código va a la dirección de la cuenta.");
                        var codigo = System.Text.RegularExpressions.Regex.Match(servidor.Datos.Replace("=\r\n", ""), @"C=C3=B3digo: ([0-9]{6})=0D=0A");
                        Assert.IsTrue(codigo.Success, "El correo de recuperación trae el código.");
                        Assert.AreEqual(1, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID=@Id AND Proposito='Recuperacion'", "@Id", cliente.Id));
                        ClicWebReal(panel, "#codigo");
                        foreach (char letra in codigo.Groups[1].Value) EnviarTeclaReal((short)letra, unicode: true);
                        ClicWebReal(panel, "#contrasena");
                        foreach (char letra in "Nueva2026Segura") EnviarTeclaReal((short)letra, unicode: true);
                        ClicWebReal(panel, "#confirmar");
                        foreach (char letra in "Nueva2026Segura") EnviarTeclaReal((short)letra, unicode: true);
                        ClicWebReal(panel, "#restablecer");
                        Esperar(() => Fake.Escalar<string>("SELECT Contraseña FROM Usuario WHERE ID=@Id", "@Id", cliente.Id) != hashAntes,
                            "Con el código recibido por correo, la contraseña cambia en SQL.");
                        GestorSesion.Instance.Cerrar();
                        Assert.IsNotNull(GestorUsuarios.Instance.Autenticar(cliente.Mail, "Nueva2026Segura"));
                    }
                });
            }
            finally
            {
                foreach (string variable in new[] { "EVENTAURA_SMTP_HOST", "EVENTAURA_SMTP_PORT", "EVENTAURA_SMTP_USER", "EVENTAURA_SMTP_PASSWORD", "EVENTAURA_SMTP_FROM", "EVENTAURA_SMTP_SSL" })
                    Environment.SetEnvironmentVariable(variable, null);
                SeleccionEnviadorCodigos.Actual = emisorAnterior;
            }
        }

        // CP-478 — RF-01, RN-44: sin servidor de correo, la recuperación avisa junto al correo, sigue abierta y deja reintentar.
        [TestMethod("CP-478: Sin servidor SMTP la recuperación avisa junto al correo y la pantalla sigue viva")]
        public void CP478_RecuperacionSinServidorAvisaYSigueViva()
        {
            var emisorAnterior = SeleccionEnviadorCodigos.Actual;
            try
            {
                InterfazGrupoA.EnSta(() =>
                {
                    Fake.Limpiar();
                    var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    PruebasCorreoSmtp.ConfigurarSmtp(PruebasCorreoSmtp.PuertoSinServidor());
                    using (var recuperacion = new Visual.frmCambiarContraseña(true))
                    {
                        InterfazGrupoA.Mostrar(recuperacion);
                        var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(recuperacion, "recuperacionWeb");
                        Esperar(() => panel.Preparado && panel.Visible, "La recuperación debe mostrar su vista web.");
                        Esperar(() => { ActivarVentana(recuperacion); return GetForegroundWindow() == recuperacion.Handle; }, "La recuperación debe estar al frente.");
                        StringAssert.Contains(Ejecutar(panel, "document.body.innerText"), "los códigos llegan a tu correo",
                            "Con correo real, la pantalla no habla de un canal simulado.");
                        ClicWebReal(panel, "#mail");
                        foreach (char letra in cliente.Mail) EnviarTeclaReal((short)letra, unicode: true);
                        Esperar(() => Ejecutar(panel, "document.getElementById('mail').value") == Newtonsoft.Json.JsonConvert.SerializeObject(cliente.Mail),
                            "El correo se escribe con el teclado.");
                        ClicWebReal(panel, "#enviar");
                        Esperar(() => Ejecutar(panel, "document.getElementById('estado-mail').textContent") ==
                            Newtonsoft.Json.JsonConvert.SerializeObject("No pudimos enviar el correo. Revisá tu conexión y reintentá."),
                            "El aviso de envío fallido aparece junto al correo.");
                        Assert.AreEqual("false", Ejecutar(panel, "document.querySelector('[data-paso=mail]').classList.contains('oculto')"),
                            "Sigue en el paso del correo para reintentar.");
                        Assert.AreEqual("false", Ejecutar(panel, "document.getElementById('enviar').disabled"), "Se puede reintentar.");
                        Assert.IsFalse(recuperacion.IsDisposed, "La pantalla sigue abierta.");
                        Assert.IsTrue(recuperacion.Visible && panel.Visible, "La aplicación sigue viva y la vista web no cae al respaldo.");
                        Assert.AreEqual(0, Fake.Escalar<int>("SELECT COUNT(*) FROM CodigosCorreo WHERE UsuarioID = @ID", "@ID", cliente.Id),
                            "Un envío fallido no guarda código.");
                    }
                });
            }
            finally
            {
                foreach (string variable in new[] { "EVENTAURA_SMTP_HOST", "EVENTAURA_SMTP_PORT", "EVENTAURA_SMTP_USER", "EVENTAURA_SMTP_PASSWORD", "EVENTAURA_SMTP_FROM", "EVENTAURA_SMTP_SSL" })
                    Environment.SetEnvironmentVariable(variable, null);
                SeleccionEnviadorCodigos.Actual = emisorAnterior;
            }
        }

        // Movimiento relativo del mouse con SendInput (MOUSEEVENTF_MOVE), sobre la ventana de EventAura al frente.
        private static void MoverReal(int dx, int dy)
        {
            ExigirVentanaEventAura();
            int size = IntPtr.Size == 8 ? 40 : 28;
            int union = IntPtr.Size == 8 ? 8 : 4;
            IntPtr entrada = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.Copy(new byte[size], 0, entrada, size);
                Marshal.WriteInt32(entrada, 0, 0); // INPUT_MOUSE
                Marshal.WriteInt32(entrada, union, dx);
                Marshal.WriteInt32(entrada, union + 4, dy);
                Marshal.WriteInt32(entrada, union + 12, 1); // MOUSEEVENTF_MOVE
                ExigirVentanaEventAura();
                Assert.AreEqual(1u, SendInput(1, entrada, size));
            }
            finally { Marshal.FreeHGlobal(entrada); }
        }

        // CP-471 — T-187, RN-54: rechazar sin motivo muestra el error como error, junto al campo, sin tapar nada.
        [TestMethod("CP-471: Rechazar sin motivo marca el campo con un error que no tapa el título")]
        public void CP471_RechazoSinMotivoMarcaElCampo()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                Fake.CambiarEstadoDeEvento(evento.Id, GestorEventos.EstadoEnRevision);
                Fake.ComoAdministrador();
                using (var form = new Visual.frmRevisarEventos())
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "revisionEventosWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La revisión debe cargar la vista web.");
                    Esperar(() => { ActivarVentana(form); return GetForegroundWindow() == form.Handle; }, "La revisión debe estar en primer plano.");
                    Esperar(() => Ejecutar(panel, "!!document.querySelector('.grilla .tarjeta')") == "true", "Debe listar el evento en revisión.");
                    ClicWebReal(panel, ".grilla .tarjeta");
                    Esperar(() => Ejecutar(panel, "!document.querySelector('#accion-revision-rechazar').disabled") == "true",
                        "Al elegir el evento, Rechazar debe habilitarse.");
                    ClicWebReal(panel, "#accion-revision-rechazar");
                    Esperar(() => Ejecutar(panel, "(document.querySelector('#error-motivo-revision')||{}).textContent||''") ==
                        "\"Escribí el motivo del rechazo.\"", "El error del motivo debe aparecer junto al campo.");
                    Application.DoEvents();
                    Assert.IsFalse(form.Controls.Cast<Control>().Any(c => c.Name == "avisoSistema" && c.Visible),
                        "El error no debe salir como aviso flotante, que tapa el título del evento.");
                    Assert.AreEqual("true", Ejecutar(panel,
                        "(()=>{const e=document.querySelector('#error-motivo-revision'),m=document.querySelector('#motivo-revision')," +
                        "t=document.querySelector('.detalleRevision h3'),b=document.querySelector('.accionesRevision');" +
                        "const r=x=>x.getBoundingClientRect(),se=(a,c)=>a.left<c.right&&c.left<a.right&&a.top<c.bottom&&c.top<a.bottom;" +
                        "const re=r(e);return m.getAttribute('aria-invalid')==='true'&&document.activeElement===m&&" +
                        "(()=>{const x=document.createElement('span');x.style.color='var(--error-texto)';document.body.append(x);const c=getComputedStyle(x).color;x.remove();return c!=='rgb(0, 0, 0)'&&getComputedStyle(e).color===c})()&&" +
                        "re.top>=r(m).bottom-1&&!se(re,r(t))&&!se(re,r(b))&&re.bottom<=innerHeight})()"),
                        "El error debe verse con el color de error, debajo del campo, con el foco en el motivo y sin tapar título ni acciones.");
                    CapturarSiSeSolicito(form, "t187-error-motivo");
                    Assert.AreEqual(GestorEventos.EstadoEnRevision, Fake.Escalar<string>("SELECT Estado FROM Eventos WHERE ID=@Id", "@Id", evento.Id),
                        "Sin motivo, el evento sigue en revisión.");
                }
            });
        }

        // CP-493 — T-206, RF-13: después de «Aprobar y publicar» con la vista web, ningún control nativo del respaldo vuelve
        // a verse (la lista de eventos asomaba en el margen izquierdo, paso 7:30 del guion). El evento queda Publicado en SQL.
        [TestMethod("CP-493: Aprobar en Eventos en revisión no deja asomar la lista nativa del respaldo")]
        public void CP493_AprobarNoDejaAsomarElRespaldo()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var primero = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                var segundo = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                Fake.CambiarEstadoDeEvento(primero.Id, GestorEventos.EstadoEnRevision);
                Fake.CambiarEstadoDeEvento(segundo.Id, GestorEventos.EstadoEnRevision);
                Fake.ComoAdministrador();
                using (var form = new Visual.frmRevisarEventos())
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "revisionEventosWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La revisión debe cargar la vista web.");
                    Esperar(() => { ActivarVentana(form); return GetForegroundWindow() == form.Handle; }, "La revisión debe estar en primer plano.");
                    Esperar(() => Ejecutar(panel, "document.querySelectorAll('.grilla .tarjeta').length") == "2", "Debe listar los dos eventos en revisión.");
                    Func<string> asomados = () => string.Join(", ", Descendientes(form)
                        .Where(c => c.Visible && c != panel && !EsAncestroDe(c, panel) && !EsAncestroDe(panel, c) && c.Top >= panel.Top && c.Parent == form)
                        .Select(c => c.Name + " " + c.Bounds));
                    Assert.AreEqual("", asomados(), "Antes de aprobar, el respaldo nativo no se ve.");
                    ClicWebReal(panel, ".grilla .tarjeta");
                    Esperar(() => Ejecutar(panel, "!document.querySelector('#accion-revision-aprobar').disabled") == "true", "Aprobar debe habilitarse.");
                    ClicWebReal(panel, "#accion-revision-aprobar");
                    Esperar(() => Fake.Escalar<int>("SELECT COUNT(*) FROM Eventos WHERE ID IN (@A,@B) AND Estado=@E", "@A", primero.Id, "@B", segundo.Id, "@E", GestorEventos.EstadoPublicado) == 1,
                        "Aprobar debe publicar el evento en SQL.");
                    Esperar(() => Ejecutar(panel, "document.querySelectorAll('.grilla .tarjeta').length") == "1", "Queda un evento en revisión.");
                    for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                    CapturarSiSeSolicito(form, "t206-despues-de-aprobar");
                    Assert.AreEqual("", asomados(), "Después de aprobar, ningún control nativo del respaldo debe verse junto a la vista web.");
                }
            });
        }

        // CP-510 — RF-08, RN-29, T-215 (B3): después de «Confirmar devolución» en la vista web de Mis entradas, ningún
        // control nativo del respaldo vuelve a verse (asomaban una «E» y un «(» recortados en el margen izquierdo).
        // SQL: la entrada queda Reembolsada.
        [TestMethod("CP-510: Devolver en Mis entradas no deja asomar la grilla nativa del respaldo")]
        public void CP510_DevolverNoDejaAsomarElRespaldo()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                Fake.ComoCliente(cliente);
                var evento = Fake.EventoPublicado(25000m, 100);
                var pedido = Fake.CompraConfirmada(cliente, evento, 2, true);
                using (var historial = new Visual.frmHistorialCliente { IDUsuario = cliente.Id })
                {
                    InterfazGrupoA.Mostrar(historial);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(historial, "historialWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Mis entradas debe abrir su vista web.");
                    Func<string> asomados = () => string.Join(", ", Descendientes(historial)
                        .Where(c => c.Visible && c != panel && c.Parent == historial && c.Name != "avisoSistema" && c.Bounds.IntersectsWith(panel.Bounds))
                        .Select(c => c.Name + " " + c.Bounds));
                    Assert.AreEqual("", asomados(), "Antes de devolver, el respaldo nativo no se ve.");
                    Esperar(() => { ActivarVentana(historial); return GetForegroundWindow() == historial.Handle; }, "Mis entradas debe estar en primer plano.");
                    ClicWebReal(panel, ".entrada-ticket input:not(:checked):not(:disabled)");
                    Esperar(() => Ejecutar(panel, "!document.querySelector('#devolver-entradas').disabled") == "true", "Devolver debe habilitarse.");
                    var dialogo = new DialogoEsperado
                    {
                        Titulo = "Devolver entradas", Texto = "¿Devolver 1 entrada?",
                        Predeterminado = DialogResult.No, Respuesta = DialogResult.Yes
                    };
                    DialogosPrueba.Comprobar(() =>
                    {
                        ClicWebReal(panel, "#devolver-entradas");
                        Esperar(() => dialogo.TextoObservado != null, "Debe abrir la confirmación de devolución.");
                    }, dialogo);
                    Esperar(() => Fake.Escalar<int>("SELECT COUNT(*) FROM Entradas WHERE ID_Compra=@Id AND Estado='Reembolsada'", "@Id", pedido.Id) == 1,
                        "SQL: la entrada elegida queda Reembolsada.");
                    for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                    CapturarSiSeSolicito(historial, "t215-despues-de-devolver");
                    Assert.AreEqual("", asomados(), "Después de devolver, ningún control nativo del respaldo debe verse junto a la vista web.");
                }
            });
        }

        // CP-511 — RF-04, RNF-03, T-217 (B3): en el armador, dentro del menú del cliente a 1200×790 y maximizado, ninguna
        // tarjeta de servicio queda debajo del panel «Tu paquete» (se cortaba el borde derecho de «Merchandising» y «VIP»).
        [TestMethod("CP-511: En el armador, las tarjetas de servicio no quedan debajo de «Tu paquete»")]
        public void CP511_ServiciosNoQuedanDebajoDelResumen()
        {
            InterfazGrupoA.EnSta(() =>
            {
                var evento = Fake.EventoPublicado(25000m, 100);
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Plata);
                Fake.ComoCliente(cliente);
                Fake.ServicioHabilitado(evento, "Hospedaje", 45000m);
                Fake.ServicioHabilitado(evento, "Traslado", 12000m);
                Fake.ServicioHabilitado(evento, "Merchandising", 18000m);
                Fake.ServicioHabilitado(evento, "VIP", 80000m);
                int servicios = Fake.Escalar<int>("SELECT COUNT(*) FROM ServiciosEvento se JOIN Servicios s ON s.ID = se.ID_Servicio WHERE se.ID_Evento = @E AND s.Activo = 1", "@E", evento.Id);
                Assert.AreEqual(4, servicios, "SQL: el evento ofrece cuatro servicios, dos por columna.");
                using (var menu = new Visual.frmMenuCliente { IDUsuario = cliente.Id })
                {
                    menu.StartPosition = FormStartPosition.Manual;
                    menu.Location = Point.Empty;
                    menu.ClientSize = new Size(1200, 790);
                    InterfazGrupoA.Mostrar(menu);
                    menu.AbrirDesdeMenu(new Visual.frmEventosCliente { IDUsuario = cliente.Id });
                    menu.NavegarDesdePantalla(new Visual.FrmCompraCliente { IDUsuario = cliente.Id, IDEvento = evento.Id });
                    var web = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(menu, "resumenCompraWeb");
                    Esperar(() => web.Visible && web.Preparado, "No cargó el armador.");
                    ActivarVentana(menu);
                    ClicWebReal(web, ".mas");
                    ClicWebReal(web, ".mas");
                    Esperar(() => Ejecutar(web, "document.querySelector('.cantidad input, .cantidad output, .cantidad span')?.value ?? document.querySelector('.cantidad').textContent").Contains("2"),
                        "Con dos clics en «+» quedan 2 entradas, como en el guion.");
                    Ejecutar(web, "document.querySelector('#servicios').scrollIntoView({block:'center'})");
                    foreach (var estado in new[] { FormWindowState.Normal, FormWindowState.Maximized })
                    {
                        menu.WindowState = estado;
                        if (estado == FormWindowState.Normal) menu.ClientSize = new Size(1200, 790);
                        for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }
                        Esperar(() => Ejecutar(web, "document.querySelectorAll('#servicios .interruptor').length") == servicios.ToString(),
                            "El armador muestra los " + servicios + " servicios de SQL.");
                        string pisadas = Ejecutar(web,
                            "(()=>{const r=document.querySelector('.resumen').getBoundingClientRect();" +
                            "if(getComputedStyle(document.querySelector('.resumen')).position==='static'&&r.top>=document.querySelector('#servicios').getBoundingClientRect().bottom)return '';" +
                            "return [...document.querySelectorAll('#servicios .interruptor')].filter(t=>{const b=t.getBoundingClientRect();return b.right>r.left-1;})" +
                            ".map(t=>t.querySelector('.n6,.etiqueta,span')?.textContent.trim()+' '+Math.round(t.getBoundingClientRect().right)+'>'+Math.round(r.left)).join('; ')})()").Trim('"');
                        CapturarSiSeSolicito(menu, "t217-servicios-" + estado);
                        if (estado == FormWindowState.Maximized)
                            Assert.AreEqual("2", Ejecutar(web, "getComputedStyle(document.querySelector('#servicios')).gridTemplateColumns.split(' ').length.toString()").Trim('"'),
                                "Maximizado, los servicios siguen en dos columnas, como antes.");
                        Assert.AreEqual("", pisadas, "A " + menu.ClientSize + " (" + estado + "), ninguna tarjeta de servicio debe llegar al panel «Tu paquete».");
                    }
                }
            });
        }

        private static bool EsAncestroDe(Control posibleAncestro, Control c)
        {
            for (Control p = c.Parent; p != null; p = p.Parent) if (p == posibleAncestro) return true;
            return false;
        }

        // CP-391 — T-58: revisión web ocupa el área del diálogo y contiene todas sus acciones.
        [TestMethod("CP-391: Revisión de eventos muestra título, motivo y acciones dentro de la vista web")]
        public void CP391_RevisionCompletaEnWeb()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var organizador = Fake.PropietarioSinLocales();
                Fake.ComoOrganizador(organizador);
                var local = new Entidades.Local { Nombre = "Local revisión", Direccion = "Rosario", Capacidad = 200 };
                local.Id = GestorLocales.Instance.Registrar(local);
                var evento = Fake.EventoPublicadoPara(organizador, 1000m, 100);
                Fake.CambiarEstadoDeEvento(evento.Id, GestorEventos.EstadoEnRevision);
                Fake.ComoAdministrador();
                using (var form = new Visual.frmRevisarEventos())
                {
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "revisionEventosWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La revisión debe cargar la vista web.");
                    Assert.IsTrue(form.Height <= 790, "La revisión debe respetar el máximo de alto.");
                    Assert.AreEqual("true", Ejecutar(panel,
                        "(()=>{const a=document.querySelector('#app'),r=a.getBoundingClientRect();return !!a.querySelector('#accion-revision-aprobar')&&!!a.querySelector('#accion-revision-rechazar')&&!!a.querySelector('#accion-revision-cerrar')&&!!a.querySelector('textarea')&&r.height<=innerHeight})()"),
                        "Título de sección, motivo y acciones deben estar dentro del área web visible.");
                    CapturarSiSeSolicito(form, "B3-Revision");
                    Assert.AreEqual("\"pre-line\"", Ejecutar(panel, "getComputedStyle(document.querySelector('.detalleRevision p')).whiteSpace"),
                        "El detalle debe conservar los saltos de linea enviados por el formulario.");
                    Assert.IsFalse(InterfazGrupoA.ControlDe<Button>(form, "btnCerrarRevision").Visible,
                        "Las acciones WinForms no deben quedar flotando debajo de la vista web.");
                }
            });
        }

        // CP-392 — T-59: el gráfico y la tabla ocupan el alto disponible de Reportes.
        [TestMethod("CP-392: Reportes da espacio al gráfico y mantiene la tabla visible en el documento")]
        public void CP392_ReportesOcupaAltoYConservaTabla()
        {
            InterfazGrupoA.EnSta(() =>
            {
                Fake.Limpiar();
                var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var evento = Fake.EventoPublicado(25000m, 100);
                Fake.CompraConfirmada(cliente, evento, 2, false);
                Fake.CambiarFechaEvento(evento.Id, DateTime.Today.AddDays(-1));
                Fake.ComoAdministrador();
                using (var form = new Visual.frmReportes())
                {
                    form.ClientSize = new Size(1100, 720);
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "reporteWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "Reportes debe cargar la vista web.");
                    Assert.IsTrue(panel.Height >= 320, "El gráfico necesita el alto libre hasta las acciones inferiores.");
                    Assert.AreEqual("true", Ejecutar(panel,
                        "(()=>{const g=document.querySelector('#datos .grafico'),t=document.querySelector('#datos table');return !!g&&!!t&&getComputedStyle(t.parentElement).display!=='none'&&!document.querySelector('#datos details')})()"),
                        "La tabla debe estar en el flujo visible, debajo del gráfico, sin quedar detrás de un desplegable.");
                    Assert.IsTrue(form.Height <= 790, "Reportes debe respetar el alto máximo de ventana.");
                }
            });
        }

        // CP-393 — T-64: la verificación en sesión ocupa todo el ancho y deja el código visible.
        [TestMethod("CP-393: Verificar correo en sesión usa todo el área y muestra el campo")]
        public void CP393_VerificacionSesionSinPanelVacio()
        {
            var emisorAnterior = SeleccionEnviadorCodigos.Actual;
            SeleccionEnviadorCodigos.Actual = new EnviadorSimulado();
            try
            {
                InterfazGrupoA.EnSta(() =>
                {
                    Fake.Limpiar();
                    var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                    Fake.ComoCliente(cliente);
                    using (var form = new Visual.frmCrearUsuario { ClientSize = new Size(1200, 760) })
                    {
                        form.ConfigurarVerificacionSesion(cliente.Id, cliente.Mail, () => { });
                        InterfazGrupoA.Mostrar(form);
                        var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "altaCuentaWeb");
                        Esperar(() => panel.Preparado && panel.Visible, "Verificar correo debe usar la vista web.");
                        Assert.AreEqual("true", Ejecutar(panel,
                            "(()=>{const e=document.querySelector('.entrada'),c=document.querySelector('.contenido').getBoundingClientRect(),i=document.querySelector('#codigo-correo').getBoundingClientRect(),b=document.querySelector('#confirmar-correo').getBoundingClientRect();return document.body.classList.contains('verificacion-sesion')&&c.width>innerWidth*.9&&i.top>=c.top&&i.bottom<=c.bottom&&b.bottom<=c.bottom})()"),
                            "El correo, el campo y la acción deben ocupar el área ancha del shell sin una columna vacía.");
                    }
                });
            }
            finally { SeleccionEnviadorCodigos.Actual = emisorAnterior; }
        }

        // CP-371 - RF-15/RNF-02: la acción de recuperación queda a la vista en el tamaño objetivo.
        [TestMethod("CP-371: Restablecer contraseña entra sin scroll a 1100x720")]
        public void CP371_RecuperacionSinDesplazamiento()
        {
            InterfazGrupoA.EnSta(() =>
            {
                using (var form = (Form)Activator.CreateInstance(typeof(Visual.frmInicio).Assembly.GetType("Visual.frmCambiarContrase\u00f1a"), new object[] { true }))
                {
                    form.ClientSize = new System.Drawing.Size(1100, 720);
                    InterfazGrupoA.Mostrar(form);
                    var panel = InterfazGrupoA.ControlDe<Visual.Web.PanelWeb>(form, "recuperacionWeb");
                    Esperar(() => panel.Preparado && panel.Visible, "La recuperación debe abrir la vista web.");
                    string visible = Ejecutar(panel,
                        "(()=>{const b=document.querySelector('#restablecer'),r=b.getBoundingClientRect();return r.bottom<=innerHeight&&r.top>=0&&document.documentElement.scrollHeight<=innerHeight})()");
                    Assert.AreEqual("true", visible, "El botón Restablecer debe quedar entero dentro del alto visible, sin desplazamiento.");
                }
            });
        }

        private static void ComprobarOjos(Visual.Web.PanelWeb panel, int cantidad, string pantalla)
        {
            string script = "(()=>{const bs=[...document.querySelectorAll('.ojo-contrasena')];return bs.length===" + cantidad +
                "&&bs.every(b=>{const i=document.getElementById(b.getAttribute('aria-controls')),r=b.getBoundingClientRect();" +
                "if(!i||r.width!==40||r.height!==40||b.tabIndex<0||getComputedStyle(b).display==='none')return false;" +
                "b.focus();if(document.activeElement!==b)return false;b.click();" +
                "if(i.type!=='text'||b.getAttribute('aria-pressed')!=='true'||b.getAttribute('aria-label')!=='Ocultar contrase\u00f1a'||getComputedStyle(b).display==='none')return false;" +
                "b.click();return i.type==='password'&&b.getAttribute('aria-pressed')==='false'&&b.getAttribute('aria-label')==='Mostrar contrase\u00f1a'&&getComputedStyle(b).display!=='none';})})()";
            Assert.AreEqual("true", Ejecutar(panel, script), "Los ojos de " + pantalla + " deben ser botones de 40 px accesibles y siempre visibles.");
        }

        private static T EsperarFormulario<T>(string mensaje) where T : Form
        {
            T resultado = null;
            Esperar(() =>
            {
                resultado = Application.OpenForms.Cast<Form>().OfType<T>().FirstOrDefault(f => f.Visible);
                return resultado != null;
            }, mensaje);
            return resultado;
        }

        // CP-359 — RF-03/RF-07/RF-11, RNF-02: sin DLL opcionales, la carga real termina en respaldo.
        [TestMethod("CP-359: Quitar las DLL de WebView2 y Newtonsoft activa el respaldo de las vistas")]
        public void CP359_RespaldoConDependenciasAusentesEnCopia()
        {
            if (Environment.GetEnvironmentVariable("EVENTAURA_CP359_HIJO") == "1")
            {
                ProbarPanelSinDependencias();
                return;
            }

            string raiz = Path.GetDirectoryName(typeof(PruebasInteraccionPantallas).Assembly.Location);
            string temporal = Path.Combine(Path.GetTempPath(), "EventAura-CP359-" + Guid.NewGuid().ToString("N"));
            CopiarCarpeta(raiz, temporal);
            try
            {
                var dependencias = Directory.GetFiles(temporal, "Microsoft.Web.WebView2.*.dll", SearchOption.AllDirectories)
                    .Concat(Directory.GetFiles(temporal, "Newtonsoft.Json.dll", SearchOption.AllDirectories))
                    .Concat(Directory.GetFiles(temporal, "WebView2Loader.dll", SearchOption.AllDirectories)).Distinct().ToArray();
                Assert.IsTrue(dependencias.Any(ruta => Path.GetFileName(ruta) == "Microsoft.Web.WebView2.Core.dll"), "La copia debe incluir WebView2.Core antes de quitarla.");
                Assert.IsTrue(dependencias.Any(ruta => Path.GetFileName(ruta) == "Microsoft.Web.WebView2.WinForms.dll"), "La copia debe incluir WebView2.WinForms antes de quitarla.");
                Assert.IsTrue(dependencias.Any(ruta => Path.GetFileName(ruta) == "Newtonsoft.Json.dll"), "La copia debe incluir Newtonsoft antes de quitarla.");
                Assert.IsTrue(dependencias.Any(ruta => Path.GetFileName(ruta) == "WebView2Loader.dll"), "La copia debe incluir los loaders antes de quitarla.");
                foreach (string archivo in dependencias)
                    File.Delete(archivo);

                string vstest = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Microsoft Visual Studio", "2022", "BuildTools", "Common7", "IDE", "CommonExtensions", "Microsoft", "TestWindow", "vstest.console.exe");
                Assert.IsTrue(File.Exists(vstest), "Se requiere vstest.console.exe para ejecutar la copia aislada.");
                var inicio = new ProcessStartInfo(vstest,
                    "\"" + Path.Combine(temporal, "Pruebas.dll") + "\" /TestCaseFilter:\"FullyQualifiedName~" + nameof(CP359_RespaldoConDependenciasAusentesEnCopia) + "\" /Logger:console;verbosity=normal")
                { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
                inicio.EnvironmentVariables["EVENTAURA_CP359_HIJO"] = "1";
                inicio.EnvironmentVariables["EVENTAURA_TEST_ROOT"] = BaseDePrueba.RaizDelRepositorio();
                using (var proceso = Process.Start(inicio))
                {
                    string salida = proceso.StandardOutput.ReadToEnd();
                    string error = proceso.StandardError.ReadToEnd();
                    Assert.IsTrue(proceso.WaitForExit(120000), "El proceso aislado debe terminar.");
                    Assert.AreEqual(0, proceso.ExitCode, salida + Environment.NewLine + error);
                    Assert.IsTrue(salida.Contains("CP-359"), salida);
                }
            }
            finally
            {
                if (Directory.Exists(temporal)) Directory.Delete(temporal, true);
            }
        }

        private static void ProbarPanelSinDependencias()
        {
            string[] paginas = { "catalogo.html", "compra.html", "armador-paquete.html", "datos.html", "datos.html", "gestion.html", "bienvenida.html", "acceso.html", "cambiar-clave.html" };
            foreach (string pagina in paginas)
            {
                using (var panel = new Visual.Web.PanelWeb())
                {
                    bool respaldo = false;
                    panel.VistaNoDisponible += () => respaldo = true;
                    panel.Cargar(pagina);
                    Assert.IsTrue(respaldo, pagina + " debe activar el evento de respaldo al faltar las DLL.");
                    Assert.IsTrue(panel.InicializacionTerminada, pagina);
                    Assert.IsFalse(panel.Preparado, pagina);
                    Assert.IsFalse(panel.Visible, pagina);
                }
            }
        }

        private static void CopiarCarpeta(string origen, string destino)
        {
            Directory.CreateDirectory(destino);
            foreach (string archivo in Directory.GetFiles(origen))
                File.Copy(archivo, Path.Combine(destino, Path.GetFileName(archivo)), true);
            foreach (string carpeta in Directory.GetDirectories(origen))
                CopiarCarpeta(carpeta, Path.Combine(destino, Path.GetFileName(carpeta)));
        }

        private static void VerificarMigracionWeb(Form formulario)
        {
            string nombre = formulario.GetType().Name;
            bool recuperacionWeb = formulario is Visual.frmCambiarContraseña && formulario.Controls.Find("recuperacionWeb", true).Length > 0;
            if (!recuperacionWeb && !new[] { "frmHistorialCliente", "frmMisLocales", "frmEventosLocal", "frmControlIngreso", "frmAuditoria", "frmRevisarEventos", "frmInicio", "frmBienvenida" }.Contains(nombre)) return;
            var panel = Descendientes(formulario).OfType<Visual.Web.PanelWeb>().Single();
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            while (!panel.InicializacionTerminada && reloj.ElapsedMilliseconds < 5000)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            Assert.IsTrue(panel.InicializacionTerminada, nombre + " debe finalizar en vista web o respaldo.");
            if (panel.Preparado)
            {
                Assert.IsTrue(panel.Visible, nombre + " dejó oculta una vista web preparada.");
                return;
            }
            Assert.IsFalse(panel.Visible, nombre + " debe ocultar un motor web no disponible.");
            if (formulario is Visual.frmBienvenida)
            {
                Assert.IsTrue(Application.OpenForms.OfType<Visual.frmInicio>().Any(f => f.Visible),
                    "Si la bienvenida web falla, debe abrir directamente el acceso WinForms.");
                return;
            }
            if (formulario is Visual.frmInicio)
            {
                bool respaldoAcceso = formulario.Controls.Find("txtMailLogin", true).Any(c => c.Visible) ||
                    formulario.Controls.Find("avisoBaseNoDisponible", true).Any(c => c.Visible);
                Assert.IsTrue(respaldoAcceso, "El acceso WinForms debe seguir visible si falla WebView2.");
                return;
            }
            bool respaldo = nombre == "frmHistorialCliente"
                ? formulario.Controls.Find("dgvCompras", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinCompras", true).Any(c => c.Visible)
                : nombre == "frmMisLocales"
                    ? formulario.Controls.Find("dgvLocales", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinLocales", true).Any(c => c.Visible)
                    : nombre == "frmEventosLocal"
                        ? formulario.Controls.Find("dgvEventos", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinEventos", true).Any(c => c.Visible)
                        : nombre == "frmControlIngreso"
                            ? formulario.Controls.Find("txtCodigo", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinIngresoAbierto", true).Any(c => c.Visible)
                            : nombre == "frmAuditoria"
                                ? formulario.Controls.Find("tablaAuditoria", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinAuditoria", true).Any(c => c.Visible)
                                : formulario.Controls.Find("lstEventosEnRevision", true).Any(c => c.Visible) || formulario.Controls.Find("estadoSinEventosRevision", true).Any(c => c.Visible);
            Assert.IsTrue(respaldo, nombre + " no dejó visible su contenido WinForms de respaldo.");
        }

        // CP-357 — RNF-02/RNF-03: interacción WinForms real, foco, teclado, y geometría en ventanas abiertas.
        [TestMethod("CP-357: Teclado y geometría de las 26 ventanas reales")]
        public void CP357_InteraccionRealDeLasPantallas()
        {
            var todosLosTipos = typeof(Visual.FormularioEventAura).Assembly.GetTypes()
                .Where(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract &&
                    t != typeof(Visual.FormularioEventAura) && t != typeof(Visual.DialogoEventAura))
                .OrderBy(t => t.Name).ToArray();
            Assert.AreEqual(26, todosLosTipos.Length);
            string filtro = Environment.GetEnvironmentVariable("EVENTAURA_CP357_FILTRO");
            var tipos = string.IsNullOrWhiteSpace(filtro) ? todosLosTipos :
                todosLosTipos.Where(t => filtro.Split(';').Any(n => t.Name.IndexOf(n.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)).ToArray();
            Assert.IsTrue(tipos.Length > 0, "EVENTAURA_CP357_FILTRO no coincide con una ventana.");
            var resultados = new List<string>();
            InterfazGrupoA.EnSta(() =>
            {
                using (var temporizador = new System.Threading.Timer(_ => CerrarDialogosDePrueba(), null, 100, 100))
                {
                    foreach (var tipo in tipos)
                    {
                        Form formulario = null;
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
                                Fake.Limpiar();
                            if (tipo == typeof(Visual.frmAuditoria) &&
                                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
                            {
                                GestorUsuarios.Instance.Autenticar("bronce@eventaura.com", "Cliente123");
                                GestorSesion.Instance.Cerrar();
                                GestorUsuarios.Instance.Autenticar("admin@eventaura.com", "Admin1234");
                            }
                            PrepararSesion(tipo);
                            formulario = tipo == typeof(Visual.frmCambiarContraseña) &&
                                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI"))
                                ? (Form)new Visual.frmCambiarContraseña(Environment.GetEnvironmentVariable("EVENTAURA_CP357_CAPTURAR_CAMBIO") != "1")
                                : (Form)Activator.CreateInstance(tipo);
                            PrepararContextoSeleccionado(formulario);
                            bool mostrado = false;
                            formulario.Shown += (s, e) => mostrado = true;
                            formulario.Show();
                            // Las altas agregan su PanelWeb en Shown. Leer los descendientes antes
                            // deja al arn?s midiendo el respaldo durante el cambio a WebView2.
                            Esperar(() => mostrado, tipo.Name + " debe completar Shown antes de localizar sus vistas.");
                            if (tipo == typeof(Visual.frmReportes))
                                Assert.IsTrue(formulario.ClientSize.Height <= 790,
                                    "frmReportes debe respetar el máximo de 790 px de ClientSize fijado en CLAUDE.md.");
                            if (Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_RESPALDO") == "1")
                            {
                                var panelesRespaldo = Descendientes(formulario).OfType<Visual.Web.PanelWeb>().ToArray();
                                var esperaRespaldo = Stopwatch.StartNew();
                                while (panelesRespaldo.Any(panel => !panel.InicializacionTerminada) && esperaRespaldo.ElapsedMilliseconds < 10000)
                                {
                                    Application.DoEvents();
                                    Thread.Sleep(20);
                                }
                                Assert.IsTrue(panelesRespaldo.All(panel => panel.InicializacionTerminada && !panel.Preparado && !panel.Visible),
                                    tipo.Name + " debe estar capturada con el respaldo WinForms, sin WebView2 activo.");
                            }
                            if (formulario is Visual.FrmCompraCliente &&
                                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CP357_TAMANO")))
                            {
                                var dimensiones = Environment.GetEnvironmentVariable("EVENTAURA_CP357_TAMANO").Split('x');
                                if (dimensiones.Length == 2 && int.TryParse(dimensiones[0], out int ancho) && int.TryParse(dimensiones[1], out int alto))
                                {
                                    formulario.Size = new Size(ancho, alto);
                                    Application.DoEvents();
                                }
                            }
                            var paneles = Descendientes(formulario).OfType<Visual.Web.PanelWeb>().ToArray();
                            Esperar(() => paneles.All(panel => !panel.Cargando),
                                tipo.Name + " debe terminar de cargar antes de medir foco y geometría.");
                            VerificarMigracionWeb(formulario);
                            foreach (var panel in paneles.Where(p => p.Visible && p.Preparado))
                                VerificarTextoRenderizado(panel);
                            VerificarTamanoVentanaWeb(formulario);

                            if (formulario is Visual.frmReportes &&
                                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
                            {
                                bool demo = Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DEMO") == "1";
                                if (demo)
                                    ((DateTimePicker)formulario.Controls["dtpDesde"]).Value = DateTime.Today.AddMonths(-6);
                                ((DateTimePicker)formulario.Controls["dtpHasta"]).Value = DateTime.Today.AddMonths(demo ? 4 : 3);
                                ((Button)formulario.Controls["btnGenerar"]).PerformClick();
                            }
                            DataGridViewCell cantidadCapturada = null;
                            if (formulario is Visual.FrmCompraCliente &&
                                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
                            {
                                var sectores = Descendientes(formulario).OfType<DataGridView>().Single(g => g.Name == "dgvSectores");
                                bool demostracion = Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DEMO") == "1";
                                var filaDisponible = sectores.Rows.Cast<DataGridViewRow>().First(f =>
                                    Convert.ToInt32(f.Cells["Disponibles"].Value) >= 2 &&
                                    (!demostracion || Convert.ToString(f.Cells["Sector"].Value) == "Campo"));
                                sectores.EndEdit();
                                cantidadCapturada = filaDisponible.Cells["Cantidad"];
                                cantidadCapturada.Value = 2;
                                if (demostracion)
                                {
                                    foreach (string nombre in new[] { "chkHospedaje", "chkTraslado", "chkSeguro" })
                                    {
                                        var casilla = Descendientes(formulario).OfType<CheckBox>().Single(c => c.Name == nombre);
                                        Assert.IsTrue(casilla.Enabled, "El paquete de demostración requiere " + nombre + ".");
                                        casilla.Checked = true;
                                    }
                                    Application.DoEvents();
                                }
                                Descendientes(formulario).OfType<Button>().Single(b => b.Name == "btnComprar").Focus();
                                var contenido = Descendientes(formulario).OfType<Panel>().Single(p => p.Name == "pnlContenidoCompra");
                                contenido.AutoScrollPosition = Point.Empty;
                                Assert.IsTrue(Descendientes(formulario).OfType<Button>().Single(b => b.Name == "btnComprar").Enabled,
                                    "La captura de compra requiere un paquete con entradas disponibles.");
                                Application.DoEvents();
                                var total = Descendientes(formulario).OfType<Label>().Single(l => l.Name == "lblTotalDestacado");
                                Rectangle areaTotal = total.RectangleToScreen(total.ClientRectangle);
                                Rectangle areaSectores = sectores.RectangleToScreen(sectores.ClientRectangle);
                                Assert.IsTrue(contenido.ClientRectangle.Contains(contenido.RectangleToClient(areaSectores)),
                                    "La grilla de sectores del evento debe entrar completa en la captura inicial.");
                                for (Control padre = total.Parent; padre != null; padre = padre.Parent)
                                    Assert.IsTrue(padre.ClientRectangle.Contains(padre.RectangleToClient(areaTotal)),
                                        "El total debe aparecer completo en la captura inicial.");
                            }
                            CapturarSiSeSolicito(formulario);
                            if (new[] { "frmAgregarEvento", "frmAgregarSector", "frmRegistrarLocal", "frmSolicitudOrganizador" }.Contains(tipo.Name))
                            {
                                foreach (var rotulo in Descendientes(formulario).OfType<Visual.Componentes.EtiquetaTematica>().Where(r => r.Visible))
                                    Assert.IsTrue(rotulo.BackColor == Color.Transparent || rotulo.BackColor == rotulo.Parent.BackColor,
                                        tipo.Name + "." + rotulo.Name + " debe integrar su fondo con el contenedor.");
                            }
                            if (cantidadCapturada != null)
                            {
                                cantidadCapturada.Value = 0;
                                cantidadCapturada.DataGridView.Focus();
                            }
                            VerificarMedidas(formulario);
                            if (formulario is Visual.frmCambiarContraseña cambio &&
                                formulario.Controls.Find("recuperacionWeb", true).Length == 0)
                                VerificarFilaAviso(cambio);
                            ActivarVentana(formulario);
                            string foco = VerificarFoco(formulario);
                            string geometria = VerificarGeometria(formulario);
                            VerificarRespaldoPosteriorALaCarga(formulario);
                            string teclado = VerificarTeclas(formulario, tipo);
                            string fila = tipo.Name + " | " + foco + " | " + teclado + " | " + geometria;
                            resultados.Add(fila);
                            Console.WriteLine(fila);
                        }
                        catch (Exception ex)
                        {
                            string fila = tipo.Name + " | DEFECTO: " + ex;
                            resultados.Add(fila);
                            Console.WriteLine(fila);
                        }
                        finally
                        {
                            foreach (Form abierta in Application.OpenForms.Cast<Form>().ToArray())
                                if (!abierta.IsDisposed) abierta.Dispose();
                            formulario?.Dispose();
                            GestorSesion.Instance.Cerrar();
                            Application.DoEvents();
                        }
                    }
                }
            });

            foreach (string resultado in resultados) TestContext?.WriteLine(resultado);
            string[] noAislables = resultados.Where(r => r.Contains("NO AISLABLE:")).ToArray();
            Assert.AreEqual(0, noAislables.Length, "Quedaron pantallas que no pudieron abrirse: " + string.Join("; ", noAislables));
            string[] defectos = resultados.Where(r => r.Contains("DEFECTO:")).ToArray();
            Assert.AreEqual(0, defectos.Length, "Interacción real defectuosa: " + string.Join("; ", defectos));
        }

        private static void VerificarTamanoVentanaWeb(Form formulario)
        {
            string nombre = formulario.GetType().Name;
            bool esCompra = nombre == "FrmCompraCliente";
            bool esRecuperacion = formulario is Visual.frmCambiarContraseña && formulario.Controls.Find("recuperacionWeb", true).Length > 0;
            bool migrada = esCompra || new[] { "frmBienvenida", "frmInicio", "frmCrearUsuario", "frmEventosCliente",
                "frmHistorialCliente", "frmMisLocales", "frmEventosLocal", "frmControlIngreso", "frmAuditoria",
                "frmRevisarEventos", "frmReportes", "frmMenuAdministrador" }.Contains(nombre) || esRecuperacion;
            if (!migrada) return;
            int ancho = esCompra ? 1366 : 1100;
            int alto = esCompra ? 768 : 720;
            if (Visual.Disposicion.Dpi(formulario) >= 120)
            {
                ancho = 1000;
                alto = 600;
            }
            Assert.IsTrue(formulario.ClientSize.Width >= ancho && formulario.ClientSize.Height >= alto,
                nombre + " abre por debajo del tamaño de su maqueta: " + formulario.ClientSize + ".");
            Assert.IsTrue(formulario.MinimumSize.Width >= (esCompra ? 1280 : 1000) && formulario.MinimumSize.Height >= 680,
                nombre + " no limita el tamaño mínimo para proteger la composición: " + formulario.MinimumSize + ".");
        }

        private static void VerificarRespaldoPosteriorALaCarga(Form formulario)
        {
            foreach (var panel in Descendientes(formulario).OfType<Visual.Web.PanelWeb>().Where(p => p.Preparado).ToArray())
            {
                panel.SimularFallaPosteriorALaCarga();
                Application.DoEvents();
                Assert.IsFalse(panel.Visible, "La vista web debe ocultarse cuando falla tras quedar visible.");
                if (formulario is Visual.frmBienvenida)
                {
                    Assert.IsTrue(Application.OpenForms.OfType<Visual.frmInicio>().Any(f => f.Visible),
                        "El fallo de la bienvenida debe conducir al acceso WinForms.");
                    continue;
                }
                if (formulario is Visual.frmCrearUsuario)
                {
                    Assert.IsTrue(formulario.Controls.Find("txtmail", true).Any(c => c.Visible) &&
                        formulario.Controls.Find("btnregistrarse", true).Any(c => c.Visible),
                        "El alta WinForms debe recuperar sus campos y acción al fallar WebView2.");
                    continue;
                }
                if (formulario is Visual.frmCambiarContraseña && formulario.Controls.Find("recuperacionWeb", true).Length > 0)
                {
                    Assert.IsTrue(formulario.Controls.Find("txtMail", true).Any(c => c.Visible) &&
                        formulario.Controls.Find("btnconfirmar", true).Any(c => c.Visible),
                        "La recuperación WinForms debe quedar operativa cuando falla WebView2.");
                    VerificarGeometria(formulario);
                    continue;
                }
                if (formulario is Visual.frmCambiarContraseña)
                {
                    Assert.IsTrue(formulario.Controls.Find("txtMail", true).Any(c => c.Visible) &&
                        formulario.Controls.Find("btnconfirmar", true).Any(c => c.Visible),
                        "El cambio de contraseña WinForms debe quedar operativo cuando falla WebView2.");
                    VerificarGeometria(formulario);
                    continue;
                }
                if (formulario is Visual.frmSuscripcion)
                {
                    Assert.IsTrue(formulario.Controls.Find("rdbMensual", true).Any(c => c.Visible) &&
                        formulario.Controls.Find("btnContratar", true).Any(c => c.Visible),
                        "La suscripción WinForms debe conservar plan y contratación cuando falla WebView2.");
                    VerificarGeometria(formulario);
                    continue;
                }
                var aviso = Descendientes(formulario).OfType<Control>()
                    .FirstOrDefault(c => c.Name.StartsWith("aviso", StringComparison.OrdinalIgnoreCase) && c.Name.EndsWith("Web", StringComparison.OrdinalIgnoreCase));
                Assert.IsNotNull(aviso, "El formulario debe conservar el aviso de respaldo.");
                Assert.IsTrue(aviso.Visible, "El aviso de respaldo debe aparecer después del fallo. " + formulario.Name + ": aviso=" + aviso.Name + ", panel terminado=" + panel.InicializacionTerminada + ", preparado=" + panel.Preparado + ", visible=" + panel.Visible + ".");
                if (formulario is Visual.frmMenuAdministrador)
                {
                    var indicadores = Descendientes(formulario).OfType<FlowLayoutPanel>().FirstOrDefault(c => c.Name == "indicadoresPanel");
                    Assert.IsNotNull(indicadores);
                    Assert.IsTrue(indicadores.Visible && indicadores.Controls.Count > 0,
                        "Los indicadores WinForms del Administrador deben quedar visibles.");
                }
            }
        }

        private static void PrepararSesion(Type tipo)
        {
            string nombre = tipo.Name;
            if (nombre == "frmInicio") { GestorSesion.Instance.Cerrar(); return; }
            if (nombre == "frmMenuAdministrador" || nombre == "frmAuditoria" || nombre == "frmReportes" ||
                nombre == "frmRevisarEventos" || nombre == "frmRevisarSolicitudesOrganizador")
                Fake.ComoAdministrador();
            else if (tipo.Namespace == "Visual.Vendedor" || nombre == "frmControlIngreso" || nombre == "frmMenuPropietario" || nombre == "frmMisLocales" ||
                nombre == "frmListasEspera" || nombre == "frmRegistrarLocal" || nombre == "frmReportes")
                Fake.ComoOrganizador();
            else if (nombre == "FrmCompraCliente" && Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DEMO") == "1")
            {
                var cuenta = Datos.RepositorioUsuarios.Instance.ObtenerPorMail("plata@eventaura.com");
                Fake.ComoCliente(Datos.RepositorioFidelizacion.Instance.ObtenerCliente(cuenta.Id));
            }
            else if ((nombre == "frmMenuCliente" || nombre == "frmHistorialCliente") && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
            {
                var cuenta = Datos.RepositorioUsuarios.Instance.ObtenerPorMail("oro@eventaura.com");
                Fake.ComoCliente(Datos.RepositorioFidelizacion.Instance.ObtenerCliente(cuenta.Id));
            }
            else
                Fake.ComoCliente(Fake.Cliente(Entidades.NivelFidelidad.Bronce));
        }

        private static string VerificarFoco(Form formulario)
        {
            Control esperadoNativo = DescendientesEnOrden(formulario).FirstOrDefault(EsCampoInicial);
            Control actualNativo = FocoProfundo(formulario);
            if (esperadoNativo != null && actualNativo == esperadoNativo)
                return VerificarFocoNativo(formulario, esperadoNativo);
            var vistaWeb = Descendientes(formulario).OfType<Visual.Web.PanelWeb>()
                .FirstOrDefault(panel => panel.Visible && panel.Preparado);
            if (vistaWeb != null)
            {
                vistaWeb.EnfocarVista();
                var tareaFoco = vistaWeb.EjecutarScriptAsync(
                    "(function(){var a=Array.from(document.querySelectorAll('a[href],button:not(:disabled),input:not(:disabled),select:not(:disabled),textarea:not(:disabled),[tabindex]')).filter(function(e){return e.tabIndex>=0&&e.getClientRects().length>0&&getComputedStyle(e).visibility!=='hidden'});if(!a.length)return 'sin-control|0';a.sort(function(x,y){return x.tabIndex-y.tabIndex});a[0].focus();var e=document.activeElement;return e.tagName+'|'+(e.id||'')+'|'+(e.disabled?'deshabilitado':'habilitado')+'|'+a.length})()");
                var reloj = System.Diagnostics.Stopwatch.StartNew();
                while (!tareaFoco.IsCompleted && reloj.ElapsedMilliseconds < 3000)
                {
                    Application.DoEvents();
                    Thread.Sleep(10);
                }
                Assert.IsTrue(tareaFoco.IsCompleted && !tareaFoco.IsFaulted, "La vista web debe responder a Tab y permitir consultar el foco DOM.");
                string focoDom = (tareaFoco.Result ?? string.Empty).Trim().Trim('"');
                string[] partes = focoDom.Split('|');
                int cantidadFoco = 0;
                Assert.IsTrue(partes.Length == 4 && int.TryParse(partes[3], out cantidadFoco) && cantidadFoco > 0,
                    "La vista web debe exponer elementos interactivos en orden de tabulación: " + focoDom);
                Assert.IsTrue(partes[2] == "habilitado", "El foco DOM debe quedar en un control habilitado: " + focoDom);
                return "foco DOM: OK (" + partes[0] + "#" + partes[1] + "; " + cantidadFoco + " controles tabulables)";
            }
            Control esperado = esperadoNativo;
            Control actual = actualNativo;
            if (esperado == null) return actual == null ? "foco: sin campo" : "foco: " + actual.Name;
            if (actual == null || actual != esperado)
                throw new AssertFailedException("Foco inicial real: " + (actual?.Name ?? "ninguno") + "; esperado: " + esperado.Name);

            var visitados = new HashSet<Control>();
            for (int i = 0; i < 40; i++)
            {
                EnviarTeclaWinForms("{TAB}");
                Application.DoEvents();
                Control siguiente = FocoProfundo(formulario);
                if (siguiente == null || !siguiente.TabStop || !siguiente.Enabled || !siguiente.Visible)
                    throw new AssertFailedException("Tab dejó el foco en un control no navegable.");
                if (siguiente == esperado && visitados.Count > 0) break;
                if (!visitados.Add(siguiente)) throw new AssertFailedException("El recorrido de Tab repitió " + siguiente.Name + " antes de cerrar el ciclo.");
            }
            return "foco/tab: OK (" + visitados.Count + " controles)";
        }

        private static string VerificarFocoNativo(Form formulario, Control esperado)
        {
            Control actual = FocoProfundo(formulario);
            if (actual != esperado)
                throw new AssertFailedException("El foco nativo debe quedar en " + esperado.Name + ".");
            var visitados = new HashSet<Control>();
            var visitadosWeb = new HashSet<string>();
            var vistas = Descendientes(formulario).OfType<Visual.Web.PanelWeb>().Where(p => p.Visible && p.Preparado).ToArray();
            const string focoWeb = "(()=>{if(!document.hasFocus())return -1;const e=document.activeElement;" +
                "return e&&e.tabIndex>=0&&e.getClientRects().length&&!e.disabled?" +
                "Array.from(document.querySelectorAll('*')).indexOf(e):-2})()";
            // T-202: WebView2 procesa la tecla en el proceso del navegador y la consulta del foco viaja por otro canal; si
            // la consulta llegaba antes que la tecla, se leía el elemento anterior y se informaba una repetición que el
            // usuario no ve (traza en docs/verificaciones/t202/). Después de cada Tab se espera hasta 3 s a que el foco
            // cambie de lugar; si no cambia, la comprobación de siempre lo cuenta como repetición.
            const string marcaWeb = "(()=>{if(!document.hasFocus())return 'fuera';return String(Array.from(document.querySelectorAll('*')).indexOf(document.activeElement))})()";
            Func<string> estadoFoco = () =>
            {
                Control nativo = FocoProfundo(formulario);
                return (nativo == null ? "ninguno" : nativo.GetHashCode().ToString()) + "|" +
                    string.Join(",", vistas.Select(v => Ejecutar(v, marcaWeb)));
            };
            for (int i = 0; i < 80; i++)
            {
                string antes = estadoFoco();
                EnviarTeclaReal(0x09);
                Application.DoEvents();
                var cambio = Stopwatch.StartNew();
                while (cambio.ElapsedMilliseconds < 3000 && estadoFoco() == antes)
                {
                    Application.DoEvents();
                    Thread.Sleep(20);
                }
                Control siguiente = FocoProfundo(formulario);
                if (vistas.Length > 0)
                {
                    bool enWeb = false;
                    foreach (var vista in vistas)
                    {
                        int indice = -1;
                        Esperar(() => int.TryParse(Ejecutar(vista, focoWeb), out indice) && indice != -2,
                            "Tab debe terminar en un elemento visible al entrar al DOM.");
                        if (indice < 0) continue;
                        Assert.IsTrue(visitadosWeb.Add(vista.Name + ":" + indice),
                            "Tab repitió un elemento del documento antes de volver al origen.");
                        enWeb = true;
                        break;
                    }
                    if (enWeb) continue;
                    siguiente = FocoProfundo(formulario);
                }
                Assert.IsTrue(siguiente != null && siguiente.TabStop && siguiente.Enabled && siguiente.Visible,
                    "Tab dejó el foco nativo en un control no navegable.");
                if (siguiente == esperado && (visitados.Count > 0 || visitadosWeb.Count > 0))
                    return $"foco/tab nativo y web: OK ({visitados.Count} controles nativos, {visitadosWeb.Count} DOM)";
                if (!visitados.Add(siguiente)) throw new AssertFailedException("Tab repitió el control " + siguiente.Name + ".");
            }
            throw new AssertFailedException("Tab no completó el ciclo de foco.");
        }

        private static string VerificarTeclas(Form formulario, Type tipo)
        {
            string nombre = formulario.GetType().Name;
            bool menu = nombre == "frmMenuCliente" || nombre == "frmMenuPropietario" || nombre == "frmMenuAdministrador";
            var botonPrincipal = formulario.AcceptButton as Button;
            bool tieneAccion = Descendientes(formulario).OfType<Button>().Any(b => b.Visible && b.Enabled && b is Visual.Componentes.BotonPrimario);
            if (tieneAccion && !menu && botonPrincipal == null)
                throw new AssertFailedException("Tiene acción primaria visible, pero el formulario no asigna AcceptButton.");

            string enter = "Enter: " + (botonPrincipal == null ? "sin acción predeterminada" : botonPrincipal.Name);
            if (nombre == "frmSuscripcion") enter = "Enter no enviado: abriría confirmación modal; pendiente de portón humano";
            else if (botonPrincipal != null && botonPrincipal.Enabled && botonPrincipal.Visible)
            {
                bool disparo = false;
                EventHandler observador = (s, e) => disparo = true;
                botonPrincipal.Click += observador;
                Control primerCampo = DescendientesEnOrden(formulario).FirstOrDefault(EsCampoInicial);
                if (primerCampo != null) primerCampo.Focus();
                ActivarVentana(formulario);
                EnviarTeclaWinForms("{ENTER}");
                Application.DoEvents();
                botonPrincipal.Click -= observador;
                if (!disparo) throw new AssertFailedException("Enter no disparó el botón principal " + botonPrincipal.Name + ".");
            }
            else if (botonPrincipal != null) enter += " (deshabilitado por falta de selección/contexto)";

            if (formulario is Visual.frmMenuCliente)
            {
                ActivarVentana(formulario);
                EnviarTeclaWinForms("{ESC}");
                Application.DoEvents();
                Assert.IsTrue(formulario.Visible && GestorSesion.Instance.HaySesion, "Escape en Mi cuenta no debe cerrar sesion.");
                return enter + "; Esc: mantiene la sesion";
            }
            var botonCancelar = formulario.CancelButton as Button;
            string nombreCancelacion = botonCancelar?.Name;
            if (botonCancelar == null)
            {
                // ProcessCmdKey ofrece Escape como cierre incluso si el formulario no tiene botón dedicado.
                using (var ventanaCancelar = CrearVentana(tipo))
                {
                    ventanaCancelar.Show();
                    Application.DoEvents();
                    ActivarVentana(ventanaCancelar);
                    EnviarTeclaWinForms("{ESC}");
                    Application.DoEvents();
                    if (!ventanaCancelar.IsDisposed && ventanaCancelar.Visible)
                        throw new AssertFailedException("Esc no cerró la ventana sin CancelButton.");
                }
                return enter + "; Esc: cierra la ventana sin CancelButton";
            }

            using (var segundaVentana = CrearVentana(tipo))
            {
                segundaVentana.Show();
                Application.DoEvents();
                if (segundaVentana is Visual.Vendedor.frmEventosLocal)
                {
                    ActivarVentana(segundaVentana);
                    EnviarTeclaReal(0x1b);
                    Esperar(() => !segundaVentana.Visible &&
                        Application.OpenForms.OfType<Visual.frmMisLocales>().Any(f => f.Visible),
                        "Esc debe volver de Eventos del local a Mis locales.");
                    return enter + "; Esc: vuelve a Mis locales";
                }
                var cancelarReal = segundaVentana.CancelButton as Button;
                bool cancelado = false;
                if (cancelarReal != null)
                {
                    EventHandler alCancelar = (s, e) => cancelado = true;
                    cancelarReal.Click += alCancelar;
                    try
                    {
                        ActivarVentana(segundaVentana);
                        EnviarTeclaReal(0x1b);
                        Esperar(() => cancelado, "Esc no disparó " + cancelarReal.Name + ".");
                    }
                    finally { cancelarReal.Click -= alCancelar; }
                }
                else
                {
                    ActivarVentana(segundaVentana);
                    EnviarTeclaWinForms("{ESC}");
                    Application.DoEvents();
                    if (!segundaVentana.IsDisposed && segundaVentana.Visible)
                        throw new AssertFailedException("Esc no cerró la ventana sin botón Cancelar.");
                }
            }
            return enter + "; Esc: " + nombreCancelacion;
        }

        private static Form CrearVentana(Type tipo)
        {
            PrepararSesion(tipo);
            var formulario = (Form)Activator.CreateInstance(tipo);
            PrepararContextoSeleccionado(formulario);
            return formulario;
        }
        private static void ActivarVentana(Form formulario)
        {
            formulario.Activate();
            formulario.BringToFront();
            SetForegroundWindow(formulario.Handle);
            Application.DoEvents();
            InterfazGrupoA.TraerAlFrente(formulario);   // si otra aplicación retiene el frente
        }

        private static void PrepararContextoSeleccionado(Form formulario)
        {
            if (formulario is Visual.frmPago pago)
            {
                pago.Compra = CrearCompraPendiente();
                return;
            }
            if (formulario is Visual.frmConfirmacion confirmacion)
            {
                var clienteConfirmacion = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
                var eventoConfirmacion = Fake.EventoPublicado(10000m, 100);
                confirmacion.Compra = Fake.CompraConfirmada(clienteConfirmacion, eventoConfirmacion, 1, false);
                confirmacion.Rutas = new List<string>();
                return;
            }
            var usuario = GestorSesion.Instance.UsuarioActual;
            if (usuario == null) return;
            var locales = usuario.TipoUsuario == "Organizador" ? GestorLocales.Instance.PorPropietario(usuario.Id) : new List<Entidades.Local>();
            int idLocal = locales.FirstOrDefault()?.Id ?? 0;
            if (formulario is Visual.Vendedor.frmEventosLocal eventosLocal)
                eventosLocal.NombreLocal = locales.FirstOrDefault()?.Nombre ?? string.Empty;
            var eventos = idLocal > 0 ? GestorEventos.Instance.PorLocal(idLocal) : GestorEventos.Instance.Vigentes();
            int idEvento = eventos.FirstOrDefault()?.Id ?? 0;
            if (formulario is Visual.FrmCompraCliente &&
                !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")))
            {
                var candidatos = eventos.Select(evento => new { Evento = evento, Sectores = GestorEventos.Instance.Sectores(evento.Id) });
                if (Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DEMO") == "1")
                {
                    var eventoGuion = eventos.FirstOrDefault(evento => evento.Nombre == "Duki en Rosario");
                    Assert.IsNotNull(eventoGuion, "La base de demostración debe contener Duki en Rosario para la captura del paquete.");
                    idEvento = eventoGuion.Id;
                    candidatos = candidatos.OrderByDescending(candidato => candidato.Sectores.Count)
                        .ThenBy(candidato => candidato.Evento.Fecha);
                }
                else
                {
                    var demostracion = candidatos.FirstOrDefault(candidato => candidato.Sectores.Count > 0 &&
                        candidato.Sectores.All(sector => GestorPaquetes.Instance.DisponiblesDe(sector.Id) >= 2))?.Evento;
                    idEvento = (demostracion ?? Fake.EventoPublicado(20000m, 100)).Id;
                }
            }
            foreach (var campo in formulario.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                if (campo.FieldType == typeof(int))
                {
                    if (campo.Name.IndexOf("Usuario", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, usuario.Id);
                    else if (campo.Name.IndexOf("Local", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, idLocal);
                    else if (campo.Name.IndexOf("Evento", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, idEvento);
                }
                else if (campo.FieldType == typeof(string))
                {
                    if (campo.Name.IndexOf("NombreUsuario", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, usuario.Nombre + " " + usuario.Apellido);
                    else if (campo.Name.IndexOf("NombreLocal", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, locales.FirstOrDefault()?.Nombre ?? string.Empty);
                    else if (campo.Name.IndexOf("NombreEvento", StringComparison.OrdinalIgnoreCase) >= 0) campo.SetValue(formulario, eventos.FirstOrDefault()?.Nombre ?? string.Empty);
                }
            }
        }

        private static Entidades.Compra CrearCompraPendiente()
        {
            var cliente = Fake.Cliente(Entidades.NivelFidelidad.Bronce);
            Fake.ComoCliente(cliente);
            var evento = Fake.EventoPublicado(10000m, 100);
            var paquete = GestorPaquetes.Instance.Nuevo(evento.Id, cliente.Id);
            GestorPaquetes.Instance.AgregarEntradas(paquete, GestorEventos.Instance.Sectores(evento.Id).First().Id, 1);
            return GestorCompras.Instance.Iniciar(paquete, GestorFidelizacion.Instance.ObtenerCliente(cliente.Id));
        }

        private static string VerificarGeometria(Form formulario)
        {
            if (formulario.FormBorderStyle == FormBorderStyle.Sizable || formulario.FormBorderStyle == FormBorderStyle.SizableToolWindow)
            {
                var original = formulario.Size;
                var minimo = formulario.MinimumSize;
                formulario.Size = new Size(Math.Max(1, minimo.Width - 32), Math.Max(1, minimo.Height - 32));
                Application.DoEvents();
                Assert.IsTrue(formulario.Width >= minimo.Width && formulario.Height >= minimo.Height,
                    "El tamaño mínimo debe impedir que colapse el contenido.");
                formulario.Size = original;
                formulario.WindowState = FormWindowState.Maximized;
                Application.DoEvents();
                formulario.WindowState = FormWindowState.Normal;
                formulario.Size = new Size(formulario.Width + 80, formulario.Height + 50);
                Application.DoEvents();
            }
            else if (formulario.MaximizeBox)
                throw new AssertFailedException("Ventana no adaptable ofrece maximizar.");

            foreach (Control control in Descendientes(formulario).Where(c => c.Visible && c.Parent != null))
            {
                if (control.Dock != DockStyle.None || (control.Parent as ScrollableControl)?.AutoScroll == true) continue;
                if (control.Left < 0 || control.Top < 0 || control.Right > control.Parent.ClientSize.Width + 2 || control.Bottom > control.Parent.ClientSize.Height + 2)
                    throw new AssertFailedException(control.Name + " " + control.Bounds + " queda fuera de " + control.Parent.Name + " " + control.Parent.ClientSize + ".");
            }
            foreach (var grupo in Descendientes(formulario).GroupBy(c => c.Parent))
            {
                var interactivos = grupo.Where(c => EsInteractivoVisible(c) || EsTextoVisible(c)).ToArray();
                for (int i = 0; i < interactivos.Length; i++)
                    for (int j = i + 1; j < interactivos.Length; j++)
                        if (interactivos[i].Bounds.IntersectsWith(interactivos[j].Bounds))
                            throw new AssertFailedException(interactivos[i].Name + " " + interactivos[i].Bounds + " se superpone con " + interactivos[j].Name + " " + interactivos[j].Bounds + ".");
            }
            return "ventana: OK (" + Visual.Disposicion.Dpi(formulario) + " DPI; " + formulario.FormBorderStyle + ")";
        }

        private static bool EsTextoVisible(Control control)
        {
            return control.Visible && !string.IsNullOrWhiteSpace(control.Text) &&
                !(control is Panel) && !(control is UserControl) && !(control is GroupBox);
        }

        private static void VerificarMedidas(Form formulario)
        {
            int Px(int medida) => Visual.Disposicion.Pixeles(formulario, medida);
            Assert.IsTrue(formulario.MinimumSize.Width > 0 && formulario.MinimumSize.Height > 0, "La ventana requiere un tamaño mínimo.");
            if (formulario is Visual.frmBienvenida ||
                (formulario is Visual.frmInicio && formulario.Controls["accesoWeb"]?.Visible == true))
            {
                var web = formulario.Controls.OfType<Visual.Web.PanelWeb>().Single();
                Assert.AreEqual(DockStyle.Fill, web.Dock, "La vista web de entrada debe ocupar el área de la ventana.");
                Assert.AreEqual(formulario.ClientSize, web.Size, "La vista web de entrada debe cubrir toda la ventana.");
                return;
            }
            var barra = formulario.Controls.OfType<Visual.Componentes.BarraSuperior>().Single();
            Assert.AreEqual(Px(56), barra.Height, "Alto de la barra superior");
            Assert.IsTrue(barra.Visible, "La barra superior tiene que estar visible");
            foreach (Control control in formulario.Controls)
            {
                if (control == barra || !control.Visible) continue;
                Assert.IsFalse(control.Bounds.IntersectsWith(barra.Bounds),
                    "La barra superior se superpone con " + control.Name + " " + control.Bounds);
            }
            var lateral = formulario.Controls["navegacionLateral"];
            if (lateral != null)
            {
                Assert.AreEqual(Px(240), lateral.Width, "Ancho del menú lateral");
                foreach (Button boton in lateral.Controls.OfType<Button>())
                    Assert.AreEqual(new Size(Px(240), Px(40)), boton.Size, boton.Name);
            }

            if (formulario is Visual.frmInicio || formulario is Visual.frmCrearUsuario ||
                formulario is Visual.frmCambiarContraseña)
            {
                foreach (TextBox campo in formulario.Controls.OfType<TextBox>().Where(c => c.Visible))
                {
                    int ancho = formulario is Visual.frmCrearUsuario && campo.Name == "txtmail"
                        ? Px(2 * Visual.Tema.AnchoCampo + Visual.Tema.Espacio.L) : Px(Visual.Tema.AnchoCampo);
                    Assert.AreEqual(new Size(ancho, Px(32)), campo.Size, campo.Name);
                    Assert.IsTrue(formulario.Controls.OfType<Label>().Any(rotulo => rotulo.Visible &&
                        rotulo.Left == campo.Left && campo.Top - rotulo.Bottom == Px(4)),
                        "Falta el rótulo a 4 px de " + campo.Name);
                }
            }

            foreach (var grilla in Descendientes(formulario).OfType<FlowLayoutPanel>())
            {
                var tarjetas = grilla.Controls.OfType<Visual.Componentes.DatoPanel>().Where(t => t.Visible).ToArray();
                foreach (var fila in tarjetas.GroupBy(t => t.Top))
                    Assert.AreEqual(1, fila.Select(t => t.Height).Distinct().Count(), "Altura común de la fila " + grilla.Name);
                foreach (var tarjeta in tarjetas)
                    Assert.AreEqual(Px(grilla.Name == "tarjetasInicioCliente" ? 264 : 208), tarjeta.Width,
                        "Ancho fijo de tarjeta");
            }

            if (formulario is Visual.frmEventosCliente)
            {
                foreach (string nombre in new[] { "marcoBusqueda", "cmbCategoria", "dtpDesde" })
                {
                    var filtro = Descendientes(formulario).Single(control => control.Name == nombre);
                    Assert.AreEqual(Px(Visual.Tema.AltoCampo), filtro.Height, nombre);
                    Assert.AreEqual(Visual.Tema.Cuerpo, filtro.Font, nombre);
                }
            }

            if (formulario is Visual.frmReportes || formulario is Visual.frmAuditoria)
            {
                foreach (Control selector in Descendientes(formulario).Where(c => c.Visible && (c is ComboBox || c is DateTimePicker)))
                    Assert.AreEqual(Px(Visual.Tema.AltoCampo), selector.Height, "Alto del selector " + selector.Name);
            }

            var acciones = formulario is Visual.frmCambiarContraseña ? new[] { "btnVolver", "btnconfirmar" }
                : formulario is Visual.frmPago ? new[] { "btnCancelar", "btnPagar" }
                : formulario is Visual.frmSuscripcion ? new[] { "btnCancelar", "btnContratar" }
                : Array.Empty<string>();
            if (acciones.Length > 0)
            {
                var botones = acciones.Select(nombre => formulario.Controls.Find(nombre, true).OfType<Button>().Single()).ToArray();
                Assert.AreEqual(botones[0].Width, botones[1].Width, "Anchos del grupo de acciones");
                Assert.IsTrue(botones.All(b => b.Height == Px(36) && b.Width >= Px(160)),
                    "Cada botón de acción mide 36 px de alto y al menos 160 px de ancho.");
            }

            foreach (var grupo in Descendientes(formulario).OfType<FlowLayoutPanel>()
                .Where(p => p.Visible && p.FlowDirection == FlowDirection.LeftToRight))
            {
                var botones = grupo.Controls.OfType<Button>().Where(b => b.Visible).ToArray();
                if (botones.Length < 2) continue;
                Assert.IsTrue(botones.All(b => b.Width == botones[0].Width),
                    "Las acciones del grupo " + grupo.Name + " tienen que usar un mismo ancho.");
            }
        }

        private static void VerificarFilaAviso(Visual.frmCambiarContraseña formulario)
        {
            var fila = (Panel)formulario.Controls["filaAvisoValidacion"];
            var campo = (TextBox)formulario.Controls["txtMail"];
            Assert.AreEqual(0, fila.Height);
            Assert.IsFalse(formulario.ControlarTxt());
            Assert.IsTrue(fila.Visible && fila.Height > 0, "La fila debe reservar espacio para el aviso.");
            foreach (Control control in formulario.Controls)
            {
                if (control == fila || !control.Visible || control.Name == "cambioContrasenaWeb") continue;
                Assert.IsFalse(control.Bounds.IntersectsWith(fila.Bounds), "El aviso se superpone con " + control.Name);
            }
            campo.Text = "prueba@eventaura.com";
            Assert.AreEqual(0, fila.Height, "La altura se libera al corregir el campo.");
            campo.Clear();
        }

        internal static void CapturarSiSeSolicito(Form formulario, string nombreArchivo = null)
        {
            string carpeta = Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI");
            if (string.IsNullOrWhiteSpace(carpeta)) return;
            string dpiEsperado = Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DPI");
            Assert.IsTrue(int.TryParse(dpiEsperado, out int dpi) && (dpi == 96 || dpi == 144),
                "Especificá el DPI real esperado (96 o 144).");
            int dpiReal = (int)GetDpiForWindow(formulario.Handle);
            Assert.AreEqual(dpi, dpiReal, $"DPI informado por Windows, WinForms informa {formulario.DeviceDpi}");
            Console.WriteLine($"{formulario.Name}: DPI Windows={dpiReal}, DPI WinForms={formulario.DeviceDpi}");
            ActivarVentana(formulario);
            var monitor = Screen.FromControl(formulario);
            var area = monitor.WorkingArea;
            if (formulario.WindowState != FormWindowState.Maximized)
            {
                if (formulario.Width > area.Width || formulario.Height > area.Height) area = monitor.Bounds;
                Assert.IsTrue(formulario.Width <= area.Width && formulario.Height <= area.Height,
                    "La ventana tiene que caber entera en el monitor para capturarla.");
                formulario.Location = new Point(
                    Math.Max(area.Left, Math.Min(formulario.Left, area.Right - formulario.Width)),
                    Math.Max(area.Top, Math.Min(formulario.Top, area.Bottom - formulario.Height)));
            }
            Assert.IsTrue(monitor.Bounds.Contains(formulario.RectangleToScreen(formulario.ClientRectangle)),
                "El área cliente capturada debe quedar dentro del monitor.");
            Application.DoEvents();
            var vistasWeb = Descendientes(formulario).OfType<Visual.Web.PanelWeb>().ToArray();
            var esperaWeb = Stopwatch.StartNew();
            while (vistasWeb.Any(vista => !vista.InicializacionTerminada) && esperaWeb.ElapsedMilliseconds < 10000)
            {
                Application.DoEvents();
                Thread.Sleep(20);
            }
            foreach (var vista in vistasWeb)
                Console.WriteLine(formulario.GetType().Name + ": " + vista.Name + " preparado=" + vista.Preparado +
                    " inicializado=" + vista.InicializacionTerminada + " visible=" + vista.Visible + " bounds=" + vista.Bounds);
            if (formulario is Visual.frmEventosCliente && Environment.GetEnvironmentVariable("EVENTAURA_CP357_CATALOGO_AGOTADOS") == "1")
            {
                var catalogo = vistasWeb.Single(v => v.Name == "catalogoWeb");
                var desplazado = catalogo.EjecutarScriptAsync("(()=>{const e=[...document.querySelectorAll('#catalogo .evento')],a=e.findIndex(x=>x.querySelector('.estado').classList.contains('agotado'));window.scrollTo(0,document.documentElement.scrollHeight);return a>=0&&e.slice(a).every(x=>x.querySelector('.estado').classList.contains('agotado'))})()");
                var esperaCatalogo = Stopwatch.StartNew();
                while (!desplazado.IsCompleted && esperaCatalogo.ElapsedMilliseconds < 3000) { Application.DoEvents(); Thread.Sleep(10); }
                Assert.IsTrue(desplazado.IsCompleted && desplazado.GetAwaiter().GetResult() == "true",
                    "La captura del catálogo debe mostrar agotados agrupados al final.");
            }
            if (formulario is Visual.FrmCompraCliente)
            {
                var compraWeb = vistasWeb.Single();
                if (compraWeb.Preparado)
                {
                    var totalVisible = compraWeb.EjecutarScriptAsync(
                        "document.querySelector('.total').getBoundingClientRect().bottom <= window.innerHeight");
                    var totalAnclado = compraWeb.EjecutarScriptAsync(
                        "getComputedStyle(document.querySelector('.resumen')).position === 'sticky' && getComputedStyle(document.querySelector('.total')).gridRowStart === '4'");
                    var esperaCompra = Stopwatch.StartNew();
                    while ((!totalVisible.IsCompleted || !totalAnclado.IsCompleted) && esperaCompra.ElapsedMilliseconds < 3000)
                    {
                        Application.DoEvents();
                        Thread.Sleep(10);
                    }
                    Assert.AreEqual("true", totalVisible.GetAwaiter().GetResult(),
                        "El TOTAL del armador debe quedar visible en la ventana capturada.");
                    Assert.AreEqual("true", totalAnclado.GetAwaiter().GetResult(),
                        "El resumen debe conservar el panel fijo y el TOTAL anclado al pie.");
                    if (Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DEMO") == "1")
                    {
                        var paqueteGuion = compraWeb.EjecutarScriptAsync(
                            "(function(){var t=document.querySelector('#total').textContent;var n=document.querySelector('#nivel-chip').textContent;var d=document.querySelector('#desglose').innerText;return t.includes('121.625')&&n.includes('Plata')&&d.includes('Campo')&&d.includes('Hotel Ríos')&&d.includes('Traslado')&&d.includes('Seguro')})()");
                        var esperaPaquete = Stopwatch.StartNew();
                        while (!paqueteGuion.IsCompleted && esperaPaquete.ElapsedMilliseconds < 3000)
                        {
                            Application.DoEvents();
                            Thread.Sleep(10);
                        }
                        Assert.AreEqual("true", paqueteGuion.GetAwaiter().GetResult(),
                            "La captura de demostración debe mostrar el paquete Plata de $ 121.625,00 del guion.");
                    }
                }
            }
            Application.DoEvents();
            var bounds = formulario.RectangleToScreen(formulario.ClientRectangle);
            Directory.CreateDirectory(carpeta);
            using (var imagen = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics lienzo = Graphics.FromImage(imagen))
                {
                    var hdc = lienzo.GetHdc();
                    try
                    {
                        ExigirVentanaEventAura(formulario);
                        Assert.IsTrue(PrintWindow(formulario.Handle, hdc, 1), "Windows debe dibujar el área cliente.");
                    }
                    finally { lienzo.ReleaseHdc(hdc); }
                }
                foreach (var vista in vistasWeb.Where(v => v.Visible && v.Preparado))
                {
                    using (var memoria = new MemoryStream())
                    {
                        var captura = vista.CapturarAsync(memoria);
                        var espera = Stopwatch.StartNew();
                        while (!captura.IsCompleted && espera.ElapsedMilliseconds < 5000)
                        {
                            Application.DoEvents();
                            Thread.Sleep(20);
                        }
                        Assert.IsTrue(captura.IsCompleted, "WebView2 debe devolver la captura.");
                        captura.GetAwaiter().GetResult();
                        memoria.Position = 0;
                        using (var capturaWeb = Image.FromStream(memoria))
                        using (var lienzo = Graphics.FromImage(imagen))
                        {
                            var destino = vista.RectangleToScreen(vista.ClientRectangle);
                            destino.Offset(-bounds.X, -bounds.Y);
                            lienzo.DrawImage(capturaWeb, destino);
                        }
                    }
                    Console.WriteLine(formulario.GetType().Name + ": contenido WebView2 capturado.");
                }
                imagen.Save(Path.Combine(carpeta, (nombreArchivo ?? formulario.GetType().Name) + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);


        private static IEnumerable<Control> Descendientes(Control raiz)
        {
            foreach (Control hijo in raiz.Controls)
            {
                yield return hijo;
                foreach (Control nieto in Descendientes(hijo)) yield return nieto;
            }
        }
        private static IEnumerable<Control> DescendientesEnOrden(Control raiz)
        {
            foreach (Control hijo in raiz.Controls.Cast<Control>().OrderBy(c => c.Top).ThenBy(c => c.Left))
            {
                yield return hijo;
                foreach (Control nieto in DescendientesEnOrden(hijo)) yield return nieto;
            }
        }
        private static Control FocoProfundo(Control raiz)
        {
            if (raiz is DataGridView grilla && grilla.ContainsFocus) return grilla;
            foreach (Control hijo in raiz.Controls)
            {
                if (hijo.Focused) return hijo;
                if (hijo.ContainsFocus) return FocoProfundo(hijo);
            }
            return raiz is Form f && f.Focused ? f : null;
        }
        private static bool EsCampoInicial(Control c) => c.Visible && c.Enabled && c.TabStop &&
            !(c is Button) && !(c is LinkLabel) && (c is TextBoxBase && !((TextBoxBase)c).ReadOnly ||
            c is ComboBox || c is NumericUpDown || c is DateTimePicker || c is DataGridView || c is RadioButton || c is CheckBox || c is ListBox);
        private static bool EsInteractivoVisible(Control c) => c.Visible && c.Enabled &&
            (c is Button || c is TextBoxBase || c is ComboBox || c is NumericUpDown || c is DateTimePicker || c is DataGridView || c is CheckBox || c is RadioButton || c is ListBox);

        private static void CerrarDialogosDePrueba()
        {
            int procesoPruebas = Process.GetCurrentProcess().Id;
            EnumWindows((hwnd, lparam) =>
            {
                var clase = new System.Text.StringBuilder(128);
                GetClassName(hwnd, clase, clase.Capacity);
                GetWindowThreadProcessId(hwnd, out uint proceso);
                if (proceso == procesoPruebas && clase.ToString() == "#32770") PostMessage(hwnd, 0x0010, IntPtr.Zero, IntPtr.Zero);
                return true;
            }, IntPtr.Zero);
        }

        private delegate bool EnumVentana(IntPtr hwnd, IntPtr lparam);
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumVentana callback, IntPtr lparam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint idProceso);
        [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetClassName(IntPtr hwnd, System.Text.StringBuilder clase, int maximo);
        [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr hwnd, int mensaje, IntPtr wparam, IntPtr lparam);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hwnd);
    }
}
