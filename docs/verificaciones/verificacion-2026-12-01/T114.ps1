. "$PSScriptRoot\Comun.ps1"
function Cuantos { Sql "SELECT COUNT(*) FROM ListaEspera" }
try { Entrar 'plata@eventaura.com' 'Cliente123'; IrMenu 179
  $e=@((Tope).FindAll($TS::Descendants,[System.Windows.Automation.Condition]::TrueCondition) | ? { $_.Current.ClassName -match '\.EDIT\.' -and -not $_.Current.IsOffscreen })[0]; Clic $e; Start-Sleep 1; Teclas 'sico Rosa'; Pulsar 'Buscar' 0 4; Pulsar 'Ver entradas' 0 4; Pulsar 'Ver lista de espera' 0 4
  "antes $(Cuantos)"; Pulsar 'Anotarme en la lista de espera' 0 4; Foto 't114-anotada'; "después $(Cuantos)"; ((Ver 80) -match 'anotaste|Ya est') -join ' '
  Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)"; IrMenu 139; Foto 't114-inicio'
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
Entrar 'admin@eventaura.com' 'Admin1234'; IrMenu 379; Foto 'b3-revision'; (Ver 60) -match 'cantautoras|Al aprobarlo|vuelve'
Cerrar-Propios $B
