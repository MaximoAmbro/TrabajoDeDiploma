# Cierra solo los procesos que lanzó Abrir.ps1: por PID y hora de inicio, nunca por nombre.
# La hora de inicio evita matar a otro proceso si Windows reutilizó el número.
function Archivo-Propios($base) { Join-Path $PSScriptRoot "pids-$base.txt" }
function Registrar-Propio($base, $p) {
  Add-Content -Path (Archivo-Propios $base) -Value ('{0};{1}' -f $p.Id, $p.StartTime.Ticks) -Encoding ASCII
}
function Cerrar-Propios($base) {
  $archivo = Archivo-Propios $base
  if (-not (Test-Path $archivo)) { return }
  foreach ($linea in Get-Content $archivo) {
    $id, $inicio = $linea -split ';'
    $p = Get-Process -Id ([int]$id) -ErrorAction SilentlyContinue
    if ($p -and $p.StartTime.Ticks -eq [long]$inicio) { Stop-Process -Id $p.Id -Force; $p.WaitForExit(5000) | Out-Null }
  }
  Remove-Item $archivo
}
