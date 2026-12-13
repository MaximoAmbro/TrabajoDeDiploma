# Lista final para JC (13/12, documento sobre `muestra-7`)

Los dos PDF están en `docs/documento/salida/`. Se pueden entregar una vez completados estos datos.

## 1. Datos que faltan

| Dato | Sección del PDF | Marcador «[[DATO JC: …]]» | Archivo en `docs/documento/` |
|---|---|---|---|
| Comisión, turno, año, legajos, fecha de entrega | Portada y encabezado | comisión, turno, año, legajo, fecha de entrega | `armar.py`, `DATOS` |
| Período del análisis | 1.4 | período del análisis | `comun/01-identificacion.md` |
| Fechas del Trabajo de Campo I | 5.1 (H-01) y 11 (iteración 0) | fechas | `comun/05-cronograma.md`, `comun/11-iteraciones.md` |
| Parcial 1: fecha, contenido y devolución | 5.1 (H-02), 9.1.2, anexo I de IS | fecha; contenido y devolución; devolución del Parcial 1 | `comun/05-cronograma.md`, `comun/09-minutas-prototipos.md`, `is/anexos/I-verificacion.md` |
| Fechas de M-01 y M-02, y si M-02 fue real | 9.1 | fecha; confirmar si fue real y su fecha | `comun/09-minutas-prototipos.md` |
| Valor hora y horas reales | 5.2, 5.3, conclusiones de IS | confirmar el valor hora; horas reales | `comun/05-cronograma.md`, `cierre/conclusiones.md` |
| Factores de la estimación por puntos de casos de uso | Anexo C de IS | confirmar los factores del entorno | `is/anexos/C-metricas.md` |
| Resultado de la prueba al 150 % | 8.2 (R-09) | resultado | `comun/08-restricciones-riesgos.md` |
| Uso de herramientas de IA | Aclaración A-7 | cómo se declara | `cierre/consideraciones.md` |
| Nombres, legajos y aporte de cada integrante; formato de la hoja | Hoja de seguimiento | nombres y legajos; confirmar con la cátedra | `cierre/seguimiento.md` |
| Fecha de consulta de las fuentes en línea (solo si la piden) | Bibliografía | fecha de consulta | `cierre/bibliografia.md` |

## 2. Capturas

**Las tiene que tomar JC (Windows al 150 %):** 51 (armador de paquetes) y 52 (resumen o confirmación), según
`docs/PROCEDIMIENTO-150.md` y `docs/LISTA-CAPTURAS.md`. Hoy el documento no las inserta: alcanza con anotar el resultado
en R-09.

**Para rehacer (terminal de código o JC):**

| Archivo en `docs/capturas/final/` | Problema |
|---|---|
| `revision.png` (commit `cf0d939`) | Muestra «Crear administrador», no la revisión de eventos. El documento usa la toma de `muestra-5`, en `docs/documento/img/revision-eventos.png` |
| `n1-catalogo-portadas.png` | Muestra 34 eventos; hoy hay 52. El documento ya no la usa |

**Son de `muestra-5` (08/12) y no de `muestra-7`, aunque lo que muestran coincide con su pie:** `alta-datos`,
`armador-paquete`, `armador-seguro`, `armador-resumen`, `n7-tope`, `pago-cargado`, `administrar-evento` y
`img/revision-eventos.png`. En `armador`, `n7-tope` y `revision-motivo` las fechas de los eventos difieren unos días entre
tomas, porque la base de demostración usa fechas relativas.

**Son de `muestra-6` (13/12):** `catalogo`, `armador`, `confirmada`, `ticket-pdf`, `reportes`, `eventos-local`,
`revision-motivo`. **De `muestra-7`:** la de Auditoría (`docs/verificaciones/t221/`), con datos de prueba.

`docs/capturas/final/registro.txt` sigue anotando el commit de `muestra-5` para todas.

## 3. Lo que no está cumplido y el documento declara

- Seguridad: los Requerimientos 2023 piden usuarios, **grupos y permisos configurables**. No existen en el código
  (anexo B de IS, tabla de estado). Es el punto más flojo y no se arregla con documentación.
- Auditoría: no filtra por entidad, no exporta a PDF y no recompone el estado anterior con un botón.
- Resguardo: solo completo, por script, sin pantalla.

## 4. Completar la carátula y regenerar

1. En `docs/documento/armar.py`, completar `DATOS` (comisión, turno, año, legajos, fecha de entrega).
2. Completar los demás marcadores en los archivos de la tabla. Para encontrarlos: `git grep -n "DATO JC" docs/documento`.
3. Verificar que no exista `D:\proyectos\ESCRITORIO.lock`; crearlo con el texto `DOC`.
4. Desde la raíz del repositorio: `py -3 -X utf8 docs/documento/armar.py is` y `py -3 -X utf8 docs/documento/armar.py td`
   (usa Edge sin interfaz).
5. Borrar el `ESCRITORIO.lock` propio y revisar la portada, el índice y las páginas tocadas.
6. Si la fecha de entrega de Diploma no es la de Ingeniería de Software, revisar H-11 y RS-01.
