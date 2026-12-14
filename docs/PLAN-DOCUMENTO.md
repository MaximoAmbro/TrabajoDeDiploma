# Plan del documento: qué se puede escribir ya y qué espera las capturas

Claude Code, 27/11/2026, para el fin de semana de JC. Es un checklist corto. El detalle de cada
página está en `docs/LISTA-PARA-MAXIMO.md` y el de cada cifra en `docs/CIERRE-DOCUMENTO.md`.

**Regla para decidir:** si el texto describe una regla, un dato o una prueba, se escribe ya. Si
describe lo que se ve en una pantalla (un botón, un título, una captura), espera la interfaz final.
Codex todavía pasa el Pago a vista web y aplica la auditoría de pulido.

## Revisión externa del 14/12: qué se corrigió y qué se descartó

**Corregido (verificado en el repositorio):**
- Objetivos (cap. 2): OE-2, OE-3, OE-5 y OE-6 citaban `muestra-7` y 565; ahora `muestra-8` y 570/570.
- Log de las 570: el anexo E de IS cita `docs/verificaciones/b3/final/` (las dos corridas dicen «Pruebas totales: 570»).
- Diploma repetía el reporte de Ingeniería de Software: su anexo D documenta RPT-02 (CP-87, CP-88).
- Reportes sin gráficos: era cierto y no estaba dicho; aclaración A-10 y límite en el anexo D de Diploma.
- PDF sin marcadores: `armar.py` los genera desde los títulos.

- Tickets de B3 (T-236, T-237): el documento ya no dice que las pruebas, en general, usan entrada real comparada contra la base; la regla de no aflojar pruebas se fecha desde el 09/12.

- Segunda pasada (01:25): anexo B de IS con la matriz de permisos por rol y sus casos de rechazo; tabla de la batería por versión (cap. 5); el estudio de usabilidad rotulado como simulado en resumen y objetivos; matriz paso a paso de RF-21 (anexo G de Diploma); encabezado compacto sin marcadores (comisión, turno, año y legajos aparecen al completarlos) y una sola numeración, en el pie; hashes fuera de resumen y conclusiones.
- Queda sin hacer: un patrón GoF distinto para Diploma (no hay otro en el código); sacar del cuerpo todas las etiquetas y números de ticket (solo se hizo en resumen y conclusiones).

- Tercera pasada (01:40): fuera del armado el anexo de verificación (`is/anexos/I-verificacion.md`, `td/anexos/F-verificacion.md`, siguen en el repositorio); las comprobaciones automatizadas quedan en el anexo de Trazabilidad (I en IS, F en Diploma). Tickets fuera del cuerpo (quedan en la hoja de seguimiento y la trazabilidad). R-04 y R-05 como riesgos de proyecto. Caso de la consigna declarado una sola vez (A-1).

- Relectura del 14/12: **error propio corregido**, el documento decía que ningún reporte tenía gráficos y RPT-01 dibuja barras en pantalla (A-10, anexo D de Diploma, anexo G de IS, RF-11). Además: hashes de commit fuera de las reglas copiadas (RN-35, RN-55), referencia rota a «Limitaciones conocidas» en el anexo B, fecha de H-10 y fila del correo en diferenciales.

**Descartado o sin cambio, y por qué:**
- Grupos y permisos (T02): cierto y ya declarado (A-9). No se inventa un desvío acordado ni una minuta: eso lo decide el equipo con la cátedra.
- Estimación 368 h contra 3.020 h: ya se muestran los dos métodos y por qué difieren; las horas reales son dato del equipo.
- Minutas y SUS simulados: simulados por diseño, rotulados (A-1).
- Patrón propio para Diploma: no hay en el código otro patrón GoF verificable que documentar (el esqueleto de los reportes está en el gestor, no es Template Method). Diploma destaca Decorator.
- Secuencias sin capa de datos: la parte de reserva muestra `RepositorioCompras` y SQL Server.
- Trazabilidad de la iteración 2: existe (anexo G de Diploma, primera tabla, y capítulo 13).
- «Suspendido» sin salida: es lo que hace el código; declarado en las conclusiones.
- Dos numeraciones: el encabezado y el pie con número siguen el formato del documento.
- Jerga interna (`muestra-N`, CP, tickets): se deja; el resumen explica la verificación y «Cómo leer» define las etiquetas.
- «[[ ]]» de la página de convenciones: es la explicación del marcador.

## Estado al 10/12: documento nuevo en `docs/documento/` (manda sobre todo lo de abajo)

Claude Code, terminal de documentación, rama `JC-docs`. **Cambio de rumbo (JC, 10/12):** no se parchea la versión 2.4.
Se arman **dos PDF** desde una fuente Markdown versionada (`docs/documento/`, ver su `README.md`). El primero es
**Ingeniería de Software**, obligatorio, para el 15/12. El segundo, **Trabajo de Diploma**, es extra y va solo cuando el
primero esté cerrado. Lo anterior de este plan y `LISTA-PARA-MAXIMO.md` quedan como **fuente de texto ya verificado**,
no como instrucciones para el Word.

| Lote | Qué | Estado |
|---|---|---|
| 1 (Opus) | Esqueleto, `armar.py`, tabla «consigna → sección», resumen, puntos 1 a 11 (objetivos, aceptación, interesados, cronograma, costos, métricas, riesgos, supuestos, restricciones, minutas, requerimientos) | **Hecho 10/12** |
| 2 (Opus) | Capítulo 12: iteración 1 (RF-05) con todos los artefactos, verificados contra el código | **Hecho 11/12** (partes A y B) |
| 3 (Sonnet) | **Hecho 11/12** (anexos A a H y J, cierre, seguimiento). Quedan [[CIFRA]] y [[DATO JC]]. Original: anexos A a H y J; consideraciones (A-1 a A-7), conclusiones, glosario, bibliografía y hoja de seguimiento con fechas de git (incluye la corrección del Parcial 2) | Pendiente |
| 4 (Sonnet + Opus) | Armado, lectura del PDF página por página, checklist de calidad, Anexo I (16 errores y 10 comprobaciones) | Anexo I y comprobaciones automáticas hechos (11/12). **Falta generar y leer el PDF**: Edge estuvo bloqueado por `ESCRITORIO.lock` de la terminal de código |
| 5 (extra) | PDF de Trabajo de Diploma (`docs/DIPLOMA-PENDIENTE.md`) | Fuente escrita (11/12, `docs/documento/td/`); PDF sin generar |

**Lote 2, parte A (10/12, 30 min, sin abrir ventanas ni armar el PDF):** merge de `JC` en `JC-docs`. Escritos en
`comun/12-iteracion-core.md`: actividad con tabla de pasos por carril y regla; estados de la entrada con tabla de
transiciones (regla y método por transición, verificados contra `EstadoEntrada`, `CK_Entradas_Estado` y `GestorCompras`);
especificación de RF-05; guion del armador con 11 elementos numerados (ids reales de `armador-paquete.html`); justificación
de include/extend; especificación de 3 CU; tabla de objetos de robustez con archivos reales. Fuentes corregidas:
`secuencia-compra-1-reserva.puml` (autonumber, `PrepararParaCompra` + `ValidarTopeEntradasParaEvento` RN-55, `opt`/`loop`/`alt`,
transacción con `sp_getapplock`, 4 salidas) y `er-1` (`Eventos.Descripcion NVARCHAR(400)`). **Los PNG no se regeneraron**
(PlantUML pendiente para el lote 4). Anexo B: decisión de diseño T-200/T-201 con CP-485 a CP-488. Cifras de batería con
«[[CIFRA: batería]]» (537/537 en `4b8c092`).
**Lote 2B hecho (11/12):** conceptos, dominio actualizado, 6 secuencias (autonumber, nombres reales, opt/loop/alt; la 1 y la 3 salen a 8,0 y 8,3 pt), clases con tabla de relaciones, tablas de código, DER con tablas de relaciones y restricciones; PNG regenerados con `Renderizar.py` (Java, sin ventanas). Lo que sigue en la lista de abajo ya está hecho; sigue el lote 3.
**(Historial) Sigue (lote 2, parte B):** tabla de conceptos del dominio; dominio actualizado; secuencias 2 y 3 con autonumber y texto;
diagrama de clases con navegabilidad, multiplicidad y estereotipos (`<<Singleton>>`, `<<Strategy>>`); implementación
(archivos por capa) y DER con tabla de relaciones y restricciones (FK, UNIQUE, CHECK de `01-esquema.sql`); regenerar PNG.

