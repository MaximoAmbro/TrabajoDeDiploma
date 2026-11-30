param([Parameter(Mandatory)][string]$LockPropio)
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot
if ((Get-Content (Join-Path $raiz '.escritorio.lock') -Raw).Trim() -ne $LockPropio) { throw 'Se requiere el escritorio reservado.' }
$bin = Join-Path $raiz 'Visual/bin/Debug'
$salida = Join-Path $raiz 'TestResults/carga-panel.csv'
Add-Type -AssemblyName System.Windows.Forms
[void][Reflection.Assembly]::LoadFrom((Join-Path $bin 'Visual.exe'))
[Windows.Forms.Application]::EnableVisualStyles()
$form = New-Object Windows.Forms.Form
$form.ClientSize = New-Object Drawing.Size(900,550)
$form.Show()
$resultados = @()
try {
    $paginas = @('bienvenida','acceso','alta-cuenta','recuperar-clave','catalogo','ficha-evento','armador-paquete','pago','confirmacion','suscripcion','cambiar-clave','gestion','datos','gestion')
    foreach ($vuelta in 1..2) {
        foreach ($nombre in $paginas) {
            $panel = New-Object Visual.Web.PanelWeb
            try {
                $form.Controls.Add($panel)
                if ($nombre -eq 'gestion') { $panel.Actualizar(@{vista='locales';locales=@()}) }
                $reloj = [Diagnostics.Stopwatch]::StartNew()
                $panel.Cargar("$nombre.html")
                while (!$panel.InicializacionTerminada -and $reloj.ElapsedMilliseconds -lt 10000) {
                    [Windows.Forms.Application]::DoEvents()
                    Start-Sleep -Milliseconds 2
                }
                if (!$panel.Preparado) { throw "Fallo en $nombre" }
                $ms = $reloj.ElapsedMilliseconds
                $motor = $panel.GetType().GetField('motor','Instance,NonPublic').GetValue($panel)
                $browser = $motor.GetType().GetField('navegador','Instance,NonPublic').GetValue($motor)
                $procesos = @($browser.CoreWebView2.Environment.GetProcessInfos() | ForEach-Object { Get-Process -Id $_.ProcessId -ErrorAction SilentlyContinue })
                $resultados += [pscustomobject]@{Vuelta=$vuelta; Vista=$nombre; Ms=$ms; Procesos=$procesos.Count; PrivadosMiB=[math]::Round(($procesos | Measure-Object PrivateMemorySize64 -Sum).Sum/1MB,1)}
            } finally { $panel.Dispose() }
        }
    }
} finally {
    $form.Dispose()
    $resultados | Export-Csv $salida -NoTypeInformation
}
