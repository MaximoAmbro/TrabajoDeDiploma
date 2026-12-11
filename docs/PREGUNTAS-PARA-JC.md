# Preguntas y datos pendientes para JC

Lista única del documento nuevo (`docs/documento/`). Cada dato aparece en el PDF como marcador amarillo «[[DATO JC: …]]»;
al contestarlo, se completa en el lugar indicado y se tacha acá. Claude Code (terminal de documentación), 10/12/2026.

## A. Datos (se completan sin cambiar nada más)

| # | Dato | Dónde va | Notas |
|---|---|---|---|
| D-1 | Comisión | Portada y encabezado (`armar.py`, `DATOS`) | Un archivo de Máximo sugiere «5TN»: confirmar |
| D-2 | Turno | Portada y encabezado | |
| D-3 | Año de cursada | Portada y encabezado | |
| D-4 | Legajos de Máximo y de JC | Portada y encabezado | |
| D-5 | Fecha de entrega que va en la portada | Portada | ¿15/12/2026? |
| D-6 | Período del análisis (Trabajo de Campo I) | 1.4 Descripción; hitos H-01 e iteración 0 | El documento 2.4 dice 2025; el 24/11 se decidió pasar los años a 2026. ¿Qué fechas son las reales? |
| D-7 | Fecha y contenido del Parcial 1, y su **devolución** | Hito H-02, minuta M-02, hoja de seguimiento | Sin la devolución, la comprobación de coherencia n.º 10 queda bloqueada |
| D-8 | Fechas de las minutas M-01 y M-02, y si M-02 fue una reunión real con la cátedra | 9.1 | M-01, M-03 y M-04 están rotuladas como simuladas |
| D-9 | Valor hora: ¿se mantiene $30.500 (Resolución 123, analista programador junior)? | 5.3 y resumen ejecutivo | Si cambia, se recalculan los importes |
| D-10 | Horas reales aproximadas por integrante, si se quieren declarar | 5.2 | Hoy se muestran commits por semana |
| D-11 | Qué hizo cada integrante y cómo se declara el uso de herramientas de IA | Consideraciones (A-7) | |
| D-12 | Resultado de la prueba manual al 150 % | Riesgo R-09 | |
| D-13 | Duración de la exposición y si hay preguntas | Guion de la exposición (fuera del PDF) | |

## B. Decisiones (cambian el contenido)

| # | Decisión | Opciones | Recomendación |
|---|---|---|---|
| X-1 | **Patrón estructural GoF.** El código tiene Singleton (creacional) y Strategy (comportamiento), pero ningún estructural genuino documentado. `PanelWeb` envuelve a `PanelWebMotor` (WebView2) y cae a Windows Forms: se evalúa en el lote 3 si cumple con honestidad el rol de Proxy, Facade o Adapter | (a) Si califica, se documenta. (b) Si no, la terminal de código hace un refactor mínimo **después de etiquetar `muestra-6`**: por ejemplo, un adaptador explícito entre `IEnviadorCodigos` y el cliente SMTP, o una fachada de compra. (c) Si no, se declara en el documento que falta | Primero (a); si no alcanza, (c) para Ingeniería de Software y (b) para Diploma |
| X-2 | **Auditoría** (anexo de Diploma): hoy no registra el cierre de sesión ni los valores anteriores de cada cambio | (a) La terminal de código lo agrega con prueba en rojo, después de `muestra-6`. (b) Se declara como limitación y se documenta como diseño | Decide JC; para Ingeniería de Software alcanza con (b) |
| X-3 | Requerimiento core del Trabajo de Diploma | (a) RF-21, publicación con revisión del primer evento (estados `Borrador`, `EnRevision`, `Publicado`, `Suspendido`). (b) RF-20, solicitud para ser organizador | (a): tiene ciclo de vida y reglas propias |
| X-4 | ¿Se entregó al docente el Parcial 2 del 27/10 (Composite `GestorPermisos`, Strategy `ServicioFidelizacion`)? | Si se entregó, la hoja de seguimiento explica por qué el diseño final no los tiene | La entrada va igual (checklist 10) |
| X-5 | Si `muestra-6` no está el sábado 12/12, ¿se cierran las cifras con `muestra-5` y se declara? | Sí / no | Sí |
| X-6 | ¿El correo real por SMTP queda como modo de la demostración o solo como opción? | Afecta el riesgo R-03 y la aclaración A-2 | Simulado por defecto y real como opción |

