# Cronograma, esfuerzo, costos y seguimiento

## Cronograma de hitos

El proyecto se desarrolló en iteraciones incrementales. En cada una se analizó, se diseñó, se construyó y se probó un
bloque de requerimientos. Las fechas de construcción salen del historial del repositorio: commits y etiquetas `muestra-N`,
que congelan una versión verificada. Las fechas anteriores al repositorio las aporta el equipo.

Tabla: Hitos del proyecto con sus fechas y su evidencia

| Hito | Fecha | Entregables | Evidencia |
|---|---|---|---|
| H-01 Análisis y Trabajo de Campo I | [[DATO JC: fechas]] | Requerimientos RF-01 a RF-13, reglas, casos de uso, prototipos, factibilidad económica | Documento versión 2.4 |
| H-02 Parcial 1 | [[DATO JC: fecha]] | [[DATO JC: contenido y devolución]] | — |
| H-03 Inicio del repositorio | 03/08/2026 | Solución con las capas vacías | Primer commit |
| H-04 Parcial 2 | 27/10/2026 | Diagramas de diseño y patrones propuestos | Entregable del parcial (ver la hoja de seguimiento) |
| H-05 Iteración 1: núcleo de compra | 08/10 a 19/10/2026 | Secciones 1 a 10: esquema y semilla, usuarios, eventos, armado de paquetes, fidelización, reserva y pago, ticket con QR, suscripción, seguro, lista de espera, reportes; diez casos de prueba | Historial del repositorio |
| H-06 Iteración 2: seguridad y tres perfiles | 11/11 a 17/11/2026 | RF-14 a RF-22: verificación del correo, recuperación, auditoría, inactividad, control de ingreso, organizador y revisión del primer evento | Historial del repositorio |
| H-07 Iteración 3: interfaz y vistas web | 14/11 a 08/12/2026 | Rediseño de las pantallas, mapa de sectores, portadas, vistas web locales | Historial del repositorio |
| H-08 Versiones verificadas | 27/11, 01/12, 03/12, 06/12, 08/12, 13/12 y 14/12/2026 | `muestra-1` a `muestra-9`: código congelado, batería completa y verificación independiente | Etiquetas del repositorio |
| H-09 Versión final del código | 13/12 | Últimas correcciones de pantalla y batería final | Etiqueta `muestra-8` |
| H-10 Documento final | 13/12/2026 | Este documento | Rama de documentación |
| H-11 Entrega y exposición de Ingeniería de Software | 15/12/2026, 8:00 | PDF y exposición | — |

## Estimación del esfuerzo

La estimación se hizo con una escala relativa de puntos por requerimiento, **4 horas por punto**, en la priorización
MoSCoW del capítulo de requerimientos. El Anexo C (Métricas) la contrasta con un conteo por **puntos de casos de uso** (151 puntos, 3.020 horas con el factor de Karner). Las dos cifras se muestran porque miden cosas distintas: **368 horas** es la escala de construcción del equipo, sobre la que se calcula el costo; **3.020 horas** es lo que un proyecto industrial promedio destinaría al mismo tamaño funcional, y se toma como cota alta. Ninguna es un registro de horas trabajadas.
Lo construido después de la estimación (RF-14 a RF-22 y el rediseño de la interfaz) **no se estimó: se midió** por el
volumen de código y de pruebas que agregó, con la misma relación de líneas por punto que tienen los requerimientos
estimados.

Tabla: Esfuerzo estimado y medido, en horas-persona

| Trabajo | Requerimientos | Puntos | Horas | Origen |
|---|---|---|---|---|
| Iteración 1: entradas, paquetes, compra y gestión de eventos | RF-01 a RF-05, RF-07, RF-12 | 41 | 164 | Estimado |
| Iteración 1: pago, descuento y suscripciones | RF-06, RF-08, RF-13 | 18 | 72 | Estimado |
| Iteración 1: reportes y lista de espera | RF-10, RF-11 | 11 | 44 | Estimado |
| **Construido de lo estimado** | | **70** | **280** | |
| Iteración 2: seguridad y tres perfiles | RF-14 a RF-22 | 13 | 52 | Medido |
| Iteración 3: rediseño de la interfaz | RNF-02, RNF-03 | 8 | 32 | Medido |
| Revisión de pertenencia de los datos | RN-41, RN-49 | 1 | 4 | Medido |
| **Alcance construido** | | **92** | **368** | |
| RF-09, estimado y no construido | RF-09 | 8 | 32 | Estimado |

**Horas reales.** El equipo no registró horas por tarea. [[DATO JC: horas reales aproximadas por integrante, si se
quieren declarar]]. Como medida objetiva de la actividad, la tabla siguiente muestra los commits por semana.

