param([ValidateSet('Compilar', 'Probar')][string]$Accion = 'Compilar')

$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (-not (Test-Path -LiteralPath $vswhere)) { throw 'No se encuentra vswhere. Instale Visual Studio o Build Tools con MSBuild.' }
    $instalacion = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
    if (-not $instalacion) { throw 'No se encuentra una instalación de MSBuild.' }
    $msbuild = Join-Path $instalacion 'MSBuild\Current\Bin\MSBuild.exe'
    & $msbuild SistemaEntradas.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Debug -v:minimal -nologo
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    if ($Accion -eq 'Probar') {
        $vstest = Join-Path $instalacion 'Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe'
        if (-not (Test-Path -LiteralPath $vstest)) {
            $vstest = & $vswhere -latest -products '*' -find '**\vstest.console.exe' | Select-Object -First 1
        }
        if (-not $vstest) { throw 'No se encuentra vstest.console.exe. Instale las herramientas de pruebas de Visual Studio.' }
        . (Join-Path $PSScriptRoot 'ServidorSql.ps1')
        # Las configuraciones copiadas junto a los binarios, nunca los App.config. La de Visual.exe la usa CP-209
        # y se restaura al terminar: quien corre las pruebas sigue abriendo la aplicación contra su servidor.
        $cfg = (Resolve-Path '.\Pruebasin\Debug
et48\Pruebas.dll.config').Path
        [IO.File]::WriteAllText($cfg, (Apuntar-Servidor ([IO.File]::ReadAllText($cfg))))
        $app = (Resolve-Path '.\Visualin\Debug\Visual.exe.config').Path
        $original = [IO.File]::ReadAllBytes($app)
        "Servidor de las pruebas: $(Servidor-Pruebas)"
        try {
            [IO.File]::WriteAllText($app, (Apuntar-Servidor ([IO.File]::ReadAllText($app))))
            & $vstest .\Pruebasin\Debug
et48\Pruebas.dll '/Logger:console;verbosity=normal'
            $salida = $LASTEXITCODE
        } finally { [IO.File]::WriteAllBytes($app, $original) }
        exit $salida
    }
} finally {
    Pop-Location
}
