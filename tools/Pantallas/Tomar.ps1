param([string]$Destino = 'docs\capturas\final', [string]$Base = 'BddEventAura_Demostracion', [int]$Solo = 0,
      [string]$Escala = '100', [string]$MailAdministrador = 'admin@eventaura.com', [string]$Rol,
      [switch]$SoloLista, [switch]$Auto, [int]$Desde = 0)
# Toma las capturas de docs/LISTA-CAPTURAS.md en una sola pasada. Usa las funciones de tools/Carga
# (abrir el ejecutable del clon limpio, UI Automation, menú). Se corre con JC presente: los pasos
# «pausa:» esperan que haga lo que dicen y apriete Enter. No cambia la escala de Windows.
# Con -Auto los hace el script (Pasos.ps1), con las contraseñas de la semilla: no toques nada mientras corre.
$ErrorActionPreference = 'Stop'
$carga = Join-Path (Split-Path $PSScriptRoot) 'Carga'
$lista = @(Import-Csv (Join-Path $PSScriptRoot 'capturas.csv') -Delimiter ';' -Encoding UTF8 | Where-Object { $_.Escala -like "$Escala*" })
if ($Rol) { $lista = @($lista | Where-Object { $_.Rol -eq $Rol }) }
if ($Solo) { $lista = @($lista | Where-Object { [int]$_.Orden -eq $Solo }) }
# -Desde retoma dentro de un perfil: los pasos que siguen tienen que poder arrancar desde el inicio de sesión.
if ($Desde) { $lista = @($lista | Where-Object { [int]$_.Orden -ge $Desde }) }
if ($SoloLista) { $lista | Format-Table Orden, Archivo, Rol, Escala, Pasos -AutoSize; return }
. "$carga\Uia.ps1"; . "$carga\Win.ps1"; . "$carga\Procesos.ps1"; . "$PSScriptRoot\Pasos.ps1"
$menus = @{
  Cliente = $MenuCliente
  Organizador = @{ 'Inicio' = 139; 'Mis locales' = 187; 'Registrar local' = 227; 'Control de ingreso' = 299; 'Listas de espera' = 339; 'Reportes' = 411 }
  Administrador = @{ 'Inicio' = 139; 'Reportes globales' = 187; 'Crear administrador' = 227; 'Registro de auditoría' = 267; 'Solicitudes' = 339; 'Eventos en revisión' = 379 }
}
$mails = @{ Cliente = 'plata@eventaura.com'; Organizador = 'organizador@eventaura.com'; Administrador = $MailAdministrador }
New-Item -ItemType Directory -Force $Destino | Out-Null
$claves = @{}; $rolActual = $null; $p = $null
# Al 150 % la ventana de 1200 × 760 son 1800 × 1140 píxeles y no entra: se usa el alto de la pantalla.
$ancho = 1200; $alto = 760; if ($Escala -eq '150') { $ancho = 1800; $alto = 1030 }
foreach ($c in $lista) {
  if ($c.Rol -ne $rolActual) {
    $rolActual = $c.Rol
    if ($mails[$rolActual] -and -not $claves[$rolActual]) {
      $claves[$rolActual] = if ($Auto) { if ($rolActual -eq 'Administrador') { 'Admin1234' } else { 'Cliente123' } } else { Read-Host "Contraseña de $($mails[$rolActual])" }
    }
    Arrancar $Base $mails[$rolActual] $claves[$rolActual] $ancho $alto
  }
  foreach ($paso in ($c.Pasos -split ' > ')) {
    $accion, $valor = $paso -split ':', 2
    switch ($accion) {
      'abrir' { Start-Sleep 3 }
      'menu' { Lateral $menus[$rolActual][$valor] }
      'clic' { Tocar $valor 4 }
      'pausa' { if ($Auto) { if (-not $Pasos.ContainsKey([int]$c.Orden)) { throw "Sin paso automático: $($c.Orden)" }; . $Pasos[[int]$c.Orden] } else { [void](Read-Host "[$($c.Orden)] $($c.Pantalla) · $($c.Estado)`n   $valor`n   Enter para capturar") } }
      default { throw "Paso desconocido: $paso" }
    }
  }
  Start-Sleep 1
  $archivo = Join-Path (Resolve-Path $Destino) ($c.Archivo + '.png')
  # El ticket no es una ventana de la aplicación: lo dibuja Ticket.py desde el PDF más nuevo, sin abrir un lector.
  if ($c.Archivo -eq 'ticket-pdf') { python -I "$PSScriptRoot\Ticket.py" $archivo | Out-Host }
  else { Guardar $archivo ([int]$c.Orden -in 23) }
  $hash = git -C $(if ($env:EA_CLON) { $env:EA_CLON } else { "$env:TEMP\eaclon" }) log -1 --format=%H
  Add-Content (Join-Path $Destino 'registro.txt') ("{0}`t{1}`t{2} %`t{3:yyyy-MM-dd HH:mm:ss}`t{4}" -f $c.Orden, $c.Archivo, $Escala, (Get-Date), $hash) -Encoding UTF8
}
Cerrar-Propios $Base
