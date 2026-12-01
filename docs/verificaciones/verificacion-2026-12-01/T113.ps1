. "$PSScriptRoot\Comun.ps1"
function Resul { ((Ver 60) -match 'lido|ya ingres|corresponde|no exist|Escane|Ingres. |Ingresos' ) -join ' ' }
function Db($c){ Sql "SELECT COUNT(FechaIngreso) FROM Entradas WHERE CodigoQR='$c'" }
try {
Entrar 'organizador@eventaura.com' 'Cliente123'; IrMenu 299; "foco $(Foco)"
Teclas 'EA-HOY-2-02{ENTER}'; Start-Sleep 2; "1) escaneo: $(Resul) base=$(Db 'EA-HOY-2-02') foco $(Foco)"
Teclas 'EA-HOY-2-04'; Pulsar 'Registrar ingreso' 0 3; "2) código + clic: $(Resul) base=$(Db 'EA-HOY-2-04') foco $(Foco)"; Foto 't113-1'
Teclas 'EA-HOY-2-06{ENTER}'; Start-Sleep 2; "3) escaneo siguiente: $(Resul) base=$(Db 'EA-HOY-2-06') foco $(Foco)"; Foto 't113-2'
Pulsar 'Registrar ingreso' 0 3; "4) clic vacío: $(Resul) foco $(Foco)"
Teclas 'EA-HOY-2-08{ENTER}'; Start-Sleep 2; "5) escaneo siguiente: $(Resul) base=$(Db 'EA-HOY-2-08') foco $(Foco)"; Foto 't113-3'
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
