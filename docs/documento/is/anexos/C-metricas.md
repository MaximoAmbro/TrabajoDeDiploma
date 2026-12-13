# Anexo C — Métricas

Las métricas de seguimiento del proyecto, con sus cifras tomadas del repositorio y del historial de git, están en el capítulo 5 y se reproducen acá para consulta.

@@incluir comun/05-cronograma.md :: ## Métricas de seguimiento :: :: 0

## Cómo se obtuvo cada cifra

Tabla: Origen de las métricas

| Cifra | Fuente | Comando o archivo |
|---|---|---|
| Commits por semana | historial de git | `git log --format=%ad --date=format:%G-W%V` |
| Líneas de código | recuento de archivos fuente por carpeta | `Entidade/`, `Datos/`, `Repo/`, `Visual/`, `Pruebas/` |
| Ejecuciones de la batería | corrida completa de la tarea «Probar» | `docs/REANUDAR.md` y `docs/verificaciones/` |
| Cobertura de reglas | matriz de trazabilidad | `python tools/GenerarMatrizTrazabilidad.py` |
| Tickets | registro de defectos | `docs/TICKETS.md` |
| Mutación | prueba dirigida del 16/11 | `docs/INFORME-MUTACION-SEGURIDAD.md` |


Cifras finales (`muestra-6`, 13/12): 546 de 546 en dos corridas seguidas sobre un clon limpio de `8a1e0e1`, etiquetado `muestra-6` tras la verificación independiente del 13/12.
