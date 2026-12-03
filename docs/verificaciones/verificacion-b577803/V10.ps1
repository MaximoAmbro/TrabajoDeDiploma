. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
function Valor($e){ try { $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value } catch { '?' } }
try {
 Nueva; Start-Sleep 2; Pulsar 'Crear cuenta Para comprar entradas, o para organizar eventos en tu local.' 0 4; Pulsar 'Continuar' 0 4
 "ALTA paso 2 foco: $(Foco)"; Teclas 'Abc'; $c=@(Campos (Tope)); "  campos: " + (($c | % { "«$($_.Current.Name)»=«$(Valor $_)»" }) -join ' | '); Foto 't144-alta-datos'
 Stop-Process -Id $p.Id -Force; Start-Sleep 1
 Entrar 'organizador@eventaura.com' 'Cliente123'; "ORG: $(Nom)"; Ver 45; Foto 'v10-org'
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B