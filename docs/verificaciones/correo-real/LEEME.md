# Correo real de verificación (T-199): evidencia

## Automática (10/12/2026)

| Archivo | Qué muestra |
|---|---|
| `cp476-478-rojo.log` | Con el `EnviadorSmtp` anterior: CP-476 a CP-478 fallan (sin HTML ni remitente «EventAura»; el fallo del SMTP salía como `SmtpException` y la pantalla no avisaba) |
| `cp476-478-verde.log` | Con `647da99`: los tres pasan, y CP-207 (correo simulado) sigue pasando |

- **CP-476:** servidor SMTP falso de la prueba en 127.0.0.1. El diálogo es SMTP (EHLO, AUTH, MAIL FROM, RCPT TO,
  DATA). El mensaje trae `multipart/alternative` con texto y HTML, remitente «EventAura» y el código, y ese código
  verifica la cuenta en SQL.
- **CP-477:** servidor inexistente. Aviso «No pudimos enviar el correo. Revisá tu conexión y reintentá.». No se
  guarda código ni descuenta del límite (T-123), el código anterior sigue valiendo y `errores.log` registra
  `SmtpException` sin la contraseña.
- **CP-478:** recuperación de contraseña sin servidor. Correo escrito con el teclado y clic real en Enviar: el aviso
  aparece junto al correo y la pantalla sigue viva, en el mismo paso, con Enviar habilitado.
- **Lanzador:** la prueba de Gmail (STARTTLS + AUTH, sin enviar correo) con credenciales falsas responde «Gmail
  rechazó la cuenta o la contraseña de aplicación».

## Manual con Gmail real: la corre JC en su terminal

La contraseña de aplicación la escribe JC cuando la orden la pide. No va en ningún archivo, log ni mensaje.

```powershell
cd <carpeta del repositorio>
powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -CorreoReal -Remitente '<cuenta de Gmail de EventAura>'
```

1. La orden tiene que decir «Gmail aceptó la cuenta» y «Modo de correo: REAL».
2. En la aplicación: **Crear cuenta** con una dirección de **Gmail** propia. Anotá la hora. Abrí el correo: ¿llegó a
   la bandeja de entrada o a «Correo no deseado»? ¿Se ve el remitente «EventAura», el código grande y el
   vencimiento? Ingresá el código: la cuenta queda verificada.
3. Repetí con una dirección de **otro proveedor** (Outlook, Yahoo o la de la facultad).
4. Desenchufá internet (o apagá el Wi-Fi) y pedí **Reenviar código**: tiene que decir «No pudimos enviar el correo.
   Revisá tu conexión y reintentá.» y la aplicación sigue abierta. Volvé a conectar y reintentá: llega.
5. Completá esta tabla con las direcciones **enmascaradas** (por ejemplo `j***@gmail.com`):

| Prueba | Dirección (enmascarada) | Hora | ¿Llegó? | Bandeja o spam | Código aceptado |
|---|---|---|---|---|---|
| Gmail | | | | | |
| Otro proveedor | | | | | |
| Sin internet | — | | aviso claro: sí / no | — | — |

Si querés guardar capturas del correo recibido, recortá o tapá la dirección antes de agregarlas a esta carpeta.
