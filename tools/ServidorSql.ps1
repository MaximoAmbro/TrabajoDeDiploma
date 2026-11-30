# Instancia de SQL Server de las pruebas y de los scripts de verificación: la variable de entorno
# EVENTAURA_SQL o, si no está, la local. Los App.config del repositorio apuntan a la instancia de
# Máximo; por eso nada de tools/ usa la que traen. Se cambia la configuración COPIADA junto al
# binario, nunca el App.config.
function Servidor-Pruebas { if ($env:EVENTAURA_SQL) { $env:EVENTAURA_SQL } else { '.\SQLEXPRESS' } }
function Apuntar-Servidor([string]$Texto) {
    # MatchEvaluator y no -replace: el nombre puede llevar «$» (canalización con nombre).
    $s = Servidor-Pruebas
    $n = [regex]::Replace($Texto, 'Data Source=[^;"]+', [Text.RegularExpressions.MatchEvaluator]{ param($m) "Data Source=$s" }.GetNewClosure())
    if (-not $n.Contains("Data Source=$s;")) { throw 'No se pudo apuntar la configuración al servidor de pruebas.' }
    $n
}
