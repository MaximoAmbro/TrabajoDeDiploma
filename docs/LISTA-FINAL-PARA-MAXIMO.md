# Lista final para Máximo

Los dos PDF están en `docs/documento/salida/`. Se entregan una vez completados estos datos. Los marcadores se ven
resaltados en amarillo y en el fuente se buscan con `git grep -n "DATO JC" docs/documento`. Se reemplaza el marcador
entero, con sus corchetes, por el dato. **No completar con datos supuestos.**

## 1. Cada marcador

Los archivos son relativos a `docs/documento/`.

| Marcador «DATO JC: …» | Sección del PDF | Archivo | Cómo completarlo |
|---|---|---|---|
| comisión, turno, año | Portada y encabezado | `armar.py`, `DATOS` | Como figuran en la inscripción |
| legajo (uno por integrante) | Portada y encabezado | `armar.py`, `DATOS["alumnos"]` | El legajo de cada uno |
| fecha de entrega | Portada | `armar.py`, `DATOS` | Fecha en que se presenta (puede ser distinta en IS y en TD) |
| período del análisis | 1.4 | `comun/01-identificacion.md` | Meses en que se hizo el análisis del Trabajo de Campo I |
| fechas | 5.1 (H-01) y 11 (iteración 0) | `comun/05-cronograma.md`, `comun/11-iteraciones.md` | Inicio y fin del Trabajo de Campo I |
| fecha; contenido y devolución | 5.1 (H-02) | `comun/05-cronograma.md` | Fecha del Parcial 1, qué se entregó y qué dijo el docente |
| confirmar si fue real y su fecha | 9.1, texto previo a las minutas | `comun/09-minutas-prototipos.md` | Si la reunión ocurrió, su fecha; si no, decirlo (queda como simulada) |
| fecha (M-01 y M-02) | 9.1 | `comun/09-minutas-prototipos.md` | Fecha de cada minuta |
| devolución del Parcial 1 | 9.1.2 (M-02, «Pendientes») | `comun/09-minutas-prototipos.md` | Las observaciones recibidas |
| confirmar el valor hora | 5.3 (se repite en el anexo C de IS) | `comun/05-cronograma.md` | Dejar $30.500 y borrar el marcador, o cambiarlo y rehacer los importes (horas × valor) en 5.3, conclusiones, resumen y anexo C |
| confirmar el valor hora y las horas reales de cada integrante | Conclusiones | `cierre/conclusiones.md` | Solo horas que se puedan sostener; si no hay registro, decirlo |
| confirmar el valor hora y, si se registran, las horas reales | Anexo C de IS | `is/anexos/C-metricas.md` | Igual que arriba |
| horas reales aproximadas por integrante | 5.2 | `comun/05-cronograma.md` | Opcional: si no se declaran, borrar la oración del marcador |
| confirmar (valor hora del resumen de IS) | Resumen ejecutivo | `is/01-resumen.md` | Igual que en 5.3 |
| confirmar los factores del entorno | Anexo C de IS | `is/anexos/C-metricas.md` | Revisar la tabla ECF; si cambia un valor, recalcular UCP y horas |
| resultado | 8.2 (R-09) | `comun/08-restricciones-riesgos.md` | Resultado de probar la compra con Windows al 150 % |
| «DECLARACIÓN DE HERRAMIENTAS: …» (marcador aparte, sin «DATO JC») | Aclaración A-7 | `cierre/consideraciones.md` | JC y Máximo deciden según la política de la UAI |
| nombres y legajos de cada integrante | Hoja de seguimiento | `cierre/seguimiento.md` | Quién es Integrante 1 e Integrante 2 |
| confirmar con la cátedra… y el aporte de cada integrante | Hoja de seguimiento | `cierre/seguimiento.md` | Formato pedido y aporte real de cada uno |
| fecha de consulta de cada fuente en línea | Bibliografía | `cierre/bibliografia.md` | Solo si la cátedra la pide; si no, borrar la línea |

Comisión, turno, año y legajos no se ven en el encabezado mientras falten; al completarlos en `armar.py` aparecen solos.

## 2. Capturas pendientes

Las capturas al 150 % (armador y resumen) se toman según `docs/PROCEDIMIENTO-150.md`. El documento no las inserta:
alcanza con anotar el resultado en R-09. La figura del aviso de tope de entradas es de `muestra-5` y el documento lo
declara.

## 3. Regenerar los PDF

Hace falta Windows con Microsoft Edge, Python 3 y los paquetes `markdown` y `pymupdf`
(`py -3 -m pip install markdown pymupdf`). Detalle en `docs/documento/README.md`.

1. Desde la raíz del repositorio: `py -3 -X utf8 docs/documento/armar.py is`
2. Después: `py -3 -X utf8 docs/documento/armar.py td`
3. Abrir los dos PDF y revisar portada, índice y las páginas tocadas.
4. `git add docs` y commit. Los dos PDF están versionados.

## 4. Lo que no está cumplido y el documento declara

- Usuarios, grupos y permisos configurables (Requerimientos 2023): no existen; hay tres perfiles fijos (A-9).
- Orden de Tab en «Iniciar sesión» (T-229, A-8).
- Auditoría sin filtro por entidad ni exportación a PDF; resguardo solo completo y por script.
- Gráficos solo en la vista en pantalla de RPT-01; los demás reportes y los PDF exportados son tablas (A-10).
