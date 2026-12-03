. "$PSScriptRoot\Comun.ps1"
$env:EA_CLON='[TRABAJO]\n8'
$n='Verificacion T69 0021'
try {
 Entrar 'organizador@eventaura.com' 'Cliente123'; Pulsar 'Mis locales' 1 4; Pulsar 'Galpón 17 Estévez Boero 600, Rosario Capacidad 3000' 0 2; Pulsar 'Ver eventos' 0 4
 Pulsar "$n 20/12/2026 21:00 Borrador" 0 2; Pulsar 'Administrar evento' 0 5; "ADMIN: $(Nom) foco $(Foco)"; Ver 70; Foto 'v13-administrar'
} catch { "PARO: $($_.Exception.Message) l.$($_.InvocationInfo.ScriptLineNumber)" }
Cerrar-Propios $B