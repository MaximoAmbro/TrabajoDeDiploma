param([string]$Base = 'BddEventAura_T56_Demostracion', [string]$Mail, [string]$Clave, [string]$Prefijo, [hashtable]$Items, [int]$Vueltas = 2, [string]$Salida)
# Mide las ventanas secundarias de un rol: clic en el menú, captura sobre el rectángulo de la
# ventana principal (las secundarias abren encima) y Esc para volver.
$v = $PSScriptRoot; . "$v\Uia.ps1"; . "$v\Win.ps1"; . "$v\Fotogramas.ps1"
New-Item -ItemType Directory -Force $Salida | Out-Null
& "$v\Abrir.ps1" -Base $Base -Mail $Mail -Clave $Clave | Out-Host
$p = Get-Process -Id (Get-Content "$v\pid.txt")
$filas = @()
for ($vuelta = 1; $vuelta -le $Vueltas; $vuelta++) {
  foreach ($it in $Items.Keys) {
    Frente $p; Start-Sleep 1
    $r = (Ventanas $p)[0].Current.BoundingRectangle
    $zona = New-Object System.Drawing.Rectangle 0, 0, 1920, 1080; [Grabador]::escala = 2
    $l = [Grabador]::Medir([int]$r.X + 110, [int]$r.Y + $Items[$it], 0, $zona, 4500); [Grabador]::Analizar($l, [Grabador]::Frente())
    $nombre = "$Prefijo-$it-v$vuelta"
    $et = Etapas $l $nombre $(if ($vuelta -eq 1) { $Salida } else { $null })
    $fila = Resumir $l $nombre $(if ($vuelta -eq 1) { $Salida } else { $null })
    $fila | Add-Member Tramos $et; $filas += $fila
    [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep 3
    if ($p.HasExited) { throw "La aplicación se cerró después de $it" }
    $abiertas = @(Ventanas $p).Count
    if ($abiertas -gt 1) { [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep 2 }
  }
}
$filas