**Para retomar:** `py -3 -X utf8 docs/documento/armar.py is` (corre Edge: en la terminal de Claude Code, fuera del
sandbox). Datos y decisiones de JC: `docs/PREGUNTAS-PARA-JC.md`. Identificadores fijos ya usados en el texto, que los
lotes siguientes respetan:
- **Anexos:** A Arquitectura, B Seguridad, C Métricas, D Riesgos, E Prueba del software (incluye la usabilidad),
  F Patrones, G Reporte, H Instructivo, I Verificación, J Trazabilidad.
- **Aclaraciones:** A-1 caso de negocio, minutas y perfiles simulados; A-2 correo solo para códigos (real o
  simulado); A-3 mensajes de texto simulados; A-4 auditoría sin cierre de sesión ni valores anteriores; A-5 pago
  simulado; A-6 limitaciones y defectos abiertos; A-7 uso de IA.
- **Otros identificadores:** OE-1 a OE-6, CG-01 a CG-08, CA-01 a CA-11, S-01 a S-10, RS-01 a RS-08, R-01 a R-12,
  I-01 a I-13, M-01 a M-04, H-01 a H-11.

## Estado al 08/12 (vigente; manda sobre todo lo de abajo)

Claude Code, 08/12/2026. **La versión final es `muestra-6`**: sale de una última tanda corta de Codex (T-182, T-184 a
T-187, T-166, T-170 a T-173) y se congela después de la prueba de Máximo. `muestra-5` (`4179419`, publicada el 08/12)
es la base de las capturas y de los guiones. `main` se toca solo con el OK explícito de JC, después de `muestra-6`.

**09/12:** candidato a `muestra-6` en la rama `JC` (`docs/REANUDAR.md`), 522 pruebas. Lo pendiente de la última tanda
(T-166, T-170 a T-173, T-188) quedó como limitación conocida en `03-mejoras-futuras.md`. Las capturas que cambian con
`muestra-6`: Reportes y Reportes globales (T-184, T-186) y Revisión de eventos con el motivo vacío (49, T-187).

### Preguntas abiertas para JC

1. **El Word fuente:** ¿dónde está el fuente editable del documento, y cuánto de `docs/CORRECCIONES-DOCUMENTO.md` ya
   aplicó Máximo? Es lo que más frena: sin él, todo se prepara pero no se pega. Si no aparece, vale el plan B de
   `docs/DOCUMENTO-ENTREGABLE.md`.
2. **La duración de la exposición:** ¿cuántos minutos, con o sin preguntas, y si el aula tiene proyector e internet?
   `docs/GUION-PRESENTACION.md` está armado para 20 minutos, con lo que se saca si son 15 y lo que se suma si son 30.
3. **Los aportes por integrante:** ¿qué hizo cada uno (JC y Máximo), cómo se declara el trabajo con los dos agentes
   de IA y si el documento lleva una sección de aportes? Máximo lo va a tener que decir en la defensa
   (`docs/PREGUNTAS-DE-DEFENSA.md` no lo cubre).
4. **Las alternativas descartadas a WebView2** (dato 5): ¿se confirman o se quitan? Son el razonamiento de Claude
   Code, no una decisión escrita en su momento.
5. **El límite del respaldo y lo simulado** (datos 6 y 7): ¿se declara que sin WebView2 el aspecto es el de Windows
   Forms, y cómo se redacta que el pago, el correo y el SMS son simulados?

~~T-175: P2 o P3~~ (decidido el 07/12: P2, arreglado y verificado). ~~Captura 42~~ (decidido el 08/12: con la cuenta
de Hernán Vidal, sin tocar la semilla).

### Capturas

| Qué | Estado |
|---|---|
| 01 a 50 al 100 %, menos la 42 | **Hechas desde `muestra-5`** (08/12), en `docs/capturas/final/`, con `registro.txt`. Revisadas una por una |
| N1 a N8 | **Hechas desde `muestra-5`** (08/12) |
| 42, Listas de espera | **Pendiente:** se rehace con `hernan.vidal@demo.eventaura.example`, dueño de Clásico Rosarino. La actual sale vacía |
| 51 y 52, al 150 % | **Pendientes, las toma JC** con `docs/PROCEDIMIENTO-150.md`, paso 4 |
| Las que cambien en `muestra-6` | **Pendientes:** Claude Code rehace solo las pantallas que toque la última tanda (Reportes y Reportes globales por T-184 a T-186, Revisión de eventos por T-187 y las de T-166 y T-170 a T-173 que entren) |

### Capítulos del borrador (`docs/borradores-documento/`)

| Capítulo | Estado | Qué falta |
|---|---|---|
| `05-seguridad.md` | **Listo** | Nada |
| `03-mejoras-futuras.md` | **Falta un dato** | El resultado del 150 % (JC). Poner las limitaciones al día con `docs/NOTAS-MUESTRA-5.md` y después con la nota de `muestra-6` |
| `01-vistas-web-locales.md` | **Faltan dos datos de JC** | Confirmar las alternativas a WebView2 (pregunta 4) y, solo si la cátedra la pide, la fecha de consulta de los enlaces |
| `02-pruebas.md` | **Espera `muestra-6`** | Cifras de la batería, commit y cantidad de casos (hoy: 513 ejecuciones, 321 casos en el catálogo) y las pruebas de Máximo |
| `04-diseno-y-accesibilidad.md` | **Espera `muestra-6`** | Repetir la medición de contraste sobre el código congelado y la fecha de consulta |
| Matriz y cobertura | **Al día con `muestra-5`** | `docs/MATRIZ-TRAZABILIDAD.md`: 51 de 53 reglas con caso (RN-07 y RN-33 sin caso), **0 casos sin fila**. Se regenera sobre `muestra-6` |
| Reglas, requerimientos, DER, diagramas y A02 | **Listos** | Pegarlos; las reglas son 53 vigentes (RN-01 a RN-55, sin RN-27 ni RN-42) |
| Instructivo, especificaciones CU, anexo de pantallas | **Listos para escribir con las capturas de `muestra-5`** | Revisar nombres de botones y títulos contra `muestra-6` |

### Orden de trabajo

1. **JC:** la pregunta 1 (el fuente). Sin él, el resto se prepara pero no se pega.
2. **Codex:** la última tanda. **Claude Code:** la verifica, corre las dos baterías, etiqueta `muestra-6` y rehace
   las capturas que cambiaron y la 42.
3. **Máximo:** prueba `muestra-6` con `docs/GUIA-PRUEBA-MAXIMO.md` (condición 3 del congelamiento). **JC:** el 150 %.
4. **Claude Code:** completa los marcadores de `02-pruebas.md` y `04-diseno-y-accesibilidad.md` y regenera la matriz.
5. **Máximo, en el Word:** primero lo que no depende de la interfaz (reglas, matriz, seguridad, mejoras futuras);
   después las capturas, el instructivo y las especificaciones.
