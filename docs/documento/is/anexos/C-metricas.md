# Anexo C — Métricas

Las métricas de seguimiento del proyecto, con sus cifras tomadas del repositorio y del historial de git, están en el capítulo 5 y se reproducen acá para consulta.

@@incluir ../../comun/05-cronograma.md :: ## Métricas de seguimiento :: :: 1

## Cómo se obtuvo cada cifra

| Cifra | Fuente | Comando o archivo |
|---|---|---|
| Commits por semana | historial de git | `git log --format=%ad --date=format:%G-W%V` |
| Líneas de código | recuento de archivos fuente por carpeta | `Entidade/`, `Datos/`, `Repo/`, `Visual/`, `Pruebas/` |
| Ejecuciones de la batería | corrida completa de la tarea «Probar» | `docs/REANUDAR.md` y `docs/verificaciones/` |
| Cobertura de reglas | matriz de trazabilidad | `python tools/GenerarMatrizTrazabilidad.py` |
| Tickets | registro de defectos | `docs/TICKETS.md` |
| Mutación | prueba dirigida del 16/11 | `docs/INFORME-MUTACION-SEGURIDAD.md` |

Tabla: Origen de las métricas

[[CIFRA: batería]] Las cifras de la batería final se cierran con la etiqueta `muestra-6`.
