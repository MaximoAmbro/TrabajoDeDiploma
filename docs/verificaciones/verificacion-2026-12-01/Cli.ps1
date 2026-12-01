. "$PSScriptRoot\Comun.ps1"
function Titulo { ((Ver 12) | Select -First 6) -join ' ' }
function Paso($n,$b){ try { & $b } catch { "FALLO PASO ${n}: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)"; if("$($_.Exception.InnerException.Message)$($_.Exception.Message)" -match 'ESCRITORIO'){ throw } } }
try {
Entrar 'plata@eventaura.com' 'Cliente123'; "inicio $(Nom)"
Paso 'T80 mis entradas' { IrMenu 251; "Mis entradas foco: $(Foco)"; Foto 't80-mis-entradas'; Teclas '{ESC}'; Start-Sleep 2; Foto 't80-mis-entradas-esc'; "tras Esc foco $(Foco) | $((Ver 60) -match 'Compras recientes|FIDELIDAD|Fidelidad|Próximas' -join ' ')" }
Paso 'T80 armador' { Armador; "armador foco: $(Foco) $(Bot)"; Teclas '{ESC}'; Start-Sleep 2; Foto 't80-armador-esc'; "tras Esc: $(Nom) | $((Ver 80) -match 'descarta|listado' -join ' ')" }
Paso 'cerrar dialogo' { Teclas '{ESC}'; Start-Sleep 2; "tras Esc en el diálogo: $(Nom) $(Bot)" }
Paso 'T112' { "reserva antes: $(Res)"; Pago; "en pago: $(Res) foco $(Foco)"; Teclas '{ESC}'; Start-Sleep 3; "1 Esc: $(Nom) $(Res) $(Bot) foco $(Foco)"; Foto 't112-1'; Teclas '{ESC}'; Start-Sleep 3; "2 Esc: $(Nom) | $((Ver 80) -match 'descarta' -join ' ')"; Foto 't112-2'; Teclas '{ESC}'; Start-Sleep 2; "3 Esc: $(Nom) $(Bot)"; Teclas '{ESC}'; Start-Sleep 2; "4 Esc: $(Nom)"; Teclas '{ESC}'; Start-Sleep 2; "5 Esc: $(Nom) $(Bot)" }
Paso 'T112 rapido' { Pago; "en pago otra vez: $(Res)"; [Guarda]::Teclas('{ESC}'); [Guarda]::Teclas('{ESC}'); Start-Sleep 4; "2 Esc seguidos: $(Nom) | $((Ver 80) -match 'descarta' -join ' ') $(Res) $(Bot)"; Foto 't112-rapido'; Teclas '{ESC}'; Start-Sleep 2; "$(Nom)" }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
