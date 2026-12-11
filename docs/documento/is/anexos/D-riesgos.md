# Anexo D — Riesgos

La matriz completa (probabilidad, impacto, mitigación y responsable) está en la sección 8.2. Este anexo agrega el estado de los riesgos al cierre y los hechos verificados que los sostienen.

@@incluir comun/08-restricciones-riesgos.md :: ## Gestión de riesgos :: :: 1

## Hechos verificados que pesan en los riesgos

Tabla: Evidencia de los riesgos

| Hecho | Evidencia | Riesgo |
|---|---|---|
| T-182 (la sesión se renovaba con una pantalla que vuelve sola) lo encontró un recorrido independiente en la aplicación real; se corrigió y CP-475 lo prueba | `docs/TICKETS.md`, `323c1dd` | R-04 |
| Una prueba, CP-357, falló de forma intermitente en el catálogo con otra terminal usando el escritorio. Aislada pasó 4 de 4. Se registró como T-202 (P2) y se cerró el 11/12: la causa estaba en el arnés de pruebas, no en el producto | `docs/REANUDAR.md`, sesión del 10/12 | R-04 |
| El correo real depende de una cuenta dedicada y de internet; el modo simulado por archivos es el plan B | `docs/CAMBIOS-PARA-DOCUMENTACION.md` (T-199) | R-03 |
| El cupo se controla con una reserva condicionada y un bloqueo por cliente; CP-31 y CP-33 prueban que no hay sobreventa | `Datos/RepositorioCompras.cs` | R-01 |

