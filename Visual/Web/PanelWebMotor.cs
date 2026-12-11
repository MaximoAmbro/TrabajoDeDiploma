using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Negocio;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Visual.Web
{
    // Esta clase se carga por reflexión desde PanelWeb. Sus dependencias opcionales quedan
    // detrás de una frontera que permite construir el respaldo aunque falten las DLL.
    public sealed class PanelWebMotor : UserControl
    {
        private const string Origen = "https://appassets.example/";
        private const int MaximoMotoresEnEspera = 1;
        private static readonly object bloqueoEntorno = new object();
        [ThreadStatic] private static Task<CoreWebView2Environment> entorno;
        [ThreadStatic] private static string perfilWebPrueba;
        [ThreadStatic] private static Task limpiezaAutocompletado;
        [ThreadStatic] private static System.Collections.Generic.Stack<PanelWebMotor> motoresEnEspera;
        private WebView2 navegador;
        private Uri pagina;
        private object datos;
        private int version;
        private bool cargada;
        private bool fallida;
        private bool mostrada;
        private bool eventosCoreVinculados;
        private ulong ultimaNavegacion;
        private Stopwatch relojCarga;
        private Stopwatch relojEtapa;
        private System.Windows.Forms.Timer caducidad;
        private int generacion;

        static PanelWebMotor()
        {
            // Evita el primer destello blanco que WebView2 puede mostrar antes de aplicar
            // DefaultBackgroundColor; se limita al proceso y al fondo opaco de las vistas.
            Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR", Tema.Fondo.ToArgb().ToString("X8"), EnvironmentVariableTarget.Process);
        }

        public event Action<object> VistaLista;
        public event Action<object> VistaNoDisponible;
        public event Action<object> Mensaje;
        public event Action<object> Escape;

        public PanelWebMotor() { BackColor = Tema.Fondo; }

        public static PanelWebMotor CrearOReutilizar()
        {
            if (motoresEnEspera != null && motoresEnEspera.Count > 0)
            {
                var motor = motoresEnEspera.Pop();
                motor.caducidad.Dispose();
                motor.caducidad = null;
                motor.BackColor = Tema.Fondo;
                return motor;
            }
            return new PanelWebMotor();
        }

        public Task CapturarAsync(Stream imagen) =>
            navegador.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, imagen);

        public void EnfocarVista(bool? adelante)
        {
            if (navegador == null) return;
            navegador.Focus();
            if (adelante.HasValue)
            {
                string direccion = adelante.Value ? "false" : "true";
                _ = navegador.ExecuteScriptAsync("window.eventAuraParadasTab(" + direccion + ")" +
                    (adelante.Value ? ".at(0)" : ".at(-1)") + "?.focus()");
                return;
            }
            _ = navegador.ExecuteScriptAsync(@"(() => {
                const visible = e => e.getClientRects().length && e.tabIndex >= 0;
                const campos = [...document.querySelectorAll('input:not([type=hidden]):not([type=radio]):not([type=checkbox]):not(:disabled), textarea:not(:disabled)')];
                const acciones = [...document.querySelectorAll('button:not(:disabled),a[href],select:not(:disabled)')];
                const preferido = document.querySelector('[data-foco-inicial]');
                if (preferido && visible(preferido)) preferido.focus({preventScroll:true});
                else if (document.activeElement === document.body)
                    (campos.find(visible) || acciones.find(visible) ||
                        [...document.querySelectorAll('[tabindex]')].find(visible))?.focus({preventScroll:true});
            })()");
        }

        public Task<string> EjecutarScriptAsync(string script) => navegador.ExecuteScriptAsync(script);

        public async void Cargar(string archivo)
        {
            if (pagina != null || fallida) return;
            generacion++;
            relojCarga = Stopwatch.StartNew();
            relojEtapa = Stopwatch.StartNew();
            pagina = new Uri(Origen + Path.GetFileName(archivo));
            string carpeta = Path.Combine(Path.GetDirectoryName(typeof(PanelWebMotor).Assembly.Location), "Web");
            try
            {
                if (!File.Exists(Path.Combine(carpeta, Path.GetFileName(archivo)))) throw new FileNotFoundException(archivo);
                // Se deja visible para que Chromium pinte; PanelWeb conserva el marco nativo por encima
                // hasta que el DOM recibe el modelo y ExecuteScriptAsync confirma la actualización.
                if (navegador == null)
                    navegador = new WebView2 { Dock = DockStyle.Fill, Visible = true, DefaultBackgroundColor = Tema.Fondo };
                navegador.Visible = true;
                navegador.Dock = DockStyle.Fill;
                Controls.Add(navegador);
                if (navegador.CoreWebView2 == null)
                    await navegador.EnsureCoreWebView2Async(await ObtenerEntornoCompartido());
                if (IsDisposed || fallida) return;
                ManejadorErrores.RegistrarEtapaCarga(Path.GetFileNameWithoutExtension(pagina.LocalPath), "control", (int)relojEtapa.ElapsedMilliseconds);
                relojEtapa.Restart();
                var core = navegador.CoreWebView2;
                if (!eventosCoreVinculados)
                {
                    core.SetVirtualHostNameToFolderMapping("appassets.example", carpeta, CoreWebView2HostResourceAccessKind.Deny);
                    // La navegación se limita al origen local mapeado y bloquea recursos externos.
                    core.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;
                    core.Settings.IsReputationCheckingRequired = false;
                    core.Settings.AreHostObjectsAllowed = false;
                    core.Settings.AreDevToolsEnabled = false;
                    core.Settings.AreDefaultContextMenusEnabled = false;
                    core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                    core.Settings.IsGeneralAutofillEnabled = false;
                    core.Settings.IsPasswordAutosaveEnabled = false;
                    core.NavigationStarting += (s, e) =>
                    {
                        e.Cancel = pagina == null || e.Uri != pagina.AbsoluteUri;
                        if (!e.Cancel) ultimaNavegacion = e.NavigationId;
                    };
                    core.FrameNavigationStarting += (s, e) => e.Cancel = true;
                    core.NewWindowRequested += (s, e) => e.Handled = true;
                    core.PermissionRequested += (s, e) => e.State = CoreWebView2PermissionState.Deny;
                    core.DownloadStarting += (s, e) => e.Cancel = true;
                    core.ProcessFailed += (s, e) => Desactivar(
                        new InvalidOperationException("WebView2 process failed: " + e.ProcessFailedKind));
                    core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
                    core.WebResourceRequested += (s, e) =>
                    {
                        if (!e.Request.Uri.StartsWith(Origen, StringComparison.Ordinal))
                            e.Response = core.Environment.CreateWebResourceResponse(null, 403, "Forbidden", "");
                    };
                    core.WebMessageReceived += Recibir;
                    core.NavigationCompleted += async (s, e) =>
                    {
                        if (IsDisposed || fallida || pagina == null || e.NavigationId != ultimaNavegacion) return;
                        if (!e.IsSuccess)
                        {
                            Desactivar(new InvalidOperationException("WebView2 navigation failed: " + e.WebErrorStatus));
                            return;
                        }
                        cargada = true;
                        ManejadorErrores.RegistrarEtapaCarga(Path.GetFileNameWithoutExtension(pagina.LocalPath), "navegacion", (int)relojEtapa.ElapsedMilliseconds);
                        relojEtapa.Restart();
                        await Renderizar();
                    };
                    await core.AddScriptToExecuteOnDocumentCreatedAsync(@"(() => {
                        if (window !== window.top) return;
                        let ultimoMovimiento = -Infinity;
                        // T-182: Windows le manda un movimiento a la vista que aparece bajo el puntero quieto, y Chromium lo
                        // entrega como confiable. Un pointermove cuenta solo si el puntero cambió de lugar; el primero solo anota.
                        let ultimaPosicion = null;
                        const registrar = evento => {
                            if (!evento.isTrusted) return;
                            if (evento.type === 'pointermove') {
                                const posicion = evento.screenX + ',' + evento.screenY;
                                const anterior = ultimaPosicion;
                                ultimaPosicion = posicion;
                                if (anterior === null || anterior === posicion) return;
                            }
                            if (evento.type === 'pointermove' || evento.type === 'wheel') {
                                const ahora = performance.now();
                                if (ahora - ultimoMovimiento < 500) return;
                                ultimoMovimiento = ahora;
                            }
                            window.chrome.webview.postMessage({tipo: 'actividadUsuario'});
                        };
                        for (const tipo of ['keydown','pointerdown','pointermove','wheel'])
                            window.addEventListener(tipo, registrar, {capture:true, passive:true});
                        window.eventAuraParadasTab = inverso => {
                            const activos = [...document.querySelectorAll(
                                'a[href],button,input,select,textarea,[tabindex],[contenteditable=true]')]
                                .filter(e => e.tabIndex >= 0 && !e.matches(':disabled,input[type=hidden]') &&
                                    !e.closest('[inert]') && e.getClientRects().length &&
                                    getComputedStyle(e).visibility === 'visible')
                                .sort((a,b) => (a.tabIndex || Infinity) - (b.tabIndex || Infinity));
                            return activos.filter(e => {
                                if (!e.matches('input[type=radio][name]')) return true;
                                const grupo = activos.filter(r => r.type === 'radio' && r.name === e.name && r.form === e.form);
                                return e === (grupo.find(r => r.checked) ||
                                    grupo[inverso ? grupo.length - 1 : 0]);
                            });
                        };
                        window.addEventListener('keydown', evento => {
                            if (!window.eventAuraTieneLateral || !evento.isTrusted || evento.defaultPrevented ||
                                evento.key !== 'Tab' || evento.altKey || evento.ctrlKey || evento.metaKey ||
                                document.querySelector('dialog[open]')) return;
                            const paradas = window.eventAuraParadasTab(evento.shiftKey);
                            const limite = paradas[evento.shiftKey ? 0 : paradas.length - 1];
                            if (limite !== document.activeElement) return;
                            evento.preventDefault();
                            window.chrome.webview.postMessage({tipo:'tabulacionFuera', adelante:!evento.shiftKey});
                        });
                    })()");
                    eventosCoreVinculados = true;
                }
                if (limpiezaAutocompletado == null)
                    limpiezaAutocompletado = LimpiarAutocompletado(core.Profile);
                await limpiezaAutocompletado;
                if (!IsDisposed && !fallida && pagina != null) core.Navigate(pagina.AbsoluteUri);
            }
            catch (Exception error)
            {
                Desactivar(error);
            }
        }

        private static async Task LimpiarAutocompletado(CoreWebView2Profile perfil)
        {
            try
            {
                await perfil.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.GeneralAutofill |
                    CoreWebView2BrowsingDataKinds.PasswordAutosave);
            }
            catch (Exception error)
            {
                ManejadorErrores.Registrar(error);
            }
        }

        public void Actualizar(object modelo)
        {
            datos = modelo;
            version++;
            if (cargada) _ = Renderizar();
        }

        private async Task Renderizar()
        {
            if (IsDisposed || fallida) return;
            int ciclo = generacion;
            int actual = version;
            try
            {
                string json = JsonConvert.SerializeObject(new { tema = Tema.VariablesWeb(), datos });
                string tieneLateral = (FindForm() as FormularioEventAura)?.LateralDeNavegacion() != null ? "true" : "false";
                // Correo real (SMTP) o simulado: las páginas de acceso ajustan sus textos (entrada-puente.js).
                string correoReal = SeleccionEnviadorCodigos.Actual is EnviadorSimulado ? "false" : "true";
                string respuesta = await navegador.ExecuteScriptAsync("(()=>{try{window.eventAuraTieneLateral=" +
                    tieneLateral + ";window.eventAuraCorreoReal=" + correoReal + ";return window.eventAuraActualizar(" + json + ");}catch(e){return 'EVENTAURA_ERROR:'+String(e&&e.message||e);}})()");
                if (IsDisposed || fallida || ciclo != generacion || actual != version) return;
                if (respuesta != "true")
                {
                    Desactivar(new InvalidOperationException("WebView2 did not render data: " + (respuesta ?? "<null>")));
                    return;
                }
                if (!mostrada)
                {
                    // T-195: la etapa «dom» se anota solo en el primer dibujo de la carga, no en cada actualización.
                    ManejadorErrores.RegistrarEtapaCarga(Path.GetFileNameWithoutExtension(pagina.LocalPath), "dom", (int)relojEtapa.ElapsedMilliseconds);
                    relojEtapa.Restart();
                    string aviso = JsonConvert.SerializeObject(new { tipo = "vistaPintada", ciclo, actual });
                    await navegador.ExecuteScriptAsync("requestAnimationFrame(()=>requestAnimationFrame(()=>chrome.webview.postMessage(" + aviso + ")))");
                }
            }
            catch (Exception error)
            {
                Desactivar(error);
            }
        }

        private static Task<CoreWebView2Environment> ObtenerEntornoCompartido()
        {
            lock (bloqueoEntorno)
            {
                if (entorno != null && !entorno.IsFaulted) return entorno;
                string perfilPruebas = Environment.GetEnvironmentVariable("EVENTAURA_WEBVIEW2_USER_DATA");
                string carpetaDatos;
                if (string.IsNullOrWhiteSpace(perfilPruebas))
                    carpetaDatos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EventAura", "WebView2");
                else
                {
                    if (perfilWebPrueba == null)
                        perfilWebPrueba = Path.Combine(perfilPruebas, Guid.NewGuid().ToString("N"));
                    carpetaDatos = perfilWebPrueba;
                }
                entorno = CoreWebView2Environment.CreateAsync(null, carpetaDatos,
                    new CoreWebView2EnvironmentOptions("--disable-background-networking --disable-component-update --disable-sync --no-pings"));
                return entorno;
            }
        }

        private void Recibir(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (pagina == null || e.Source != pagina.AbsoluteUri) return;
            JObject mensaje;
            try { mensaje = JObject.Parse(e.WebMessageAsJson); }
            catch (JsonException) { return; }
            if (mensaje["tipo"]?.ToString() == "vistaPintada")
            {
                if (mostrada || (int?)mensaje["ciclo"] != generacion || (int?)mensaje["actual"] != version) return;
                mostrada = true;
                ManejadorErrores.RegistrarCarga(Path.GetFileNameWithoutExtension(pagina.LocalPath), (int)relojCarga.ElapsedMilliseconds);
                VistaLista?.Invoke(null);
                return;
            }
            if (mensaje["tipo"]?.ToString() == "tabulacionFuera")
            {
                if (mostrada && Visible && Parent is PanelWeb panel && FindForm() is FormularioEventAura formulario)
                    formulario.TabularDesde(panel, (bool?)mensaje["adelante"] == true);
                return;
            }
            if (mensaje["tipo"]?.ToString() == "actividadUsuario")
            {
                if (mostrada && Visible && ControlSesionInactiva.HuboEntradaRealReciente()) GestorSesion.Instance.RegistrarActividad();
                return;
            }
            if (mensaje["tipo"]?.ToString() == "escape") Escape?.Invoke(null);
            else Mensaje?.Invoke(mensaje.ToString(Formatting.None));
        }

        public bool IntentarReciclar()
        {
            if (fallida || !mostrada || navegador == null || (motoresEnEspera != null && motoresEnEspera.Count >= MaximoMotoresEnEspera)) return false;
            VistaLista = VistaNoDisponible = Mensaje = Escape = null;
            navegador.Visible = false;
            try { navegador.CoreWebView2?.Stop(); } catch (Exception error) { Trace.WriteLine(error); }
            generacion++;
            Parent = null;
            pagina = null; datos = null; version = 0; cargada = false; mostrada = false; ultimaNavegacion = 0; relojCarga = null; relojEtapa = null;
            if (motoresEnEspera == null) motoresEnEspera = new System.Collections.Generic.Stack<PanelWebMotor>();
            motoresEnEspera.Push(this);
            caducidad = new System.Windows.Forms.Timer { Interval = 3000 };
            caducidad.Tick += (s, e) => LiberarMotoresEnEspera();
            caducidad.Start();
            return true;
        }

        public static void LiberarMotoresEnEspera()
        {
            while (motoresEnEspera != null && motoresEnEspera.Count > 0)
            {
                var motor = motoresEnEspera.Pop();
                motor.caducidad?.Dispose();
                motor.Dispose();
            }
        }

        private void Desactivar(Exception motivo = null)
        {
            if (IsDisposed || fallida) return;
            if (motivo != null) ManejadorErrores.Registrar(motivo);
            fallida = true;
            Hide();
            VistaNoDisponible?.Invoke(null);
        }
    }
}
