# Carga de las vistas web: banco de pruebas de WebView2 (T-76)

Claude Code, 30/11/2026, entre las 00:20 y las 00:46, sin JC. Banco independiente en
`tools/CargaWebView2/`: un programa mínimo que aloja WebView2 con las páginas del clon limpio de `145a502`
(`C:\EAase\Visualin\Debug\Web`). No toca `Visual/`.

## Conclusión

**Los ~2 s salen de dos cosas juntas: un host `.local` y la verificación de reputación (SmartScreen).** Quitar
cualquiera de las dos los elimina. Que sea la búsqueda del nombre por multidifusión (mDNS), con un vencimiento
de 2 s, es una inferencia: el banco mide el efecto, no la red. Con cualquier host reservado que no sea
`.local` la navegación baja de **2039 ms a 70 ms**. Apagar la verificación de reputación con `.local`
da lo mismo (67 ms).

**El negro es aparte:** es el `#121212` del fondo oscuro de Chromium, que sigue el tema de Windows.
Se ve mientras la página no llegó. Con `PreferredColorScheme = Light` no aparece en ninguna carga.

**Combinación ganadora:** host `appassets.example` + `IsReputationCheckingRequired = false` + esquema claro
+ un entorno compartido + los paneles reutilizados (uno en espera).

- **Codex ya hizo lo del host,** en `1149744`. El resto no está en el HEAD.
- **Los argumentos `--no-proxy-server`, `--disable-background-networking` y `--disable-component-update` no
  cambian nada** (2036 a 2042 ms con cada uno por separado).

## ¿El banco reproduce el problema real?

Sí. `errores.log`, etapa «navegacion» de la aplicación:

| Cuándo | Código | n | Mediana | Mínimo | Máximo |
|---|---|---|---|---|---|
| 27/11, 19 h | `.local` | 230 | **2042 ms** | 2016 | 2854 |
| 29/11, 23 h | mezcla, sobre todo después de `1149744` | 123 | **58 ms** | 15 | 2100 |
| 30/11, 00 h | pruebas del clon `145a502` | 6 | **2036 ms** | 192 | 2072 |

El banco da 2039 ms en `a2` (lo que hace Visual en `145a502`). En el primer renglón del brief, «un
entorno por panel y `file://`», Visual **no** está: en `145a502` ya usa un entorno compartido y un host
virtual. `a1` es esa variante y `a2` es la real.

## Cómo se midió

- 1920 × 1080, 96 DPI, WebView2 Runtime 158.0.4370.45, tema oscuro de Windows, antivirus activo.
- **Frío:** proceso y carpeta de datos nuevos, 10 veces (11 con la primera del grupo tibio). **Tibio:** los
  10 paneles siguientes del mismo proceso, uno por vez, liberando el anterior.
- Página: `acceso.html`. Se fotografía la ventana cada ~15 ms y se compara con el último fotograma.
- **Primer pintado correcto:** primer fotograma con menos del 1 % de píxeles distintos del final.
  **Negro:** más del 10 % de la ventana con RGB < 30. Datos: `carga-webview2/banco.csv`.

## Tabla

