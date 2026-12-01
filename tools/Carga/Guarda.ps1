# Guarda del escritorio: ningun clic, tecla ni captura sale si no es sobre la ventana de EventAura.
# Se pregunta antes de CADA envio: (1) la ventana del frente es de un Visual.exe; (2) el punto del clic cae
# sobre esa aplicacion; (3) nadie uso el mouse o el teclado desde nuestro ultimo envio. Si algo falla, lanza
# "ESCRITORIO:" y no se envia nada. Nunca se le saca el frente a un programa a pantalla completa ni a una
# persona que uso la PC hace menos de $env:EA_INACTIVO segundos (180 por omision).
$ErrorActionPreference = 'Stop'
Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing @"
using System; using System.Diagnostics; using System.Drawing; using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms;
public static class Guarda {
  [StructLayout(LayoutKind.Sequential)] public struct P { public int X, Y; }
  [StructLayout(LayoutKind.Sequential)] public struct U { public uint cb, t; }
  [StructLayout(LayoutKind.Sequential)] public struct R { public int L, T, Rr, B; }
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(P p);
  [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref U l);
  [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, uint x, uint y, uint d, UIntPtr e);
  static uint propio = 0; static bool activo = false; const uint Margen = 400;
  static uint Ultima() { var l = new U(); l.cb = 8; GetLastInputInfo(ref l); return l.t; }
  public static int Inactivo() { return (int)(unchecked((uint)Environment.TickCount - Ultima()) / 1000); }
  public static int Pid(IntPtr h) { uint q; GetWindowThreadProcessId(h, out q); return (int)q; }
  static string Nombre(IntPtr h) { try { return Process.GetProcessById(Pid(h)).ProcessName; } catch { return "?"; } }
  public static bool EsMia(IntPtr h) { return h != IntPtr.Zero && Nombre(h) == "Visual"; }
  public static string AlFrente() { return Nombre(GetForegroundWindow()); }
  static bool Completa(IntPtr h) {
    R r; if (h == IntPtr.Zero || !GetWindowRect(h, out r)) return false;
    string n = Nombre(h); if (n == "explorer" || n == "Visual") return false;
    var b = Screen.FromHandle(h).Bounds; return r.L <= b.Left && r.T <= b.Top && r.Rr >= b.Right && r.B >= b.Bottom;
  }
  static void Falla(string s) { throw new InvalidOperationException("ESCRITORIO: " + s); }
  // El ultimo envio propio queda en un archivo: otro proceso de la misma verificacion lo reconoce.
  static readonly string Huella = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "eventaura-guarda.txt");
  static bool Propia() { try { return unchecked((int)(Ultima() - uint.Parse(System.IO.File.ReadAllText(Huella)))) <= 0 && Inactivo() < 1800; } catch { return false; } }
  public static void Ajena() {
    if (!activo) {
      int espera; if (!int.TryParse(Environment.GetEnvironmentVariable("EA_INACTIVO"), out espera)) espera = 180;
      if (!Propia() && Inactivo() < espera) Falla("hubo actividad hace " + Inactivo() + " s");
      activo = true; propio = unchecked((uint)Environment.TickCount + Margen); return;
    }
    if (unchecked((int)(Ultima() - propio)) > 0) Falla("actividad ajena desde el ultimo envio");
  }
  public static void Frente() { IntPtr h = GetForegroundWindow(); if (!EsMia(h)) Falla("al frente esta " + Nombre(h)); }
  static void Marca() { Thread.Sleep(60); propio = unchecked((uint)Environment.TickCount + Margen); try { System.IO.File.WriteAllText(Huella, propio.ToString()); } catch { } }
  public static void Clic(int x, int y) {
    Ajena(); Frente(); var p = new P { X = x, Y = y };
    IntPtr h = GetAncestor(WindowFromPoint(p), 2); if (!EsMia(h)) Falla("el punto " + x + "," + y + " es de " + Nombre(h));
    SetCursorPos(x, y); mouse_event(2,0,0,0,UIntPtr.Zero); mouse_event(4,0,0,0,UIntPtr.Zero); Marca();
  }
  public static void Teclas(string t) { Ajena(); Frente(); SendKeys.SendWait(t); Marca(); }
  // Trae la ventana sin simular Alt: esa tecla le llegaria a quien este al frente.
  public static void Traer(IntPtr h) {
    Ajena(); if (EsMia(GetForegroundWindow())) return;
    if (Completa(GetForegroundWindow())) Falla("hay un programa a pantalla completa: " + AlFrente());
    SetForegroundWindow(h); Thread.Sleep(400);
    if (!EsMia(GetForegroundWindow())) { ShowWindow(h, 6); Thread.Sleep(300); ShowWindow(h, 9); SetForegroundWindow(h); Thread.Sleep(700); }
    Frente();
  }
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out R r, int t);
  // Captura recortada a la ventana: el borde visible (DWM, sin los 7 px invisibles), 2 px menos por lado y las
  // esquinas redondeadas rellenas. Nunca entra lo que hay detras, la barra de tareas ni un aviso.
  public static void Capturar(IntPtr h, string ruta) {
    if (!EsMia(h)) Falla("la ventana a capturar es de " + Nombre(h));
    R r; if (DwmGetWindowAttribute(h, 9, out r, 16) != 0) Falla("no se pudo medir la ventana");
    var s = Screen.FromHandle(h).WorkingArea;
    int l = Math.Max(r.L + 2, s.Left), t = Math.Max(r.T + 2, s.Top), d = Math.Min(r.Rr - 2, s.Right), b = Math.Min(r.B - 2, s.Bottom);
    Limpia(l, t, d, b);
    using (var m = new Bitmap(d - l, b - t)) {
      using (var g = Graphics.FromImage(m)) g.CopyFromScreen(l, t, 0, 0, m.Size);
      for (int i = 0; i < 8; i++) for (int j = 0; j < 8; j++) if ((7.5 - i) * (7.5 - i) + (7.5 - j) * (7.5 - j) > 49)
        for (int q = 0; q < 4; q++) {
          int x = (q & 1) == 0 ? i : m.Width - 1 - i, y = (q & 2) == 0 ? j : m.Height - 1 - j;
          m.SetPixel(x, y, (q & 2) == 0 ? m.GetPixel(m.Width / 2, 4) : m.GetPixel((q & 1) == 0 ? 9 : m.Width - 10, m.Height - 10));
        }
      Limpia(l, t, d, b); m.Save(ruta);
    }
  }
  // Para capturar: toda la superficie (salvo el borde) tiene que ser de la aplicacion.
  public static void Limpia(int l, int t, int r, int b) {
    Ajena(); Frente(); int mio = Pid(GetForegroundWindow());   // por numero de proceso: preguntar el nombre en cada punto tarda segundos y los avisos se borran
    for (int x = l + 14; x < r - 14; x += 24) for (int y = t + 14; y < b - 14; y += 24) {
      IntPtr h = GetAncestor(WindowFromPoint(new P { X = x, Y = y }), 2);
      if (Pid(h) != mio) Falla("la captura tendria una ventana de " + Nombre(h) + " en " + x + "," + y);
    }
  }
}
"@
