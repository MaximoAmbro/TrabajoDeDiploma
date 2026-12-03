. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
function Valor($e){ try { $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value } catch { '?' } }
try {
 Nueva; Start-Sleep 2; 
 Pulsar 'Iniciar sesión Ya tengo una cuenta.' 0 5; "ACCESO foco: $(Foco)"; Teclas 'abc'; Start-Sleep 1
 $c=@(Campos (Tope)); "  campos: " + (($c | % { "«$($_.Current.Name)»=«$(Valor $_)»" }) -join ' | '); Foto 't144-acceso'
 
 Stop-Process -Id $p.Id -Force; Start-Sleep 1
 foreach($par in @(@('Crear cuenta Para comprar entradas, o para organizar eventos en tu local.','alta'),@('Recuperarla','recuperar'))){
  Nueva; Start-Sleep 2; Pulsar $par[0] 0 5; "$($par[1].ToUpper()) foco: $(Foco)"; Teclas 'abc'; Start-Sleep 1
  $c=@(Campos (Tope)); "  campos: " + (($c | % { "«$($_.Current.Name)»=«$(Valor $_)»" }) -join ' | '); Foto "t144-$($par[1])"
  Stop-Process -Id $p.Id -Force; Start-Sleep 1 }
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
