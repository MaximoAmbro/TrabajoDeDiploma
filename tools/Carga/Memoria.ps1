# Cuenta los msedgewebview2.exe que dependen de un Visual.exe y su memoria (descendientes del PID,
# no por nombre: en la máquina hay otros WebView2, de Windows y de otros programas).
function Medir-WebView2([int]$raiz) {
  $todos = @(Get-CimInstance Win32_Process -Property ProcessId, ParentProcessId, Name)
  $hijos = New-Object System.Collections.Generic.List[int]; $cola = New-Object System.Collections.Generic.Queue[int]
  $cola.Enqueue($raiz)
  while ($cola.Count) {
    $x = $cola.Dequeue()
    foreach ($q in $todos) { if ($q.ParentProcessId -eq $x -and $q.Name -eq 'msedgewebview2.exe') { $hijos.Add([int]$q.ProcessId); $cola.Enqueue([int]$q.ProcessId) } }
  }
  $ps = @($hijos | ForEach-Object { Get-Process -Id $_ -ErrorAction SilentlyContinue })
  $v = Get-Process -Id $raiz
  [pscustomobject]@{
    Procesos = $ps.Count
    'WebView2 privada (MB)' = [Math]::Round(($ps | Measure-Object PrivateMemorySize64 -Sum).Sum / 1MB)
    'WebView2 residente (MB)' = [Math]::Round(($ps | Measure-Object WorkingSet64 -Sum).Sum / 1MB)
    'Visual privada (MB)' = [Math]::Round($v.PrivateMemorySize64 / 1MB)
    Manejadores = $v.HandleCount
  }
}
