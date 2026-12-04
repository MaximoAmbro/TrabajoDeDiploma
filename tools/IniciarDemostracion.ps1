param(
    [string]$Servidor = '',
    [string]$Base = 'BddEventAura_Demostracion',
    [switch]$SinRearmar,
    [switch]$Compilar,
    [switch]$SinAbrir
)
# La demostración de EventAura con una sola orden, desde la raíz del repositorio:
#
#   powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
#
# 1. Busca SQL Server: el -Servidor indicado o, si no se indica, .\SQLEXPRESS, después la instancia
#    del Visual.exe.config compilado y por último (localdb)\MSSQLLocalDB.
# 2. Rearma la base de demostración con fechas relativas a HOY (tools\RearmarDemostracion.ps1, que
#    termina con la comprobación por SQL). Solo acepta un nombre terminado en _Demostracion: nunca
#    toca BddEventAura, la base real, ni BddEventAura_Pruebas, la de la batería.
# 3. Compila si el ejecutable no existe o es más viejo que el código (o siempre, con -Compilar).
# 4. Copia el ejecutable a %LOCALAPPDATA%\EventAura\Demostracion y apunta SOLO esa copia a la base
#    de demostración. La aplicación lee la conexión de Visual.exe.config y no de una variable de
#    entorno, así que la copia es la forma de no tocar Visual\bin\Debug ni los App.config.
# 5. Abre la copia e imprime las cuentas de prueba y qué mirar con cada una.
#
# Opciones: -Servidor '<instancia>'   otra instancia de SQL Server (la de tu PC);
#           -SinRearmar               abre sin rearmar: conserva lo que se hizo en la base;
#           -Compilar                 compila aunque el ejecutable parezca al día;
#           -SinAbrir                 prepara todo pero no abre la aplicación.
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$reloj = [Diagnostics.Stopwatch]::StartNew()
if ($Base -notmatch '^[A-Za-z0-9_]+_Demostracion$') { throw "La demostración usa una base terminada en _Demostracion; no «$Base»." }
$destino = Join-Path $env:LOCALAPPDATA 'EventAura\Demostracion'
$exeDemo = Join-Path $destino 'Visual.exe'
$binRepo = Join-Path $raiz 'Visual\bin\Debug'
function Paso($texto) { ''; Write-Host "== $texto" -ForegroundColor Cyan }

# 0. Una copia abierta no se puede reemplazar, y rearmar la base la desconectaría a mitad de uso.
$abiertas = @(Get-Process -Name Visual -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and $_.Path.StartsWith($destino, [StringComparison]::OrdinalIgnoreCase) } catch { $false } })
if ($abiertas.Count) {
    throw ("La demostración ya está abierta (PID " + (($abiertas | ForEach-Object Id) -join ', ') +
           "). Cerrala con «Salir» o con la X y volvé a ejecutar esta orden.")
}

# 1. SQL Server.
Paso 'SQL Server'
function Probar-Servidor([string]$s) {
    try {
        $c = New-Object Data.SqlClient.SqlConnection "Data Source=$s;Initial Catalog=master;Integrated Security=True;Connect Timeout=5;Pooling=False"
        $c.Open()
        $k = $c.CreateCommand(); $k.CommandText = "SELECT CAST(SERVERPROPERTY('ProductVersion') AS varchar(20))"
        $v = $k.ExecuteScalar(); $c.Dispose(); $v
    } catch { $null }
}
$candidatos = @()
if ($Servidor) { $candidatos = @($Servidor) } else {
    $candidatos = @('.\SQLEXPRESS')
    $cfgRepo = Join-Path $binRepo 'Visual.exe.config'
    if (Test-Path $cfgRepo) {
        $m = [regex]::Match([IO.File]::ReadAllText($cfgRepo), 'Data Source=([^;"]+)')
        if ($m.Success -and $candidatos -notcontains $m.Groups[1].Value) { $candidatos += $m.Groups[1].Value }
    }
    $candidatos += '(localdb)\MSSQLLocalDB'
}
$elegido = $null
foreach ($s in $candidatos) {
    $version = Probar-Servidor $s
    if ($version) { $elegido = $s; "Instancia $s, SQL Server $version"; break }
    "No responde: $s"
}
if (-not $elegido) {
    throw ("No se pudo conectar con SQL Server. Comprobá que el servicio esté iniciado (services.msc, " +
           "«SQL Server (SQLEXPRESS)» o el nombre de tu instancia) y repetí con -Servidor '<tu instancia>'.")
}
$Servidor = $elegido

