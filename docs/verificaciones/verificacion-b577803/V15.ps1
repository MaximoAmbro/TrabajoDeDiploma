. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
function Valor($e){ try { $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value } catch { '?' } }
function Sol { (Sql "SELECT COUNT(*) FROM SolicitudesOrganizador") -join '' }
try {
 "SQL antes: solicitudes $(Sol)"
 Entrar 'plata@eventaura.com' 'Cliente123'; $e=@(Buscar (Tope) 'Solicitar ser Organizador') ; ($e | % { "$($_.Current.ControlType.ProgrammaticName) «$($_.Current.Name)»" })
 Adelante; Clic $e[-1]; Start-Sleep 5; "SOL: $(Nom) foco $(Foco)"; Foto 'v15-solicitud'
 $c=@(Campos (Tope)); "campos: " + (($c | % { "«$($_.Current.Name)»" }) -join ' ')
 Teclas 'Persona Ficticia{TAB}301{TAB}'; Start-Sleep 1; $b=@(Buscar (Tope) 'Enviar solicitud') | ? { $_.Current.ControlType.ProgrammaticName -eq 'ControlType.Button' }; Adelante; Clic $b[0]; Start-Sleep 3; Foto 'v15-cuit-enviar'; "foco: $(Foco)"; Ver 70 | Select-String 'Text\]' | Select -First 6
 "SQL después: solicitudes $(Sol)"
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B