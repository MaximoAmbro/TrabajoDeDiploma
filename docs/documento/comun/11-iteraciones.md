# Iteraciones del proyecto

El proyecto siguió un proceso **iterativo e incremental**. En cada iteración se analiza, se diseña, se construye y se
prueba un bloque de requerimientos, y se cierra con una versión verificada. Las fechas de la construcción salen del
historial del repositorio.

Tabla: Iteraciones, requerimiento core, objetivos, entregables y criterio de cierre

| It. | Fechas | Requerimiento core | Objetivos | Requerimientos | Entregables | Criterio de cierre (cumplido) |
|---|---|---|---|---|---|---|
| 0 | [[DATO JC: fechas]] | RF-05 (definido) | — | RF-01 a RF-13 (análisis) | Requerimientos, reglas, casos de uso, prototipos y factibilidad económica (documento 2.4) | Aprobación del Trabajo de Campo I |
| **1** | 08/10 a 19/10/2026 | **RF-05, armado de paquetes personalizados** | OE-1, OE-2, OE-3 | RF-01 a RF-08, RF-10 a RF-13 | Base de datos, cuatro capas, compra completa con reserva, pago simulado y QR, fidelización, suscripción, seguro, lista de espera y reportes | Los diez casos de prueba de la lógica de fidelización, correctos (`b262597`) |
| 2 | 11/11 a 17/11/2026 | RF-21, publicación con revisión del primer evento | OE-5 | RF-14 a RF-17, RF-20 a RF-22 | Tres perfiles, solicitud de organizador, revisión del primer evento, verificación del correo, recuperación, auditoría, inactividad, control de ingreso | Batería de 318 ejecuciones correcta (`57512c7`) |
| 3 | 14/11 a 08/12/2026 | — (mejora transversal) | OE-1, OE-4 | RF-18, RF-19, RNF-02, RNF-03 | Rediseño de las pantallas, vistas web, mapa de sectores y portadas; corrección de los defectos de los recorridos | `muestra-5`: 513/513 dos veces y recorrido independiente |
| Cierre | 09/12 a 13/12/2026 | — | OE-6 | Defectos T-182 y siguientes | Versión final del código y este documento | `muestra-6` [[PENDIENTE CÓDIGO: `muestra-6`]] |

**Qué iteración se desarrolla en este documento.** La entrega de Ingeniería de Software desarrolla la **iteración 1**,
cuyo requerimiento core es el **armado de paquetes personalizados (RF-05)**, con la cadena completa de artefactos del
capítulo siguiente. La iteración 2, con su requerimiento core RF-21, se desarrolla en la entrega de Trabajo de Diploma, que incluye también la iteración 1 como base común.
Como el sistema siguió creciendo después de la iteración 1, los artefactos de RF-05 muestran el **código que se entrega**,
no el de octubre. Por ejemplo, la secuencia de reserva incluye el tope por evento de RN-55, que se agregó el 03/12.
