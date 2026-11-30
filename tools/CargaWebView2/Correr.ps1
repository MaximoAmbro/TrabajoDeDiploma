param([Parameter(Mandatory)][string]$Clon, [Parameter(Mandatory)][string]$Salida, [int]$Frio = 10, [int]$Tibio = 10, [string[]]$Solo = @())
# Compila Banco.cs contra las DLL de WebView2 del clon y corre cada variante en procesos nuevos.
# $Clon: clon limpio ya compilado. Las páginas salen de $Clon\Visual\bin\Debug\Web, no de Visual/ del repo.
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Salida | Out-Null
$bin = Join-Path $Clon 'Visual\bin\Debug'
$obra = Join-Path $env:TEMP 'banco-webview2'; New-Item -ItemType Directory -Force $obra | Out-Null
Copy-Item (Join-Path $bin 'Microsoft.Web.WebView2.Core.dll'), (Join-Path $bin 'Microsoft.Web.WebView2.WinForms.dll') $obra -Force
Copy-Item (Join-Path $bin 'runtimes\win-x64\native\WebView2Loader.dll') $obra -Force
$csc = Get-ChildItem 'C:\Program Files\Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\Roslyn\csc.exe' | Select-Object -First 1
& $csc.FullName /nologo /platform:x64 /target:winexe "/out:$obra\Banco.exe" "/r:$obra\Microsoft.Web.WebView2.Core.dll" "/r:$obra\Microsoft.Web.WebView2.WinForms.dll" /r:System.Drawing.dll /r:System.Windows.Forms.dll "$PSScriptRoot\Banco.cs"
if ($LASTEXITCODE) { throw 'No compiló Banco.cs' }
$web = Join-Path $bin 'Web'; $csv = Join-Path $Salida 'banco.csv'
$hoy = '--disable-background-networking_--disable-component-update_--disable-sync_--no-pings'
# nombre -> argumentos del banco
$v = [ordered]@{
  'a1-archivo-entorno-por-panel' = "archivo=1 porpanel=1"
  'a2-visual-145a502'            = "host=eventaura.local args=$hoy"
  'b-archivo-entorno-unico'      = "archivo=1"
  'c1-host-.local'               = "host=eventaura.local"
  'c2-host-.example'             = "host=appassets.example"
  'c3-host-.test'                = "host=eventaura.test"
  'c4-host-.invalid'             = "host=eventaura.invalid"
  'd1-local+no-proxy'            = "host=eventaura.local args=--no-proxy-server"
  'd2-local+sin-red-de-fondo'    = "host=eventaura.local args=--disable-background-networking"
  'd3-local+sin-componentes'     = "host=eventaura.local args=--disable-component-update"
  'd4-local+sin-smartscreen'     = "host=eventaura.local sinsmartscreen=1"
  'd5-local+todo'                = "host=eventaura.local sinsmartscreen=1 args=--no-proxy-server_--disable-background-networking_--disable-component-update"
  'd6-local+resolver-loopback'   = "host=eventaura.local args=--host-resolver-rules=`"MAP_eventaura.local_127.0.0.1`""
  'd7-example+todo'              = "host=appassets.example sinsmartscreen=1 args=--no-proxy-server_--disable-background-networking_--disable-component-update"
  'd8-example+hoy'               = "host=appassets.example args=$hoy"
  'c5-local+esquema-claro'       = "host=eventaura.local claro=1"
  'a3-archivo-por-panel+claro'   = "archivo=1 porpanel=1 claro=1"
  'd9-example-sin-filtro'        = "host=appassets.example args=$hoy filtro=0"
}
function Lanzar($nombre, $argumentos) {
  $p = Start-Process "$obra\Banco.exe" -ArgumentList "nombre=$nombre csv=`"$csv`" paginas=`"$web`" $argumentos" -PassThru
  if (-not $p.WaitForExit(240000)) { Stop-Process -Id $p.Id -Force; "  $nombre no terminó" }
}
foreach ($n in $v.Keys) {
  if ($Solo.Count -and -not ($Solo | Where-Object { $n -like "$_*" })) { continue }
  for ($i = 0; $i -lt $Frio; $i++) { Lanzar $n ($v[$n] + ' reps=1') }       # frío: proceso y carpeta de datos nuevos
  Lanzar $n ($v[$n] + " reps=$($Tibio + 1)")                                # tibio: paneles siguientes del mismo proceso
  "$n listo $(Get-Date -Format HH:mm:ss)"
}
if (-not $Solo.Count -or ($Solo -contains 'e')) {
  for ($i = 0; $i -lt 3; $i++) { Lanzar 'e1-pool-.local' "modo=pool host=eventaura.local args=$hoy reps=4"; Lanzar 'e2-pool-.example' "modo=pool host=appassets.example args=$hoy reps=4"; Lanzar 'e3-pool-.example-precargado' "modo=pool precarga=1 host=appassets.example args=$hoy reps=4" }
}
if (-not $Solo.Count -or ($Solo -contains 'f')) { Lanzar 'f-un-webview-sin-navegar' "modo=unico host=appassets.example args=$hoy reps=12" }
