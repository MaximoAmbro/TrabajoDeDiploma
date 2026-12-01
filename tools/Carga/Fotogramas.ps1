# Mide cuánto tarda una pantalla en pintar: hace clic en (x, y) y captura la región indicada
# cada pocos milisegundos durante $Ms. Devuelve, por fotograma, el tiempo, la proporción de
# píxeles casi negros y la diferencia con el último fotograma (el estado final).
Add-Type -ReferencedAssemblies System.Drawing, System.Windows.Forms -TypeDefinition @"
using System; using System.Collections.Generic; using System.Diagnostics; using System.Drawing;
using System.Drawing.Imaging; using System.Runtime.InteropServices;
public class Fotograma { public double Ms; public double Negro; public double Diferencia; public double Luz; public double Cambio; public Bitmap Imagen; }
public static class Grabador {
  [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, uint x, uint y, uint d, UIntPtr e);
  [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  static byte[] Pixeles(Bitmap b) {
    var d = b.LockBits(new Rectangle(0,0,b.Width,b.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
    var a = new byte[d.Stride * b.Height]; Marshal.Copy(d.Scan0, a, 0, a.Length); b.UnlockBits(d); return a;
  }
  // tecla: 0 = clic en (x, y); otro = código virtual de tecla.
  public static int escala = 1;
  public static List<Fotograma> Medir(int x, int y, int tecla, Rectangle r, int ms) {
    zona = r; var grande = new Bitmap(r.Width, r.Height, PixelFormat.Format24bppRgb);
    var lista = new List<Fotograma>(); var sw = new Stopwatch();
    Action capturar = () => {
      var b = new Bitmap(r.Width / escala, r.Height / escala, PixelFormat.Format24bppRgb);
      using (var g = Graphics.FromImage(grande)) g.CopyFromScreen(r.X, r.Y, 0, 0, r.Size);
      using (var g = Graphics.FromImage(b)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor; g.DrawImage(grande, 0, 0, b.Width, b.Height); }
      lista.Add(new Fotograma { Ms = sw.Elapsed.TotalMilliseconds, Imagen = b });
    };
    sw.Start(); capturar(); capturar();
    double cero = sw.Elapsed.TotalMilliseconds;
    // Misma regla que Guarda.ps1: si al frente no hay un Visual.exe, no se envía nada.
    uint q; GetWindowThreadProcessId(GetForegroundWindow(), out q); if (Process.GetProcessById((int)q).ProcessName != "Visual") throw new InvalidOperationException("ESCRITORIO: al frente no está EventAura");
    if (tecla == 0) { SetCursorPos(x, y); mouse_event(2,0,0,0,UIntPtr.Zero); mouse_event(4,0,0,0,UIntPtr.Zero); }
    else { keybd_event((byte)tecla,0,0,UIntPtr.Zero); keybd_event((byte)tecla,0,2,UIntPtr.Zero); }
    while (sw.Elapsed.TotalMilliseconds - cero < ms) { double antes = sw.Elapsed.TotalMilliseconds; capturar(); int resto = 25 - (int)(sw.Elapsed.TotalMilliseconds - antes); if (resto > 0) System.Threading.Thread.Sleep(resto); }
    foreach (var f in lista) f.Ms -= cero;
    return lista;
  }
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  // Guarda solo la zona de la ventana del frente, y solo si es de EventAura: nunca el escritorio.
  static Rectangle zona;
  public static void Guardar(Bitmap b, string ruta) {
    uint q; GetWindowThreadProcessId(GetForegroundWindow(), out q); if (Process.GetProcessById((int)q).ProcessName != "Visual") return;
    var f = Frente(); var c = Rectangle.FromLTRB((f.Left + 10 - zona.X) / escala, (f.Top + 2 - zona.Y) / escala, (f.Right - 10 - zona.X) / escala, (f.Bottom - 10 - zona.Y) / escala);
    c.Intersect(new Rectangle(0, 0, b.Width, b.Height)); if (c.Width < 1 || c.Height < 1) return;
    using (var m = b.Clone(c, b.PixelFormat)) m.Save(ruta);
  }
  [StructLayout(LayoutKind.Sequential)] public struct RR { public int L, T, R, B; }
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RR r);
  public static Rectangle Frente() { RR r; GetWindowRect(GetForegroundWindow(), out r); return Rectangle.FromLTRB(r.L, r.T, r.R, r.B); }
  // Estadísticas dentro de z (coordenadas de pantalla), sin la barra de título.
  public static void Analizar(List<Fotograma> lista, Rectangle z) {
    int e = escala; var a = Rectangle.FromLTRB(Math.Max(0, (z.Left + 8) / e), Math.Max(0, (z.Top + 32) / e),
      Math.Min(lista[0].Imagen.Width, (z.Right - 8) / e), Math.Min(lista[0].Imagen.Height, (z.Bottom - 8) / e));
    int ancho = lista[0].Imagen.Width;
    var fin = Pixeles(lista[lista.Count - 1].Imagen); byte[] previo = null;
    int stride = ((ancho * 3) + 3) & ~3;
    foreach (var f in lista) {
      var p = Pixeles(f.Imagen); long negros = 0, distintos = 0, total = 0, movidos = 0; double luz = 0;
      for (int y = a.Top; y < a.Bottom; y += 2) for (int x = a.Left; x < a.Right; x += 2) {
        int i = y * stride + x * 3;
        int l = (p[i] + p[i+1] + p[i+2]) / 3; luz += l; total++;
        if (p[i] < 30 && p[i+1] < 30 && p[i+2] < 30) negros++;
        if (Math.Abs(p[i]-fin[i]) + Math.Abs(p[i+1]-fin[i+1]) + Math.Abs(p[i+2]-fin[i+2]) > 30) distintos++;
        if (previo != null && Math.Abs(p[i]-previo[i]) + Math.Abs(p[i+1]-previo[i+1]) + Math.Abs(p[i+2]-previo[i+2]) > 30) movidos++;
      }
      f.Negro = (double)negros / total; f.Diferencia = (double)distintos / total; f.Luz = luz / total; f.Cambio = (double)movidos / total; previo = p;
    }
  }
}
"@

# Resume una medición: primer cambio visible, fotogramas negros y momento en que queda igual al final.
function Resumir($lista, $nombre, $carpeta) {
  $base = $lista[0]
  $cambio = $lista | Where-Object { $_.Ms -gt 0 -and $_.Diferencia -lt $base.Diferencia - 0.02 } | Select-Object -First 1
  $negros = @($lista | Where-Object { $_.Ms -gt 0 -and $_.Negro -gt 0.10 })
  $estable = $null
  for ($i = $lista.Count - 1; $i -ge 0; $i--) { if ($lista[$i].Diferencia -gt 0.01) { $estable = $lista[[Math]::Min($i + 1, $lista.Count - 1)]; break } }
  if (-not $estable) { $estable = $lista[0] }
  $intervalo = ($lista[-1].Ms - $lista[1].Ms) / [Math]::Max(1, $lista.Count - 2)
  if ($carpeta) {
    $seguro = $nombre -replace '[^\w-]', '-'
    if ($negros.Count) { [Grabador]::Guardar($negros[0].Imagen, (Join-Path $carpeta "$seguro-negro.png")) }
    $mitad = $lista | Where-Object { $_.Ms -ge ($estable.Ms / 2) } | Select-Object -First 1
    if ($mitad) { [Grabador]::Guardar($mitad.Imagen, (Join-Path $carpeta "$seguro-mitad.png")) }
    [Grabador]::Guardar($lista[-1].Imagen, (Join-Path $carpeta "$seguro-final.png"))
  }
  $maxNegro = ($lista | Where-Object { $_.Ms -gt 0 } | Measure-Object Negro -Maximum).Maximum
  [pscustomobject]@{
    Pantalla = $nombre
    Fotogramas = $lista.Count
    'Cada (ms)' = [Math]::Round($intervalo)
    'Negro antes (%)' = [Math]::Round($base.Negro * 100)
    'Negro máx (%)' = [Math]::Round($maxNegro * 100)
    'Con negro (ms)' = if ($negros.Count) { [Math]::Round($negros[-1].Ms - $negros[0].Ms + $intervalo) } else { 0 }
    'Negro desde (ms)' = if ($negros.Count) { [Math]::Round($negros[0].Ms) } else { $null }
    'Primer cambio (ms)' = if ($cambio) { [Math]::Round($cambio.Ms) } else { $null }
    'Final (ms)' = [Math]::Round($estable.Ms)
  }
  foreach ($f in $lista) { $f.Imagen.Dispose() }
}

function Etapas($lista, $nombre, $carpeta) {
  # Tramos: un cambio de más del 2 % de la zona entre fotogramas seguidos abre un tramo nuevo.
  $seguro = $nombre -replace '[^\w-]', '-'; $n = 0; $salida = @()
  for ($i = 1; $i -lt $lista.Count; $i++) {
    if ($lista[$i].Ms -gt 0 -and $lista[$i].Cambio -gt 0.02) {
      $n++; $salida += ("{0:N0} ms ({1:P0} de la zona cambia; negro {2:P0})" -f $lista[$i].Ms, $lista[$i].Cambio, $lista[$i].Negro)
      if ($carpeta -and $n -le 6) { [Grabador]::Guardar($lista[[Math]::Min($i + 1, $lista.Count - 1)].Imagen, (Join-Path $carpeta ("{0}-tramo{1}-{2:0}ms.png" -f $seguro, $n, $lista[$i].Ms))) }
    }
  }
  $salida -join ' | '
}