. "$PSScriptRoot\Comun.ps1"
function Paso($nn,$accion){ try { & $accion } catch { "FALLO PASO ${nn}: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)"; if("$($_.Exception.InnerException.Message)$($_.Exception.Message)" -match 'ESCRITORIO'){ throw } } }
function XReal { [Guarda]::Frente(); $q=New-Object Win+R; [void][Win]::GetWindowRect([Cerrar]::GetForegroundWindow(),[ref]$q); [Guarda]::Clic($q.Rr-28,$q.T+16); Start-Sleep 4; $p.Refresh(); if($p.HasExited){'TERMINADO'}else{"vivo: $(Nom)"} }
try {
Paso 'bienvenida' { Nueva; "X Bienvenida: $(XReal)" }
Paso 'acceso' { Nueva; Pulsar 'Iniciar sesión Ya tengo una cuenta.' 0 3; "X Acceso ($(Nom)): $(XReal)" ; if(-not $p.HasExited){ "  otra X: $(XReal)" } }
Paso 'alta' { Nueva; Pulsar 'Crear cuenta Para comprar entradas, o para organizar eventos en tu local.' 0 3; $n=Nom; "X alta ($n): $(XReal)"; if(-not $p.HasExited){ "  otra X: $(XReal)" } }
Paso 'alta esc' { Nueva; Pulsar 'Crear cuenta Para comprar entradas, o para organizar eventos en tu local.' 0 3; Teclas '{ESC}'; Start-Sleep 2; "Esc alta: $(Nom)"; Pulsar 'Iniciar sesión Ya tengo una cuenta.' 0 3; Pulsar 'Crear una' 0 3; $n=Nom; Teclas '{ESC}'; Start-Sleep 2; "Esc alta desde acceso ($n): $(Nom) foco $(Foco)"; Teclas '{ESC}'; Start-Sleep 2; "Esc acceso: $(Nom)"; Pulsar 'Recuperarla' 0 3; $n=Nom; Teclas '{ESC}'; Start-Sleep 2; "Esc recuperar ($n): $(Nom)"; Pulsar 'Recuperarla' 0 3; "X recuperar: $(XReal)" ; if(-not $p.HasExited){ "  otra X: $(XReal)" } }
Paso 'T114' { Entrar 'plata@eventaura.com' 'Cliente123'; IrMenu 179; [void](Adelante)
  $e=@((Tope).FindAll($TS::Descendants,[System.Windows.Automation.Condition]::TrueCondition) | ? { $_.Current.ClassName -match '\.EDIT\.' -and -not $_.Current.IsOffscreen })[0]; Clic $e; Start-Sleep 1; Teclas 'sico Rosa'; Pulsar 'Buscar' 0 4; Pulsar 'Ver entradas' 0 4; Foto 't114-ficha'
  (Ver 60) -match 'Button' -join ' '
  Pulsar 'Ver lista de espera' 0 4; Foto 't114-armador'; (Ver 80) -match 'Anotarme|lista' -join ' '
  "lista antes: $(Sql "SELECT COUNT(*) FROM ListaEspera l JOIN Usuarios u ON u.ID=l.ID_Usuario WHERE u.Mail='plata@eventaura.com'")"
  Pulsar 'Anotarme en la lista de espera' 0 4; Foto 't114-anotada'; (Ver 80) -match 'anotaste|Ya estás' -join ' '
  "lista después: $(Sql "SELECT COUNT(*) FROM ListaEspera l JOIN Usuarios u ON u.ID=l.ID_Usuario WHERE u.Mail='plata@eventaura.com'")" }
Paso 'T114 tarjeta de inicio' { IrMenu 139; Start-Sleep 2 }
Paso 'T115' { IrMenu 363; Foto 't115'; "$(Nom)" }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
