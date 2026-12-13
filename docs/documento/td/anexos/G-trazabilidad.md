# Anexo G — Trazabilidad

Tabla: Trazabilidad de la iteración 2

| Requerimiento | Caso de uso | Diagramas | Archivos | Pruebas |
|---|---|---|---|---|
| RF-21 Publicación y revisión del primer evento | Publicar evento; Revisar el primer evento | Actividad, estados, robustez, secuencias, clases 5, DER 4 | `Repo/GestorEventos.cs`, `Datos/RepositorioEventos.cs`, `Visual/Propietario/frmRevisarEventos.cs` | CA-12 a CA-17: CP-198, CP-199, CP-204, CP-205, CP-471 |
| RF-16 Registro de auditoría | Consultar el registro de auditoría | Clases de auditoría, DER 4 | `Repo/GestorAuditoria.cs`, `Datos/RepositorioAuditoria.cs`, `Visual/Propietario/frmAuditoria.cs` | CP-163, CP-175, CP-206, CP-385, CP-396 (anexo A) |
| Resguardo y restauración (anexo B) | Diseño, sin caso de uso implementado | — | [[PENDIENTE CÓDIGO: sin archivos]] | [[PENDIENTE CÓDIGO: sin casos]] |
| Patrón Decorator (anexo C) | Envío de códigos | Strategy de envío de códigos | [[PENDIENTE CÓDIGO: EnviadorConRegistro no existe]] | [[PENDIENTE CÓDIGO: sin casos]] |

@@incluir comun/trazabilidad-rf.md :: ## Todos :: :: 0
