param([string]$Clon='<TRABAJO>\n4')
. "$PSScriptRoot\Comun.ps1"; $env:EA_CLON=$Clon; "clon $Clon"
function Boton($n,$seg=3,$i=0){ Adelante; Clic @(Buscar (Tope) $n | ? { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
function Abrir2($cual){ IrMenu 187; if($cual -eq 'Eventos'){ Boton 'Ver eventos' 3 } }
try {
 foreach($cual in 'Locales','Eventos'){ foreach($que in 'nada','tab26','tab3','max'){
  Entrar 'organizador@eventaura.com' '<CLAVE>'; Abrir2 $cual; $a=Nom
  if($que -match 'tab(\d+)'){ 1..([int]$Matches[1]) | % { [Guarda]::Teclas('{TAB}'); Start-Sleep -Milliseconds 160 } }
  if($que -eq 'max'){ $h=[Cerrar]::GetForegroundWindow(); [void][Win]::ShowWindow($h,3); Start-Sleep 1; [void][Win]::ShowWindow($h,9); Start-Sleep 1 }
  $f=Foco; Teclas '{ESC}'; Start-Sleep 2; $d=Nom; $f2=Foco; $extra=''; if($d -eq $a){ Teclas '{ESC}'; Start-Sleep 2; $extra=" | segundo Esc -> $(Nom)" }
  "$cual tras $que | foco $f | Esc: $a -> $d$extra"
  Stop-Process -Id $p.Id -Force; Start-Sleep 1
 } }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B