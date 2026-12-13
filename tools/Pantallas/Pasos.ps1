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
function Mia { [Guarda]::Frente() }
function Traer { [Guarda]::Traer((Arriba)) }
function Tecla($t) { [Guarda]::Teclas($t); Start-Sleep -Milliseconds 700 }
function Texto($t) { Tecla ($t -replace '([+^%~(){}\[\]])', '{$1}') }
function Tocar($n, $seg = 3, $i = 0) { Traer; Clic @(Buscar (Raiz) $n)[$i]; Start-Sleep $seg }
function Visible($n) { @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::NameProperty, $n))) | Where-Object { -not $_.Current.IsOffscreen }) }
function Boton($n, $seg = 3, $i = 0) { Traer; Clic @(Buscar (Raiz) $n | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
# Los botones del diálogo propio (DialogoEventAura) son paneles con clase BUTTON para UI Automation.
function BotonQue($patron, $seg = 3, $i = 0) { Traer; Clic @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { ($_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON') -and $_.Current.Name -match $patron -and -not $_.Current.IsOffscreen })[$i]; Start-Sleep $seg }
function ElementoQue($patron, $seg = 2) { Traer; Clic @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match $patron -and -not $_.Current.IsOffscreen })[0]; Start-Sleep $seg }
function Llenar($n, $t) { Traer; Clic @(Visible $n | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Edit })[0]; Start-Sleep -Milliseconds 200; Tecla '^a'; Texto $t }
# Campos nativos, de arriba abajo y de izquierda a derecha.
function Nativo($i, $t) {
  Traer; $e = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.ClassName -match '\.EDIT\.' -and -not $_.Current.IsOffscreen } | Sort-Object { $_.Current.BoundingRectangle.Y }, { $_.Current.BoundingRectangle.X })
  Clic $e[$i]; Start-Sleep -Milliseconds 200; Tecla '^a'; Texto $t
}
# Las opciones del Administrador se tocan por su nombre (el lateral se compactó y las alturas fijas caían en otra opción).
function Lateral($y, $seg = 4) { Traer; $r = (Raiz).Current.BoundingRectangle; [Guarda]::Clic([int]$r.X + 110, [int]$r.Y + $y); Start-Sleep $seg }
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
  [Guarda]::Capturar($h, $ruta)   # recorta a la ventana de EventAura
}
# Cierra las ventanas abiertas encima del shell. En el Cliente y el Administrador el shell queda visible y cambia de
# título con la página: se cierra mientras haya más de una. En el Organizador la ventana secundaria oculta al shell: se
# cierra hasta volver a «Organizador». Los títulos llevan «· Demostración».
function Titulo-Shell { ([Vent]::Titulo((Arriba))) -replace ' · .*$', '' }
function Cerrar-Secundaria {
  for ($k = 0; $k -lt 6; $k++) {
    $n = @([Vent]::De($p.Id)).Count
    if ($n -eq 0 -or ($n -eq 1 -and ($rolActual -ne 'Organizador' -or (Titulo-Shell) -eq 'Organizador'))) { break }
    (Raiz).GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close(); Start-Sleep 2
  }
}
$mailNuevo = 'lucia.prueba@eventaura.example'
$Pasos = @{
  3  = { Tecla '{ESC}'; Start-Sleep 2; Tocar 'Crear cuenta Para comprar entradas, o para organizar eventos en tu local.'; Tocar 'Continuar'
         Llenar 'Nombre' 'Lucía'; Llenar 'Apellido' 'Prueba'; Llenar 'Mail' $mailNuevo; Llenar 'Contraseña' 'Rosario-2026!'; Llenar 'Confirmar contraseña' 'Rosario-2026!'; Start-Sleep 1 }
  4  = { Boton 'Crear cuenta' 5 }
  5  = { & "$carga\Abrir.ps1" -Base $Base | Out-Host; $script:p = Get-Process -Id (Get-Content "$carga\pid.txt"); Start-Sleep 2; Tocar 'Recuperarla' }
  6  = { Llenar 'Mail' 'plata@eventaura.com'; Tocar 'Enviar código' 4 }
  9  = { Lateral 179; BotonQue '^Teatro$' 3 }
  10 = { Lateral 179; BotonQue '^Todas$' 2; Buscar-Evento 'Rosarino' }
  11 = { BotonQue '^Todas$' 2; Buscar-Evento 'Brisa'; Boton 'Ver entradas' 4 }
  12 = { Sector '^VIP \d+ disponibles' }
  13 = { Boton 'Armar paquete' 5 }
  14 = { Activar 'Quitar una entrada' 0; 1..2 | ForEach-Object { Activar 'Agregar una entrada' 2 }; Activar-Servicio '45\.000'; Al-Final; Start-Sleep 1 }
  15 = { Al-Principio }
  16 = { BotonQue '^Continuar al pago$' 3 }
  17 = { ElementoQue '^Agregar seguro$' 2; BotonQue '^Continuar al pago$' 4 }
  18 = { Llenar 'Titular (como figura en la tarjeta)' 'Paula Plata'; Llenar 'Número de tarjeta' '4242424242424242'; Llenar 'Vencimiento (MM/AA)' '1228'; Llenar 'Código de seguridad' '123'; Start-Sleep 1 }
  19 = { Boton 'Pagar' 7 }
  20 = { Start-Sleep 1 }
  22 = { Lateral 249; BotonQue '^Brisa Norte en Rosario' 3; Marcar-Primera; BotonQue '^Devolver \d' 3 }
  23 = { BotonQue '^Confirmar devolución$' 4 }
  25 = { Boton 'Contratar' 3 }
  26 = { BotonQue '^(Confirmar|Contratar|Sí)' 4 -1 }
  27 = { Lateral 179; BotonQue '^Todas$' 2; Buscar-Evento 'sico Rosa'; Boton 'Ver entradas' 3; Boton 'Ver lista de espera' 4; BotonQue '^Anotarme' 3 }
  29 = { Llenar 'Responsable · nombre completo' 'Lucía Prueba'; Llenar 'CUIT (11 dígitos)' '27000000046'; Llenar 'Teléfono argentino' '3415551234'; Llenar 'Nombre del local' 'Sala de prueba'; Llenar 'Dirección' 'Mitre 100, Rosario'; Al-Final }
  30 = { Cerrar-Secundaria; Lateral 401; Llenar 'Contraseña actual' 'Cliente123'; Llenar 'Contraseña nueva' 'Rosario-2026!'; Start-Sleep 1 }
  31 = { Arrancar $Base $mailNuevo 'Rosario-2026!' 1200 760; Lateral 179; Buscar-Evento 'Brisa'; Boton 'Ver entradas' 3; Boton 'Armar paquete' 3 }
  34 = { Cerrar-Secundaria; Lateral 227 }
  35 = { Cerrar-Secundaria; Lateral 187; BotonQue '^Galpón 17' 1; Boton 'Ver eventos' 4 }
  36 = { Boton 'Agregar evento' 4; Llenar 'Nombre evento' 'Noche de prueba'; $f = (Get-Date).AddMonths(1); Fecha-Campo 'Fecha' $f.ToString('ddMM') $f.ToString('yyyy') '2100'; Elegir-Combo 'Conc' }
  37 = { Boton 'Registrar' 4; BotonQue '^Brisa Norte en Rosario' 1; Boton 'Administrar evento' 5 }
  38 = { Boton 'Agregar sector' 4; Llenar 'Nombre' 'Palco'; Llenar 'Capacidad' '40'; Llenar 'Precio' '18000'; Start-Sleep 1 }
  39 = { Cerrar-Secundaria; Lateral 299; Elegir-Combo 'P'; Codigo-Ingreso 'EA-HOY-1-02' }
  40 = { Codigo-Ingreso 'EA-HOY-1-02' }
  41 = { Codigo-Ingreso 'EA-HOY-2-02' }
  42 = { Cerrar-Secundaria; Lateral 339 }
  43 = { Cerrar-Secundaria; Lateral 411; Boton 'Generar' 4 }
  46 = { Lateral 139; Lateral 227 }
  # Crear administrador oculta el panel mientras está abierto (una sola ventana): se cierra por su título.
  47 = { if ((Raiz).Current.Name -like 'Crear administrador*') { (Raiz).GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close(); Start-Sleep 3 }; Boton 'Solicitudes de organizador' 4 }
  48 = { Cerrar-Secundaria; Boton 'Eventos en revisión' 4 }
  49 = { Boton 'Rechazar y devolver' 2 }
  50 = { Cerrar-Secundaria; Boton 'Registro de auditoría' 4; Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox))))[0]; Start-Sleep 1; Tecla 'I'; Tecla '{ENTER}'; Boton 'Buscar' 3 }
}
# El buscador del catálogo web no expone un nombre accesible: se toca por su lugar en la ventana (1200 × 760).
function En-Ventana($x, $y, $seg = 1) { Traer; $r = (Raiz).Current.BoundingRectangle; [Guarda]::Clic([int]$r.X + $x, [int]$r.Y + $y); Start-Sleep $seg }
function Buscar-Evento($t) { En-Ventana 450 231; Tecla '^a'; Texto $t; En-Ventana 662 231 3 }
function Sector($patron) {
  $c = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match $patron })[0]
  try { $c.GetCurrentPattern([System.Windows.Automation.ScrollItemPattern]::Pattern).ScrollIntoView() } catch {}; Start-Sleep 1
  $c = @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.Name -match $patron })[0]
  Traer; Clic $c; Start-Sleep 2
}
# Fecha y hora de un campo datetime-local de la vista web: día y mes, año, y la hora después de pasar al segmento.
function Fecha-Campo($nombre, $ddmm, $aaaa, $hhmm) { Traer; Clic @(Visible $nombre | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Edit })[0]; Start-Sleep -Milliseconds 400; Tecla '{HOME}'; Tecla $ddmm; Tecla $aaaa; Tecla '{RIGHT}'; Tecla $hhmm; Start-Sleep 1 }
function Elegir-Combo($inicial, $i = 0) { Traer; Clic @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox))) | Where-Object { -not $_.Current.IsOffscreen })[$i]; Start-Sleep 1; Tecla $inicial; Tecla '{ENTER}'; Start-Sleep 1 }
function Codigo-Ingreso($t) { Traer; Clic @(Campos (Raiz) | Where-Object { $_.Current.Name -eq 'CÓDIGO DEL TICKET' })[0]; Tecla '^a'; Texto $t; Tecla '{ENTER}'; Start-Sleep 2 }
# La casilla de Mis entradas responde al clic sobre el cuadro, no al centro de la fila.
function Marcar-Primera {
  $c = @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::CheckBox))) | Where-Object { $_.Current.IsEnabled -and -not $_.Current.IsOffscreen })[0]
  $r = $c.Current.BoundingRectangle; Traer; [Guarda]::Clic([int]($r.X + 8), [int]($r.Y + $r.Height / 2)); Start-Sleep 1
  $b = @((Raiz).FindAll($TS::Descendants, (New-Object $UPC ($UAE::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button))) | Where-Object { $_.Current.Name -match '^Devolver \d' })[0]
  try { $b.GetCurrentPattern([System.Windows.Automation.ScrollItemPattern]::Pattern).ScrollIntoView() } catch {}; Start-Sleep 1
}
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
