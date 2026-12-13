param(
    [ValidateSet('Preparar', 'Respaldar', 'Verificar', 'Restaurar')] [string]$Accion = 'Respaldar',
    [string]$Servidor = '.\SQLEXPRESS',
    [string]$Base = '',
    [string]$Carpeta = 'C:\EventAura-Resguardos',
    [string]$Archivo = '',
    [int]$Retener = 7,
    [switch]$Reemplazar,
    [switch]$Demostracion,
    [switch]$Produccion
)
# Resguardo y restauración de la base de EventAura (T-219). Política e instructivo paso a paso:
# docs/RESGUARDO-Y-RESTAURACION.md. Usa SqlClient, no sqlcmd.
#
#   Preparar  : crea la carpeta y le da permiso a la cuenta del servicio de SQL Server (una sola vez).
#   Respaldar : BACKUP completo con CHECKSUM, RESTORE VERIFYONLY, registro de filas por tabla
#               (<archivo>.filas.txt) y retención: quedan los $Retener más nuevos de esa base.
#   Verificar : restaura el archivo en <Base>_Verificacion, compara las filas tabla por tabla con el
#               registro y borra la copia. No toca la base en uso.
#   Restaurar : restaura el archivo en -Base. Si la base existe hace falta -Reemplazar, y la aplicación
#               tiene que estar CERRADA (se desconecta a todos). Después compara las filas con el registro.
#
# Ejemplos:
#   tools\Resguardo.ps1 -Accion Preparar
#   tools\Resguardo.ps1 -Accion Respaldar -Base BddEventAura
#   tools\Resguardo.ps1 -Accion Verificar -Base BddEventAura -Archivo C:\EventAura-Resguardos\BddEventAura_....bak
#   tools\Resguardo.ps1 -Accion Restaurar -Base BddEventAura -Archivo C:\EventAura-Resguardos\BddEventAura_....bak -Reemplazar
# Guarda (B3, 13/12): por defecto solo trabaja con bases terminadas en _Pruebas. Para la base de demostración
# (*_Demostracion) hace falta -Demostracion; para la base real de la aplicación, -Produccion. Así un error de tipeo
# no respalda ni reemplaza la base equivocada.
#   tools\Resguardo.ps1 -Accion Respaldar -Base BddEventAura_Demostracion -Demostracion
#   tools\Resguardo.ps1 -Accion Respaldar -Base BddEventAura -Produccion
# Termina con código 1 si algo falla o si las filas no coinciden.
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
function Conectar($catalogo) {
    $c = New-Object Data.SqlClient.SqlConnection "Data Source=$Servidor;Initial Catalog=$catalogo;Integrated Security=True;Pooling=False;TrustServerCertificate=True"
    $c.Open(); $c
}
function Comando($c, $sql, $parametros = @{}) {
    $k = $c.CreateCommand(); $k.CommandTimeout = 600; $k.CommandText = $sql
    foreach ($p in $parametros.Keys) { [void]$k.Parameters.AddWithValue($p, $parametros[$p]) }
    $k
}
function Exigir-Nombre($n) { if ($n -notmatch '^[A-Za-z0-9_]{1,100}$') { throw "Nombre de base no válido: «$n»." } }
function Exigir-BasePermitida($n) {
    if ($n -match '_Pruebas$') { return }
    if ($Demostracion -and $n -match '_Demostracion$') { return }
    if ($Produccion -and $n -notmatch '_(Pruebas|Demostracion|Verificacion)$') { return }
    throw "Por seguridad, este script solo trabaja con bases terminadas en _Pruebas. Para «$n» agregá -Demostracion (base *_Demostracion) o -Produccion (base real), según corresponda."
}
function Contar-Filas($catalogo) {
    $c = Conectar $catalogo
    try {
        $tablas = @(); $r = (Comando $c "SELECT QUOTENAME(s.name)+'.'+QUOTENAME(t.name) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE t.is_ms_shipped=0 ORDER BY 1").ExecuteReader()
        while ($r.Read()) { $tablas += $r.GetString(0) }; $r.Close()
        $filas = [ordered]@{}
        foreach ($t in $tablas) { $filas[$t] = [long](Comando $c "SELECT COUNT_BIG(*) FROM $t").ExecuteScalar() }
        $filas
    } finally { $c.Dispose() }
}
function Leer-Filas($ruta) {
    $filas = @{}
    foreach ($l in Get-Content -LiteralPath $ruta -Encoding UTF8) { if ($l -match "^(.+)`t(\d+)$") { $filas[$Matches[1]] = [long]$Matches[2] } }
    $filas
}
function Comparar($esperadas, $obtenidas) {
    $dif = @()
    foreach ($t in @($esperadas.Keys) + @($obtenidas.Keys) | Sort-Object -Unique) {
        if (-not $esperadas.Contains($t) -or -not $obtenidas.Contains($t) -or $esperadas[$t] -ne $obtenidas[$t]) {
            $dif += "$t : $($esperadas[$t]) en el resguardo, $($obtenidas[$t]) restauradas"
        }
    }
    $dif
}
function Restaurar-En($destino, $reemplazar) {
    Exigir-Nombre $destino
    $m = Conectar 'master'
    try {
        $existe = -not ((Comando $m 'SELECT DB_ID(@b)' @{ '@b' = $destino }).ExecuteScalar() -is [DBNull])
        if ($existe -and -not $reemplazar) { throw "La base $destino existe. Para pisarla con el resguardo, agregá -Reemplazar (con la aplicación cerrada)." }
        (Comando $m 'RESTORE VERIFYONLY FROM DISK=@r WITH CHECKSUM' @{ '@r' = $Archivo }).ExecuteNonQuery() | Out-Null
        $datos = [string](Comando $m "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(400))").ExecuteScalar()
        $lista = @(); $r = (Comando $m 'RESTORE FILELISTONLY FROM DISK=@r' @{ '@r' = $Archivo }).ExecuteReader()
        while ($r.Read()) { $lista += [pscustomobject]@{ Logico = [string]$r['LogicalName']; Tipo = [string]$r['Type'] } }; $r.Close()
        $k = Comando $m ''
        $sql = 'RESTORE DATABASE @b FROM DISK=@r WITH CHECKSUM, RECOVERY'
        if ($existe) { $sql += ', REPLACE' }
        for ($i = 0; $i -lt $lista.Count; $i++) {
            $sql += ", MOVE @l$i TO @f$i"
            [void]$k.Parameters.AddWithValue("@l$i", $lista[$i].Logico)
            [void]$k.Parameters.AddWithValue("@f$i", (Join-Path $datos ("{0}_{1}{2}" -f $destino, $i, $(if ($lista[$i].Tipo -eq 'L') { '.ldf' } else { '.mdf' }))))
        }
        [void]$k.Parameters.AddWithValue('@b', $destino); [void]$k.Parameters.AddWithValue('@r', $Archivo)
        if ($existe) { (Comando $m "ALTER DATABASE $('[' + $destino + ']') SET SINGLE_USER WITH ROLLBACK IMMEDIATE").ExecuteNonQuery() | Out-Null }
        try { $k.CommandText = $sql; $k.ExecuteNonQuery() | Out-Null }
        finally { if ($existe) { (Comando $m "IF DB_ID(@b) IS NOT NULL ALTER DATABASE $('[' + $destino + ']') SET MULTI_USER" @{ '@b' = $destino }).ExecuteNonQuery() | Out-Null } }
    } finally { $m.Dispose() }
}

