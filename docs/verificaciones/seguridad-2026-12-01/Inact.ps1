. "$PSScriptRoot\Comun.ps1"; $env:EA_CLON='C:\EA\g'
$log="$env:LOCALAPPDATA\EventAura\errores.log"
try {
 Sql "UPDATE Parametros SET Valor='2' WHERE Clave='SESION_INACTIVIDAD_MIN'; UPDATE Parametros SET Valor='30' WHERE Clave='SESION_AVISO_SEG'"
 foreach($c in @(@('plata@eventaura.com','Cliente123'),@('organizador@eventaura.com','Cliente123'),@('admin@eventaura.com','Admin1234'))){
  Entrar $c[0] $c[1]; $ini=Get-Date; $n="$(Nom)"; $aviso=''
  while(((Get-Date)-$ini).TotalSeconds -lt 150){ Start-Sleep 5; $p.Refresh(); if($p.HasExited){ break }; $t=Nom; if($t -ne $n){ break }; if(-not $aviso){ try { $aviso=((Ver 60) -match 'inactividad') -join ' ' } catch {} } }
  $p.Refresh(); "$($c[0]): a los $([int]((Get-Date)-$ini).TotalSeconds) s; aviso: $aviso; proceso terminado=$($p.HasExited); ventanas: $(if(-not $p.HasExited){Nom})"
  if(-not $p.HasExited){ try { "  texto: $(((Ver 60) -match 'inactividad|Iniciar') -join ' ')"; $cs=Campos (Tope); "  campos: $(@($cs | % { try { $_.Current.Name+'='+$_.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value.Length } catch {'?'} }) -join '; ')"; Foto "seg-inact-$($c[0].Split('@')[0])" } catch { "  $_" } }
  Get-Content $log -Tail 12 -Encoding utf8 | ? { $_ -match 'ApplicationExit; |ProcessExit' } | Select -Last 2 | % { '  log: '+$_.Substring(0,[Math]::Min(200,$_.Length)) }
 }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
finally { Sql "UPDATE Parametros SET Valor='15' WHERE Clave='SESION_INACTIVIDAD_MIN'; UPDATE Parametros SET Valor='60' WHERE Clave='SESION_AVISO_SEG'" }
Cerrar-Propios $B