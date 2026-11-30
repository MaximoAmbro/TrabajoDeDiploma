// Banco de pruebas de la carga de WebView2, independiente de Visual/. Cada ejecución es un proceso
// nuevo con una sola variante. Escribe una línea CSV por carga. Lo maneja Correr.ps1.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

static class Banco
{
    static Dictionary<string, string> op = new Dictionary<string, string>();
    static string Op(string k, string d) { string v; return op.TryGetValue(k, out v) ? v : d; }
    static Form form;
    static readonly Color Fondo = Color.FromArgb(0xF4, 0xF5, 0xF7);
    static Task<CoreWebView2Environment> compartido;
    static int numeroUdf;
    static string paginas, host, argumentos, udf;
    static bool archivo, entornoPorPanel, sinSmartScreen, conFiltro, instantaneas;
    static StreamWriter salida;

    [STAThread]
    static void Main(string[] a)
    {
        foreach (string x in a) { int i = x.IndexOf('='); op[x.Substring(0, i)] = x.Substring(i + 1); }
        paginas = Op("paginas", ""); host = Op("host", "eventaura.local"); argumentos = Op("args", "").Replace('_', ' ');
        udf = Op("udf", Path.Combine(Path.GetTempPath(), "banco-" + Guid.NewGuid().ToString("N")));
        archivo = Op("archivo", "0") == "1"; entornoPorPanel = Op("porpanel", "0") == "1";
        sinSmartScreen = Op("sinsmartscreen", "0") == "1"; conFiltro = Op("filtro", "1") == "1";
        instantaneas = Op("fotos", "") != "";
        salida = new StreamWriter(Op("csv", "banco.csv"), true);
        Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR", "FFF4F5F7");
        Application.EnableVisualStyles();
        form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(40, 40), ClientSize = new Size(1000, 640), TopMost = true, BackColor = Fondo, Text = "Banco" };
        form.Shown += async (s, e) =>
        {
            try { await Task.Delay(300); await Correr(); }
            catch (Exception ex) { salida.WriteLine("ERROR;" + Op("nombre", "") + ";" + ex.Message.Replace(';', ',').Replace("\r\n", " ")); }
            salida.Dispose(); form.Close();
        };
        Application.Run(form);
        try { if (Op("borrar", "1") == "1") { Thread.Sleep(800); foreach (string d in Directory.GetDirectories(Path.GetDirectoryName(udf), Path.GetFileName(udf) + "*")) Directory.Delete(d, true); } } catch { }
    }

    static async Task Correr()
    {
        int reps = int.Parse(Op("reps", "5"));
        string pagina = Op("pagina", "acceso.html");
        string modo = Op("modo", "carga");
        if (modo == "pool") { await Pool(pagina, reps); return; }
        if (modo == "unico") { await Unico(reps); return; }
        if (modo == "recorrido") { await Recorrido(); return; }
        for (int i = 0; i < reps; i++)
        {
            var panel = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Fondo };
            await Cargar(panel, pagina, i == 0 ? "frio" : "tibio", true);
            panel.Dispose();
            await Task.Delay(250);
        }
    }

    static Task<CoreWebView2Environment> Entorno()
    {
        if (!entornoPorPanel && compartido != null) return compartido;
        string carpeta = entornoPorPanel ? udf + "-" + (numeroUdf++) : udf;
        var t = CoreWebView2Environment.CreateAsync(null, carpeta, new CoreWebView2EnvironmentOptions(argumentos));
        if (!entornoPorPanel) compartido = t;
        return t;
    }

    static async Task Preparar(WebView2 panel)
    {
        await panel.EnsureCoreWebView2Async(await Entorno());
        var core = panel.CoreWebView2;
        if (!archivo) core.SetVirtualHostNameToFolderMapping(host, paginas, CoreWebView2HostResourceAccessKind.Deny);
        if (Op("claro", "0") == "1") core.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;
        if (sinSmartScreen) core.Settings.IsReputationCheckingRequired = false;
        if (conFiltro)
        {
            core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += (s, e) => { };
        }
    }

    static string Url(string pagina) { return archivo ? new Uri(Path.Combine(paginas, pagina)).AbsoluteUri : "https://" + host + "/" + pagina; }

    // Carga una página en un panel y mide: control listo, NavigationCompleted, primer pintado igual al final.
    static async Task Cargar(WebView2 panel, string pagina, string estado, bool nuevo)
    {
        Directory.CreateDirectory(udf);
        var reloj = Stopwatch.StartNew();
        var camara = new Camara(form.RectangleToScreen(form.ClientRectangle), reloj);
        camara.Iniciar();
        if (nuevo) { form.Controls.Add(panel); panel.BringToFront(); await Preparar(panel); }
        else { panel.Visible = true; panel.BringToFront(); }
        long control = reloj.ElapsedMilliseconds;
        var fin = new TaskCompletionSource<bool>();
        EventHandler<CoreWebView2NavigationCompletedEventArgs> alTerminar = (s, e) => fin.TrySetResult(e.IsSuccess);
        panel.CoreWebView2.NavigationCompleted += alTerminar;
        panel.CoreWebView2.Navigate(Url(pagina));
        bool ok = await fin.Task;
        long nav = reloj.ElapsedMilliseconds;
        panel.CoreWebView2.NavigationCompleted -= alTerminar;
        await Task.Delay(700);
        camara.Terminar();
        Camara.Resultado r = camara.Analizar(Op("fotos", ""), Op("nombre", "") + "-" + estado);
        salida.WriteLine(string.Join(";", new[] { Op("nombre", ""), pagina, estado, ok ? "ok" : "falla", control.ToString(), (nav - control).ToString(), nav.ToString(), r.Pintado.ToString("0"), r.Negro.ToString("0.0", CultureInfo.InvariantCulture), r.Color }));
        salida.Flush();
    }

    // e) paneles creados y ocultos de antemano; se mide mostrar y navegar uno.
    static async Task Pool(string pagina, int reps)
    {
        var lista = new List<WebView2>();
        for (int i = 0; i < reps; i++)
        {
            var p = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Fondo };
            form.Controls.Add(p); await Preparar(p);
            if (Op("precarga", "0") == "1")
            {
                var f = new TaskCompletionSource<bool>(); p.CoreWebView2.NavigationCompleted += (s, e) => f.TrySetResult(true);
                p.CoreWebView2.Navigate("about:blank"); await f.Task;
            }
            p.Visible = false; lista.Add(p);
        }
        await Task.Delay(1000);
        foreach (WebView2 p in lista) { await Cargar(p, pagina, "pool", false); p.Visible = false; await Task.Delay(200); }
    }

    // f) un solo WebView2: cambiar el contenido por script, sin navegar.
    static async Task Unico(int reps)
    {
        var panel = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Fondo };
        await Cargar(panel, "gestion.html", "frio", true);
        string[] vistas = { "locales", "auditoria", "eventosLocal", "historial" };
        for (int i = 0; i < reps; i++)
        {
            var reloj = Stopwatch.StartNew();
            var camara = new Camara(form.RectangleToScreen(form.ClientRectangle), reloj); camara.Iniciar();
            string json = "{\"tema\":{},\"datos\":{\"vista\":\"" + vistas[i % vistas.Length] + "\",\"locales\":[],\"eventos\":[],\"filas\":[],\"entradas\":[]}}";
            string resp = await panel.CoreWebView2.ExecuteScriptAsync("(()=>{try{return window.eventAuraActualizar(" + json + ")}catch(e){return String(e)}})()");
            long ms = reloj.ElapsedMilliseconds;
            await Task.Delay(500); camara.Terminar();
            Camara.Resultado r = camara.Analizar("", "");
            salida.WriteLine(string.Join(";", new[] { Op("nombre", ""), vistas[i % vistas.Length], "cambio", resp == "true" ? "ok" : "falla", "0", ms.ToString(), ms.ToString(), r.Pintado.ToString("0"), r.Negro.ToString("0.0", CultureInfo.InvariantCulture), r.Color }));
        }
    }

    // Memoria: 14 vistas dos veces con un panel nuevo por vista (o un pool de 1, si reutilizar=1).
    static async Task Recorrido()
    {
        string[] v = { "bienvenida", "acceso", "alta-cuenta", "recuperar-clave", "catalogo", "ficha-evento", "armador-paquete", "pago", "confirmacion", "suscripcion", "cambiar-clave", "gestion", "datos", "gestion" };
        WebView2 unico = null;
        for (int vuelta = 1; vuelta <= int.Parse(Op("vueltas", "2")); vuelta++)
        {
            foreach (string n in v)
            {
                WebView2 p = unico ?? new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = Fondo };
                bool nuevo = p.CoreWebView2 == null;
                await Cargar(p, n + ".html", "vuelta" + vuelta, nuevo);
                if (Op("reutilizar", "0") == "1") unico = p; else if (Op("liberar", "1") == "1") p.Dispose();
            }
            await Task.Delay(2500);
            var ids = compartido != null ? (await compartido).GetProcessInfos().Select(x => (int)x.ProcessId).ToList() : new List<int>();
            long priv = 0, res = 0; int n2 = 0;
            foreach (int id in ids) try { var q = Process.GetProcessById(id); priv += q.PrivateMemorySize64; res += q.WorkingSet64; n2++; } catch { }
            salida.WriteLine("MEMORIA;" + Op("nombre", "") + ";vuelta" + vuelta + ";" + n2 + ";" + priv / 1048576 + ";" + res / 1048576); salida.Flush();
        }
    }
}

