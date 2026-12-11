# T-200 y T-201 (10/12/2026)

**Inventario de flujos con código** (todos pasan por `IEnviadorCodigos`; nadie escribe `.eml` ni `.sms.txt` fuera de `EnviadorSimulado`):

| Flujo | Archivo | Enviador |
|---|---|---|
| Alta de cuenta y reenvío del código | `frmCrearUsuario.cs` → `GestorUsuarios.RegistrarCliente` / `GestorCodigosCorreo.EnviarVerificacion`, `ReenviarVerificacion` | `SeleccionEnviadorCodigos.Actual` (SMTP o simulado) |
| Verificar correo desde la sesión | `frmCrearUsuario.ConfigurarVerificacionSesion` → `EnviarVerificacion` | ídem |
| Recuperar contraseña | `frmCambiarContraseña.cs` → `GestorCodigosCorreo.SolicitarRecuperacion` | ídem; sin cuenta: aviso real (SMTP) o señuelo (simulado) |
| Teléfono del Organizador (alta y solicitud) | `frmCrearUsuario.cs`, `frmSolicitudOrganizador.cs` → `GestorSolicitudesOrganizador.EnviarCodigoTelefono` | Siempre simulado (`.sms.txt`): limitación, no hay proveedor SMS |
| Cambiar contraseña con sesión, suscripción | — | No usan código |

Logs: `t200-a.log` (CP-484 pasa con el código previo), `t200-rojo.log`/`t200-verde.log` (CP-488), `t201-rojo.log`/
`t201-verde.log` (CP-485 a CP-487), `cp203.log`, `t201-reg.log` (seguridad y correo, sin regresiones salvo CP-203,
reescrita). Captura `t201-alta-duplicada.png`: la aplicación real rechaza `PLATA@eventaura.com` con el aviso; SQL, 1 cuenta.