6. **JC:** preguntas 2 a 5 y los datos 9 a 11 de abajo, antes de cerrar el Word.

## Lista cerrada y ordenada del 06/12 (antecedente)

Claude Code, 06/12/2026. Fue la lista vigente hasta el 08/12; la reemplaza «Estado al 08/12», arriba. **No tiene fechas:**
la entrega no tiene fecha fija y el congelamiento lo declara JC (`docs/CONGELAMIENTO-2026-12-01.md`, «Criterio
vigente»). Está ordenada por prioridad: cada paso necesita los anteriores o pesa más en la nota.

### Preguntas que JC tiene que contestar (al 06/12, noche)

1. **El Word fuente:** ¿dónde está el fuente editable del documento, y cuánto de `docs/CORRECCIONES-DOCUMENTO.md` ya
   aplicó Máximo? Es lo que más frena: sin él, todo lo de abajo se prepara pero no se pega.
2. **La duración de la exposición:** ¿cuántos minutos, con o sin preguntas, y si el aula tiene proyector e internet?
   `docs/GUION-PRESENTACION.md` está armado para 20 minutos.
3. **Los aportes por integrante:** ¿qué parte hizo cada uno (JC y Máximo), cómo se declara el trabajo con los dos
   agentes de IA, y si el documento lleva una sección de aportes? Máximo lo va a tener que decir en la defensa
   (`docs/PREGUNTAS-DE-DEFENSA.md` no lo cubre).
4. **T-175** (Agregar sector no avisa cuando se supera la capacidad del local): ¿P2, que bloquea `muestra-5` hasta que
   Codex lo arregle, o P3? Todo lo demás para etiquetar está hecho.

### (a) Datos que tiene que aportar JC

| Orden | Dato | Para qué | Dónde se usa |
|---|---|---|---|
| 1 | **El fuente editable del documento (Word) y cuánto de `docs/CORRECCIONES-DOCUMENTO.md` ya aplicó Máximo** (T-17) | Sin el fuente no se puede pegar nada de esta lista. Si no aparece, vale el plan B de `docs/DOCUMENTO-ENTREGABLE.md` | Todo el documento |
| 2 | **Resultado de las pruebas de Máximo con la guía**, desde el tag | Es la condición 3 del congelamiento, y el capítulo de pruebas lo cita | `docs/borradores-documento/02-pruebas.md`; `docs/TICKETS.md` |
| 3 | **Resultado al 150 %** con `docs/PROCEDIMIENTO-150.md`, o la decisión de declararlo «no verificado» | Limitaciones y pruebas | `03-mejoras-futuras.md` y `02-pruebas.md`, marcador `[[DATO]]` |
| 4 | ~~Las capturas con «· Demostración» en la barra de título~~ **Decidido por JC el 06/12: se aceptan** (T-174 cerrado) | Todas las capturas de ventana llevan la barra | `docs/LISTA-CAPTURAS.md` |
| 5 | **Las alternativas descartadas a WebView2**: confirmarlas o quitarlas. Son el razonamiento de Claude Code, no una decisión escrita en su momento | Arquitectura (p. 57) | `01-vistas-web-locales.md`, `[[DATO: JC confirma]]` |
| 6 | **Si se declara el límite del respaldo** (sin WebView2 el aspecto es el de Windows Forms, y a 144 DPI no se verificó) | Arquitectura | `01-vistas-web-locales.md`, «Límite conocido» |
| 7 | **La redacción sobre lo simulado:** pago, correo y SMS | Arquitectura y mejoras futuras | `01-vistas-web-locales.md`, `03-mejoras-futuras.md` |
| 8 | **Duración de la exposición** y si el aula tiene proyector e internet | El guion de Máximo está armado para 20 minutos | `docs/GUION-PRESENTACION.md` |
| 8 bis | **Aportes por integrante** (pregunta 3 de arriba) | La defensa y, si la cátedra la pide, una sección del documento | `docs/GUION-PRESENTACION.md`, `docs/PREGUNTAS-DE-DEFENSA.md` |
| 9 | **El video**, grabado con `docs/GUION-GRABACION.md`, y con qué tag se grabó | Plan B de la defensa | `docs/GUION-PRESENTACION.md`, sección 6 |
| 10 | Fechas del historial de versiones y del cronograma | Carátula y planificación | Documento, pp. 6 y 15 a 17 |
| 11 | Fecha de consulta de cada enlace de la bibliografía, **solo si la cátedra la pide** | Bibliografía | `01-vistas-web-locales.md` y `04-diseno-y-accesibilidad.md` |

### (b) Capturas pendientes

**08/12: tomadas desde `muestra-5`** las 50 del 100 % y las N1 a N8, en `docs/capturas/final/` (detalle y qué mirar al
pegarlas: `docs/LISTA-CAPTURAS.md`). Falta solo el grupo 8, al 150 %, que hace JC.

**Todas se toman desde el tag final (`muestra-5`)**, en una sola pasada, con la base de demostración rearmada el mismo
día y Windows al 100 %. Las 50 que hay en `docs/capturas/final/` son de `muestra-2` (`7cc5c99`, 01/12): **sirven
de referencia, no de figura.** Las de `docs/verificaciones/` tampoco son figuras.

**El dato 4 de (a) ya está decidido:** las capturas llevan «· Demostración» en la barra de título, como las guarda
`tools/Pantallas/Tomar.ps1`. **Lo que esperaba cada grupo ya está cerrado en `60e8b35`** (T-162 a T-165, el QR de
T-169 y T-163; verificado el 06/12, `docs/AUDITORIA-RECORRIDO-2026-12-06.md`). En el grupo 5, Agregar sector se
captura vacío o con un sector válido: con una capacidad que supera la del local no muestra nada (T-175).

| Grupo | Capturas | Pantallas | Estado | Por qué hay que rehacerlas |
|---|---|---|---|---|
| 1 | 01 a 07, 30 y 31 | Bienvenida, acceso, alta (datos y código), recuperación, inicio del cliente, cambio de contraseña, cuenta sin verificar | **Tomadas desde `muestra-5` (08/12)** | Pulido del 02/12 y la barra de título |
| 2 | 08 a 20 | Catálogo, filtrado, agotado, ficha, armador, pago, confirmación y ticket PDF | **Tomadas desde `muestra-5` (08/12)** | Catálogo nuevo con fotos y filtros, ficha con mapa y armador con la foto (`muestra-4`). La 20, el PDF, no lleva barra |
| 3 | 21 a 27 | Mis entradas, devolución, suscripción, lista de espera del cliente | **Tomadas desde `muestra-5` (08/12)** | Pulido del 02/12. La 21, Mis entradas, espera T-169 (el QR) |
| 4 | 28, 29 y 47 | Solicitar ser Organizador y solicitudes del Administrador | **Tomadas desde `muestra-5` (08/12)** | Pasó a vista web (T-73). La 28 espera T-164 (el aviso previo) |
| 5 | 32 a 43 | Inicio del Organizador, locales, eventos, Agregar evento, Administrar evento, Agregar sector, control de ingreso, listas de espera, reportes | **Tomadas desde `muestra-5` (08/12)** | Pasaron a vista web (T-68, T-69). La 36 espera T-165 y la 37, T-162 |
| 6 | 44 a 46 y 48 a 50 | Panel, reportes globales, crear administrador, revisión con motivo, auditoría | **Tomadas desde `muestra-5` (08/12)** | La barra de título. La 50, la auditoría, espera T-172 si se quiere sin nombres internos |
| 7 | N1 a N8 | Catálogo con portadas, filtros, filtros combinados, sin resultados, mapa de sectores, mapa agotado, tope de 6, reporte por categoría | **Tomadas desde `muestra-5` (08/12)** | Funciones de `muestra-4`. N4, sin resultados, espera T-163 |
| 8 | 51 y 52, al 150 % | Las que diga `docs/PROCEDIMIENTO-150.md` | **Sin tomar** | Las toma JC: Claude Code no cambia la escala de Windows |