**Respuestas de JC del 10/12 (noche):** X-1, se verifica con criterio estricto en el lote 3; si `PanelWeb` no cumple, se declara
faltante y se pide un cambio mínimo a la terminal de código después de `muestra-6`, en una rama aparte. X-2, Ingeniería de
Software documenta solo lo que existe; lo faltante va como «[[PENDIENTE CÓDIGO]]» en el PDF de Diploma. X-3, confirmado RF-21
(publicación con revisión del primer evento). X-4, sin confirmar: la hoja de seguimiento registra la corrección sin afirmar
si se entregó. X-5, marcadores «[[CIFRA: batería]]» hasta `muestra-6`; sin la etiqueta el sábado 12/12 a mediodía, se cierra
con `muestra-5` y se declara. X-6 sigue abierta.

## C. Para la terminal de código (no las resuelve la documentación)

| # | Qué | Por qué |
|---|---|---|
| C-1 (resuelta: RN-43 ya corregida en la rama JC, `docs/CAMBIOS-PARA-DOCUMENTACION.md`) | `docs/02-reglas-negocio.md`, RN-43: dice «la entrega usa la bandeja simulada del sistema». Desde T-199 (`647da99`) puede ser correo real | El documento incluye las reglas desde ese archivo (fuente única). Hasta que se corrija, la aclaración A-2 lo explica |
| C-2 | Capturas 03 a 06 (alta y recuperación) cambian de texto en modo correo real; 42, 43, 45 y 49 se rehacen con `muestra-6` | Están marcadas «[[PENDIENTE CÓDIGO]]» en 9.2 |
| C-3 | Cifras finales de la batería sobre `muestra-6` | Resumen ejecutivo, CG-02, métricas y OE-6 |


## D. Patrón estructural: propuesta mínima (lote 3, 11/12)

`PanelWeb` se evaluó con criterio estricto y **no se documenta como patrón**: envuelve un solo `PanelWebMotor`, lo alcanza por reflexión y no comparte una interfaz declarada. El anexo F declara que no hay patrón estructural. Si la cátedra exige uno, el cambio mínimo y real, **solo después de etiquetar `muestra-6` y en una rama aparte**, a cargo de la terminal de código: extraer una interfaz `IVistaWeb` (Cargar, Actualizar, CapturarAsync, eventos) que implementen `PanelWebMotor` y `PanelWeb`, de modo que `PanelWeb` sea un Proxy virtual explícito del motor, sin reflexión. Se agrega una prueba que falle sin el cambio. Sin ese cambio, la declaración honesta del anexo F alcanza para Ingeniería de Software (un patrón implementado, y hay dos).


## E. Marcadores visibles en el documento (generado el 11/12, tarde)

Total en las fuentes (los capítulos compartidos cuentan una vez): DATO JC 21, PENDIENTE CÓDIGO 17, CIFRA 12. Se resuelven con el dato de JC o con `muestra-6`.

