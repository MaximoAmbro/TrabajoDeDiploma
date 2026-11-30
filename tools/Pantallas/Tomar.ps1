param([string]$Destino = 'docs\capturas\final', [string]$Base = 'BddEventAura_Demostracion', [int]$Solo = 0,
      [string]$Escala = '100', [string]$MailAdministrador = 'admin@eventaura.com', [switch]$SoloLista)
# Toma las capturas de docs/LISTA-CAPTURAS.md en una sola pasada. Usa las funciones de tools/Carga
# (abrir el ejecutable del clon limpio, UI Automation, menú). Se corre con JC presente: los pasos
# «pausa:» esperan que haga lo que dicen y apriete Enter. No cambia la escala de Windows.
$ErrorActionPreference = 'Stop'
$carga = Join-Path (Split-Path $PSScriptRoot) 'Carga'
$lista = @(Import-Csv (Join-Path $PSScriptRoot 'capturas.csv') -Delimiter ';' -Encoding UTF8 | Where-Object { $_.Escala -like "$Escala*" })
if ($Solo) { $lista = @($lista | Where-Object { [int]$_.Orden -eq $Solo }) }
if ($SoloLista) { $lista | Format-Table Orden, Archivo, Rol, Escala, Pasos -AutoSize; return }
. "$carga\Uia.ps1"; . "$carga\Win.ps1"; . "$carga\Procesos.ps1"
$menus = @{
  Cliente = $MenuCliente
  Organizador = @{ 'Inicio' = 139; 'Mis locales' = 187; 'Registrar local' = 227; 'Control de ingreso' = 299; 'Listas de espera' = 339; 'Reportes' = 411 }
  Administrador = @{ 'Inicio' = 139; 'Reportes globales' = 187; 'Crear administrador' = 227; 'Registro de auditoría' = 267; 'Solicitudes' = 339; 'Eventos en revisión' = 379 }
}
$mails = @{ Cliente = 'plata@eventaura.com'; Organizador = 'organizador@eventaura.com'; Administrador = $MailAdministrador }
New-Item -ItemType Directory -Force $Destino | Out-Null
$claves = @{}; $rol = $null; $p = $null
foreach ($c in $lista) {
  if ($c.Rol -ne $rol) {
    $rol = $c.Rol
    $extra = @{}
    if ($mails[$rol]) {
      if (-not $claves[$rol]) { $claves[$rol] = Read-Host "Contraseña de $($mails[$rol])" }
      $extra = @{ Mail = $mails[$rol]; Clave = $claves[$rol] }
    }
    & "$carga\Abrir.ps1" -Base $Base @extra | Out-Host
    $p = Get-Process -Id (Get-Content "$carga\pid.txt")
  }
  foreach ($paso in ($c.Pasos -split ' > ')) {
    $accion, $valor = $paso -split ':', 2
    switch ($accion) {
      'abrir' { Start-Sleep 3 }
      'menu' { Menu $p $valor $menus[$rol] }
      'clic' { Frente $p; Clic (Buscar (Ventanas $p)[0] $valor)[0]; Start-Sleep 4 }
      'pausa' { [void](Read-Host "[$($c.Orden)] $($c.Pantalla) · $($c.Estado)`n   $valor`n   Enter para capturar") }
      default { throw "Paso desconocido: $paso" }
    }
  }
  Start-Sleep 2
  # El ticket se ve en el lector de PDF: se copia la ventana del frente, no la de la aplicación.
  if ($c.Archivo -eq 'ticket-pdf') { Start-Sleep 3; $rect = New-Object Win+R; [void][Win]::GetWindowRect([Win]::GetForegroundWindow(), [ref]$rect)
    $bmp = New-Object System.Drawing.Bitmap ($rect.Rr - $rect.L), ($rect.B - $rect.T)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($rect.L, $rect.T, 0, 0, $bmp.Size); $g.Dispose()
    $bmp.Save((Join-Path (Resolve-Path $Destino) ($c.Archivo + '.png'))); $bmp.Dispose()
  } else { Frente $p; Capturar (Ventanas $p)[0] (Join-Path (Resolve-Path $Destino) ($c.Archivo + '.png')) }
  $hash = git -C "$env:TEMP\eaclon" log -1 --format=%H
  Add-Content (Join-Path $Destino 'registro.txt') ("{0}`t{1}`t{2} %`t{3:yyyy-MM-dd HH:mm:ss}`t{4}" -f $c.Orden, $c.Archivo, $Escala, (Get-Date), $hash) -Encoding UTF8
}
Cerrar-Propios $Base
