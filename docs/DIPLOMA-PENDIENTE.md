# Trabajo de Diploma: estado y lo que falta

Claude Code (terminal de documentación), 10/12/2026. Es el PDF 2, que se hace **solo después** de cerrar el de
Ingeniería de Software. Comparte los capítulos 1 a 11 desde `docs/documento/comun/`.

| Pieza | Existe en el código | Falta | Quién decide o hace |
|---|---|---|---|
| Segunda iteración: RF-21, publicación con revisión del primer evento | Sí: estados `Borrador`, `EnRevision`, `Publicado` y `Suspendido` (`CK_Eventos_Estado`, constantes de `GestorEventos`), RN-54, CU-17 y CU-19, CP-198, CP-199, CP-204 y CP-205 | Toda la cadena de artefactos (actividad, estados con regla por transición, casos de uso, dominio, robustez, secuencias, clases, código y DER). El estado del evento es texto, no un enum: el diagrama lo tiene que decir así | Documentación (Opus), con la confirmación de JC (X-3) |
| Anexo Auditoría | Parcial: tabla `Auditoria` (usuario, correo, acción, entidad, id, fecha y resultado), trigger `TR_Auditoria_SoloAltas` (RN-45) y consulta del administrador | **No registra el cierre de sesión** (`GestorSesion.Cerrar()` no audita). **No guarda valores anteriores ni posteriores** de ninguna entidad | JC (X-2): se implementa en la terminal de código o se documenta como diseño con «[[PENDIENTE CÓDIGO]]» |
| Anexo Resguardo y restauración | **No existe** nada en la aplicación | Política, tipos (completo, diferencial y del registro de transacciones) con ventajas y desventajas, soporte, responsable, frecuencia, verificación (`RESTORE VERIFYONLY`) e instructivos con las herramientas de SQL Server | Documentación; JC corre una vez el resguardo y la restauración como evidencia |
| Patrones, reporte e instructivo | Singleton y Strategy; los cinco reportes | Ficha de un patrón; reporte e instructivo del core de Diploma («Publicar un evento») | Documentación |

Lo que dependa de código que no existe se redacta como **diseño**, marcado «[[PENDIENTE CÓDIGO]]» con el ticket que lo
cubra. No se declara implementado.


## Estado al 11/12 (fuente escrita, PDF sin generar)

La fuente del PDF de Trabajo de Diploma está en `docs/documento/td/` y se arma con `py -3 -X utf8 docs/documento/armar.py td`.

| Pieza | Estado |
|---|---|
| Iteración 2 (RF-21): actividad, estados del evento, especificación con CA-12 a CA-17, guion, CU, robustez, secuencias, clases, DER | Escrita y verificada contra `GestorEventos` y el esquema |
| Anexo Auditoría | Escrito: lo que existe y lo que falta (`[[PENDIENTE CÓDIGO]]`: cierre de sesión y valores anteriores) |
| Anexo Resguardo y restauración | Escrito como **diseño**; no hay código ni ticket: decide la terminal de código |
| Patrones, Reporte | Reutilizan los del PDF 1 (sin patrón estructural) |
| Instructivo «Publicar un evento» | Escrito |
| Limitación declarada | Un evento Suspendido no se puede reactivar desde la aplicación |

Para la terminal de código: tickets a abrir si JC quiere cerrar los faltantes: cierre de sesión en la auditoría, valores anteriores y nuevos, resguardo y restauración, reactivar un evento suspendido.
