param([string]$Rol,[string]$Mail,[string]$Clave='Cliente123',[string[]]$Items,[string]$Clon='C:\EA\n2')
. "$PSScriptRoot\Comun.ps1"; $env:EA_CLON=$Clon
function XReal { $h=[Cerrar]::GetForegroundWindow(); [Guarda]::Frente(); $q=New-Object Win+R; [void][Win]::GetWindowRect($h,[ref]$q); [Guarda]::Clic($q.Rr-28,$q.T+16) }
function Estado { $p.Refresh(); if($p.HasExited){"PROCESO TERMINADO ($($p.ExitCode))"}else{"vivo; ventanas: "+(Nom)} }
function Esperar-Cierre($s=8){ $f=(Get-Date).AddSeconds($s); while((Get-Date) -lt $f){ $p.Refresh(); if($p.HasExited){return}; Start-Sleep -Milliseconds 200 } }
try {
foreach($it in $Items){
  Entrar $Mail $Clave; $origen=Nom
  foreach($paso in ($it -split '>')){ if($paso -match '^y(\d+)$'){ IrMenu ([int]$Matches[1]) } elseif($paso -eq 'Pago'){ Pago } elseif($paso -match '^(.+)#(\d)$'){ Pulsar $Matches[1] ([int]$Matches[2]) 4 } elseif($paso){ Pulsar $paso 0 4 } }
  Adelante; $antes=Nom; $n=([Cerrar]::Todas($p.Id)).Count
  XReal; Esperar-Cierre 6; $e1=Estado
  "{0} | {1} | antes: {2} | X -> {3}" -f $Rol,$it,$antes,$e1
  if(-not $p.HasExited){ $ventanas=@([Cerrar]::Todas($p.Id)).Count; if($ventanas -eq 0){ "   FALLA: vivo sin ventana" } else { try{Foto ("x111-$Rol-"+($it -replace '[^\w]','-'))}catch{"   sin foto: $_"}; if($antes -ne $origen -and (Nom) -eq $origen){ XReal; Esperar-Cierre 6; "   segunda X en origen -> "+(Estado) } } }
  if(-not $p.HasExited){ Stop-Process -Id $p.Id -Force; Start-Sleep 1 }
}
} catch { "PARO: $($_.Exception.Message) $($_.Exception.InnerException.Message)" }
Cerrar-Propios $B