// Fotografía la ventana cada ~15 ms desde otro hilo y compara con el último fotograma.
class Camara
{
    public class Resultado { public double Pintado, Negro; public string Color; }
    class Foto { public double Ms; public byte[] P; }
    readonly Rectangle zona; readonly Stopwatch reloj; readonly List<Foto> fotos = new List<Foto>(); volatile bool seguir = true; Thread hilo;
    const int Paso = 4; int ancho, alto;
    public Camara(Rectangle z, Stopwatch r) { zona = z; reloj = r; }
    public void Iniciar()
    {
        ancho = zona.Width / Paso; alto = zona.Height / Paso;
        hilo = new Thread(() =>
        {
            using (var grande = new Bitmap(zona.Width, zona.Height, PixelFormat.Format24bppRgb))
                while (seguir)
                {
                    double ms = reloj.Elapsed.TotalMilliseconds;
                    using (Graphics g = Graphics.FromImage(grande)) g.CopyFromScreen(zona.Location, Point.Empty, zona.Size);
                    var d = grande.LockBits(new Rectangle(0, 0, zona.Width, zona.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                    var p = new byte[ancho * alto * 3]; var fila = new byte[d.Stride];
                    for (int y = 0; y < alto; y++)
                    {
                        Marshal.Copy(IntPtr.Add(d.Scan0, y * Paso * d.Stride), fila, 0, d.Stride);
                        for (int x = 0; x < ancho; x++) for (int c = 0; c < 3; c++) p[(y * ancho + x) * 3 + c] = fila[x * Paso * 3 + c];
                    }
                    grande.UnlockBits(d);
                    fotos.Add(new Foto { Ms = ms, P = p });
                    Thread.Sleep(5);
                }
        }) { IsBackground = true };
        hilo.Start();
    }
    public void Terminar() { seguir = false; hilo.Join(); }
    public Resultado Analizar(string carpeta, string nombre)
    {
        byte[] fin = fotos[fotos.Count - 1].P; int n = fin.Length / 3; double pintado = 0, negro = 0; var colores = new Dictionary<int, int>();
        for (int i = 0; i < fotos.Count; i++)
        {
            byte[] p = fotos[i].P; int dif = 0, neg = 0;
            for (int k = 0; k < p.Length; k += 3)
            {
                if (Math.Abs(p[k] - fin[k]) + Math.Abs(p[k + 1] - fin[k + 1]) + Math.Abs(p[k + 2] - fin[k + 2]) > 30) dif++;
                if (p[k] < 30 && p[k + 1] < 30 && p[k + 2] < 30) neg++;
            }
            if (dif > n / 100) pintado = i + 1 < fotos.Count ? fotos[i + 1].Ms : fotos[i].Ms;
            negro = Math.Max(negro, 100.0 * neg / n);
            if (dif > n / 10) // todavía no está el contenido: color del centro
            {
                int c = (alto / 2 * ancho + ancho / 2) * 3; int rgb = (p[c + 2] << 16) | (p[c + 1] << 8) | p[c];
                int v; colores.TryGetValue(rgb, out v); colores[rgb] = v + 1;
            }
        }
        if (carpeta != "") { var b = new Bitmap(ancho, alto); for (int y = 0; y < alto; y++) for (int x = 0; x < ancho; x++) { int k = (y * ancho + x) * 3; b.SetPixel(x, y, Color.FromArgb(fin[k + 2], fin[k + 1], fin[k])); } b.Save(Path.Combine(carpeta, nombre + ".png")); }
        string color = colores.Count == 0 ? "-" : "#" + colores.OrderByDescending(x => x.Value).First().Key.ToString("X6");
        return new Resultado { Pintado = pintado, Negro = negro, Color = color };
    }
}
