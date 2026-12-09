$S = $PSScriptRoot
. "C:\EA\vb\tools\Carga\Uia.ps1"
Add-Type -AssemblyName System.Drawing
$i,$t = (Get-Content "$S\pid.txt") -split ';'; $p = Get-Process -Id $i
$log = "$S\monitor.log"; "inicio $(Get-Date -f HH:mm:ss) pid $i" | Out-File $log -Encoding utf8
$prev = ''; $n = 0
for ($k = 0; $k -lt 210; $k++) {
  if ($p.HasExited) { "$(Get-Date -f HH:mm:ss) PROCESO TERMINADO" | Out-File $log -Append; break }
  $tits = (Ventanas $p | % { $_.Current.Name }) -join ' / '
  $line = "$(Get-Date -f HH:mm:ss) idleSO=$([Guarda]::Inactivo())s ventanas=[$tits] cursor=$([System.Windows.Forms.Cursor]::Position)"
  if ($tits -ne $prev) { $line += ' <CAMBIO>'; $n++; $b=New-Object Drawing.Bitmap 1920,1040; $g=[Drawing.Graphics]::FromImage($b); $g.CopyFromScreen(0,0,0,0,$b.Size); $b.Save("$S\cap\mon-$n.png"); $g.Dispose(); $b.Dispose() }
  $prev = $tits; $line | Out-File $log -Append -Encoding utf8
  Start-Sleep 5
}
"fin $(Get-Date -f HH:mm:ss)" | Out-File $log -Append