La correspondencia de cada captura con su figura del documento está en `docs/LISTA-CAPTURAS.md`, columna «Figura del
documento». Las N1 a N8 están descritas en la sección «Nuevas para `muestra-4`», más abajo.

### (c) Capítulos del borrador

Los borradores están en `docs/borradores-documento/`. Se pega lo que está debajo de «Texto para el documento».

| Capítulo | Estado | Qué falta |
|---|---|---|
| `05-seguridad.md` | **Listo** | Nada: no tiene marcadores |
| `03-mejoras-futuras.md` (incluye las butacas numeradas) | **Listo salvo un dato** | El 150 % (dato 3) y poner las limitaciones al día con `docs/NOTAS-MUESTRA-4.md` o la nota de `muestra-5` |
| `01-vistas-web-locales.md` | **Falta poco** | La cantidad de pantallas web en el tag (hoy 17 páginas HTML en `Visual/Web/`), y los datos 5, 6 y 11 |
| `02-pruebas.md` | **Espera el tag final** | Las cifras de la batería y el commit de `muestra-5`, la cantidad de casos y las pruebas de Máximo (dato 2) |
| `04-diseno-y-accesibilidad.md` | **Espera el tag final** | El contraste medido de nuevo sobre `muestra-5`, y la fecha de consulta |
| Matriz y cobertura (pp. 106 a 111) | **Lista para regenerar** | `docs/MATRIZ-TRAZABILIDAD.md` se genera con `python tools/GenerarMatrizTrazabilidad.py`: hoy, 51 de 53 reglas con caso; RN-07 y RN-33 sin caso. Regenerarla sobre el tag final |
| Reglas, requerimientos, DER, diagramas y A02 | **Listos** desde el 27/11 (sección 1 de abajo) | Pegarlos. Las reglas son ahora 53 vigentes (RN-01 a RN-55, sin RN-27 ni RN-42): sumar RN-55 |
| Instructivo, especificaciones CU, anexo de pantallas | **Esperan las capturas** de (b) | Los nombres de botones y títulos, contra la interfaz del tag |

### Orden de trabajo

1. **JC:** el dato 1 (el fuente). Sin él, el resto se prepara pero no se pega.
2. ~~**Codex:** cierra los P2 (T-162 a T-165).~~ Hecho y verificado el 06/12. **Queda T-175:** si JC lo deja en P2,
   Codex lo arregla y Claude Code lo verifica; con eso (o si JC lo baja a P3), Claude Code etiqueta `muestra-5` y lo
   publica. Las dos baterías y los guiones ensayados ya están.
3. **Máximo:** prueba `muestra-5` con la guía (dato 2). ~~**JC:** decide el dato 4.~~ Decidido: se acepta.
4. **Claude Code:** toma las capturas de (b), grupos 1 a 7, desde `muestra-5`. **JC:** las del grupo 8, al 150 %.
5. **Claude Code:** completa los marcadores de `02-pruebas.md`, `04-diseno-y-accesibilidad.md` y `01-vistas-web-locales.md`, y regenera la matriz.
6. **Máximo, en el Word:** primero lo que no depende de la interfaz (reglas con RN-55, matriz, seguridad, mejoras
   futuras); después las capturas, el instructivo y las especificaciones.
7. **JC:** datos 5 a 11, en cualquier orden, antes de cerrar el Word.

---

## Lista cerrada para después del congelamiento (02/12, antecedente)

Claude Code, 02/12/2026. **Esta lista manda sobre las secciones 1 a 4**, que quedan como antecedente. Está ordenada:
cada paso necesita el anterior. «Quién» dice quién lo resuelve; «Dónde» indica el marcador que se completa.

### A. Datos que faltan

| # | Dato | Quién | Dónde | Cuándo |
|---|---|---|---|---|
| 1 | Commit de `muestra-3` y el número final de pruebas (dos corridas al 100 %) | Claude Code | README, `GUIA-PRUEBA-MAXIMO.md` (`[[PRUEBAS]]`), `02-pruebas.md` (`[[DATO: N de N]]`, `[[DATO: commit]]`), `05-seguridad.md` | Al crear el tag |
| 2 | Cantidad de casos `CP-xx` y los marcadores `[[CASOS]]`, `[[ULTIMO-CASO]]` y `[[RANGO-CASOS-FINALES]]` | Claude Code, contando sobre el código del tag | `02-pruebas.md`, `LISTA-PARA-MAXIMO.md` | Después del 1 |
| 3 | Cantidad de pantallas con vista web (`[[VISTAS_WEB]]`) y si T-68, T-69 y T-73 entraron como web | Claude Code, sobre el código del tag | `CIERRE-DOCUMENTO.md` §4, `01-vistas-web-locales.md`, `03-mejoras-futuras.md` | Después del 1 |
| 4 | Lista de limitaciones: quitar los tickets que se hayan cerrado | Claude Code | `03-mejoras-futuras.md`, «Limitaciones conocidas» | Después del 1 |
| 5 | Contraste medido sobre el código congelado | Claude Code | `04-diseno-y-accesibilidad.md`, línea 25 | Después del 1 |
| 6 | Resultado al 150 % (códigos de salida y qué se vio) | **JC**, con `docs/PROCEDIMIENTO-150.md` | `03-mejoras-futuras.md`, `02-pruebas.md` | Antes del 05/12 |
| 7 | Las pruebas manuales de Máximo con la guía (o «no se hicieron») | **JC**, con lo que mande Máximo | `02-pruebas.md` | Antes del 08/12 |
| 8 | La redacción sobre lo simulado (pago y correo) | **JC** | `01-vistas-web-locales.md` línea 22, `03-mejoras-futuras.md` | Cuando quiera |
| 9 | Fechas del historial y del cronograma | **JC** | Documento, pp. 6 y 15 a 17 | Cuando quiera |
| 10 | Fecha de consulta de cada enlace de la bibliografía, si la cátedra la pide | **JC** decide si va | `01-vistas-web-locales.md` línea 82, `04-diseno-y-accesibilidad.md` línea 60 | Cuando quiera |
| 11 | **El fuente editable del documento** (Word). Sin él, plan B de `docs/DOCUMENTO-ENTREGABLE.md` | **JC**, con Máximo | — | **Lo antes posible:** bloquea pegar todo lo de arriba |

### B. Capturas pendientes (`docs/LISTA-CAPTURAS.md`)

Las 50 capturas al 100 % de `docs/capturas/final/` son de `muestra-2` (`7cc5c99`, 01/12). **Hay que tomarlas de nuevo
con el código de `muestra-3`**, porque el pulido del 02/12 cambió el acceso, el alta, la recuperación, la ficha, Mis
entradas, la suscripción, el cambio de contraseña, la solicitud de Organizador y los formularios de evento y sector.

| # | Qué | Quién | Cómo |
|---|---|---|---|
| 1 | Las 50 al 100 %, en una sola pasada | Claude Code, con el escritorio libre, o JC | `tools\Pantallas\Tomar.ps1 -Auto -Base BddEventAura_Capturas_Demostracion`, con `$env:EA_CLON` apuntando a un clon compilado del tag (unos 10 minutos) |
| 2 | Revisar las 50: ningún correo real y nada cortado | Claude Code | Mirando cada imagen; comparar con `registro.txt` que el hash sea el del tag |
| 3 | Las 2 al 150 % (51 y 52) | **JC** | `docs/PROCEDIMIENTO-150.md`, paso 4 |
| 4 | Pegarlas en el documento, según la columna «Figura del documento» | JC o Máximo | `docs/LISTA-CAPTURAS.md` |

