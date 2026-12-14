# Anexo F — Trazabilidad

Tabla: Trazabilidad de la iteración 2

| Requerimiento | Caso de uso | Diagramas | Archivos | Pruebas |
|---|---|---|---|---|
| RF-21 Publicación y revisión del primer evento | Publicar evento; Revisar el primer evento | Actividad, estados, robustez, secuencias, clases 5, DER 4 | `Repo/GestorEventos.cs`, `Datos/RepositorioEventos.cs`, `Visual/Propietario/frmRevisarEventos.cs` | CA-12 a CA-17: CP-198, CP-199, CP-204, CP-205, CP-471 |
| RF-16 Registro de auditoría | Consultar el registro de auditoría | Clases de auditoría, DER 4 | `Repo/GestorAuditoria.cs`, `Datos/RepositorioAuditoria.cs`, `Visual/Propietario/frmAuditoria.cs` | CP-163, CP-175, CP-206, CP-385, CP-396, CP-499 a CP-502, CP-508, CP-509, CP-514, CP-516, CP-518 (anexo A) |
| Resguardo y restauración (anexo B) | Operación por script, sin pantalla | — | `Repo/GestorResguardo.cs`, `Datos/RepositorioResguardo.cs`, `tools/Resguardo.ps1` | CP-503 a CP-507, CP-513, CP-515 |
| Patrón Decorator (anexo C) | Envío de códigos | Decorator | `Repo/EnviadorConRegistro.cs`, `Repo/IEnviadorCodigos.cs` | CP-498, CP-512 |

Tabla: Matriz de trazabilidad de RF-21, paso a paso

| Paso | Método de `GestorEventos` | Dato | Reglas | Criterios | Casos |
|---|---|---|---|---|---|
| Publicar sin sectores con capacidad | `Publicar` | `Eventos.Estado` | RN-06 | CA-12 | CP-205 |
| Primera publicación: pasa a revisión | `Publicar` | `Eventos.Estado`, `Propietario.PrimerEventoAprobado` | RN-54, RN-09 | CA-13 | CP-204 |
| Listar y aprobar (solo Administrador) | `PendientesDeRevision`, `AprobarPrimerEvento` | `Eventos.Estado` | RN-53, RN-48 | CA-14, CA-17 | CP-198, CP-204 |
| Rechazar con motivo y volver a publicar | `RechazarPrimerEvento`, `Publicar` | `Eventos.MotivoRechazo` | RN-54 | CA-15, CA-16 | CP-198, CP-199, CP-471 |

@@incluir comun/trazabilidad-rf.md :: ## Todos :: :: 0

## Comprobaciones de coherencia automatizadas

Un script de lectura recorre los capítulos y anexos y comprueba que cada figura exista, que cada regla citada esté en `docs/02-reglas-negocio.md`, cada caso de prueba en `docs/04-casos-prueba.md` y cada identificador entre comillas inversas (clase, método, tabla, restricción) en el código o en el script de la base. Resultado el 13/12: sin hallazgos. Una segunda comprobación recorre los nombres de método de las secuencias y de los diagramas de clases 4 y 7: ninguno falta.
