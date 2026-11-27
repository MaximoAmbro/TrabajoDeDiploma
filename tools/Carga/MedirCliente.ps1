param([string]$Base = 'BddEventAura_T56_Demostracion', [int]$Vueltas = 3, [string]$Salida)
$v = $PSScriptRoot; . "$v\Uia.ps1"; . "$v\Win.ps1"; . "$v\Fotogramas.ps1"
New-Item -ItemType Directory -Force $Salida | Out-Null
& "$v\Abrir.ps1" -Base $Base -Mail 'plata@eventaura.com' -Clave 'Cliente123' | Out-Host
$p = Get-Process -Id (Get-Content "$v\pid.txt")
$filas = @()
$items = 'Eventos disponibles', 'Mis entradas', 'Mi suscripción', 'Cambiar contraseña'
for ($vuelta = 1; $vuelta -le $Vueltas; $vuelta++) {
  foreach ($it in $items) {
    Menu $p 'Inicio'; Start-Sleep 2; Frente $p
    $r = (Ventanas $p)[0].Current.BoundingRectangle
    $zona = New-Object System.Drawing.Rectangle 0, 0, 1920, 1080; [Grabador]::escala = 2
    $l = [Grabador]::Medir([int]$r.X + 110, [int]$r.Y + $MenuCliente[$it], 0, $zona, 4000); [Grabador]::Analizar($l, [Grabador]::Frente())
    $nombre = "cli-$it-v$vuelta"
    $et = Etapas $l $nombre $(if ($vuelta -eq 1) { $Salida } else { $null })
    $fila = Resumir $l $nombre $(if ($vuelta -eq 1) { $Salida } else { $null })
    $fila | Add-Member Tramos $et; $filas += $fila
  }
}
$filas
