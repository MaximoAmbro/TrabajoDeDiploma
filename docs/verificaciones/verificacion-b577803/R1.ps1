. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[REPO]'
function Pane($n){ $e=@(Buscar (Tope) $n) | ? { $_.Current.ControlType.ProgrammaticName -match 'Pane|Button' }; Adelante; Clic $e[-1]; Start-Sleep 4 }
function Err { if ((Ver 200) -match 'inesperado') { 'ERROR INESPERADO' } else { 'sin error' } }
try {
 Entrar 'plata@eventaura.com' 'Cliente123'; "cliente: $(Nom)"
 Armador; "armador: $(Nom) $(Bot)"; Foto 'r-armador'; Pago; "pago: $(Nom) $(Err)"; Foto 'r-pago'; "reserva: $(Res)"; Teclas '{ESC}'; Start-Sleep 3; "tras Esc: $(Nom) reserva: $(Res)"
 Pane 'Mis entradas'; "mis entradas: $(Nom) $(Err)"; Foto 'r-mis-entradas'
 Pane 'Solicitar ser Organizador'; "solicitud: $(Nom) $(Err)"; Foto 'r-solicitud'
 Cerrar-Propios $B; Entrar 'organizador@eventaura.com' 'Cliente123'; Pane 'Control de ingreso'; "ingreso: $(Nom) $(Err)"; Teclas 'EA-NOEXISTE{ENTER}'; Start-Sleep 2; Foto 'r-ingreso'; ((Ver 80) | Select-String 'Text\]' | Select -Last 4)
 Cerrar-Propios $B; Entrar 'admin@eventaura.com' 'Admin1234'; Pane 'Reportes globales'; "reportes: $(Nom) $(Err)"; Pulsar 'Generar' 0 5; Foto 'r-reportes'; "tras Generar: $(Err)"
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B