**Nuevas para `muestra-4` (03/12).** Con la base de demostración rearmada (`tools\RearmarDemostracion.ps1`) y
**después de T-153 y T-154**: hoy el catálogo muestra bordes cortados detrás del panel y el armador una letra en
lugar de la portada. Las de la verificación del 03/12 (`docs/verificaciones/verificacion-db7904a/`) sirven de
referencia, no de figura.

| # | Captura | Cuenta y pasos | Qué tiene que verse |
|---|---|---|---|
| N1 | Catálogo con portadas | Paula, **Eventos disponibles** | «34 eventos», chips de las ocho categorías, primera fila con fotos y sellos «Últimas entradas» / «Disponible» |
| N2 | Filtros abiertos | Paula, **Más filtros y orden** | Ciudad, Fecha, Precio máximo, Orden y «Solo con entradas disponibles» |
| N3 | Filtros combinados | Chip **Concierto**, Ciudad **Rosario**, Precio máximo **30000** | «4 eventos» |
| N4 | Sin resultados | Precio máximo **1** | «No encontramos eventos con esos filtros» y «Limpiar filtros» |
| N5 | Mapa de sectores | Buscar `Brisa`, **Ver entradas** | Escenario arriba; VIP, Platea y Campo, del más caro al más barato y cada vez más anchos |
| N6 | Mapa deportivo y agotado | Buscar `Clásico`, **Ver entradas** | «Cancha», los tres sectores «Agotado» y **Ver lista de espera** |
| N7 | Tope de 6 (RN-55) | Paula ya compró 4 en un evento; **Armar paquete** otra vez y sumar | «Podés comprar hasta 6 entradas por evento; ya tenés 4.» y «Llegaste al máximo de 2» |
| N8 | Reporte por categoría | Administrador, **Inicio**, **Por categoría** | Las ocho categorías de la semilla con sus entradas |

## 1. Ya, sin esperar la interfaz

- [ ] **Reglas de negocio** (pp. 25 a 27, 32, 33): 52 vigentes, RN-01 a RN-54, sin RN-27 ni RN-42.
- [ ] **Requerimientos** (pp. 23, 24, 35 a 38): 22, RF-01 a RF-22, con RF-09 como Won't have. La
  oración de WebView2 de las pp. 18 y 24 ya está en la lista: es la opción (a), del 24/11.
- [ ] **DER** (p. 89): `er-1` a `er-4`. El esquema no cambia con la interfaz.
- [ ] **Diagramas de casos de uso, dominio, estados, actividad y robustez** (pp. 71, 86 a 88).
- [ ] **Diagramas de clases 4, 5, 7 y 8d.** 4, 5 y 8d regenerados con el código de `9295e3c`; la 7 no cambia. Ver la
  sección 3.
- [ ] **Arquitectura, p. 57: el párrafo de WebView2** (sección 4).
- [ ] **Casos de prueba y batería** (pp. 68 a 70, 107 a 111): 232 casos y 377 ejecuciones,
  377/377 sobre `9295e3c`. **La cifra final se congela con el commit de la entrega.** Si Codex
  suma casos, cambia; los lugares están marcados `[[...]]` en la lista.
- [ ] **Matriz y cobertura** (pp. 106 a 111): 50 de 52 reglas con caso; RN-07 y RN-33 sin caso.
- [ ] **Mutación** (p. 7): 73 de 77 sobre `65225e7`. No se vuelve a medir (decisión de JC).
- [ ] **A02, reportes** (pp. 98 a 105): no depende de la interfaz; solo la captura del PDF.
- [ ] **Datos de JC** (pp. 6, 15 a 17): fechas del historial y del cronograma.
- [ ] **Bloques de código** (pp. 63 a 67, 102 a 105): pegarlos sin comillas tipográficas
  (aviso al principio de la lista).

## 2. Espera las capturas finales

Se hace después de que Codex termine el Pago web y el pulido, sobre el commit congelado.

- [ ] **Prototipos y guion de interfaz** (pp. 45, 47 a 49): tres capturas.
- [ ] **Instructivo** (pp. 51 a 55): controles, recorrido, las figuras 1 a 4 y los mensajes. Los
  nombres de los botones y los textos de los diálogos cambiaron con los diálogos EventAura
  (`689a0c8`).
- [ ] **Especificaciones CU-01 a CU-21** (pp. 72 a 85 y las nuevas): solo los nombres de botones
  y menús. El flujo y las reglas no cambian.
- [ ] **Usabilidad** (pp. 90 a 97): el párrafo sobre el rediseño.
- [ ] **Anexo «Pantallas del sistema»** (después de la p. 105): unas 52 capturas.
- [ ] **Secuencias de la compra**: revisarlas cuando el Pago sea web, porque cambia quién llama.

## 3. Diagramas de clases adelantados

Fuentes en `docs/diagramas/fuentes/`, imágenes en `docs/diagramas/`. Ver la nota del final de
`docs/CIERRE-DOCUMENTO.md`, sección 3.3, con lo que se agregó a cada vista.

## 4. El párrafo de WebView2

Borrador adelantado en `docs/CIERRE-DOCUMENTO.md`, sección 4, contra `9295e3c`: **15 pantallas**
con vista web (11 páginas HTML), 16 cuando el Pago sea web. La cantidad queda como marcador
`[[VISTAS_WEB]]` y se completa al congelar el código. Las afirmaciones de seguridad del párrafo se
comprobaron en `Visual/Web/PanelWebMotor.cs`.

---

> **Lo que sigue es el plan anterior, del 11/11** (fuentes, prueba de conversión con Word y pdf2docx). Se conserva porque lo citan `docs/DOCUMENTO-ENTREGABLE.md` y los reportes de esa fecha. Para el fin de semana vale el checklist de arriba.

## Antecedente: el plan de conversión del 11/11

Claude Code, a pedido de JC. La prioridad vuelve a ser el documento: el docente pide la
documentación de requerimientos presentable para la próxima reunión, y es lo que más pesa en
la nota.

Todas las horas son **estimadas**. Este plan no aplica ninguna corrección: las aplica JC
cuando apruebe el método.

---

## 1. Con qué fuentes contamos

Relevado en el repositorio.

| Pieza | Qué es | ¿Sirve para editar? |
|---|---|---|
| `Documentacion/EventAura_v2.pdf` | El documento final, versión 2.4, 112 páginas, armado con pypdf | **Es la única fuente.** Texto real, no escaneado |
| `Anexo_A02_Reportes.docx`, `Instructivo_Compra_Paquetes.docx` (raíz) | Borradores viejos con contenido que nunca se construyó | No |
| `Documentacion/EventAura.pdf` | Una versión anterior, de 2,6 MB | No: es más vieja que la 2.4 |
| `Documentacion/Entrega 1, 2 y 3.pdf`, `Carpeta modelo.pdf`, `Requermientos Proyecto 2023.pdf` | Consignas y entregas parciales | Solo como referencia |
| Las partes originales y el script que armó el PDF | — | **No están** en el repositorio ni en la PC |

**Herramientas que hay en la máquina** (no se instaló nada):
- **Word 365:** ahora está activado y acepta automatización. Abre un `.docx` y lo guarda en
  PDF sin problemas. **Abrir un PDF en Word se cuelga** cuando lo hace la automatización: el
  aviso «Word convertirá el PDF…» espera un clic que nadie da. A mano, JC sí podría hacerlo;
  no se probó.
- **pdf2docx y pymupdf:** en la carpeta temporal de Claude Code, de la prueba del 04/11.
- **LibreOffice:** no está instalado.

