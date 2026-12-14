# Lista final para JC (13/12, documento sobre `muestra-8`)

> **Desde el 14/12 la lista vigente es `docs/LISTA-FINAL-PARA-MAXIMO.md`.** Los PDF citan `muestra-10` (572 casos); lo de abajo quedó como registro del 13/12.

Los dos PDF están en `docs/documento/salida/`. Se pueden entregar una vez completados estos datos.

## 1. Datos que faltan

| Dato | Sección del PDF | Marcador «[[DATO JC: …]]» | Archivo en `docs/documento/` |
|---|---|---|---|
| Comisión, turno, año, legajos, fecha de entrega | Portada y encabezado | comisión, turno, año, legajo, fecha de entrega | `armar.py`, `DATOS` |
| Período del análisis | 1.4 | período del análisis | `comun/01-identificacion.md` |
| Fechas del Trabajo de Campo I | 5.1 (H-01) y 11 (iteración 0) | fechas | `comun/05-cronograma.md`, `comun/11-iteraciones.md` |
| Parcial 1: fecha, contenido y devolución | 5.1 (H-02), 9.1.2 | fecha; contenido y devolución; devolución del Parcial 1 | `comun/05-cronograma.md`, `comun/09-minutas-prototipos.md` |
| Fechas de M-01 y M-02, y si M-02 fue real | 9.1 | fecha; confirmar si fue real y su fecha | `comun/09-minutas-prototipos.md` |
| Valor hora y horas reales | 5.2, 5.3, conclusiones y anexo C de IS | confirmar el valor hora; horas reales | `comun/05-cronograma.md`, `cierre/conclusiones.md`, `is/anexos/C-metricas.md` |
| Factores de la estimación por puntos de casos de uso | Anexo C de IS | confirmar los factores del entorno | `is/anexos/C-metricas.md` |
| Resultado de la prueba al 150 % | 8.2 (R-09) | resultado | `comun/08-restricciones-riesgos.md` |
| Declaración de herramientas | Aclaración A-7 | «DECLARACIÓN DE HERRAMIENTAS: …» | `cierre/consideraciones.md` |
| Nombres, legajos y aporte de cada integrante; formato de la hoja | Hoja de seguimiento | nombres y legajos; confirmar con la cátedra | `cierre/seguimiento.md` |
| Fecha de consulta de las fuentes en línea (solo si la piden) | Bibliografía | fecha de consulta | `cierre/bibliografia.md` |

## 2. Capturas

**Las tiene que tomar JC (Windows al 150 %):** 51 (armador de paquetes) y 52 (resumen o confirmación), según
`docs/PROCEDIMIENTO-150.md` y `docs/LISTA-CAPTURAS.md`. Hoy el documento no las inserta: alcanza con anotar el resultado
en R-09.

**Ya resuelto en `muestra-8`:** `revision.png` muestra Eventos en revisión y las capturas 01 a 50 se volvieron a tomar
sobre su código (las que no cambiaron ningún píxel conservan el archivo anterior).

**Queda de `muestra-5`:** solo `n7-tope.png` (aviso de tope de entradas, figura de la iteración 1). Muestra lo que dice su
pie, con otra fecha del mismo evento. Para rehacerla: terminal de código.

**Sin usar en el documento:** `n1-catalogo-portadas.png` sigue mostrando 34 eventos (hoy hay 52).

El texto chico de las capturas se lee en pantalla con zoom; impreso queda al límite.

## 3. Lo que no está cumplido y el documento declara

- Seguridad: los Requerimientos 2023 piden usuarios, **grupos y permisos configurables**. No existen en el código
  (anexo B de IS, tabla de estado). Es el punto más flojo y no se arregla con documentación.
- Auditoría: no filtra por entidad, no exporta a PDF y no recompone el estado anterior con un botón.
- Resguardo: solo completo, por script, sin pantalla.

**Para la terminal de código (no afecta la entrega):** en `docs/04-casos-prueba.md`, CP-517 cita RF-11 (es de Crear
administrador, RF-22) y CP-519 cita RF-10 (es de reportes, RF-11). El anexo de trazabilidad cuenta lo que cita el
catálogo.

## 4. Completar la carátula y regenerar

1. En `docs/documento/armar.py`, completar `DATOS` (comisión, turno, año, legajos, fecha de entrega).
2. Completar los demás marcadores en los archivos de la tabla. Para encontrarlos: `git grep -n "DATO JC" docs/documento`.
3. Verificar que no exista un bloqueo de escritorio de otra sesión en la máquina; Edge no debe correr a la vez que las pruebas de interfaz.
4. Desde la raíz del repositorio: `py -3 -X utf8 docs/documento/armar.py is` y `py -3 -X utf8 docs/documento/armar.py td`
   (usa Edge sin interfaz).
5. Revisar la portada, el índice y las páginas tocadas.
6. Si la fecha de entrega de Diploma no es la de Ingeniería de Software, revisar H-11 y RS-01.
