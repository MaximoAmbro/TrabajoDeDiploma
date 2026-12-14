# Anexo D — Riesgos

La matriz de riesgos (probabilidad, impacto, mitigación y responsable) se presenta en la sección 8.2. Este anexo la reproduce y agrega los hechos verificados que sostienen los riesgos.

@@incluir comun/08-restricciones-riesgos.md :: ## Gestión de riesgos :: :: 0

## Hechos verificados que pesan en los riesgos

Tabla: Evidencia de los riesgos

| Hecho | Evidencia | Riesgo |
|---|---|---|
| Un defecto visible que la batería no detectaba (la sesión de usuario se renovaba con una pantalla que vuelve sola) se encontró en una verificación independiente; se corrigió y CP-475 lo prueba | `323c1dd` | R-04 |
| Una prueba, CP-357, falló de forma intermitente; la causa estaba en la prueba y no en el producto, y se corrigió sin reducir la exigencia | `docs/REANUDAR.md` | R-05 |
| El modo real del correo depende de una cuenta dedicada y de internet; el modo simulado por archivos no necesita ninguno de los dos | `docs/CAMBIOS-PARA-DOCUMENTACION.md` | R-03 |
| El cupo se controla con una reserva condicionada y un bloqueo por cliente; CP-31 y CP-33 prueban que no hay sobreventa | `Datos/RepositorioCompras.cs` | R-01 |

