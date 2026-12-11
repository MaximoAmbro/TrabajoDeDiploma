# T-202: CP-357 «Tab repitió un elemento» intermitente (11/12/2026)

**Causa: defecto del arnés, no del producto.** Después de enviar Tab con SendInput, la prueba consultaba de inmediato
qué elemento tenía el foco. WebView2 procesa la tecla en el proceso del navegador y la consulta viaja por otro canal,
sin orden garantizado entre los dos. Si la consulta llegaba antes que la tecla, devolvía el elemento anterior (ya
visitado) y la prueba informaba una repetición que el usuario no ve.

**Evidencia.**
- `traza-falla-catalogo.txt`: paso 6 → índice 61; paso 7, leído enseguida → 61 otra vez; **400 ms después → 74**, el
  siguiente «Ver entradas». El DOM está estable (`n=106` en todos los pasos), el frente es del propio proceso
  (`frente pid = propio`) y `readyState=complete`.
- `captura-falla-catalogo.png`: el foco está bien puesto en el segundo «Ver entradas».
- `carrera-lectura-inmediata.txt`: la lectura inmediata y la de 300 ms difieren en el paso que falló.
- Se descartó que las portadas corrieran los índices: en la base de pruebas no hay imágenes (`imgs=0`).

**Tasas.** «Aislada» es una prueba sola por cada corrida de vstest.

| Corrida | Antes | Después |
|---|---|---|
| CP-357 aislada, candidato `4b8c092` | 0/30 y 0/60 con diagnóstico | ver más abajo |
| CP-357 aislada, `muestra-5` con el arnés de foco actual | **1/30** (mismo síntoma: ya existía) | — |
| CP-420 aislada, candidato / `muestra-5` | 0/30 / 0/30 | ver más abajo |
| CP-357 con la CPU cargada al 100 % (10 corridas) | catálogo 1, frmRegistrarLocal «Tab repitió el control» 1 | **0 repeticiones de Tab** |
| Batería completa sobre `4b8c092` | CP-357 falló en 2 de 4 | ver más abajo |

Con la CPU al 100 % aparecen además «La interfaz no terminó en 120 s», con y sin el arreglo, y una vez «Enter no disparó
el botón principal» con el arreglo. Son efecto de la carga artificial y no aparecieron en ninguna batería real.

`muestra5-arnes-viejo-primer-plano-ajeno.txt`: con el arnés de `muestra-5` lanzado desde un proceso de fondo, las 30
corridas fallan con «Primer plano ajeno» sin enviar entrada. Por eso la comparación usa el arnés de foco actual.

**Arreglo** (`Pruebas/PruebasInteraccionPantallas.cs`, `VerificarFocoNativo`): después de cada Tab, el arnés espera hasta
3 s a que el foco cambie de lugar (control nativo o elemento del documento). Después aplica **la misma comprobación de
siempre**. Si el foco no se mueve o vuelve a un elemento ya visitado, la prueba falla igual.

**Sabotaje** (clon descartable `C:\EA\vs`, con el arreglo): `catalogo.js` alterado a propósito.
- A: Tab desde «Más filtros y orden» vuelve a «Todas» (`sabotaje-A-vuelve-a-visitado.log`).
- B: Tab desde «Más filtros y orden» no mueve el foco (`sabotaje-B-foco-trabado.log`).
- En los dos casos CP-357 **falla** con «Tab repitió un elemento del documento antes de volver al origen».

CP-420 falló una sola vez en batería (Sesión A, 10/12), con «El documento no tomó el primer plano», sin enviar entrada,
mientras otra terminal tenía el frente: es la condición de foco legítima, no un defecto.

## Confirmación (11/12)

- `8648c72` (clon limpio `C:\EA\vb4`):
  - CP-357 aislada: **50/50** (`confirmacion-357-x50.txt`).
  - CP-420 aislada: **30/30** (`confirmacion-420-x30.txt`).
  - Batería 1: **537/537**.
  - Batería 2: 536/537. CP-408 falló con `ObjectDisposedException` dentro de `TraerAlFrente`, una reentrada del
    temporizador de la prueba: **T-203**.
- **T-203** (`55b4c1d`): un tick no corre mientras otro está en curso.
  - CP-408 aislada: 8/8.
  - Con una ventana que retiene el frente cada 10 ms: 3/3 fallan con «Primer plano ajeno» y la ventana no recibe
    ninguna entrada (`t203-*`).
- **`55b4c1d`: batería 1 537/537 (05:22–05:30) y batería 2 537/537 (05:30–05:39), seguidas**, con las terminales y
  la aplicación de Claude minimizadas (`bat-55b4c1d-B*.log`).
