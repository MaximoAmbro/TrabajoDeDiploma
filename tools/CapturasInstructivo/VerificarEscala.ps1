# JC-R01: verifica la compra a la escala que tenga Windows EN ESTE MOMENTO.
# Uso, desde la raíz de un clon compilado y después de cambiar la escala (y cerrar sesión en Windows):
#   powershell -ExecutionPolicy Bypass -File tools\CapturasInstructivo\VerificarEscala.ps1 -Nombre 150
# Arma una base de demostración propia (BddEventAura_Escala_Demostracion), abre una copia del ejecutable de este
# clon apuntada a ella, entra como Paula y arma el paquete máximo en el armador web de «Brisa Norte en Rosario»:
# 2 entradas por sector (6, el tope), todos los servicios y el seguro. Comprueba, con la ventana como abre y
# maximizada, que la ventana entre en el área útil y que «Continuar al pago», «Volver a eventos» y el total se vean
# dentro de la ventana. Deja capturas (solo la ventana de EventAura) y el resultado en docs/capturas/escalado/.
# Reemplaza a la versión con Captura.cs (T-189): aquella armaba la compra nativa con un usuario propio.
# No toca los App.config ni BddEventAura ni BddEventAura_Pruebas. NO toques el mouse ni el teclado mientras corre.
param([Parameter(Mandatory = $true)][string]$Nombre, [string]$Servidor = '.\SQLEXPRESS',
      [string]$Base = 'BddEventAura_Escala_Demostracion')
$ErrorActionPreference = 'Stop'
$raiz = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$carga = Join-Path $raiz 'tools\Carga'
# La guarda no le saca el frente a quien usó la PC hace poco. Quien corre esto acaba de apretar Enter.
if (-not $env:EA_INACTIVO) { $env:EA_INACTIVO = '5' }
. "$carga\Uia.ps1"; . "$carga\Win.ps1"
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Dpi {
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern uint GetDpiForSystem();
}
"@
[void][Dpi]::SetProcessDPIAware()
$salida = Join-Path $raiz 'docs\capturas\escalado'
New-Item -ItemType Directory -Force $salida | Out-Null
$log = Join-Path $salida "escala-$Nombre.txt"
$lineas = New-Object System.Collections.Generic.List[string]
function Anotar($t) { $lineas.Add($t); Write-Host $t }
$fallas = 0
function Comprobar($ok, $texto) { if ($ok) { Anotar "OK     $texto" } else { Anotar "FALLA  $texto"; $script:fallas++ } }

# 1. Base y copia del ejecutable, fuera del repositorio.
& (Join-Path $raiz 'tools\RearmarDemostracion.ps1') -Base $Base -Servidor $Servidor | Out-Null
if ($LASTEXITCODE) { throw "La comprobación de $Base encontró problemas." }
$bin = Join-Path $env:TEMP 'EventAuraEscala\bin'
Remove-Item (Split-Path $bin) -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $bin | Out-Null
Copy-Item (Join-Path $raiz 'Visual\bin\Debug\*') $bin -Recurse -Force
$cfg = Join-Path $bin 'Visual.exe.config'
$texto = [IO.File]::ReadAllText($cfg) -replace 'Initial Catalog=[^;]+;', "Initial Catalog=$Base;" -replace 'Data Source=[^;]+;', "Data Source=$Servidor;"
if ($texto -notmatch [regex]::Escape("Initial Catalog=$Base;")) { throw 'No se pudo apuntar la copia a la base de escala.' }
[IO.File]::WriteAllText($cfg, $texto)
$p = Start-Process (Join-Path $bin 'Visual.exe') -WorkingDirectory $bin -PassThru