> **Restricción de JC (11/11): mientras Codex corre pruebas de interfaz, no se abre ninguna
> aplicación con interfaz, ni siquiera Word oculto por automatización.** Una ventana que
> roba el foco hace fallar una prueba sin que haya defecto.
>
> **El método depende de Word en un solo paso:** pasar el `.docx` corregido a PDF. Convertir,
> corregir, limpiar, reinsertar y renumerar son bibliotecas de Python, sin interfaz. Por eso:
> - **o el paso a PDF se hace solo cuando Codex no está probando**, todo junto al final de cada
>   tanda de páginas;
> - **o se instala LibreOffice y se usa sin interfaz** (`soffice --headless --convert-to pdf`).
>   Necesita la autorización de JC, y una prueba nueva de fidelidad, porque dibuja distinto
>   que Word.
>
> **La prueba del 11/11 usó Word por automatización entre las 13:59 y las 14:11**, antes de que
> llegara la restricción.

## 2. La prueba de conversión (11/11)

**Las tres páginas:**
- **la 110,** texto corrido con una tabla: conclusiones, ítem 21;
- **la 107,** la matriz principal, que es la tabla más compleja: ítem 18;
- **la 53,** con figuras: las capturas 2 a 4 del instructivo, ítem 9.

**Las correcciones aplicadas son las reales de la lista.**

**El circuito:**
1. separar la página del PDF (pymupdf);
2. convertirla a `.docx` (pdf2docx);
3. aplicar las correcciones;
4. limpiar el `.docx` (ver abajo);
5. guardar en PDF con Word;
6. reinsertar en una **copia** del PDF y renumerar las páginas siguientes.

**El original no se tocó.**

### Resultado: funciona

- **Texto y tablas:** el contenido sale entero. Las tablas conservan forma, sombreado y bordes.
- **Márgenes y posiciones:** quedan dentro de 1 a 4 puntos del original.
- **Tipografía:** pasa de Liberation Serif a Times New Roman. Liberation Serif no está
  instalada en Windows, y las dos tienen las mismas medidas: a simple vista no se distingue,
  pero los metadatos del PDF dicen otra fuente.
- **Encabezado y pie:** en la limpieza pasan a ser el encabezado y el pie reales de Word, con
  el número de página como campo. Así, una página que crece y pasa a ocupar dos lleva
  encabezado y número correctos sola.
- **Figuras:** entran sin problema.
- **Renumeración:** el script reescribe el número impreso de todas las páginas siguientes. En
  la prueba fueron 62.

### Qué se rompe o se pierde, y cómo se arregla

| Problema | Arreglo | ¿Se automatiza? |
|---|---|---|
| Las filas de las tablas tienen alto **exacto**: el texto nuevo queda cortado | Pasarlas a alto mínimo | Sí, ya está en el script |
| El encabezado queda como texto suelto en el cuerpo, y las páginas que crecen salen sin él | Moverlo al encabezado de Word | Sí, ya está |
| pdf2docx escribe el ancho de letra con decimales, y Word lo dibuja espaciado («U N I V E R S I D A D») | Borrar ese atributo | Sí, ya está |
| **Dos palabras pegadas en una unión de renglón** («permitióestablecer», página 110) | Corregirlas a mano | **No: hay que leer cada página convertida** |
| Una celda angosta corta el último caracter («CP-3» por «CP-30») | Ensanchar la columna | No, se ajusta a mano |
| «Año: 2025» salta al renglón siguiente en el encabezado | Ajustar la sangría derecha | Sí, una vez para todas |
| El título de una tabla queda solo al pie de la página (110) | «Conservar con el siguiente» | A mano |
| **Crecen tres páginas:** la 53 (figuras legibles), la 107 (casos de prueba en la matriz) y la 110. El PDF pasa de 112 a 115 páginas | Se renumera con el script; **el índice (páginas 2 a 5) se rehace**, que ya era el ítem 22 | Renumerar sí; el índice, no |
| Las figuras en el tamaño del espacio reservado (5,9 cm de alto) no se leen | Agrandarlas, a costa de una página más | Decisión de diseño |

### Cuánto tardó

| Tramo | Tiempo |
|---|---|
| Separar, convertir, aplicar las correcciones de las tres páginas, guardar con Word y armar la copia | **unos 6 minutos de trabajo**, más 5½ minutos perdidos con Word colgado al abrir el PDF |
| Segunda vuelta: limpieza de encabezado, pie, filas y espaciado, y renumeración | unos 3 minutos |
| **Total, de la primera página separada a la copia de prueba** | **unos 12 minutos de reloj** |

**Lo que este dato no incluye:**
- **escribir las correcciones:** ya estaban redactadas en la lista;
- **la revisión de JC de cada página contra el original:** es lo que la prueba no puede medir,
  y donde se van a encontrar los problemas de la tabla que no se automatizan.

### Re-estimado

- **Por página:** de 4 a 7 minutos de Claude Code, más 3 a 5 de revisión de JC. **Son 7 a 12
  minutos por página.**
- **Una sola vez:**
  - el script generalizado;
  - reemplazar comisión, turno, legajos y año en el encabezado de las 112 páginas (ítem 1);
  - el índice;
  - el armado final y una lectura de corrido.

  **Son 1,5 a 2 horas.**
- **Las ~41 páginas del plan anterior: 6 a 10 horas** (antes, 8 a 12).
- **La lista completa:** suma las páginas de los ítems 24 y 11b (ver sección 3). **Son 9 a 16
  horas, de las que 3 a 4 son de revisión de JC.**

**Archivos de la prueba**, para que JC los mire (fuera del repositorio):
- `…\scratchpad\conv\EventAura_v2-PRUEBA-CONVERSION.pdf`: la copia completa con las tres
  páginas reinsertadas;
- `…\scratchpad\conv\final-p53.png`, `final-p107.png` y `final-p110.png`: el original a la
  izquierda y el resultado a la derecha.

---

## 3. Las correcciones por lo que valen en la nota

**El criterio:**
- **imprescindible:** lo que un docente que evalúa requerimientos marca, como errores de
  contenido, inconsistencias entre secciones o lo que el documento afirma y no es así;
- **importante:** lo que hace que se vea un trabajo cuidado;
- **prescindible:** lo que se deja si el tiempo aprieta.

**Puede cambiar** cuando llegue el documento de referencia del compañero (Parte 3 del encargo).

### Imprescindibles: 4 a 6,5 horas (incluye el costo de una sola vez)

| Ítem | Pág. | Por qué es imprescindible |
|---|---|---|
| 1 | 1 y encabezado de todas | «Comisión: «completar»», legajos vacíos y «Año: 2025» en **las 112 páginas**: es lo primero que se ve. ⚠ **Necesita los datos de JC**, los de JC y los de Máximo, que sigue en el proyecto (JC lo confirmó el 13/11) |
| 3, 4 | 7 y 8 | El resumen ejecutivo dice 36 reglas y 22,2 % de cobertura. El resto del documento corregido dice otra cosa |
| 4b | 24 | RNF-03 promete compatibilidad con navegadores: el sistema es de escritorio |
| 5, 6 | 26 y 27 | Las reglas son el centro de la documentación de requerimientos. RN-06, RN-29 y RN-35 no coinciden con el sistema; faltan RN-38 y RN-39 |
| 7 | 36 a 38 | RF-09 es Could en la priorización y Won't en la matriz |
| 8 | 50 | Afirma que los servicios, el seguro y el descuento no están implementados. Lo están |
| 9 | 52 y 53 | Cuatro «Espacio reservado para captura de pantalla» en el requerimiento core |
| 11 | 83 | CU-07 contradice RN-35 |
| 13, 14 | 100 y 101 | Un ejemplo de A02 marca «Agotado» eventos que por RN-10 no lo están. Son dos páginas y salen baratas |
| 17 a 21 | 106 a 111 | Matriz, cobertura, brechas y conclusiones: es lo que más mira quien evalúa trazabilidad. Hoy la matriz dice que 10 de 13 requerimientos no tienen pruebas |
| 22 | 2 a 5 | El índice: obligatorio en cuanto cualquier página se corre |
| 24, solo la parte de lo simulado | varias | La regla de JC: lo simulado dice «simulado». Incluye el «(simulado)» del título del informe de usabilidad (11b) |