Tabla: Actividad del repositorio por semana (commits)

| Semana | 03/08 | 05/10 | 12/10 | 19/10 | 02/11 | 09/11 | 16/11 | 23/11 | 30/11 | 07/12 |
|---|---|---|---|---|---|---|---|---|---|---|
| Commits | 3 | 3 | 15 | 7 | 44 | 17 | 101 | 154 | 173 | 112 (al 13/12) |

## Estimación de costos

**Supuesto: valor hora V = $30.500** [[DATO JC: confirmar el valor hora]]. Corresponde al rol «Analista Programador»,
nivel junior, de la Resolución N.º 123 del Colegio de Ingenieros Especialistas de la Provincia de Santa Fe, vigente desde
el 01/11/2026. Se toma el nivel junior porque el equipo son dos estudiantes. Todos los importes son horas × V: si V
cambia, basta con repetir la multiplicación.

Tabla: Costo del desarrollo

| Concepto | Horas | Costo (horas × V) |
|---|---|---|
| Construido de lo estimado | 280 | $8.540.000 |
| Ampliación medida (iteraciones 2 y 3 y revisión de pertenencia) | 88 | $2.684.000 |
| **Alcance construido** | **368** | **$11.224.000** |
| RF-09, estimado y no construido | 32 | $976.000 |
| **Total con RF-09** | **400** | **$12.200.000** |

No hay costo de licencias. Visual Studio Community, SQL Server Express, PlantUML y el componente WebView2 son gratuitos,
y los equipos son de los integrantes. **Sensibilidad:** con V ±25 %, el alcance construido cuesta entre $8.418.000 y
$14.030.000. La factibilidad económica del negocio está en el capítulo de requerimientos.

## Métricas de seguimiento

Son las métricas con las que el equipo siguió el avance. Los valores salen del repositorio: commits, etiquetas, la
batería de pruebas y el registro de defectos.

Tabla: Métricas de seguimiento con sus valores reales

| Métrica | Definición | Umbral | 19/10 (it. 1) | 17/11 (it. 2) | 01/12 | 08/12 | 13/12 |
|---|---|---|---|---|---|---|---|
| Ejecuciones de la batería | Casos automatizados ejecutados en una corrida | Crece en cada iteración | 10 casos | 318 | 414 | 513 | 570 (`muestra-8`, 13/12) |
| Resultado de la batería | Correctas sobre ejecutadas, dos corridas seguidas | 100 % | 100 % | 100 % | 100 % | 100 % ×2 | 100 % ×2 |
| Cobertura de reglas | Reglas vigentes con al menos un caso | ≥ 95 % (OE-6) | — | — | — | 96,2 % | 96,2 % |
| Defectos registrados | Tickets T-xxx registrados desde el 24/11 | — | — | — | — | — | 223 registrados, 138 marcados como cerrados, hechos o resueltos (13/12) |
| Defectos bloqueantes abiertos | Tickets P0 o P1 sin cerrar | 0 para congelar | — | — | 0 | 0 | 0 en `muestra-8` (13/12) |
| Pruebas de mutación | Mutantes que la batería detecta | ≥ 90 % | — | 73 de 77 (94,8 %), el 16/11 | — | — | — |
| Líneas de código | C# sin archivos generados, más HTML de las vistas web | — | — | — | — | — | 19.330 de producto; 15.250 de pruebas; 5.027 de vistas web (medido el 10/12) |

Las columnas 01/12 y 08/12 corresponden a `muestra-2` y `muestra-5`. Las celdas con «—» no se midieron en esa fecha. Los valores intermedios de la batería están en el Anexo E.

Tabla: Evolución de la batería por versión

| Versión | Fecha | Casos | Resultado |
|---|---|---|---|
| Iteración 1 | 19/10 | 10 | 100 % |
| Iteración 2 | 17/11 | 318 | 100 % |
| `muestra-2` | 01/12 | 414 | 100 % en dos corridas |
| `muestra-5` | 08/12 | 513 | 100 % en dos corridas |
| `muestra-6` | 13/12 | 546 | 100 % en dos corridas |
| `muestra-7` | 13/12 | 565 | 100 % en dos corridas |
| `muestra-8` (versión final del código) | 13/12 | **570** | 100 % en dos corridas |
| `muestra-9` (demostración; mismo código) | 14/12 | 570 | 100 % en una corrida |

Los registros de las dos corridas de 570 están en `docs/verificaciones/b3/final/`. `muestra-9` es la versión de la demostración: tiene el mismo código que `muestra-8` y otra corrida completa de 570 (`docs/verificaciones/b3/final2/`).
