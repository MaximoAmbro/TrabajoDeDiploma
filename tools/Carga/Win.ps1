Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Win {
  [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int hh, bool r);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
  [StructLayout(LayoutKind.Sequential)] public struct R { public int L, T, Rr, B; }
  [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out R r);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
}
"@
function Hwnd($p) { $p.Refresh(); [IntPtr]((Ventanas $p)[0].Current.NativeWindowHandle) }
function Frente($p) { $h = Hwnd $p; [Win]::keybd_event(0x12,0,0,[UIntPtr]::Zero); [Win]::keybd_event(0x12,0,2,[UIntPtr]::Zero); [Win]::ShowWindow($h, 9) | Out-Null; [Win]::SetForegroundWindow($h) | Out-Null; Start-Sleep -Milliseconds 400 }
function Tamano($p, $Ancho, $Alto) {
  $h = Hwnd $p; [Win]::ShowWindow($h, 9) | Out-Null; [Win]::MoveWindow($h, 20, 10, $Ancho, $Alto, $true) | Out-Null; Start-Sleep 2
  $r = New-Object Win+R; $c = New-Object Win+R; [Win]::GetWindowRect($h, [ref]$r) | Out-Null; [Win]::GetClientRect($h, [ref]$c) | Out-Null
  "ventana {0}x{1}, área cliente {2}x{3}" -f ($r.Rr - $r.L), ($r.B - $r.T), $c.Rr, $c.B
}
$script:MenuCliente = @{ 'Inicio' = 139; 'Eventos disponibles' = 179; 'Mis entradas' = 251; 'Mi suscripción' = 291; 'Solicitar ser Organizador' = 363; 'Cambiar contraseña' = 403; 'Cerrar sesión' = 443 }
function Menu($p, $nombre, $tabla = $MenuCliente) { Frente $p; $r = (Ventanas $p)[0].Current.BoundingRectangle; [Raton]::Clic([int]$r.X + 110, [int]$r.Y + $tabla[$nombre]); Start-Sleep 6 }
