. "$PSScriptRoot\Comun.ps1"
try {
Entrar 'organizador@eventaura.com' 'Cliente123'; "inicio: $(Nom)"
# T-80 Mis locales recién abierta, cinco veces, y con Ver eventos
1..3 | % { IrMenu 187; $a=Nom; $f=Foco; Teclas '{ESC}'; Start-Sleep 2; "T80 MisLocales #$_ | abierta: $a | foco: $f | tras Esc: $(Nom)" }
IrMenu 187; Pulsar 'Ver eventos' 0 4; $a=Nom; Foto 'b2-eventos-local'; Teclas '{ESC}'; Start-Sleep 2; "Eventos del local: $a -> $(Nom)"; Teclas '{ESC}'; Start-Sleep 2; " y otro Esc -> $(Nom)"
foreach($y in 227,299,339,411){ IrMenu $y; $a=Nom; Teclas '{ESC}'; Start-Sleep 2; "y=$y $a -> $(Nom)" }
# T-113
IrMenu 299; "ingreso: $(Nom) foco $(Foco)"
Teclas 'EA-HOY-1-01{ENTER}'; Start-Sleep 2; (Ver 40) -match 'v.lido|ingres|corresponde|no exist' 
Pulsar 'Registrar ingreso' 0 2; "tras clic vacío, foco: $(Foco)"
Teclas 'EA-HOY-1-02{ENTER}'; Start-Sleep 2; Foto 't113-a'; (Ver 40) -match 'v.lido|ingres|corresponde|no exist'
Teclas 'EA-HOY-1-03'; Pulsar 'Registrar ingreso' 0 2; "tras clic con código, foco: $(Foco)"; (Ver 40) -match 'v.lido|ingres|corresponde|no exist'
Teclas 'EA-HOY-1-04{ENTER}'; Start-Sleep 2; Foto 't113-b'; (Ver 40) -match 'v.lido|ingres|corresponde|no exist'
Sql "SELECT CodigoQR,FechaIngreso FROM Entradas WHERE CodigoQR LIKE 'EA-HOY-1%' OR CodigoQR LIKE 'EA-HOY-2%' ORDER BY 1"
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
