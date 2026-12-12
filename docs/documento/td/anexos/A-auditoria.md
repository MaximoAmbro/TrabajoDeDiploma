# Anexo A — Auditoría

## Objetivo y alcance

La auditoría responde quién hizo qué y cuándo. Se divide en dos partes, que sigue la Carpeta modelo (T06): la **bitácora** de actividad (T06a) y el **control de cambios** de una entidad (T06b). La primera está implementada en su núcleo; la segunda está diseñada y no implementada.

## Bitácora: qué existe hoy

La auditoría registra las operaciones sensibles en la tabla `Auditoria` (RN-45). `GestorAuditoria.Registrar` toma el usuario de la sesión y guarda el mail, la acción, la entidad afectada, el identificador, la fecha en UTC y el resultado. Solo el Administrador la consulta (`GestorAuditoria.Consultar`, con filtro por período y acción) desde la pantalla `frmAuditoria`.

Tabla: Estructura de Auditoria

| Columna | Tipo | Contenido |
|---|---|---|
| `ID` | BIGINT, identidad | Clave |
| `UsuarioID`, `UsuarioMail` | INT, VARCHAR(150) | Quién actuó |
| `Accion` | VARCHAR(80) | Qué hizo |
| `Entidad`, `EntidadID` | VARCHAR(80), INT | Sobre qué |
| `Fecha` | DATETIME2, por defecto la hora UTC | Cuándo |
| `Resultado` | VARCHAR(200) | «Correcto» o el motivo (por ejemplo, el motivo de un rechazo) |


Hay un índice por fecha y acción (`IX_Auditoria_Fecha_Accion`) y el disparador `TR_Auditoria_SoloAltas` rechaza cualquier modificación o borrado (error 51171), también desde fuera de la aplicación. Además se documentó el permiso mínimo de la cuenta de conexión.

**Acciones que se registran hoy:** inicio de sesión, cambio de contraseña, código de recuperación emitido, restablecimiento rechazado, creación de administrador, compra iniciada, compra confirmada, devolución, control de ingreso y la gestión de eventos (crear, sector, categoría, portada, preventa, publicar o enviar a revisión, aprobar y rechazar el primer evento, suspender, eliminar).

## Consulta de la bitácora

`frmAuditoria` pide un período (desde y hasta) y una acción, y muestra los registros de `GestorAuditoria.Consultar`, que exige el rol Administrador (`GestorSesion.RequerirAdministradorParaAuditoria`). Los rechazos del control de ingreso se muestran en castellano.

Límites de la consulta: no se puede filtrar por usuario ni combinar más datos que período y acción, y la lista de acciones de la pantalla no ofrece todas las que se registran (por ejemplo, aprobar y rechazar el primer evento, portada, categoría y creación de administrador se ven solo con «Todas»).

Tabla: Trazabilidad de la auditoría

| Elemento | Valor |
|---|---|
| Requerimiento y regla | RF-16, RN-45 |
| Clases | `GestorAuditoria`, `RepositorioAuditoria`, `RegistroAuditoria`, `frmAuditoria` |
| Base de datos | Tabla `Auditoria`, índice `IX_Auditoria_Fecha_Accion`, disparador `TR_Auditoria_SoloAltas` |
| Casos de prueba | CP-163, CP-169, CP-174, CP-175, CP-206, CP-385, CP-396 |

## Lo que falta

Tabla: Lo que la auditoría todavía no hace

| Faltante | Por qué importa | Estado |
|---|---|---|
| Cierre de sesión | Sin él no se sabe cuánto duró una sesión ni si se cerró sola por inactividad | [[PENDIENTE CÓDIGO: registro del cierre de sesión]] |
| Valores anteriores y nuevos | `Resultado` guarda un texto, no el valor previo: no se puede reconstruir qué cambió | [[PENDIENTE CÓDIGO: control de cambios]] |
| Búsqueda combinada | La Carpeta modelo pide buscar combinando los datos guardados | [[PENDIENTE CÓDIGO: filtro por usuario y entidad]] |
| Reportes de auditoría | Hoy solo hay consulta en pantalla | [[PENDIENTE CÓDIGO: exportación a PDF]] |

## Diseño propuesto (no implementado)

**Cierre de sesión.** `GestorSesion.Cerrar` registraría la acción «Cierre de sesión» antes de borrar el usuario actual, con el motivo en `Resultado` («Voluntario» o «Inactividad»). El inicio y el cierre quedarían pareados por usuario y hora.

**Control de cambios.** La entidad elegida es el evento, con sus sectores y los parámetros del sistema: son los datos que un usuario edita y que cambian precios, cupos o reglas. Cada cambio guardaría el valor anterior y el nuevo en dos columnas nuevas de `Auditoria`, `ValorAnterior` y `ValorNuevo` (NVARCHAR, con los campos modificados). Para recomponer el estado anterior de un objeto se aplican los valores anteriores en orden inverso de fecha; la recomposición es una consulta, no modifica la bitácora. La escritura se hace en la misma transacción que el cambio, para que no exista un cambio sin registro.

**Reportes.** Se proponen dos, sobre la misma estrategia de exportación `IExportador`: actividad de un usuario en un período, e historial de cambios de un evento.

Tabla: Ejemplo de historial de cambios de un sector (diseño)

| Fecha | Usuario | Campo | Valor anterior | Valor nuevo |
|---|---|---|---|---|
| Alta del sector | Organizador | Precio | (vacío) | precio inicial |
| Modificación | Organizador | Precio | precio inicial | precio nuevo |

Cada punto del diseño se implementa con una prueba que falle sin el cambio. Hasta entonces, ningún texto de este documento afirma que el cierre de sesión o los valores anteriores se auditan.

![Clases de auditoría](../../../diagramas/clases-6b-auditoria.png)