| Variante | Estado | n | Crear el control (ms) | Navegación (ms): mediana (mín–máx) | Hasta NavigationCompleted (ms) | Primer pintado correcto (ms) | Cargas con negro | Color mientras carga |
|---|---|---|---|---|---|---|---|---|
| `a1-archivo-entorno-por-panel` | frío | 11 | 217 | **229** (222–250) | 444 | 557 | 11 de 11 | `#F4F5F7` |
| `a1-archivo-entorno-por-panel` | tibio | 10 | 176 | **268** (238–287) | 447 | 557 | 10 de 10 | `#F4F5F7` |
| `a2-visual-145a502` | frío | 11 | 220 | **2039** (2032–2046) | 2259 | 2410 | 11 de 11 | `#121212` |
| `a2-visual-145a502` | tibio | 10 | 173 | **2039** (2032–2044) | 2210 | 2356 | 10 de 10 | `#121212` |
| `b-archivo-entorno-unico` | frío | 11 | 221 | **230** (217–264) | 454 | 564 | 11 de 11 | `#F4F5F7` |
| `b-archivo-entorno-unico` | tibio | 10 | 171 | **67** (66–73) | 238 | 431 | 0 de 10 | `#F4F5F7` |
| `c1-host-.local` | frío | 11 | 218 | **2040** (2033–2048) | 2256 | 2397 | 11 de 11 | `#121212` |
| `c1-host-.local` | tibio | 10 | 178 | **2041** (2032–2043) | 2213 | 2362 | 10 de 10 | `#121212` |
| `c2-host-.example` | frío | 11 | 224 | **76** (65–110) | 295 | 523 | 0 de 11 | `#F4F5F7` |
| `c2-host-.example` | tibio | 10 | 170 | **69** (67–74) | 240 | 433 | 0 de 10 | `#F4F5F7` |
| `c3-host-.test` | frío | 11 | 219 | **69** (61–82) | 289 | 531 | 0 de 11 | `#F4F5F7` |
| `c3-host-.test` | tibio | 10 | 168 | **71** (69–76) | 239 | 432 | 0 de 10 | `#F4F5F7` |
| `c4-host-.invalid` | frío | 11 | 220 | **68** (62–87) | 291 | 535 | 0 de 11 | `#F4F5F7` |
| `c4-host-.invalid` | tibio | 10 | 170 | **70** (67–84) | 240 | 437 | 0 de 10 | `#F4F5F7` |
| `c5-local+esquema-claro` | frío | 11 | 217 | **2038** (2033–2047) | 2259 | 2401 | 0 de 11 | `#F4F5F7` |
| `c5-local+esquema-claro` | tibio | 10 | 170 | **2034** (2029–2046) | 2211 | 2356 | 0 de 10 | `#F4F5F7` |
| `a3-archivo-por-panel+claro` | frío | 11 | 223 | **231** (196–250) | 453 | 563 | 0 de 11 | `#F4F5F7` |
| `a3-archivo-por-panel+claro` | tibio | 10 | 174 | **238** (232–267) | 415 | 526 | 0 de 10 | `#F4F5F7` |
| `d1-local+no-proxy` | frío | 11 | 223 | **2040** (2033–2048) | 2264 | 2408 | 11 de 11 | `#121212` |
| `d1-local+no-proxy` | tibio | 10 | 175 | **2036** (2031–2047) | 2214 | 2356 | 10 de 10 | `#121212` |
| `d2-local+sin-red-de-fondo` | frío | 11 | 221 | **2038** (2033–2044) | 2258 | 2403 | 11 de 11 | `#121212` |
| `d2-local+sin-red-de-fondo` | tibio | 10 | 171 | **2034** (2030–2042) | 2206 | 2352 | 10 de 10 | `#121212` |
| `d3-local+sin-componentes` | frío | 11 | 217 | **2042** (2032–2049) | 2261 | 2405 | 11 de 11 | `#121212` |
| `d3-local+sin-componentes` | tibio | 10 | 169 | **2036** (2028–2044) | 2209 | 2344 | 10 de 10 | `#121212` |
| `d4-local+sin-smartscreen` | frío | 11 | 223 | **67** (61–74) | 290 | 533 | 0 de 11 | `#F4F5F7` |
| `d4-local+sin-smartscreen` | tibio | 10 | 169 | **71** (68–74) | 241 | 437 | 0 de 10 | `#F4F5F7` |
| `d5-local+todo` | frío | 11 | 223 | **64** (59–77) | 289 | 519 | 0 de 11 | `#F4F5F7` |
| `d5-local+todo` | tibio | 10 | 169 | **71** (69–77) | 240 | 427 | 0 de 10 | `#F4F5F7` |
| `d6-local+resolver-loopback` | frío | 11 | 224 | **2040** (2032–2043) | 2261 | 2406 | 11 de 11 | `#121212` |
| `d6-local+resolver-loopback` | tibio | 10 | 171 | **2038** (2034–2045) | 2208 | 2348 | 10 de 10 | `#121212` |
| `d7-example+todo` | frío | 11 | 220 | **69** (63–84) | 294 | 535 | 0 de 11 | `#F4F5F7` |
| `d7-example+todo` | tibio | 10 | 167 | **70** (68–83) | 237 | 434 | 0 de 10 | `#F4F5F7` |
| `d8-example+hoy` | frío | 11 | 222 | **73** (67–128) | 297 | 531 | 0 de 11 | `#F4F5F7` |
| `d8-example+hoy` | tibio | 10 | 165 | **70** (68–75) | 237 | 426 | 0 de 10 | `#F4F5F7` |
| `d9-example-sin-filtro` | frío | 11 | 215 | **78** (66–115) | 298 | 519 | 0 de 11 | `#F4F5F7` |
| `d9-example-sin-filtro` | tibio | 10 | 168 | **69** (67–77) | 238 | 430 | 0 de 10 | `#F4F5F7` |
| `e1-pool-.local` | pool | 12 | 2 | **2038** (2028–2049) | 2040 | 2051 | 12 de 12 | `#121212` |
| `e2-pool-.example` | pool | 12 | 2 | **31** (28–45) | 33 | 44 | 12 de 12 | `#121212` |
| `e3-pool-.example-precargado` | pool | 12 | 2 | **30** (27–46) | 32 | 45 | 12 de 12 | `#121212` |
| `e4-pool-.example+claro` | pool | 12 | 2 | **30** (27–37) | 32 | 45 | 0 de 12 | `#F4F5F7` |