# 2. La base.
if ($SinRearmar) {
    Paso "Base $Base (sin rearmar)"
    $c = New-Object Data.SqlClient.SqlConnection "Data Source=$Servidor;Initial Catalog=master;Integrated Security=True;Pooling=False"
    $c.Open(); $k = $c.CreateCommand()
    $k.CommandText = 'SELECT create_date FROM sys.databases WHERE name = @b'; [void]$k.Parameters.AddWithValue('@b', $Base)
    $creada = $k.ExecuteScalar(); $c.Dispose()
    if (-not $creada) { throw "La base $Base no existe en $Servidor. Ejecutá la orden sin -SinRearmar." }
    $horas = ((Get-Date) - [datetime]$creada).TotalHours
    "Armada el {0:dd/MM HH:mm}, hace {1:N0} horas." -f $creada, $horas
    if ($horas -gt 10) { Write-Warning 'Tiene más de diez horas: el control de ingreso de hoy ya no funciona. Rearmala (sin -SinRearmar).' }
} else {
    Paso "Rearmar $Base con las fechas de hoy"
    & (Join-Path $PSScriptRoot 'RearmarDemostracion.ps1') -Base $Base -Servidor $Servidor
    if ($LASTEXITCODE) { throw 'La comprobación de la base encontró problemas (arriba). No se abre la aplicación.' }
}

# 3. Compilar si hace falta.
Paso 'Ejecutable'
$exeRepo = Join-Path $binRepo 'Visual.exe'
$motivo = $null
if ($Compilar) { $motivo = 'se pidió -Compilar' }
elseif (-not (Test-Path $exeRepo)) { $motivo = 'no está compilado' }
else {
    $fuentes = Get-ChildItem (Join-Path $raiz 'Visual'), (Join-Path $raiz 'Repo'), (Join-Path $raiz 'Datos'), (Join-Path $raiz 'Entidade') -Recurse -File |
        Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' -and $_.Extension -match '^\.(cs|resx|csproj|config|html|js|css|svg|png|jpg)$' }
    $ultima = $fuentes | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($ultima -and $ultima.LastWriteTime -gt (Get-Item $exeRepo).LastWriteTime) { $motivo = "cambió $($ultima.Name)" }
}
if ($motivo) {
    "Compilando ($motivo)…"
    & (Join-Path $PSScriptRoot 'Proyecto.ps1') -Accion Compilar
    if ($LASTEXITCODE) { throw 'La compilación falló (arriba).' }
} else { 'Al día; no hace falta compilar.' }

# 4. La copia de la demostración, apuntada a la base.
Paso 'Copia de la demostración'
if (Test-Path $destino) { Remove-Item $destino -Recurse -Force }
New-Item -ItemType Directory -Force $destino | Out-Null
Copy-Item (Join-Path $binRepo '*') $destino -Recurse -Force
$cfgDemo = Join-Path $destino 'Visual.exe.config'
$xml = New-Object Xml.XmlDocument
$xml.PreserveWhitespace = $true
$xml.Load($cfgDemo)
$nodo = $xml.SelectSingleNode("/configuration/connectionStrings/add[@name='Visual.Properties.Settings.BddEventAura']")
if (-not $nodo) { throw 'Visual.exe.config no trae la cadena Visual.Properties.Settings.BddEventAura.' }
# set_Item y get_Item explícitos: PowerShell trata el constructor como un diccionario y su indexador no cambia la cadena.
$cadena = New-Object Data.Common.DbConnectionStringBuilder
$cadena.set_ConnectionString($nodo.GetAttribute('connectionString'))
$cadena.set_Item('Data Source', $Servidor)
$cadena.set_Item('Initial Catalog', $Base)
$nodo.SetAttribute('connectionString', $cadena.get_ConnectionString())
$xml.Save($cfgDemo)
$xml2 = New-Object Xml.XmlDocument; $xml2.Load($cfgDemo)
$leida = New-Object Data.Common.DbConnectionStringBuilder
$leida.set_ConnectionString($xml2.SelectSingleNode("/configuration/connectionStrings/add[@name='Visual.Properties.Settings.BddEventAura']").GetAttribute('connectionString'))
if ($leida.get_Item('Initial Catalog') -ne $Base -or $leida.get_Item('Data Source') -ne $Servidor) { throw 'No se pudo apuntar la copia a la base de demostración.' }
"La copia en $destino usa $Servidor, base $Base."
'Visual\bin\Debug y los App.config quedan como estaban.'

