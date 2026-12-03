. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
$n='Verificacion T69 ' + (Get-Date -f HHmm); "nombre: $n"
function Ev { (Sql "SELECT e.Nombre+'|'+e.Estado+'|'+CONVERT(varchar,e.Fecha,120)+'|'+ISNULL(e.Categoria,'') FROM Eventos e WHERE e.Nombre='$n'") -join ' ; ' }
try {
 "SQL antes: eventos con ese nombre = «$(Ev)»"
 Entrar 'organizador@eventaura.com' 'Cliente123'; Pulsar 'Mis locales' 1 4; Pulsar 'Galpón 17 Estévez Boero 600, Rosario Capacidad 3000' 0 2; Pulsar 'Ver eventos' 0 4
 Pulsar 'Agregar evento' 0 4; "foco: $(Foco)"
 Teclas $n; Teclas '{TAB}'; Teclas '20122026{RIGHT}2100'; Teclas '{TAB}'; "tras fecha foco: $(Foco)"
 for($i=0;$i -lt 4 -and (Foco) -notmatch 'Categor';$i++){ Teclas '{TAB}' }; "foco: $(Foco)"; Teclas '{DOWN}'; Start-Sleep 1
 Foto 'v12-evento-lleno'; Pulsar 'Registrar' 0 4; "tras Registrar: $(Nom)"; Ver 25; Foto 'v12-evento-registrado'
 "SQL después: «$(Ev)»"
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B