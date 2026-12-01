# Capítulo de pruebas: cifras y clasificación de fallas

**Notas.** Complementa «Metodología de verificación» (`docs/METODOLOGIA-VERIFICACION.md`), que explica cobertura y
mutación. **Aquel texto dice 214 casos y 360 ejecuciones, sobre `2db272e`: es viejo.** Las cifras de acá son las del 30/11 y
se vuelven a mirar sobre el código congelado. Fuentes: `docs/04-casos-prueba.md`,
`docs/verificaciones/verificacion-2026-11-30/bateria-head.log` y `once-145a502.log`.

| Corrida (clon limpio, Claude Code) | Commit | Resultado |
|---|---|---|
| 27/11 | `ed23ac0` (`muestra-1`) | 379 de 379 |
| 30/11, 00:40 | `145a502` | las 15 ejecuciones de los 11 casos en duda: 11 fallan y 4 pasan |
| 30/11, madrugada | `b01c347` (código `f066baa`) | 397 de 398; falla CP-357 |
| 30/11, 11:37 | `f73472b` | 403 de 403 |
| 30/11, 20:30 | `6261e43` | 407 de 407 |
| 01/12, 02:15 | `7cc5c99` (`muestra-2`) | 414 de 414 |
| Código congelado | [[DATO: commit]] | [[DATO: N de N]] |

## Texto para el documento

### Resultados de las pruebas

**Pruebas automáticas.** La batería tiene [[DATO: casos; contar sobre el código congelado]] casos de prueba, que suman [[DATO:
ejecuciones; 414 el 01/12, `muestra-2`]] ejecuciones, porque algunos se repiten con datos o pantallas distintos. Son pruebas de
integración: trabajan sobre una base SQL Server que se crea de cero en cada corrida, y las de interfaz abren los
formularios reales. La última corrida, sobre el código que se entrega ([[DATO: commit]]), dio [[DATO: N de N]].

**La corrida se hace desde un clon limpio.** Antes se corría sobre la carpeta de trabajo, que podía tener cambios sin
guardar. El 29/11 la misma batería que pasaba en esa carpeta dio once fallas en una copia nueva del repositorio. Desde
entonces una corrida cuenta solo si se hace sobre un clon del commit que se entrega.

**Pruebas manuales.** Fueron 129, repartidas entre los dos integrantes. Las 65 de Juan Cruz Riggio se ejecutaron el
03/11/2026 sobre la aplicación real, salvo dos que necesitan un celular. [[DATO: estado de las 64 de Máximo Ambrosino y de
los dos escaneos]]

**Verificación sobre el ejecutable.** Además de la batería, cada versión candidata se recorrió sobre el programa
compilado, con clics y teclas reales, a 1200 × 760 y 96 puntos por pulgada, y se contrastó con la base de datos.

### Cómo se clasificaron las fallas

Una prueba que falla no siempre señala un defecto del programa. Las once ejecuciones que fallaron se repitieron una por
una sobre el mismo commit, y cada una se clasificó según su causa, no según su mensaje:

| Clase | Casos | Causa | Corrección |
|---|---|---|---|
| **Defecto del producto** | CP-74 (dos ejecuciones) y CP-82 | Con la pantalla nueva, el Organizador no podía agregar el primer sector: el botón al que llamaba estaba oculto. Las pruebas, además, buscaban ese botón | El programa y las pruebas |
| **Defecto del producto** | CP-385 | Dos ventanas pasaban el alto máximo de 790 píxeles (RNF-03) | El programa |
| **Defecto del producto** | CP-359 | Sin las bibliotecas de WebView2, al cerrar una vista se cargaba la que faltaba | El programa |
| **Prueba frágil** | CP-160 y CP-188 | Exigían una medida interna y un texto que habían cambiado. El comportamiento era correcto, y se comprobó midiendo la pantalla | La prueba |
| **Datos de prueba** | CP-391, CP-392, CP-393 y CP-371 | Un caso dejaba un local sin borrar, y la limpieza de los siguientes fallaba | La prueba |

Las once pasan en la versión siguiente. Ninguna se resolvió quitando la comprobación. La falla que quedó esa madrugada, CP-357, era
una carrera entre la prueba y la carga más rápida de las vistas, y se corrigió haciendo que la prueba espere.

**Severidad.** Cada defecto tiene un ticket y una prioridad:
- **P0:** impide un recorrido principal. No se entrega con uno abierto.
- **P1:** impide o confunde una tarea.
- **P2:** se ve mal o incomoda, y hay otro camino.
- **P3:** detalle.

**Lo que las pruebas automáticas no vieron.** El 30/11, con la batería en 397 de 398, el recorrido manual encontró un
defecto P0: en «Eventos del local» los botones se veían y no respondían. Las pruebas comprobaban que el botón
estuviera, pero no lo usaban. Se corrigió, y CP-395 ahora toca cada botón y
mira su efecto. En la ronda siguiente, con 403 de 403, el recorrido volvió a encontrar lo que la batería no veía: al
cancelar el pago, la pantalla decía que liberaba la reserva y la base la conservaba. Se corrigió, y las pruebas nuevas usan el
teclado real o consultan la base. Para comprobar que servían, se corrieron también sobre la versión con los defectos: las diez fallaron. Aun así, el recorrido
siguiente encontró que desde las tarjetas no se llegaba a la lista de espera de un evento agotado. También se corrigió y se volvió a comprobar en la aplicación antes de congelar el código. Por
eso se conservan las dos verificaciones.