### Importantes para la presentación: 4,5 a 8 horas

| Ítem | Pág. | Qué |
|---|---|---|
| 11b | 90 a 97 | Reemplazar el informe de usabilidad por el de la versión 2.5. Son 8 páginas de texto nuevo, conviene escribirlas en Word con el estilo del documento en lugar de convertirlas: 2 a 3 h. **Va atado:** si no se hace, los ítems 18, 19 y 21 conservan las cifras viejas de usabilidad (SUS 74,5) en lugar de 78,8 |
| 2 | 6 | Historial de revisión con la versión 2.5 |
| 12 | 99 | Filtros y fórmula del catálogo de reportes |
| 24, el resto | 9, 10, 12 a 17, 21, 29, 39, 44 y 45 | «Estimado» en las cifras de esfuerzo y los rótulos que faltan. **Cinco de ellos esperan un dato de JC** (ver el final de `CORRECCIONES-DOCUMENTO.md`) |
| 23 | 6 a 8 y 108 a 110 | Las pruebas de interfaz convertidas en casos. **Condicionado** al reporte de la séptima tanda de Codex |
| 25 | 6 a 8, 25 o 26 y 106 a 111 | Seguridad: RN-18 completa y RN-40 a RN-42. **Condicionado** a que Codex entregue SEG-1 a SEG-3 con sus pruebas pasando. Si no llegan, esas filas no se escriben. Las páginas ya están convertidas por los ítems 17 a 21, así que suma poco: 0,5 a 1 h |

### Prescindibles: 0,5 a 1,5 horas

| Ítem | Pág. | Por qué se puede dejar |
|---|---|---|
| 15 | 102 y 103 | Diseño técnico de A02: «logotipo» por «nombre como texto» y una línea de un diagrama |
| 16 | 104 y 105 | El SQL de RPT-01 en el anexo no corre contra el esquema. Es un error de contenido, pero está en código dentro de un anexo, y el docente revisa el código en el repositorio. Son bloques en tipografía monoespaciada, que es lo que peor convierte |
| 10 | 54 | Sin cambios |

### En resumen

| Hasta dónde | Horas estimadas | De ellas, revisión de JC |
|---|---|---|
| **Mínimo digno** (imprescindibles) | **4 a 6,5** | 1,5 a 2 |
| Lo que querríamos (más las importantes) | 8,5 a 14,5 | 3 a 4 |
| Todo | 9 a 16 | 3 a 4 |

**Orden, sin fechas:**
1. JC aprueba el método mirando la copia de prueba.
2. JC pasa los datos del ítem 1.
3. Script generalizado.
4. Imprescindibles, de la primera página a la última.
5. Índice y armado.
6. Revisión de JC.
7. Importantes, en el mismo orden.
8. Los condicionados (23 y 25), cuando Codex entregue.

---

## Estado al 11/12 (mañana): PDF generados y revisados — LISTA PARA REGENERAR

PDF generados una sola vez en la mañana del 11/12 con el candado respetado (IS 95 págs, TD 97 págs). No se regeneran hasta que JC avise (hay pruebas con entrada real).

**Correcciones hechas en la fuente tras leer el PDF 1:**
- 46 epígrafes «Tabla:» estaban después de la tabla (quedaban sueltos en la página siguiente y duplicaban el título): movidos antes de cada tabla en 20 archivos.
- Los capítulos sin número («Consideraciones y aclaraciones») numeraban sus subtítulos como 12.9, 12.10, 12.11: `armar.py` ya no los numera.
- Marcadores entre comillas de código se mostraban como HTML crudo: reescritos en consideraciones, td/consideraciones, td/00-consigna y td/01-resumen.
- Marcador raro del capítulo 6 («los criterios del requerimiento core… van en su propio documento») reemplazado por una frase real.
- CSS: un párrafo en negrita o que precede a una lista o tabla no queda solo al pie de página; la fila de títulos de la tabla no se separa de la primera fila.
- Anexo I, comprobación 16 (figuras legibles): pasa. Medido con `Renderizar.py`: todas ≥ 8,5 pt salvo las secuencias 1 y 3 (8,0 y 8,3 pt).

**Pendientes (no son de redacción):** marcadores DATO JC, CIFRA y PENDIENTE CÓDIGO (lista en `docs/PREGUNTAS-PARA-JC.md`, sección E); comprobación 10 del anexo I (devolución del Parcial 1); capturas 42, 43, 45 y 49 dependen de `muestra-6`.

**Sin releer aún:** páginas 13–40 y 69–84 del PDF 1 se revisaron solo por muestreo (listado automático de páginas cortas y miniaturas); el PDF 2 (TD) no se leyó en imagen. Tras regenerar: releer ambos y verificar que ningún epígrafe quede suelto.

---

## 11/12 tarde: lectura completa de los dos PDF y segunda regeneración

PDF generados dos veces más con el candado respetado (último: IS 94 págs, TD 96 págs). Rama de código tomada: `JC-pulido` (merge hasta `570a0c3`). T-205 y T-209 no aparecen en el código ni en CAMBIOS-PARA-DOCUMENTACION: no se describen. T-204 y T-206 siguen abiertos en TICKETS, así que el documento los declara abiertos (T-204) o no los menciona (T-206).

### Tabla de defectos (PDF 1, salvo donde se indica)

| Página (PDF previo) | Defecto | Estado |
|---|---|---|
| 8–9 | Tabla de la consigna partida (4 filas en la página siguiente), con la numeración «11» repetida | Corregido: tabla compacta en una página |
| 9, 11, 41 y otras | 46 epígrafes de tabla estaban después de su tabla: quedaban sueltos. La baja de 104 a 74 tablas es esa: eran epígrafes duplicados, no contenido perdido (74 tablas = 74 epígrafes; el número de filas no cambió) | Corregido en 20 archivos y verificado con el conteo del HTML |
| 63–64 | Capítulos 12 y 13: tablas seguidas con epígrafe cruzado | Corregido: cada epígrafe va antes de su tabla |
| 65 | Subtítulos de «Consideraciones» numerados 12.9 a 12.11 | Corregido en `armar.py` |
| 65, 66 | Marcadores entre comillas de código salían como HTML crudo | Corregido (consideraciones, consigna TD, resumen TD) |
| 22 | Marcador raro del capítulo 6 | Corregido: frase real |
| 53–60 | Secuencias 1 y 3 a 8,0 y 8,3 pt | Corregido: 10,6 y 9,1 pt (mensajes en varias líneas) |
| 41 | Diagrama de actividad con el carril Organizador vacío | Corregido: el carril lleva los pasos 1 y 2 |
| 75–76 | Anexos C y D: subtítulos «C.0.1» y «D.0.1» | Corregido: C.1, C.2, D.1, D.2 |
| 63, 64, 83–84 | Tablas chicas partidas con una fila sola en la página siguiente | Corregido por CSS (tablas de hasta 8 filas no se parten) |
| 92 | Página casi vacía con un solo marcador | Corregido: el marcador sube al inicio del anexo H |
| 62, 79 | Epígrafes con comillas de código visibles | Corregido |
| 80 | Dos marcadores «DATO CÓDIGO» en RN-55 | Resueltos con CP-50 y CP-11 (existen en `docs/04-casos-prueba.md`) |
| 20 | Cifra de tickets sin marcador | Marcada [[CIFRA]] |
| 28 | Captura N1 (catálogo con 34 eventos) frente a los 52 de `JC-pulido` | Marcada [[PENDIENTE CÓDIGO]] |
| 66, 74 | «JC» escrito en el texto del documento | Corregido: «el equipo» |
| PDF 2, 81, 94 | Epígrafe con comillas y marcador de verificación sin resolver | Corregido |
| Todas | Encabezado en todas las páginas menos la portada, número en el pie, ninguna página toca el borde, ninguna imagen fuera del margen | Verificado por píxeles en ambos PDF |
| 49–50, 62 y otras | Espacios en blanco al pie cuando una figura grande no entra | Aceptado: es el costo de no achicar figuras por debajo de 8 pt |
| 91 | Figura 35 (confirmación y comprobante) con letra de captura chica | Pendiente: la captura la rehace la terminal de código con `muestra-6` |
| Todas | Letra de las tablas apaisadas a 7 pt | Corregido en la fuente (10 pt de origen); se confirma al regenerar |

