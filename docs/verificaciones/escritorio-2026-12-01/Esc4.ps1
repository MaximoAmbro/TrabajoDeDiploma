. "$PSScriptRoot\Comun.ps1"
function Boton($n,$seg=3,$i=0){ Adelante; Clic @(Buscar (Tope) $n | ? { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
function Vuelta($n,$t){ "-- $n"; for($i=0;$i -lt $t;$i++){ $f=$UAE::FocusedElement; $r=$f.Current.BoundingRectangle; "  $i $($f.Current.ControlType.ProgrammaticName -replace 'ControlType.','') «$($f.Current.Name)» $($f.Current.ClassName.Split('.')[1]) rid=$($f.GetRuntimeId()[-1]) $([int]$r.X),$([int]$r.Y) $([int]$r.Width)x$([int]$r.Height)"; [Guarda]::Teclas('{TAB}'); Start-Sleep -Milliseconds 220 } }
try {
 $env:EA_CLON='C:\EA\n4'; Entrar 'plata@eventaura.com' 'Cliente123'; IrMenu 179; Vuelta 'Catalogo' 14; IrMenu 291; Vuelta 'Suscripcion' 16
 Entrar 'organizador@eventaura.com' 'Cliente123'; Vuelta 'Organizador inicio' 14
 $env:EA_CLON='C:\EA\g'; Entrar 'organizador@eventaura.com' 'Cliente123'; IrMenu 187; Boton 'Ver eventos' 3; $a=Nom; 1..26 | % { [Guarda]::Teclas('{TAB}'); Start-Sleep -Milliseconds 160 }; $f=Foco; Teclas '{ESC}'; Start-Sleep 2; "muestra-2: Eventos tras tab26 | foco $f | Esc $a -> $(Nom)"
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B