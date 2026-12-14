# Documento final de EventAura: fuente y armado

Fuente única de los dos PDF:
- **Ingeniería de Software** (`is`, obligatorio);
- **Trabajo de Diploma** (`td`, se hace después).

Los capítulos comunes (puntos 1 a 11 de la guía y la iteración 1) están una sola vez, en `comun/`, para que los dos PDF
no se contradigan.

| Carpeta | Contenido |
|---|---|
| `comun/` | Puntos 1 a 11 y la iteración core |
| `is/` | Resumen y tabla de consigna de Ingeniería de Software; `is/anexos/` con los anexos A a J |
| `td/` | Lo propio del Trabajo de Diploma (lote 5) |
| `cierre/` | Consideraciones, conclusiones, glosario, bibliografía y hoja de seguimiento |
| `salida/` | PDF generados. `salida/tmp/` está ignorada por git |

**Armado** (necesita Microsoft Edge y PyMuPDF; `pip install markdown pymupdf`):

    py -3 -X utf8 docs/documento/armar.py is

Las convenciones del Markdown (títulos numerados, `Tabla:`, figuras, `{apaisada}`, `@@incluir` y marcadores) están en el
encabezado de `armar.py`. **Las reglas de negocio no se copian:** se incluyen desde `docs/02-reglas-negocio.md`. Los
diagramas salen de `docs/diagramas/fuentes/`, y las capturas de `docs/capturas/final/`.

**Formato (Carpeta modelo):**
- A4, Arial: 11 pt el cuerpo (el máximo es 12), 13 pt los subtítulos y 14 pt los títulos.
- Márgenes: 3 cm izquierdo, 2 cm derecho, 4 cm superior y 1,5 cm inferior.
- Encabezado compacto en todas las hojas menos la portada: universidad, materia, docente, versión, alumnos y sección;
  comisión, turno, año y legajos se agregan solos cuando se completan en `DATOS`.
- Número de página, solo en el pie.
- Índice con páginas, y figuras y tablas numeradas con su propio índice.

Los datos que faltan van como «[[DATO JC: …]]» y se listan en `docs/PREGUNTAS-PARA-JC.md`.