| Tipo | Archivo | Qué falta |
|---|---|---|
| DATO JC | `documento/cierre/bibliografia.md` | fecha de consulta de cada fuente en línea, si la cátedra la pide |
| CIFRA | `documento/cierre/conclusiones.md` | batería final sobre `muestra-6` |
| DATO JC | `documento/cierre/conclusiones.md` | confirmar el valor hora y las horas reales de cada integrante |
| CIFRA | `documento/cierre/consideraciones.md` | tickets abiertos sobre `muestra-6` |
| DATO JC | `documento/cierre/consideraciones.md` | cómo se declara el uso de asistentes de IA en la construcción y en la documentación |
| DATO JC | `documento/cierre/seguimiento.md` | nombres y legajos de cada integrante |
| DATO JC | `documento/cierre/seguimiento.md` | confirmar con la cátedra si la hoja de seguimiento se espera con una fila por clase o por entrega, y el aporte de cada integrante |
| DATO JC | `documento/comun/01-identificacion.md` | período del análisis |
| DATO JC | `documento/comun/05-cronograma.md` | fechas |
| DATO JC | `documento/comun/05-cronograma.md` | fecha |
| DATO JC | `documento/comun/05-cronograma.md` | contenido y devolución |
| PENDIENTE CÓDIGO | `documento/comun/05-cronograma.md` | `muestra-6` |
| DATO JC | `documento/comun/05-cronograma.md` | horas reales aproximadas por integrante, si se quieren declarar |
| DATO JC | `documento/comun/05-cronograma.md` | confirmar el valor hora |
| CIFRA | `documento/comun/05-cronograma.md` | batería |
| CIFRA | `documento/comun/05-cronograma.md` | tickets sobre `muestra-6` |
| CIFRA | `documento/comun/05-cronograma.md` | batería |
| PENDIENTE CÓDIGO | `documento/comun/06-aceptacion.md` | `muestra-6` |
| DATO JC | `documento/comun/08-restricciones-riesgos.md` | resultado |
| DATO JC | `documento/comun/09-minutas-prototipos.md` | confirmar si fue real y su fecha |
| DATO JC | `documento/comun/09-minutas-prototipos.md` | fecha |
| DATO JC | `documento/comun/09-minutas-prototipos.md` | fecha |
| DATO JC | `documento/comun/09-minutas-prototipos.md` | devolución del Parcial 1 |
| PENDIENTE CÓDIGO | `documento/comun/09-minutas-prototipos.md` | 03 a 06 cambian con el correo real |
| PENDIENTE CÓDIGO | `documento/comun/09-minutas-prototipos.md` | N1 y el catálogo se rehacen con `muestra-6`: la base de demostración trae más eventos |
| PENDIENTE CÓDIGO | `documento/comun/09-minutas-prototipos.md` | 42 y 43 se rehacen con `muestra-6` |
| PENDIENTE CÓDIGO | `documento/comun/09-minutas-prototipos.md` | 45 se rehace con `muestra-6` |
| PENDIENTE CÓDIGO | `documento/comun/09-minutas-prototipos.md` | 49 se rehace con `muestra-6` |
| DATO JC | `documento/comun/11-iteraciones.md` | fechas |
| PENDIENTE CÓDIGO | `documento/comun/11-iteraciones.md` | `muestra-6` |
| PENDIENTE CÓDIGO | `documento/comun/12-iteracion-core.md` | muestra-6. Si cambian las capturas 42, 43, 45 o 49, se reemplazan las de esta sección |
| CIFRA | `documento/is/01-resumen.md` | batería sobre `muestra-6`; última medida 537 de 537 sobre el candidato `4b8c092` (10/12), segunda corrida pendiente; si el sábado 12/12 a mediodía no existe `muestra-6`, se cierra con 513 de 513 de `muestra-5` y se declara en las aclaraciones |
| DATO JC | `documento/is/01-resumen.md` | confirmar |
| CIFRA | `documento/is/anexos/C-metricas.md` | batería |
| CIFRA | `documento/is/anexos/E-pruebas.md` | batería |
| CIFRA | `documento/is/anexos/E-pruebas.md` | estado de T-204 sobre `muestra-6` |
| PENDIENTE CÓDIGO | `documento/is/anexos/G-reporte.md` | muestra-6. Incluir una captura del reporte y la primera página del PDF generado |
| PENDIENTE CÓDIGO | `documento/is/anexos/H-instructivo.md` | muestra-6. Si cambian las capturas 42, 43, 45 o 49, se reemplazan las figuras de este instructivo |
| DATO JC | `documento/is/anexos/I-verificacion.md` | devolución del Parcial 1 |
| CIFRA | `documento/is/anexos/J-trazabilidad.md` | cobertura de reglas sobre `muestra-6`; 96,2 % al 08/12 |
| CIFRA | `documento/td/01-resumen.md` | batería |
| PENDIENTE CÓDIGO | `documento/td/13-iteracion-2.md` | muestra-6. Si cambian las capturas de estas pantallas, se reemplazan |
| PENDIENTE CÓDIGO | `documento/td/anexos/A-auditoria.md` | ticket a abrir por la terminal de código |
| PENDIENTE CÓDIGO | `documento/td/anexos/A-auditoria.md` | ticket a abrir por la terminal de código |
| PENDIENTE CÓDIGO | `documento/td/anexos/B-resguardo.md` | el sistema no trae hoy ninguna herramienta de resguardo ni de restauración. Todo este anexo es diseño; ningún ticket lo cubre todavía y la terminal de código decide si se implementa |
| DATO JC | `documento/td/anexos/B-resguardo.md` | nombre del rol responsable |
| DATO JC | `documento/td/anexos/B-resguardo.md` | confirmar la retención |
| PENDIENTE CÓDIGO | `documento/td/anexos/B-resguardo.md` | la prueba y el procedimiento automatizado no existen todavía |
| CIFRA | `documento/td/conclusiones.md` | batería final sobre `muestra-6` |
| PENDIENTE CÓDIGO | `documento/td/consideraciones.md` |  |
