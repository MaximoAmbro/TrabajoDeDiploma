param([string]$Base = 'BddEventAura_Demostracion', [string]$Mail, [string]$Clave, [int]$Ancho = 1200, [int]$Alto = 760)
# Copia el ejecutable compilado en el clon limpio de %TEMP%\eaclon (cada vez, para no correr uno viejo),
# lo apunta a $Base en .\SQLEXPRESS, lo abre e inicia sesión. Anota el hash del clon.
$ErrorActionPreference = 'Stop'
$v = $PSScriptRoot; . "$v\Uia.ps1"; . "$v\Win.ps1"
$clon = if ($env:EA_CLON) { $env:EA_CLON } else { "$env:TEMP\eaclon" }
$app = Join-Path $v ("app-" + $Base)
. "$v\Procesos.ps1"
Cerrar-Propios $Base
Start-Sleep -Milliseconds 500
# Siempre recopia del clon: nunca correr un ejecutable viejo.
if (Test-Path $app) { Remove-Item $app -Recurse -Force }
Copy-Item (Join-Path $clon "Visual/bin/Debug") $app -Recurse
$cfg = Join-Path $app 'Visual.exe.config'
$t = [IO.File]::ReadAllText($cfg) -replace 'Initial Catalog=[^;]+;', "Initial Catalog=$Base;" -replace 'Data Source=[^;]+;', 'Data Source=.\SQLEXPRESS;'
[IO.File]::WriteAllText($cfg, $t)
"ejecutable: clon " + (git -C $clon log -1 --format=%h) + ", compilado " + (Get-Item (Join-Path $app 'Visual.exe')).LastWriteTime
$p = Start-Process (Join-Path $app 'Visual.exe') -WorkingDirectory $app -PassThru
Set-Content "$v\pid.txt" $p.Id
Registrar-Propio $Base $p
$w = Ventana $p '*' 40; Start-Sleep 4
for ($i = 0; $i -lt 40 -and -not ((Ventanas $p) | Where-Object { $_.Current.Name }); $i++) { Start-Sleep -Milliseconds 500 }
$w = (Ventanas $p | Where-Object { $_.Current.Name })[0]
"primera ventana: " + $w.Current.Name
if ($Mail) {
  if ($w.Current.Name -eq 'Bienvenida') { Clic (Buscar $w 'Iniciar sesión Ya tengo una cuenta.')[0]; Start-Sleep 4; $w = (Ventanas $p)[0] }
  Frente $p
  $cs = Campos $w; Escribir $cs[0] $Mail; Escribir $cs[1] $Clave; [System.Windows.Forms.SendKeys]::SendWait('{ENTER}'); Start-Sleep 8
  for ($i = 0; $i -lt 40 -and -not ((Ventanas $p) | Where-Object { $_.Current.Name -and $_.Current.Name -ne 'Iniciar sesión' }); $i++) { Start-Sleep -Milliseconds 500 }
  $w = (Ventanas $p)[0]; "tras entrar: " + $w.Current.Name
  Tamano $p $Ancho $Alto
}
