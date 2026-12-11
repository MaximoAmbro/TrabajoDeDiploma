# Anexo A — Auditoría

## Qué existe hoy

La auditoría registra las operaciones sensibles en la tabla `Auditoria` (RN-45). `GestorAuditoria.Registrar` toma el usuario de la sesión y guarda el mail, la acción, la entidad afectada, el identificador, la fecha en UTC y el resultado. Solo el Administrador la consulta (`GestorAuditoria.Consultar`, con filtro por período y acción) desde la pantalla `frmAuditoria`.

Tabla: Estructura de `Auditoria`

| Columna | Tipo | Contenido |
|---|---|---|
| `ID` | BIGINT, identidad | Clave |
| `UsuarioID`, `UsuarioMail` | INT, VARCHAR(150) | Quién actuó |
| `Accion` | VARCHAR(80) | Qué hizo |
| `Entidad`, `EntidadID` | VARCHAR(80), INT | Sobre qué |
| `Fecha` | DATETIME2, por defecto la hora UTC | Cuándo |
| `Resultado` | VARCHAR(200) | «Correcto» o el motivo (por ejemplo, el motivo de un rechazo) |


Hay un índice por fecha y acción (`IX_Auditoria_Fecha_Accion`) y la cuenta de conexión de la aplicación no puede modificar ni borrar registros (se documentó el permiso mínimo de esa cuenta).

**Acciones que se registran hoy:** inicio de sesión, cambio de contraseña, código de recuperación emitido, restablecimiento rechazado, creación de administrador, compra iniciada, compra confirmada, devolución, control de ingreso y la gestión de eventos (crear, sector, categoría, portada, preventa, publicar o enviar a revisión, aprobar y rechazar el primer evento, suspender, eliminar).

## Qué falta

Tabla: Lo que la auditoría todavía no hace

| Faltante | Por qué importa | Estado |
|---|---|---|
| **Cierre de sesión** | Sin el cierre no se sabe cuánto duró una sesión ni se detecta una sesión que no se cerró | [[PENDIENTE CÓDIGO: ticket a abrir por la terminal de código]] |
| **Valores anteriores y nuevos de cada cambio** | `Resultado` guarda un texto, no el valor previo: no se puede reconstruir qué cambió | [[PENDIENTE CÓDIGO: ticket a abrir por la terminal de código]] |


## Diseño propuesto (no implementado)

Agregar a `Auditoria` dos columnas, `ValorAnterior` y `ValorNuevo` (NVARCHAR), y una acción «Cierre de sesión» en `GestorSesion`. Cada cambio de un dato editable (evento, sector, parámetro) registraría el par de valores. Se acompaña de una prueba que falle sin el cambio. Hasta que exista, ningún texto de este documento afirma que esas dos cosas se auditan.

![Clases de auditoría](../../../diagramas/clases-6b-auditoria.png)