Letra mínima impresa: el texto corrido y las tablas salen entre 7,4 y 9,5 pt; los diagramas, a 8,5 pt o más (todos medidos con `Renderizar.py`). El renglón 2 del encabezado baja a 6,8–7,5 pt solo mientras tenga los marcadores largos de comisión, turno y año.

### Las diez cosas que todavía restan puntos (con costo estimado)

| # | Qué resta | Criterio | Costo |
|---|---|---|---|
| 1 | Carátula con marcadores: comisión, turno, año, legajos, fecha | Formalidades | 0,2 h de JC |
| 2 | Cifras de la batería, tickets y cobertura sin cerrar (`muestra-6`) | Funcionalidad, estimaciones | 0,5 h tras el tag |
| 3 | Capturas 03–06, 42, 43, 45, 49 y la figura 35 con la versión anterior a `JC-pulido` | Funcionalidad, corrección | 1 h tras el tag |
| 4 | Fechas y contenido de las minutas M-01 y M-02, y devolución del Parcial 1 | Coherencia de iteraciones | 0,3 h de JC |
| 5 | Valor hora y horas reales por integrante sin confirmar | Estimaciones de costo | 0,3 h de JC |
| 6 | Sin patrón estructural en el código (PanelWeb no califica) | Diseño arquitectónico | 3 a 4 h de código tras `muestra-6` (propuesta en PREGUNTAS D) |
| 7 | Auditoría sin cierre de sesión ni valores anteriores; sin resguardo ni restauración | TD, funcionalidad | 4 a 6 h de código (ver DIPLOMA-PENDIENTE) |
| 8 | Declaración del uso de asistentes de IA | Honestidad académica | 0,2 h de JC |
| 9 | Una sola iteración desarrollada a fondo en IS; la segunda (RF-21) vive en TD | Coherencia de iteraciones | 0 h: es la estructura pedida; solo hay que explicarlo en la defensa |
| 10 | Minutas y estudio de usabilidad simulados (aceptado por la cátedra, A-1) | Técnicas de gestión | 0 h; confirmar la aceptación por escrito, 0,1 h de JC |

### Lista para regenerar

Quedan cambios en la fuente (letra de tablas apaisadas) que se ven en la próxima generación. Se regenera una sola vez al cierre, con el candado, y se relee en imagen lo que cambie.

## 12/12: lectura completa de los dos PDF y correcciones

| Defecto | Estado |
|---|---|
| Edge achicaba toda la impresión (0,82) por nombres de código sin cortes: texto a 9 pt y tablas a 7,4 pt | Corregido: 11 pt y 9 pt; figuras a 7,8 pt o más en la medición del PDF |
| Epígrafes y títulos perdían la última letra | Corregido (`.marca` con margen) |
| `<span>` visible en las consideraciones de TD | Corregido |
| Instructivo de IS con pantallas anteriores al rediseño | Corregido: capturas de `docs/capturas/final/` (`muestra-5`) |
| Reporte sin captura | Corregido: pantalla RPT-01; falta la primera página del PDF |
| Tablas que cortaban identificadores (relaciones, estrategias) | Corregido: apaisadas |
| Interesados: tabla y explicación en hojas casi vacías | Mejorado |
| Anexos de TD: Auditoría, Resguardo, Decorator y trazabilidad | Completados como diseño; lo no implementado está marcado |

Pendiente: `muestra-6` (no existe), rama `JC-mejoras` (no existe) y la carpeta de referencia indicada (no está en el equipo).

## 13/12: fase 2 (`muestra-6`)

- `muestra-6` apareció y B3 la verificó (546/546 dos veces, guion de punta a punta). Cifras, objetivos, cronograma, métricas, resumen y conclusiones actualizados en ambos documentos.
- Referencias a anexos en el Trabajo de Diploma corregidas; catálogo de casos de uso y trazabilidad de los 22 requerimientos agregados.
- Los PDF en `docs/documento/salida` son anteriores a estos cambios hasta la próxima generación.

**Lo que falta:** `muestra-7` (auditoría, resguardo y Decorator, de la terminal de código); capturas nuevas de `muestra-6`; primera página del PDF de reportes; datos de JC (sección A de `PREGUNTAS-PARA-JC.md`). La carpeta de referencia indicada no está en el equipo, así que no se contrastó contra ella.

## 13/12, 07:40: relectura de los PDF sobre `muestra-6` (IS 119 páginas, TD 123)

| Defecto | Estado |
|---|---|
| Objetivos y métricas con el estado al 10/12 y «cumple en `muestra-5`» | Corregido |
| Conclusiones decían que las 53 reglas tienen prueba; son 51 | Corregido |
| Glosario sin orden alfabético; falta `muestra-6` en la hoja de seguimiento | Corregido |
| Frases que no correspondían a su lugar (anexo de riesgos, anexo de patrones de TD) | Corregido |
| Nota interna de desarrollo en el diagrama de auditoría | Corregido |
| La tabla «punto de la consigna» de IS y algunas tablas largas siguen en la página siguiente con espacio en blanco | Abierto, estético |
| Capturas de `muestra-5`; falta la primera página del PDF de reportes | Abierto, depende del escritorio de la terminal de código |

Se releyeron las hojas de página de IS completas y las de TD propias; las páginas comunes de TD salen de la misma fuente que las de IS.

## 13/12, tarde: saltos de hoja

- Corregido: `armar.py` achica la figura que no entra en el hueco (hasta un mínimo legible) o adelanta el texto que la
  sigue; las tablas chicas con filas altas pueden partirse; los párrafos que empiezan con un rótulo ya no se atan a la
  hoja siguiente. Tres tablas angostas pasaron a vertical.
- Queda (sin solución sin perder legibilidad): hojas parcialmente en blanco antes de diagramas de hoja entera y de las
  hojas apaisadas (matriz de riesgos, registro de interesados).
- Cuidado: una tabla demasiado ancha hace que Edge achique todo el documento. Comprobar con un histograma que el texto
  siga a 11 pt y las tablas a 9 pt.

## 13/12, fase 3: `muestra-7` incorporada

- Fusionada (`c7b5a89`, 565/565 dos veces). Auditoría, Resguardo y Decorator pasaron a texto definitivo, con sus límites
  declarados. No queda ningún «PENDIENTE CÓDIGO».
- Defectos abiertos del documento: hojas parcialmente en blanco antes de diagramas de hoja entera y de hojas apaisadas;
  las capturas son de `muestra-6` (salvo la de Auditoría, con datos de prueba).
- Falta, depende de JC: los datos de `docs/PREGUNTAS-PARA-JC.md`.
