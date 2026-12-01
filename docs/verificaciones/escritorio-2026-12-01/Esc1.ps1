param([string]$Clon='C:\EA\g',[string]$Salida='C:\EA\seg\escritorio.csv',[string[]]$Roles=@('pre','cli','org','adm'))
# Convenciones de escritorio por pantalla: foco inicial, recorrido con Tab, tamano minimo, maximizar y restaurar,
# blancos de menos de 24 px, controles sin nombre para UI Automation y Esc.
. "$PSScriptRoot\Comun.ps1"; $env:EA_CLON=$Clon
$CT=[System.Windows.Automation.ControlType]
function Boton($n,$seg=3,$i=0){ Adelante; Clic @(Buscar (Tope) $n | ? { $_.Current.ControlType -eq $CT::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
function Medir($nombre,[bool]$tamano=$true){
  try {
    Adelante; $h=[Cerrar]::GetForegroundWindow(); $w=$UAE::FromHandle($h); $q=New-Object Win+R; [void][Win]::GetWindowRect($h,[ref]$q)
    $wp=$null; try { $wp=$w.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Current } catch {}
    $foco=Foco; $orden=@(); $vis=0; $atras=0; $prev=$null; $vueltas=0
    for($i=0;$i -lt 26;$i++){ $f=$UAE::FocusedElement; $r=$f.Current.BoundingRectangle; $id="$($f.Current.ControlType.ProgrammaticName -replace 'ControlType.','') «$($f.Current.Name)»"
      if($i -gt 2 -and $orden.Count -gt 1 -and $id -eq $orden[0]){ $vueltas=1; break }
      if($prev -and -not $r.IsEmpty -and ($r.Y -lt $prev.Y-40)){ $atras++ }; if(-not $r.IsEmpty){ $prev=$r }
      $orden+=$id; [Guarda]::Teclas('{TAB}'); Start-Sleep -Milliseconds 160 }
    $todos=@($w.FindAll($TS::Descendants,[System.Windows.Automation.Condition]::TrueCondition) | ? { -not $_.Current.IsOffscreen -and $_.Current.BoundingRectangle.Width -gt 0 })
    $inter=@($todos | ? { $_.Current.IsKeyboardFocusable -and $_.Current.ControlType -in $CT::Button,$CT::Edit,$CT::CheckBox,$CT::RadioButton,$CT::ComboBox,$CT::Hyperlink,$CT::ListItem,$CT::DataItem })
    $chicos=@($inter | ? { $bb=$_.Current.BoundingRectangle; $bb.Height -lt 24 -or $bb.Width -lt 24 } | % { $bb=$_.Current.BoundingRectangle; "$($_.Current.ControlType.ProgrammaticName -replace 'ControlType.','') «$($_.Current.Name)» $([int]$bb.Width)x$([int]$bb.Height)" })
    $sin=@($inter | ? { -not $_.Current.Name } | % { "$($_.Current.ControlType.ProgrammaticName -replace 'ControlType.','') $($_.Current.AutomationId)" })
    $sinFoco=@($inter | ? { $n="$($_.Current.ControlType.ProgrammaticName -replace 'ControlType.','') «$($_.Current.Name)»"; $orden -notcontains $n -and $_.Current.IsEnabled } | % { $_.Current.Name } | Select -Unique)
    $tam='-'
    if($tamano){ [void][Win]::MoveWindow($h,20,10,300,200,$true); Start-Sleep -Milliseconds 700; $z=New-Object Win+R; [void][Win]::GetWindowRect($h,[ref]$z); $min="$($z.Rr-$z.L)x$($z.B-$z.T)"; try{ Foto ("esc-"+($nombre -replace '[^\w]','-')+'-min') }catch{}
      $mx='fija'; if($wp -and $wp.CanMaximize){ [void][Win]::ShowWindow($h,3); Start-Sleep 1; [void][Win]::GetWindowRect($h,[ref]$z); $mx="$($z.Rr-$z.L)x$($z.B-$z.T)"; try{ Foto ("esc-"+($nombre -replace '[^\w]','-')+'-max') }catch{}; [void][Win]::ShowWindow($h,9); Start-Sleep -Milliseconds 600 }
      [void][Win]::MoveWindow($h,$q.L,$q.T,($q.Rr-$q.L),($q.B-$q.T),$true); Start-Sleep -Milliseconds 700; [void][Win]::GetWindowRect($h,[ref]$z); $tam="abre $($q.Rr-$q.L)x$($q.B-$q.T); minimo $min; maximizada $mx; restaura $($z.Rr-$z.L)x$($z.B-$z.T)" }
    Foto ("esc-"+($nombre -replace '[^\w]','-'))
    $o=[pscustomobject]@{ Pantalla=$nombre; Titulo=[Cerrar]::Tit($h); FocoInicial=$foco; Tab=$orden.Count; Cierra=$vueltas; SaltosArriba=$atras; Orden=($orden -join ' > '); Interactivos=$inter.Count; Menos24=$chicos.Count; Chicos=($chicos -join '; '); SinNombre=$sin.Count; Cuales=($sin -join '; '); SinTab=($sinFoco -join '; '); Ventana=$tam }
    $o | Export-Csv $Salida -Append -NoTypeInformation -Encoding UTF8; "$nombre | foco: $foco | Tab $($orden.Count) cierra=$vueltas saltos=$atras | <24: $($chicos.Count) | sin nombre: $($sin.Count) | $tam"
  } catch { "FALLO ${nombre}: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)"; if("$($_.Exception.InnerException.Message)$($_.Exception.Message)" -match 'ESCRITORIO: (actividad|hubo|al frente|hay un)'){ throw } }
}
function Ir($n,$y,$accion){ try { if((Nom) -notmatch '(^| / )(Mi cuenta|Organizador|Administración de plataforma)$' -or (Nom) -match 'Eventos del local|Mis locales'){ Entrar $script:m1 $script:c1 }; IrMenu $y; if($accion){ & $accion } ; Medir $n; $a=Nom; Teclas '{ESC}'; Start-Sleep 2; "   Esc: $a -> $(Nom)" } catch { "FALLO ir ${n}: $($_.Exception.Message)"; if("$($_.Exception.InnerException.Message)$($_.Exception.Message)" -match 'ESCRITORIO: (actividad|hubo|al frente|hay un)'){ throw } } }
try {
if($Roles -contains 'pre'){ Nueva; Medir 'Bienvenida'; Pulsar 'Iniciar sesión Ya tengo una cuenta.' 0 3; Medir 'Acceso'; Pulsar '¿La olvidaste?' 0 3; Medir 'Recuperar'; Teclas '{ESC}'; Start-Sleep 2; Pulsar 'Crear una' 0 3; Medir 'Alta' }
if($Roles -contains 'cli'){ $script:m1='plata@eventaura.com'; $script:c1='Cliente123'; Entrar 'plata@eventaura.com' 'Cliente123'; Medir 'Cliente inicio'; Ir 'Catalogo' 179; Ir 'Ficha' 179 { Boton 'Ver entradas' 3 }; Ir 'Mis entradas' 251; Ir 'Mi suscripcion' 291; Ir 'Solicitar Organizador' 363; Ir 'Cambiar contrasena' 403
  Armador; Medir 'Armador'; Pago; Medir 'Pago' }
if($Roles -contains 'org'){ $script:m1='organizador@eventaura.com'; $script:c1='Cliente123'; Entrar 'organizador@eventaura.com' 'Cliente123'; Medir 'Organizador inicio'; Ir 'Mis locales' 187; Ir 'Eventos del local' 187 { Boton 'Ver eventos' 3 }; Ir 'Registrar local' 227; Ir 'Control de ingreso' 299; Ir 'Listas de espera' 339; Ir 'Reportes org' 411
  Entrar 'organizador@eventaura.com' 'Cliente123'; IrMenu 187; Boton 'Ver eventos' 3; Boton 'Agregar evento' 3; Medir 'Agregar evento'; Teclas '{ESC}'; Start-Sleep 2; Boton 'Administrar evento' 3; Medir 'Administrar evento'; Boton 'Agregar sector' 3; Medir 'Agregar sector' }
if($Roles -contains 'adm'){ $script:m1='admin@eventaura.com'; $script:c1='Admin1234'; Entrar 'admin@eventaura.com' 'Admin1234'; Medir 'Panel de plataforma'; Ir 'Reportes globales' 187; Ir 'Crear administrador' 227; Ir 'Auditoria' 267; Ir 'Solicitudes' 339; Ir 'Eventos en revision' 379 }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B
