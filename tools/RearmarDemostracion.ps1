param([string]$Base = 'BddEventAura_Demostracion', [string]$Servidor = '.\SQLEXPRESS')
# Rearma de cero la base de la demostración: la borra, la crea y corre 01, 02 y la semilla.
# BORRA la base indicada. Solo acepta nombres que terminen en _Demostracion.
# Se corre el MISMO DÍA de la demostración, y no más de diez horas antes: los eventos con
# el ingreso abierto se calculan con la hora en que se arma.
# Usa SqlClient, no sqlcmd: hay dos sqlcmd distintos y no aceptan las mismas opciones.
$ErrorActionPreference = 'Stop'
if ($Base -notmatch '^[A-Za-z0-9_]+_Demostracion$') { throw "Solo se rearma una base terminada en _Demostracion; no «$Base»." }
$raiz = Split-Path $PSScriptRoot
$reloj = [Diagnostics.Stopwatch]::StartNew()
function Conectar($catalogo) {
  $c = New-Object Data.SqlClient.SqlConnection "Data Source=$Servidor;Initial Catalog=$catalogo;Integrated Security=True;Pooling=False"
  $c.Open(); $c
}
function Ejecutar($c, $sql) { $k = $c.CreateCommand(); $k.CommandTimeout = 300; $k.CommandText = $sql; [void]$k.ExecuteNonQuery() }
$m = Conectar 'master'
Ejecutar $m "IF DB_ID('$Base') IS NOT NULL BEGIN ALTER DATABASE [$Base] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$Base]; END"
Ejecutar $m "CREATE DATABASE [$Base]"
$m.Dispose()
$c = Conectar $Base
try {
  foreach ($f in '01-esquema.sql', '02-semilla.sql', 'semilla-demostracion.sql') {
    $texto = [IO.File]::ReadAllText((Join-Path $raiz "BaseDatos\$f"), [Text.Encoding]::UTF8)
    foreach ($lote in [regex]::Split($texto, '(?im)^[ \t]*GO[ \t]*\r?$')) { if ($lote.Trim()) { Ejecutar $c $lote } }
    "$f listo"
  }
  $k = $c.CreateCommand()
  $k.CommandText = @"
SELECT 'eventos futuros publicados: ' + CAST(COUNT(*) AS varchar(10)) FROM Eventos WHERE Estado = 'Publicado' AND Fecha > GETDATE()
UNION ALL SELECT 'eventos en revisión: ' + CAST(COUNT(*) AS varchar(10)) FROM Eventos WHERE Estado = 'EnRevision'
UNION ALL SELECT 'ingreso abierto: ' + Nombre + ', desde ' + CONVERT(varchar(16), Fecha, 120) FROM Eventos WHERE Estado = 'Publicado' AND Fecha BETWEEN DATEADD(HOUR, -12, GETDATE()) AND GETDATE()
UNION ALL SELECT 'entradas EA-HOY sin usar: ' + CAST(COUNT(*) AS varchar(10)) FROM Entradas WHERE CodigoQR LIKE 'EA-HOY-%' AND FechaIngreso IS NULL
"@
  $r = $k.ExecuteReader(); while ($r.Read()) { $r.GetString(0) }; $r.Close()
} finally { $c.Dispose() }
"lista en {0:N0} s" -f $reloj.Elapsed.TotalSeconds
