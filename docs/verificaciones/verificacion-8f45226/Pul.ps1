param([string]$Clon='C:\EA\n4',[string]$Pre='despues',[string]$Solo='')
. "$PSScriptRoot\Comun.ps1"; $env:EA_CLON=$Clon
function Paso($nn,$accion){ if($Solo -and $nn -notmatch $Solo){ return }; "--- $nn"; try { & $accion } catch { "FALLO ${nn}: $($_.Exception.Message) / $($_.Exception.InnerException.Message) l.$($_.InvocationInfo.ScriptLineNumber)"; if("$($_.Exception.InnerException.Message)$($_.Exception.Message)" -match 'ESCRITORIO: (actividad|hubo|al frente|hay un)'){ throw } } }
function Boton($n,$seg=3,$i=0){ Adelante; Clic @(Buscar (Tope) $n | ? { $_.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button -or $_.Current.ClassName -match 'BUTTON' })[$i]; Start-Sleep $seg }
function Resul { ((Ver 60) -match 'lido|ya ingres|corresponde|no exist|Escane|Ingresos' ) -join ' ' }
function Db($c){ Sql "SELECT COUNT(FechaIngreso) FROM Entradas WHERE CodigoQR='$c'" }
try {
Entrar 'organizador@eventaura.com' 'Cliente123'
Paso 'T118 ingreso' { Sql "UPDATE Entradas SET FechaIngreso=NULL WHERE CodigoQR IN ('EA-HOY-2-02','EA-HOY-2-04','EA-HOY-2-06')"; IrMenu 299; "foco $(Foco)"; Teclas 'EA-HOY-2-02{ENTER}'; Start-Sleep 2; "1) escaneo: $(Resul) base=$(Db 'EA-HOY-2-02')"
  Boton 'Registrar ingreso' 2; "2) clic vacio: $(Resul) foco $(Foco)"; Foto "$Pre-ingreso-vacio"; Teclas 'EA-HOY-2-04{ENTER}'; Start-Sleep 2; "3) escaneo siguiente: $(Resul) base=$(Db 'EA-HOY-2-04')"; Foto "$Pre-ingreso-siguiente"
  Teclas '{ENTER}'; Start-Sleep 1; "4) Enter vacio: $(Resul) foco $(Foco)"; Teclas 'EA-HOY-2-06'; Boton 'Registrar ingreso' 2; "5) codigo y clic: $(Resul) base=$(Db 'EA-HOY-2-06')"
  1..3 | % { Boton 'Registrar ingreso' 1 }; Teclas 'EA-HOY-2-06{ENTER}'; Start-Sleep 2; "6) tres clics vacios y repetido: $(Resul) foco $(Foco)"; Teclas '   {ENTER}'; Start-Sleep 1; "7) espacios: $(Resul) foco $(Foco)"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)" }
Paso 'Eventos del local' { IrMenu 187; Foto "$Pre-mis-locales"; Boton 'Ver eventos' 3; Foto "$Pre-eventos-local"; Teclas '{ESC}'; Start-Sleep 2; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)" }
Paso 'Reportes org' { IrMenu 411; Foto "$Pre-reportes-org-1"; Boton 'Generar' 4; Foto "$Pre-reportes-org"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)" }
Entrar 'admin@eventaura.com' 'Admin1234'
Paso 'Reportes adm' { IrMenu 187; Boton 'Generar' 4; Foto "$Pre-reportes-adm" }
Paso 'Auditoria' { IrMenu 267; Foto "$Pre-auditoria"; "titulos: $(@((Ver 60) -match 'Auditor' ) -join ' ')"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)" }
Paso 'Solicitudes' { IrMenu 339; Foto "$Pre-solicitudes"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)"; Sql "UPDATE SolicitudesOrganizador SET Estado='Rechazada',MotivoRevision='pru' WHERE Estado='Pendiente'"; IrMenu 339; Foto "$Pre-solicitudes-vacio"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)"; Sql "UPDATE SolicitudesOrganizador SET Estado='Pendiente',MotivoRevision=NULL WHERE MotivoRevision='pru'" }
Paso 'Revision' { IrMenu 379; Foto "$Pre-revision"; Teclas '{ESC}'; Start-Sleep 2; "Esc: $(Nom)"; Sql "UPDATE Eventos SET Estado='Suspendido' WHERE Estado='EnRevision'"; IrMenu 379; Foto "$Pre-revision-vacio"; "botones: $(@((Ver 60) -match 'Button' ) -join ' ')"; try { Boton 'Cerrar' 2; "Cerrar: $(Nom)" } catch { "sin Cerrar propio"; Teclas '{ESC}'; Start-Sleep 2 }; Sql "UPDATE Eventos SET Estado='EnRevision' WHERE Nombre LIKE 'Ciclo de cantautoras%' OR Nombre LIKE 'Feria de dise%independiente%'" }
} catch { "PARO: $($_.Exception.Message) / $($_.Exception.InnerException.Message) en $($_.InvocationInfo.ScriptLineNumber)" }
finally { Sql "UPDATE SolicitudesOrganizador SET Estado='Pendiente',MotivoRevision=NULL WHERE MotivoRevision='pru'" }
Cerrar-Propios $B