`c3`, `c4` y `d7` a `d9` dan lo mismo que `c2`: el host solo tiene que no ser `.local`.

**Variante f (un solo WebView2, cambiar el contenido por script sin navegar):** en 12 cambios de vista
sobre `gestion.html`, **0 a 2 ms** hasta que responde el script y **0 a 63 ms** hasta el pintado. La primera
carga tarda lo mismo que las demás. Es la más rápida, pero obliga a juntar las páginas en una sola. Con la
combinación ganadora no hace falta.

## Memoria: 14 vistas recorridas

Panel nuevo por vista, medido con `GetProcessInfos` 2,5 s después de cada vuelta (`carga-webview2/memoria.csv`):

| Variante | Vuelta 1 | Vuelta 2 | Vuelta 3 |
|---|---|---|---|
| Panel nuevo, liberado al salir | el navegador se cierra entero | igual | igual |
| Panel nuevo, **sin liberar** | 18 procesos, 495 MB | **32 procesos, 870 MB** | — |
| **Un panel reutilizado** | 5 procesos, 185 MB | 5 procesos, 197 MB | 5 procesos, 203 MB |

- **Sin liberar crece sin techo** (unos 27 MB y un proceso por vista).
- **Con uno reutilizado no crecen los procesos** y la memoria sube 12 y 6 MB por vuelta.
- **Liberarlos todos también cierra los procesos**, pero la vista siguiente arranca en frío (el control
  tarda unos 220 ms en lugar de 2).

## Antivirus

La misma página servida desde tres carpetas, 6 cargas en frío y 5 en tibio (host `.example`):

| Carpeta | Frío: navegación | Frío: pintado | Tibio: navegación | Tibio: pintado |
|---|---|---|---|---|
| Repositorio (`D:\...in\Debug\Web`) | 73 ms | 519 ms | 70 ms | 429 ms |
| `%TEMP%` | 69 ms | 522 ms | 70 ms | 424 ms |
| Clon en `C:\EA` | 73 ms | 514 ms | 69 ms | 426 ms |

**No influye.** No se cambió ninguna configuración de Windows Defender.

## Receta para Codex

Archivo: `Visual/Web/PanelWebMotor.cs`. **El cambio del host ya está en `1149744`**
(`Origen = "https://appassets.example/"` y `SetVirtualHostNameToFolderMapping("appassets.example", …)`). Falta:

1. **Esquema claro y reputación apagada.** Dentro del bloque `if (!eventosCoreVinculados)`, junto a los
   otros `core.Settings`:
   ```csharp
   core.Profile.PreferredColorScheme = CoreWebView2PreferredColorScheme.Light;   // sin #121212
   core.Settings.IsReputationCheckingRequired = false;                          // contenido propio, sin red
   ```
   `IsReputationCheckingRequired` alcanza por sí solo aunque alguien vuelva a poner `.local`. Las páginas
   son archivos propios y `NavigationStarting` ya cancela cualquier otra dirección.
2. **No usar `.local`.** Si se renombra el host, tiene que terminar en `.example`, `.test` o `.invalid`.
3. **Mantener un motor reutilizado** y no liberarlo entre vistas: crear un control en frío cuesta ~220 ms y
   en el pool 2 ms. El cambio sin commitear de Codex (`caducidad` de 1 s) lo libera al segundo: **subirlo a
   60 s o más**, o la segunda vista vuelve a arrancar en frío.
4. **Comentario roto:** `La composici?n est? lista` en `PanelWebMotor.cs`, por la codificación.

**No hace falta** tocar los argumentos del navegador.
