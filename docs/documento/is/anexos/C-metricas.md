# Anexo C — Métricas

Las métricas de seguimiento del proyecto, con sus cifras tomadas del repositorio y del historial de git, están en el capítulo 5 y se reproducen acá para consulta.

@@incluir comun/05-cronograma.md :: ## Métricas de seguimiento :: :: 0

## Métrica de estimación: puntos de casos de uso

**Método.** Puntos de casos de uso (Karner). Se cuentan los actores y los 21 casos de uso del catálogo del capítulo 10, y el resultado se ajusta con un factor técnico (TCF) y un factor de entorno (ECF).

Tabla: Peso de los actores (UAW)

| Actor | Tipo | Peso |
|---|---|---|
| Visitante, Cliente, Organizador y Administrador | Complejo (persona con interfaz gráfica) | 4 × 3 = 12 |
| Servidor de correo (SMTP) | Medio (sistema por protocolo) | 2 |
| **UAW** | | **14** |

Tabla: Peso de los casos de uso (UUCW)

| Complejidad | Criterio | Casos de uso | Peso |
|---|---|---|---|
| Complejo | Más de 7 transacciones | CU-01 | 1 × 15 = 15 |
| Medio | 4 a 7 transacciones | CU-02, 04, 08, 13, 15, 16, 17, 18, 19 | 9 × 10 = 90 |
| Simple | Hasta 3 transacciones | CU-03, 05, 06, 07, 09, 10, 11, 12, 14, 20, 21 | 11 × 5 = 55 |
| **UUCW** | | 21 | **160** |

Puntos sin ajustar: UUCP = UAW + UUCW = 14 + 160 = **174**.

Las calificaciones de los factores (0 a 5) son una propuesta de esta estimación. [[DATO JC: confirmar los factores del entorno]]

Tabla: Factor de complejidad técnica (TCF)

| Factor | Peso | Valor | Producto |
|---|---|---|---|
| T1 Sistema distribuido | 2 | 0 | 0 |
| T2 Tiempo de respuesta | 1 | 3 | 3 |
| T3 Eficiencia del usuario final | 1 | 4 | 4 |
| T4 Procesamiento complejo | 1 | 3 | 3 |
| T5 Código reutilizable | 1 | 2 | 2 |
| T6 Facilidad de instalación | 0,5 | 2 | 1 |
| T7 Facilidad de uso | 0,5 | 4 | 2 |
| T8 Portabilidad | 2 | 0 | 0 |
| T9 Facilidad de cambio | 1 | 3 | 3 |
| T10 Concurrencia | 1 | 4 | 4 |
| T11 Seguridad | 1 | 4 | 4 |
| T12 Acceso de terceros | 1 | 0 | 0 |
| T13 Capacitación de usuarios | 1 | 0 | 0 |
| **Suma** | | | **26** |

TCF = 0,6 + 0,01 × 26 = **0,86**.

Tabla: Factor de entorno (ECF)

| Factor | Peso | Valor | Producto |
|---|---|---|---|
| E1 Familiaridad con el proceso | 1,5 | 3 | 4,5 |
| E2 Experiencia en la aplicación | 0,5 | 1 | 0,5 |
| E3 Experiencia en orientación a objetos | 1 | 3 | 3 |
| E4 Capacidad del analista líder | 0,5 | 2 | 1 |
| E5 Motivación | 1 | 5 | 5 |
| E6 Estabilidad de los requisitos | 2 | 3 | 6 |
| E7 Personal de tiempo parcial | −1 | 5 | −5 |
| E8 Dificultad del lenguaje | −1 | 2 | −2 |
| **Suma** | | | **13** |

ECF = 1,4 − 0,03 × 13 = **1,01**. Resultado: **UCP = 174 × 0,86 × 1,01 = 151**.

### Estimación de tiempos

**Alcance.** Los 21 casos de uso; no incluye RF-09 ni la documentación.

**Resultado.** Con el factor de Karner de 20 horas por punto: 151 × 20 = **3.020 horas-persona**. Con la variante de Schneider y Winters, que para estos factores de entorno usa 28 horas, serían 4.230.

**Por qué difiere de las 368 horas de la sección 5.2.** Los dos métodos cuentan cosas distintas. Los puntos de casos de uso miden el **tamaño funcional** (actores y transacciones) y lo convierten en horas con una productividad tomada de proyectos industriales, que reparte dentro de cada punto el análisis, el diseño, la construcción, las pruebas, la gestión y la documentación. La escala de la sección 5.2 es **relativa y propia**: ordena el esfuerzo de construcción entre requerimientos y supone 4 horas por punto, un valor que no se calibró con horas registradas porque el equipo no las registró. Dividir 368 horas por 151 puntos da 2,4 horas por punto, contra las 20 de Karner. Como control, entre la primera semana con commits (03/08) y el 13/12 hay 19 semanas: con dos integrantes, 3.020 horas exigirían unas 80 horas semanales cada uno, algo que no es verosímil para dos estudiantes; 368 horas equivalen a unas 10. Por eso el costo se calcula sobre 368 horas y las 3.020 se informan solo como **cota alta**: lo que costaría presupuestar este tamaño funcional con la productividad industrial ($92.110.000 al mismo valor hora). [[DATO JC: confirmar el valor hora y, si se registran, las horas reales]]

Tabla: Los dos métodos frente a frente

| | Escala relativa (sección 5.2) | Puntos de casos de uso |
|---|---|---|
| Qué mide | Esfuerzo de construcción de cada requerimiento | Tamaño funcional del sistema |
| Unidad y conversión | 92 puntos × 4 h | 151 UCP × 20 h |
| Horas | 368 | 3.020 |
| Uso en este documento | Presupuesto y costo | Cota alta |

**Distribución.** La parte de cada iteración es proporcional al peso de sus casos de uso. La iteración 2 de esta tabla reúne todo lo construido después de la primera.

Tabla: Distribución de la estimación por iteración

| Iteración | Fechas | Casos de uso | UUCW | Horas-persona |
|---|---|---|---|---|
| 1 | 08/10 a 19/10/2026 | CU-01 a 08, 10 y 11 | 75 | 1.416 |
| 2 y siguientes | 11/11 a 13/12/2026 | CU-09 y 12 a 21 | 85 | 1.604 |
| **Total** | | 21 | **160** | **3.020** |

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


Cifras finales (13/12): 570 de 570 en dos corridas seguidas sobre un clon limpio de la versión `muestra-8`, commit `f0800eb` (código idéntico a `0ff68df`), tras la verificación independiente del 13/12.
