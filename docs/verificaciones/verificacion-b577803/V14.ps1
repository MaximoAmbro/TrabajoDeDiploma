. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
$n='Verificacion T69 0021'
function Se { (Sql "SELECT s.Nombre+'|'+CAST(s.Capacidad AS varchar)+'|'+CAST(s.Precio AS varchar) FROM Sectores s JOIN Eventos e ON e.ID=s.EventoID WHERE e.Nombre='$n'") -join ' ; ' }
function Es { (Sql "SELECT Estado FROM Eventos WHERE Nombre='$n'") -join '' }
try {
 "SQL antes: sectores «$(Se)» estado $(Es)"
 Entrar 'organizador@eventaura.com' 'Cliente123'; Pulsar 'Mis locales' 1 4; Pulsar 'Galpón 17 Estévez Boero 600, Rosario Capacidad 3000' 0 2; Pulsar 'Ver eventos' 0 4
 Pulsar "$n 20/12/2026 21:00 Borrador" 0 2; Pulsar 'Administrar evento' 0 5
 Teclas '{ENTER}'; Start-Sleep 4; "SECTOR: $(Nom) foco $(Foco)"; Foto 'v14-sector-vacio'
 Teclas 'Platea verificacion'; Teclas '{TAB}'; "foco2 $(Foco)"; Teclas '120'; Teclas '{TAB}'; "foco3 $(Foco)"; Teclas '15000'; Foto 'v14-sector-lleno'
 $bb=@(Buscar (Tope) 'Agregar sector') | ? { $_.Current.ControlType.ProgrammaticName -eq 'ControlType.Button' }; Adelante; Clic $bb[0]; Start-Sleep 4; "tras agregar: $(Nom)"; Ver 40 | Select-String 'Text\]' | Select-Object -First 12; Foto 'v14-sector-agregado'
 "SQL sectores: «$(Se)»"
 Xis; "tras X: $(Nom)"; Foto 'v14-administrar-con-sector'; $pb=@(Buscar (Tope) 'Publicar') | ? { $_.Current.ControlType.ProgrammaticName -eq 'ControlType.Button' }; Adelante; Clic $pb[0]; Start-Sleep 4; "tras Publicar: $(Nom)"; Ver 60 | Select-String 'Text\]' | Select-Object -First 14; "SQL estado: $(Es)"; Foto 'v14-publicado'
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B