try {
  # La primera ventana visible del proceso: al iniciar sesión, la de acceso queda oculta detrás.
  function Raiz { $w = @(Ventanas $p | Where-Object { $_.Current.Name -and -not $_.Current.IsOffscreen }); if ($w) { $w[0] } else { (Ventanas $p)[0] } }
  function Todo { @((Raiz).FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition)) }
  function Visibles($patron, $tipo) { @(Todo | Where-Object { $_.Current.Name -match $patron -and -not $_.Current.IsOffscreen -and ($null -eq $tipo -or $_.Current.ControlType -eq $tipo) }) }
  function Tocar($patron, $seg = 3) {
    $lim = (Get-Date).AddSeconds(20)
    do {
      Frente $p   # detrás de otra ventana, el contenido web figura fuera de pantalla para UI Automation
      $e = @(Visibles $patron | Where-Object { $_.Current.ControlType -in [System.Windows.Automation.ControlType]::Button, [System.Windows.Automation.ControlType]::Hyperlink -or $_.Current.ClassName -match 'BUTTON' })[0]   # los nativos dibujados a mano son Pane de clase BUTTON
      if (-not $e) { Start-Sleep -Milliseconds 400 }
    } while (-not $e -and (Get-Date) -lt $lim)
    if (-not $e) { throw ("No apareció el botón «$patron». Ventanas: " + ((Ventanas $p | ForEach-Object { "«$($_.Current.Name)» oculta=$($_.Current.IsOffscreen) elementos=$(@($_.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition)).Count)" }) -join '; ') + ". Visibles: " + ((Todo | Where-Object { $_.Current.Name -and -not $_.Current.IsOffscreen -and $_.Current.ControlType.ProgrammaticName -match 'Button|Hyperlink' } | ForEach-Object { $_.Current.Name } | Select-Object -First 25) -join ' | ')) }
    Frente $p; Clic $e; Start-Sleep $seg
  }
  function Mostrar($e) { try { $e.GetCurrentPattern([System.Windows.Automation.ScrollItemPattern]::Pattern).ScrollIntoView() } catch {}; Start-Sleep -Milliseconds 600 }
  function Invocar($e) { try { $e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() } catch { Mostrar $e; Frente $p; Clic $e }; Start-Sleep -Milliseconds 600 }

  $w = Ventana $p 'Bienvenida*' 60; Start-Sleep 3
  $h = [IntPtr]$w.Current.NativeWindowHandle
  $k = [Dpi]::GetDpiForWindow($h) / 96.0
  $area = [System.Windows.Forms.Screen]::FromHandle($h).WorkingArea
  Anotar ("Escala {0}: DPI del sistema {1}, de la ventana {2}; área útil {3} x {4}" -f $Nombre, [Dpi]::GetDpiForSystem(), [Dpi]::GetDpiForWindow($h), $area.Width, $area.Height)

  # 2. Entrar como Paula e ir al armador de Brisa Norte en Rosario, solo con nombres accesibles.
  Tocar '^Iniciar sesión Ya tengo una cuenta\.$'
  $cs = Campos (Raiz); Escribir $cs[0] 'plata@eventaura.com'; Escribir $cs[1] 'Cliente123'; [Guarda]::Teclas('{ENTER}')
  [void](Ventana $p 'Mi cuenta*' 40); Start-Sleep 4
  Tocar '^Explorar eventos$' 4
  Tocar '^Concierto$' 3
  Frente $p
  $titulo = @(Todo | Where-Object { $_.Current.Name -eq 'Brisa Norte en Rosario' })[0]
  if (-not $titulo) { throw 'No aparece «Brisa Norte en Rosario» en el catálogo filtrado por Concierto.' }
  Mostrar $titulo; $t = $titulo.Current.BoundingRectangle
  $ver = @(Visibles '^Ver entradas$' ([System.Windows.Automation.ControlType]::Button) |
           Where-Object { $_.Current.BoundingRectangle.Y -gt $t.Y } |
           Sort-Object { [Math]::Abs(($_.Current.BoundingRectangle.X + $_.Current.BoundingRectangle.Width / 2) - ($t.X + $t.Width / 2)) + ($_.Current.BoundingRectangle.Y - $t.Y) / 10 })[0]
  Frente $p; Clic $ver; Start-Sleep 4
  Tocar '^Armar paquete$' 5

  # 3. Paquete máximo: 2 por sector, todos los servicios y el seguro.
  for ($i = 0; $i -lt 3; $i++) { for ($n = 0; $n -lt 2; $n++) { Invocar @(Todo | Where-Object { $_.Current.Name -eq 'Agregar una entrada' })[$i] } }
  # Prender un servicio redibuja la vista: las casillas se vuelven a leer después de cada cambio.
  function Casillas { @(Todo | Where-Object { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::CheckBox -and $_.Current.Name }) }
  function Estado($c) { try { $c.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern).Current.ToggleState } catch { 'Sin' } }
  for ($n = 0; $n -lt 12; $n++) {
    $apagada = @(Casillas | Where-Object { (Estado $_) -eq 'Off' })[0]
    if (-not $apagada) { break }
    try { $apagada.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern).Toggle() } catch { Mostrar $apagada; Frente $p; Clic $apagada }
    Start-Sleep -Milliseconds 800
  }
  $c = @(Casillas); Comprobar (@($c | Where-Object { (Estado $_) -eq 'On' }).Count -eq $c.Count -and $c.Count -ge 5) ("servicios y seguro prendidos: " + (($c | ForEach-Object { "$(($_.Current.Name -split ' ')[0])=$(Estado $_)" }) -join ', '))
  Start-Sleep 2
  Anotar ("Paquete: " + ((Visibles '^\d de \d$|^Total \$|^\$ [\d.]+') | ForEach-Object { $_.Current.Name } | Select-Object -Unique) -join ' / ')

  # 4. Comprobar como abre y maximizada.
  foreach ($estado in 'como-abre', 'maximizada') {
    if ($estado -eq 'maximizada') {
      $wp = (Raiz).GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern)
      if (-not $wp.Current.CanMaximize) { Anotar "-- maximizada: la ventana no se puede maximizar (T-133); se comprueba solo como abre"; continue }
      $wp.SetWindowVisualState('Maximized'); Start-Sleep 3
    }
    $v = (Raiz).Current.BoundingRectangle
    Anotar ("-- {0}: ventana {1} x {2} en {3},{4}" -f $estado, [int]$v.Width, [int]$v.Height, [int]$v.X, [int]$v.Y)
    $tol = 8 * $k   # el borde invisible de Windows 11 queda un poco afuera al maximizar
    Comprobar ($v.Left -ge $area.Left - $tol -and $v.Top -ge $area.Top - $tol -and $v.Right -le $area.Right + $tol -and $v.Bottom -le $area.Bottom + $tol) 'ventana dentro del área útil'
    foreach ($objetivo in '^Continuar al pago$', '^Volver a eventos$', '^Total \$') {
      $e = @(Todo | Where-Object { $_.Current.Name -match $objetivo })[0]
      if (-not $e) { Comprobar $false "«$objetivo» existe"; continue }
      $r = $e.Current.BoundingRectangle
      Comprobar (-not $e.Current.IsOffscreen -and $r.Width -gt 0 -and $r.Left -ge $v.Left -and $r.Right -le $v.Right -and
                 $r.Top -ge $v.Top -and $r.Bottom -le $v.Bottom -and $r.Bottom -le $area.Bottom) ("«{0}» a la vista en {1},{2} ({3} x {4})" -f $e.Current.Name, [int]$r.X, [int]$r.Y, [int]$r.Width, [int]$r.Height)
    }
    $png = Join-Path $salida "escala-$Nombre-$estado.png"
    # La guarda no captura si otra ventana (una notificación de Windows) queda encima: se reintenta.
    for ($n = 1; $n -le 6; $n++) { try { Frente $p; Capturar (Raiz) $png; break } catch { if ($n -eq 6) { throw }; Anotar "  captura demorada: $($_.Exception.Message)"; Start-Sleep 5 } }
    Anotar "captura: $(Split-Path $png -Leaf)"
  }
}
finally {
  if (-not $p.HasExited) { Stop-Process -Id $p.Id -Force; $p.WaitForExit(5000) | Out-Null }
  [IO.File]::WriteAllLines($log, $lineas, (New-Object Text.UTF8Encoding $true))
}
if ($fallas) { Write-Host "ERROR: $fallas comprobaciones fallaron a escala $Nombre"; exit 1 }
Write-Host "Todo a la vista a escala $Nombre."
exit 0