# 5. Lo que hay que saber para recorrerla, leído de la base.
$c = New-Object Data.SqlClient.SqlConnection "Data Source=$Servidor;Initial Catalog=$Base;Integrated Security=True;Pooling=False"
$c.Open()
function Valor($sql) { $k = $c.CreateCommand(); $k.CommandText = $sql; $k.ExecuteScalar() }
$catalogo = Valor "SELECT COUNT(*) FROM Eventos WHERE Estado = 'Publicado' AND Fecha > GETDATE()"
$descuentoOro = [decimal](Valor "SELECT Valor FROM Parametros WHERE Clave = 'DESCUENTO_ORO'") * 100
$enRevision = Valor "SELECT COUNT(*) FROM Eventos WHERE Estado = 'EnRevision'"
$comprasOro = Valor @"
SELECT COUNT(*) FROM Compras c JOIN Usuario u ON u.ID = c.ID_Usuario
WHERE u.Mail = 'oro@eventaura.com' AND c.Estado = 'Confirmada' AND c.FechaCompra >= DATEADD(MONTH, -12, GETDATE())
"@
$k = $c.CreateCommand()
$k.CommandText = @"
SELECT ev.Nombre, LEFT(MIN(e.CodigoQR), 9) + '01 a ' + RIGHT(MAX(e.CodigoQR), 2) AS Codigos
FROM Entradas e JOIN Eventos ev ON ev.ID = e.ID_Evento
WHERE e.CodigoQR LIKE 'EA-HOY-%' GROUP BY ev.Nombre, LEFT(e.CodigoQR, 8) ORDER BY LEFT(e.CodigoQR, 8)
"@
$ingreso = @(); $r = $k.ExecuteReader(); while ($r.Read()) { $ingreso += "«$($r.GetString(0))»: $($r.GetString(1))" }; $r.Close()
$c.Dispose()

Paso 'Cuentas de la demostración'
Write-Host 'Las cuentas que creaste en otra base NO existen en la demostración: usá las de esta tabla.' -ForegroundColor Yellow
@(
    [pscustomobject]@{ Rol = 'Cliente Plata';  Correo = 'plata@eventaura.com';       Contraseña = 'Cliente123'; 'Qué mirar' = "Catálogo de $catalogo eventos con foto, filtros, ficha con mapa de sectores, compra, Mis entradas con QR, suscripción" }
    [pscustomobject]@{ Rol = 'Cliente Oro';    Correo = 'oro@eventaura.com';         Contraseña = 'Cliente123'; 'Qué mirar' = "Nivel Oro ($comprasOro compras en 12 meses): descuento del $($descuentoOro.ToString('0.#', [Globalization.CultureInfo]'es-AR')) % en el armador, historial largo, tope de 6 entradas" }
    [pscustomobject]@{ Rol = 'Cliente Bronce'; Correo = 'bronce@eventaura.com';      Contraseña = 'Cliente123'; 'Qué mirar' = 'Sin descuento; tiene una solicitud de Organizador pendiente' }
    [pscustomobject]@{ Rol = 'Organizador';    Correo = 'organizador@eventaura.com'; Contraseña = 'Cliente123'; 'Qué mirar' = 'Sus locales y eventos, crear evento con sectores y preventa, portada, control de ingreso, reportes' }
    [pscustomobject]@{ Rol = 'Administrador';  Correo = 'admin@eventaura.com';       Contraseña = 'Admin1234';  'Qué mirar' = "Eventos en revisión ($enRevision), solicitudes de Organizador, auditoría, reportes globales" }
) | Format-Table -AutoSize -Wrap | Out-String -Width 220
'Organizadores de las productoras: laura.mendez@demo.eventaura.example (y diego.sosa@, carla.peralta@, ramiro.quiroga@,'
'ines.correa@, gabriel.ortiz@ del mismo dominio), contraseña Cliente123.'
'Clientes con historial: cualquier …@demo.eventaura.example, contraseña Cliente123.'
''
'Control de ingreso (Organizador), códigos para tipear; los pares no ingresaron todavía:'
$ingreso | ForEach-Object { "  $_" }
'Tarjeta de prueba: Paula Plata, 4111 1111 1111 1111, 12/29, 123. La terminada en 0000 se rechaza. Nunca una real.'
'Cuenta nueva: «Crear cuenta» en la bienvenida; el código llega a %LOCALAPPDATA%\EventAura\BandejaSimulada.'
'Cinco contraseñas mal bloquean la cuenta 15 minutos; quince minutos sin uso cierran la sesión.'

if ($SinAbrir) { ''; "Lista en {0:N0} s. No se abre la aplicación (-SinAbrir): {1}" -f $reloj.Elapsed.TotalSeconds, $exeDemo; exit 0 }
$p = Start-Process $exeDemo -WorkingDirectory $destino -PassThru
''; "Abierta (PID $($p.Id)) en {0:N0} s. Para volver a empezar de cero, cerrala y repetí esta orden." -f $reloj.Elapsed.TotalSeconds
