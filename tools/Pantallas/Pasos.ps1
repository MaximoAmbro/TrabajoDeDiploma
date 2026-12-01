# Los pasos «pausa:» de capturas.csv hechos por el script, para Tomar.ps1 -Auto. Datos inventados.
# Cada bloque deja la pantalla como la pide la lista. Usa solo nombres accesibles, no coordenadas,
# salvo el menú lateral. Se detiene si la ventana del frente no es la de la aplicación.
Add-Type @"
using System;using System.Text;using System.Collections.Generic;using System.Runtime.InteropServices;
public static class Vent{
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h,int a,out R r,int t);
 [StructLayout(LayoutKind.Sequential)] public struct R{public int L,T,Rr,B;}
 delegate bool E(IntPtr h,IntPtr l);
 [DllImport("user32.dll")] static extern bool EnumWindows(E e,IntPtr l);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] static extern int GetWindowText(IntPtr h,StringBuilder s,int n);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
 public static string Titulo(IntPtr h){var s=new StringBuilder(200);GetWindowText(h,s,200);return s.ToString();}
 public static List<IntPtr> De(int pid){var r=new List<IntPtr>();EnumWindows((h,l)=>{uint q;GetWindowThreadProcessId(h,out q);if(q==pid&&IsWindowVisible(h)&&Titulo(h)!="")r.Add(h);return true;},IntPtr.Zero);return r;}
}
"@
[void][Vent]::SetProcessDPIAware()
function Arriba { [Vent]::De($p.Id)[0] }
function Raiz { $UAE::FromHandle((Arriba)) }
function Mia { if (-not ([Vent]::De($p.Id) -contains [Vent]::GetForegroundWindow())) { throw 'La ventana del frente no es la de la aplicación.' } }
function Traer {
  if ([Vent]::De($p.Id) -contains [Vent]::GetForegroundWindow()) { return }
  [void][Vent]::SetForegroundWindow((Arriba)); Start-Sleep -Milliseconds 400
  # Windows puede negar el cambio de ventana; con Alt lo permite. Solo si hizo falta: Alt se come el Esc siguiente.
  if (-not ([Vent]::De($p.Id) -contains [Vent]::GetForegroundWindow())) { [Win]::keybd_event(0x12,0,0,[UIntPtr]::Zero); [Win]::keybd_event(0x12,0,2,[UIntPtr]::Zero); [void][Vent]::SetForegroundWindow((Arriba)); Start-Sleep -Milliseconds 400 }
  Mia
}
function Tecla($t) { Mia; [System.Windows.Forms.SendKeys]::SendWait($t); Start-Sleep -Milliseconds 700 }
function Texto($t) { Tecla ($t -replace '([+^%~(){}\[\]])', '{$1}') }
function Tocar($n, $seg = 3, $i = 0) { Traer; Clic @(Buscar (Raiz) $n)[$i]; Start-Sleep $seg }
function Visible($n) { @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::NameProperty, $n))) | Where-Object { -not $_.Current.IsOffscreen }) }
function Boton($n, $seg = 3, $i = 0) { Traer; Clic @(Buscar (Raiz) $n | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
function BotonQue($patron, $seg = 3, $i = 0) { Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button))) | Where-Object { $_.Current.Name -match $patron -and -not $_.Current.IsOffscreen })[$i]; Start-Sleep $seg }
function ElementoQue($patron, $seg = 2) { Traer; Clic @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match $patron -and -not $_.Current.IsOffscreen })[0]; Start-Sleep $seg }
function Llenar($n, $t) { Traer; Clic @(Visible $n | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Edit })[0]; Start-Sleep -Milliseconds 200; Tecla '^a'; Texto $t }
# Campos nativos, de arriba abajo y de izquierda a derecha.
function Nativo($i, $t) {
  Traer; $e = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.ClassName -match '\.EDIT\.' -and -not $_.Current.IsOffscreen } | Sort-Object { $_.Current.BoundingRectangle.Y }, { $_.Current.BoundingRectangle.X })
  Clic $e[$i]; Start-Sleep -Milliseconds 200; Tecla '^a'; Texto $t
}
function Lateral($y, $seg = 4) { Traer; $r = (Raiz).Current.BoundingRectangle; [Raton]::Clic([int]$r.X + 110, [int]$r.Y + $y); Start-Sleep $seg }
function Arrancar($base, $mail, $clave, $ancho, $alto) {
  & "$carga\Abrir.ps1" -Base $base | Out-Host
  $script:p = Get-Process -Id (Get-Content "$carga\pid.txt"); Start-Sleep 2; Traer
  if ($mail) {
    Tocar 'Iniciar sesión Ya tengo una cuenta.'; $cs = Campos (Raiz)
    Clic $cs[0]; Texto $mail; Clic $cs[1]; Start-Sleep -Milliseconds 300; Texto $clave; Tecla '{ENTER}'; Start-Sleep 7; Traer
    [void](Tamano $p $ancho $alto)
  }
}
function Guardar($ruta, [bool]$principal) {
  Traer   # falla si otra ventana quedó adelante: nunca se guarda lo que no es de la aplicación
  $h = if ($principal) { [Vent]::De($p.Id)[-1] } else { Arriba }
  $r = New-Object Vent+R; [void][Vent]::DwmGetWindowAttribute($h, 9, [ref]$r, 16)
  $bmp = New-Object System.Drawing.Bitmap ($r.Rr - $r.L), ($r.B - $r.T)
  $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($r.L, $r.T, 0, 0, $bmp.Size); $bmp.Save($ruta); $g.Dispose(); $bmp.Dispose()
}
function Cerrar-Secundaria { while (@([Vent]::De($p.Id)).Count -gt 0 -and [Vent]::Titulo((Arriba)) -notin 'Organizador', 'Administración de plataforma', 'Mi cuenta') { (Raiz).GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close(); Start-Sleep 2 } }
$mailNuevo = 'lucia.prueba@eventaura.example'
$Pasos = @{
  3  = { Tecla '{ESC}'; Start-Sleep 2; Tocar 'Crear cuenta Para comprar entradas, o para organizar eventos en tu local.'; Tocar 'Continuar'
         Llenar 'Nombre' 'Lucía'; Llenar 'Apellido' 'Prueba'; Llenar 'Mail' $mailNuevo; Llenar 'Contraseña' 'Rosario-2026!'; Llenar 'Confirmar contraseña' 'Rosario-2026!'; Start-Sleep 1 }
  4  = { Boton 'Crear cuenta' 5 }
  5  = { & "$carga\Abrir.ps1" -Base $Base | Out-Host; $script:p = Get-Process -Id (Get-Content "$carga\pid.txt"); Start-Sleep 2; Tocar 'Recuperarla' }
  6  = { Llenar 'Mail' 'plata@eventaura.com'; Tocar 'Enviar código' 4 }
  9  = { Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox))))[0]; Start-Sleep 1; Tecla 'T'; Tecla '{ENTER}'; Boton 'Buscar' 3 }
  10 = { Boton 'Limpiar' 3; Al-Final }
  11 = { Buscar-Evento 'Duki'; Boton 'Ver entradas' 3 }
  12 = { BotonQue '^VIP .*disponibles' }
  13 = { Boton 'Armar paquete' 4 }
  14 = { Activar 'Quitar una entrada' 0; 1..2 | ForEach-Object { Activar 'Agregar una entrada' 2 }; Activar-Servicio '45\.000'; Al-Final; Start-Sleep 1 }
  15 = { Al-Principio }
  16 = { BotonQue '^Continuar al pago$' 3 }
  17 = { ElementoQue '^Agregar seguro$' 2; BotonQue '^Continuar al pago$' 4 }
  18 = { Tecla 'Paula Plata{TAB}4242424242424242{TAB}1228{TAB}123' }
  19 = { Tecla '{ENTER}'; Start-Sleep 6 }
  20 = { Start-Sleep 1 }
  22 = { Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::CheckBox))) | Where-Object { -not $_.Current.IsOffscreen })[0]; Start-Sleep 1; BotonQue '^Devolver' 3 }
  23 = { $h = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match "^(Devolver|Sí|Aceptar|Confirmar)" -and -not $_.Current.IsOffscreen }); Traer; Clic $h[-1]; Start-Sleep 4 }
  25 = { Boton 'Contratar' 3 }
  26 = { BotonQue '^(Confirmar|Contratar|Sí)' 4 -1 }
  27 = { Lateral 179; Buscar-Evento 'sico Rosa'; Boton 'Ver como tabla' 2; Boton 'Comprar' 4; BotonQue '^Anotarme' 3 }
  29 = { Nativo 0 'Lucía Prueba'; Nativo 1 '27000000046'; Nativo 2 '3415551234'; Nativo 4 'Sala de prueba'; Nativo 5 'Mitre 100, Rosario' }
  30 = { Cerrar-Secundaria; Lateral 403; $c3 = Campos (Raiz); Clic $c3[1]; Texto 'Cliente123'; Clic $c3[2]; Texto 'Rosario-2026!'; Start-Sleep 1 }
  31 = { Arrancar $Base $mailNuevo 'Rosario-2026!' 1200 760; Lateral 179; Buscar-Evento 'Duki'; Boton 'Ver entradas' 3; Boton 'Armar paquete' 1 }
  34 = { Cerrar-Secundaria; Lateral 227 }
  35 = { Cerrar-Secundaria; Lateral 187; Boton 'Ver eventos' 3 }
  36 = { Boton 'Agregar evento' 3; Nativo 0 'Noche de prueba'; Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox))))[0]; Start-Sleep 1; Tecla 'T'; Tecla '{ENTER}' }
  37 = { Cerrar-Secundaria; Lateral 187; Boton 'Ver eventos' 3; BotonQue '^Jazz en el galpón' 1; Boton 'Administrar evento' 3 }
  38 = { Boton 'Agregar sector' 3; Nativo 0 'Palco'; Nativo 1 '40'; Nativo 2 '18000' }
  39 = { Cerrar-Secundaria; Lateral 299; Tecla '+{TAB}'; Tecla 'P'; Tecla '{TAB}'; Tecla 'EA-HOY-1-02{ENTER}'; Start-Sleep 2 }
  40 = { Tecla 'EA-HOY-1-02{ENTER}'; Start-Sleep 2 }
  41 = { Tecla 'EA-HOY-2-02{ENTER}'; Start-Sleep 2 }
  42 = { Cerrar-Secundaria; Lateral 339 }
  43 = { Cerrar-Secundaria; Lateral 411; Boton 'Generar' 4 }
  46 = { Lateral 139; Lateral 227 }
  47 = { Cerrar-Secundaria; Lateral 339 }
  48 = { Cerrar-Secundaria; Lateral 379 }
  49 = { Boton 'Rechazar y devolver' 2 }
  50 = { Cerrar-Secundaria; Lateral 267; Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox))))[0]; Start-Sleep 1; Tecla 'I'; Tecla '{ENTER}'; Boton 'Buscar' 3 }
}
function Buscar-Evento($t) { Nativo 0 $t; Boton 'Buscar' 3 }
function Activar($n, $i = 0) { @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::NameProperty, $n))))[$i].GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep 1 }
# Un servicio es una casilla: se prende sin importar si quedó debajo del borde.
function Activar-Servicio($patron) {
  $x = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match $patron -and $_.Current.ControlType.ProgrammaticName -match 'CheckBox|RadioButton|Button' })[0]
  try { $x.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern).Toggle() } catch { try { $x.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select() } catch { $x.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() } }
  Start-Sleep 1
}
function Al-Documento { Traer; @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::Document))) | Where-Object { -not $_.Current.IsOffscreen })[-1].SetFocus(); Start-Sleep -Milliseconds 400 }
function Al-Final { Al-Documento; Tecla '{END}'; Start-Sleep 1 }
function Al-Principio { Al-Documento; Tecla '{HOME}'; Start-Sleep 1 }
