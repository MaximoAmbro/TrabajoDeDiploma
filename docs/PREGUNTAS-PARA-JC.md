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
| C-2 | Las capturas de `docs/capturas/final/` son de `muestra-5` y `muestra-6` (detalle en `LISTA-FINAL-PARA-JC.md`); de las pantallas nuevas de `muestra-7` solo hay la de Auditoría, con datos de prueba | El documento lo declara. `registro.txt` de las capturas quedó con el commit anterior |
| C-5 | `docs/capturas/final/revision.png` (commit `cf0d939`) muestra «Crear administrador», no la revisión de eventos | El documento usa la toma anterior, copiada en `docs/documento/img/` |
| C-4 | La matriz `docs/MATRIZ-TRAZABILIDAD.md` dice 513 de `muestra-5` | El documento usa 565 sobre `muestra-7` |

X-1 y X-2 quedaron resueltas en `muestra-7`: Decorator (`EnviadorConRegistro`), auditoría con valores anterior y nuevo y resguardo.

## E. Marcadores visibles en el documento (generado el 13/12, sobre `muestra-7`)

Además, en la portada y el encabezado (`armar.py`, `DATOS`): comisión, turno, año, legajos y fecha de entrega (D-1 a D-5).

| Archivo:línea | Marcador |
|---|---|
| `cierre/bibliografia.md:14` | DATO JC: fecha de consulta de cada fuente en línea, si la cátedra la pide |
| `cierre/conclusiones.md:7` | DATO JC: confirmar el valor hora y las horas reales de cada integrante |
| `cierre/consideraciones.md:22` | DATO JC: cómo se declara el uso de asistentes de IA en la construcción y en la documentación |
| `cierre/seguimiento.md:3` | DATO JC: nombres y legajos de cada integrante |
| `is/anexos/C-metricas.md` | DATO JC: confirmar los factores del entorno |
| `cierre/seguimiento.md:28` | DATO JC: confirmar con la cátedra si la hoja de seguimiento se espera con una fila por clase o por entrega, y el aporte de cada integrante |
| `comun/01-identificacion.md:40` | DATO JC: período del análisis |
| `comun/05-cronograma.md:13` | DATO JC: fechas |
| `comun/05-cronograma.md:14` | DATO JC: fecha |
| `comun/05-cronograma.md:14` | DATO JC: contenido y devolución |
| `comun/05-cronograma.md:58` | DATO JC: confirmar el valor hora |
| `comun/08-restricciones-riesgos.md:45` | DATO JC: resultado |
| `comun/09-minutas-prototipos.md:7` | DATO JC: confirmar si fue real y su fecha |
| `comun/09-minutas-prototipos.md:14` | DATO JC: fecha |
| `comun/09-minutas-prototipos.md:25` | DATO JC: fecha |
| `comun/09-minutas-prototipos.md:30` | DATO JC: devolución del Parcial 1 |
| `comun/11-iteraciones.md:11` | DATO JC: fechas |
| `is/anexos/I-verificacion.md:44` | DATO JC: devolución del Parcial 1 |
