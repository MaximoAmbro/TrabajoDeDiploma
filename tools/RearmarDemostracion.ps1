param([string]$Base = 'BddEventAura_Demostracion', [string]$Servidor = '.\SQLEXPRESS')
# Una sola orden para la base de la demostración: la borra, la crea, corre 01, 02 y la semilla,
# carga una portada por evento y comprueba los datos (tools\ComprobarDemostracion.sql).
# BORRA la base indicada. Solo acepta nombres que terminen en _Demostracion: nunca toca
# BddEventAura ni BddEventAura_Pruebas. Con -Servidor se usa en cualquier instancia.
# Se corre el MISMO DÍA de la demostración, y no más de diez horas antes: los eventos con
# el ingreso abierto se calculan con la hora en que se arma.
# Termina con código 1 si la comprobación encuentra un dato roto.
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
$problemas = 0
try {
  foreach ($f in '01-esquema.sql', '02-semilla.sql', 'semilla-demostracion.sql') {
    $texto = [IO.File]::ReadAllText((Join-Path $raiz "BaseDatos\$f"), [Text.Encoding]::UTF8)
    foreach ($lote in [regex]::Split($texto, '(?im)^[ \t]*GO[ \t]*\r?$')) { if ($lote.Trim()) { Ejecutar $c $lote } }
    "$f listo"
  }

  # Portadas: el mismo dato que guarda «Cambiar portada» (GestorEventos.CambiarImagenPortada →
  # RepositorioEventos.ActualizarImagenPortada): un JPEG de hasta 1280 x 720 y 512 KB en
  # Eventos.ImagenPortada. Las de BaseDatos\portadas ya están en 960 x 540 y pesan menos de 200 KB.
  $lista = Join-Path $raiz 'BaseDatos\portadas\portadas.csv'
  if (Test-Path $lista) {
    $cargadas = 0
    foreach ($fila in (Import-Csv $lista -Delimiter ';' -Encoding UTF8)) {
      $archivo = Join-Path $raiz "BaseDatos\portadas\$($fila.Archivo)"
      $bytes = [IO.File]::ReadAllBytes($archivo)
      if ($bytes.Length -gt 512KB -or $bytes[0] -ne 0xFF -or $bytes[1] -ne 0xD8) { throw "La portada $($fila.Archivo) no es un JPEG de hasta 512 KB." }
      $k = $c.CreateCommand()
      # NOCOUNT OFF: la semilla lo deja en ON en esta conexión y, sin esto, no se sabe cuántas filas cambió.
      $k.CommandText = 'SET NOCOUNT OFF; UPDATE dbo.Eventos SET ImagenPortada = @Imagen WHERE Nombre = @Nombre'
      [void]$k.Parameters.Add('@Imagen', [Data.SqlDbType]::VarBinary, -1); $k.Parameters['@Imagen'].Value = $bytes
      [void]$k.Parameters.Add('@Nombre', [Data.SqlDbType]::VarChar, 100); $k.Parameters['@Nombre'].Value = $fila.Evento
      if ($k.ExecuteNonQuery() -ne 1) { throw "La portada $($fila.Archivo) no encontró el evento «$($fila.Evento)»." }
      $cargadas++
    }
    "portadas cargadas: $cargadas"
  } else { 'portadas: no está BaseDatos\portadas\portadas.csv; quedan las generadas por la aplicación' }

  $k = $c.CreateCommand()
  $k.CommandText = @"
SELECT 'ingreso abierto: ' + Nombre + ', desde ' + CONVERT(varchar(16), Fecha, 120) FROM Eventos WHERE Estado = 'Publicado' AND Fecha BETWEEN DATEADD(HOUR, -12, GETDATE()) AND GETDATE()
UNION ALL SELECT 'entradas EA-HOY sin usar: ' + CAST(COUNT(*) AS varchar(10)) FROM Entradas WHERE CodigoQR LIKE 'EA-HOY-%' AND FechaIngreso IS NULL
"@
  $r = $k.ExecuteReader(); while ($r.Read()) { $r.GetString(0) }; $r.Close()

  # Comprobación: eventos por categoría y estado, totales y datos rotos.
  $k = $c.CreateCommand(); $k.CommandTimeout = 120
  $k.CommandText = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'ComprobarDemostracion.sql'), [Text.Encoding]::UTF8)
  $tablas = New-Object Data.DataSet
  [void](New-Object Data.SqlClient.SqlDataAdapter $k).Fill($tablas)
  ''; 'Eventos por categoría y estado de venta:'
  $tablas.Tables[0] | Format-Table -AutoSize | Out-String -Width 200
  'Totales:'
  $tablas.Tables[1] | Format-Table -AutoSize | Out-String -Width 200
  $problemas = $tablas.Tables[2].Rows.Count
  if ($problemas) { "PROBLEMAS: $problemas"; $tablas.Tables[2] | Format-Table -AutoSize | Out-String -Width 200 }
  else { 'Problemas: ninguno (acentos, nulos, fechas, cupos, capacidades, orden de precios y portadas).' }
} finally { $c.Dispose() }
"lista en {0:N0} s" -f $reloj.Elapsed.TotalSeconds
if ($problemas) { exit 1 }
