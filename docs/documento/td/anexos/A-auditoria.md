# Anexo A — Auditoría

## Objetivo y alcance

La auditoría responde quién hizo qué y cuándo. Se divide en dos partes, que sigue la Carpeta modelo (T06): la **bitácora** de actividad (T06a) y el **control de cambios** de una entidad (T06b). La primera registra las operaciones sensibles; la segunda guarda el valor anterior y el nuevo en las modificaciones de eventos y en las devoluciones.

## Bitácora: qué existe hoy

La auditoría registra las operaciones sensibles en la tabla `Auditoria` (RN-45). `GestorAuditoria.Registrar` toma el usuario de la sesión y guarda el mail, la acción, la entidad afectada, el identificador, la fecha en UTC y el resultado; `RegistrarCambio` agrega el valor anterior y el nuevo. Solo el Administrador la consulta (`GestorAuditoria.Consultar`, con filtro por período, acción y usuario) desde la pantalla `frmAuditoria`.

Tabla: Estructura de Auditoria

| Columna | Tipo | Contenido |
|---|---|---|
| `ID` | BIGINT, identidad | Clave |
| `UsuarioID`, `UsuarioMail` | INT, VARCHAR(150) | Quién actuó |
| `Accion` | VARCHAR(80) | Qué hizo |
| `Entidad`, `EntidadID` | VARCHAR(80), INT | Sobre qué |
| `Fecha` | DATETIME2, por defecto la hora UTC | Cuándo |
| `Resultado` | VARCHAR(200) | «Correcto» o el motivo (por ejemplo, el motivo de un rechazo) |
| `ValorAnterior`, `ValorNuevo` | NVARCHAR(400), opcionales | Lo que había y lo que quedó (`18-auditoria-valores.sql`) |


Hay índices por fecha y acción (`IX_Auditoria_Fecha_Accion`) y por usuario (`IX_Auditoria_UsuarioMail`), y el disparador `TR_Auditoria_SoloAltas` rechaza cualquier modificación o borrado (error 51171), también desde fuera de la aplicación. Además se documentó el permiso mínimo de la cuenta de conexión.

**Acciones que se registran hoy:** inicio y cierre de sesión, envío de correo, cambio de contraseña, código de recuperación emitido, restablecimiento rechazado, creación de administrador, compra iniciada, compra confirmada, devolución, control de ingreso y la gestión de eventos (crear, sector, categoría, portada, preventa, publicar o enviar a revisión, aprobar y rechazar el primer evento, suspender, eliminar), y el resguardo y la verificación de la base.

La secuencia muestra cómo queda registrado un cambio, con la suspensión de un evento como ejemplo:

![Secuencia: registro de un cambio en la auditoría](../../../diagramas/secuencia-auditoria-registro.png)

## Consulta de la bitácora

`frmAuditoria` pide un período (desde y hasta), una acción y, si se quiere, una parte del correo o del nombre de la persona. `GestorAuditoria.Consultar` exige el rol Administrador (`GestorSesion.RequerirAdministradorParaAuditoria`), devuelve hasta 500 registros, el más nuevo primero, con el nombre de la persona y del evento, y muestra la columna «Antes → después». Los motivos y errores se presentan en castellano.

![Registro de auditoría con usuario y antes → después (datos de prueba)](../../../verificaciones/t221/despues-1200x790.png)

## Control de cambios

Los cambios de un evento (crear, publicar o enviar a revisión, aprobar, rechazar, suspender, eliminar, preventa, categoría, portada y sectores) y las devoluciones guardan su valor anterior y nuevo; por ejemplo, «Estado: Publicado → Estado: Suspendido» o «2 entradas confirmadas → 1 entrada devuelta · reembolso». El cierre de sesión se registra al salir; si la auditoría no se puede escribir, la sesión se cierra igual.

Límites: la consulta no filtra por entidad, no hay exportación de la auditoría a PDF, el estado anterior de un objeto no se recompone con un botón (se lee de la secuencia de cambios) y el cambio y su registro se escriben en operaciones separadas.

Tabla: Trazabilidad de la auditoría

| Elemento | Valor |
|---|---|
| Requerimiento y regla | RF-16, RN-45 |
| Clases | `GestorAuditoria`, `RepositorioAuditoria`, `RegistroAuditoria`, `frmAuditoria` |
| Base de datos | Tabla `Auditoria`, índices `IX_Auditoria_Fecha_Accion` e `IX_Auditoria_UsuarioMail`, disparador `TR_Auditoria_SoloAltas`, script `18-auditoria-valores.sql` |
| Casos de prueba | CP-163, CP-169, CP-174, CP-175, CP-206, CP-385, CP-396, CP-499 a CP-502, CP-508, CP-509, CP-514, CP-516 |

![Clases de auditoría](../../../diagramas/clases-6b-auditoria.png)