switch ($Accion) {
    'Preparar' {
        New-Item -ItemType Directory -Force $Carpeta | Out-Null
        $c = Conectar 'master'
        try { $cuenta = [string](Comando $c "SELECT TOP 1 service_account FROM sys.dm_server_services WHERE servicename LIKE 'SQL Server (%' ORDER BY servicename").ExecuteScalar() } finally { $c.Dispose() }
        if ($cuenta -and $cuenta -notmatch '^(LocalSystem|NT AUTHORITY\\SYSTEM)$') {
            icacls $Carpeta /grant "${cuenta}:(OI)(CI)M" | Out-Null
            if ($LASTEXITCODE) { throw "No se pudo dar permiso a $cuenta sobre $Carpeta." }
        }
        "Carpeta lista: $Carpeta (permiso para $cuenta)."
    }
    'Respaldar' {
        if (-not $Base) { throw 'Indicá la base con -Base.' }; Exigir-Nombre $Base; Exigir-BasePermitida $Base
        if ($Retener -lt 1) { throw 'Hay que conservar al menos un resguardo.' }
        if (-not (Test-Path -LiteralPath $Carpeta)) { throw "La carpeta $Carpeta no existe: corré antes -Accion Preparar." }
        $Archivo = Join-Path (Resolve-Path -LiteralPath $Carpeta) ("{0}_{1}.bak" -f $Base, (Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
        $filas = Contar-Filas $Base
        $c = Conectar $Base
        try {
            (Comando $c 'DECLARE @b sysname = DB_NAME(); BACKUP DATABASE @b TO DISK=@r WITH CHECKSUM, INIT, COPY_ONLY, NAME=@n' @{ '@r' = $Archivo; '@n' = "EventAura $Base" }).ExecuteNonQuery() | Out-Null
            (Comando $c 'RESTORE VERIFYONLY FROM DISK=@r WITH CHECKSUM' @{ '@r' = $Archivo }).ExecuteNonQuery() | Out-Null
        } finally { $c.Dispose() }
        ($filas.Keys | ForEach-Object { "$_`t$($filas[$_])" }) -join "`r`n" | Set-Content -LiteralPath "$Archivo.filas.txt" -Encoding UTF8 -NoNewline
        $viejos = Get-ChildItem -LiteralPath $Carpeta -Filter "${Base}_*.bak" | Where-Object { $_.Name.Length -eq $Base.Length + 24 } |
            Sort-Object Name -Descending | Select-Object -Skip $Retener
        foreach ($v in $viejos) { Remove-Item -LiteralPath $v.FullName; Remove-Item -LiteralPath "$($v.FullName).filas.txt" -ErrorAction SilentlyContinue; "Retención: borrado $($v.Name)" }
        "Resguardo: $Archivo ($($filas.Count) tablas, $(($filas.Values | Measure-Object -Sum).Sum) filas). Verificado con CHECKSUM."
    }
    'Verificar' {
        if (-not $Base -or -not $Archivo) { throw 'Indicá -Base y -Archivo.' }; Exigir-Nombre $Base; Exigir-BasePermitida $Base
        $copia = "${Base}_Verificacion"; Exigir-Nombre $copia
        $esperadas = Leer-Filas "$Archivo.filas.txt"
        try {
            Restaurar-En $copia $false
            $dif = Comparar $esperadas (Contar-Filas $copia)
        } finally {
            $m = Conectar 'master'; try { (Comando $m "IF DB_ID(@b) IS NOT NULL BEGIN ALTER DATABASE [$copia] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$copia]; END" @{ '@b' = $copia }).ExecuteNonQuery() | Out-Null } finally { $m.Dispose() }
        }
        if ($dif) { $dif; 'Verificación: CON DIFERENCIAS.'; exit 1 }
        "Verificación: correcta ($($esperadas.Count) tablas, $(($esperadas.Values | Measure-Object -Sum).Sum) filas iguales al resguardo)."
    }
    'Restaurar' {
        if (-not $Base -or -not $Archivo) { throw 'Indicá -Base y -Archivo.' }; Exigir-Nombre $Base; Exigir-BasePermitida $Base
        $esperadas = Leer-Filas "$Archivo.filas.txt"
        Restaurar-En $Base $Reemplazar.IsPresent
        $dif = Comparar $esperadas (Contar-Filas $Base)
        if ($dif) { $dif; "Restauración en $Base : CON DIFERENCIAS."; exit 1 }
        "Restauración en $Base : correcta ($($esperadas.Count) tablas, $(($esperadas.Values | Measure-Object -Sum).Sum) filas iguales al resguardo)."
    }
}
