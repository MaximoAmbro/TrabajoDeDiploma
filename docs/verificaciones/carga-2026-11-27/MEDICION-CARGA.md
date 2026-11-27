# Tiempo de carga de las vistas: la pantalla en negro

Claude Code, 27/11/2026 entre las 18:30 y las 18:50, sin JC. Es la medición **de antes** del
arreglo de Codex (T-76).

**Condiciones:**
- **Ejecutable:** HEAD `c82e945`, compilado en un clon limpio a las 18:11:59. Su último commit de
  código es `9977314`.
- **Base:** `BddEventAura_T56_Demostracion`, con la semilla de T-56.
- **Pantalla:** 1920 × 1080 a 96 DPI; ventanas de 1200 × 760.
- **Método:** `tools/Carga/`. Captura de la pantalla cada unos 30 ms desde el clic hasta 4 s
  después, y análisis dentro de la ventana que queda al frente.
- **Vueltas:** 3 por pantalla. La tabla da el rango.
- **Datos:** `antes.csv`. Fotogramas en `antes/`.

## Qué pasa, en orden

Es igual en **todas** las vistas web:

1. **0 a 120 ms:** abre la pantalla o la ventana y aparece la **versión de respaldo WinForms**: la
   de cuando falta WebView2, con su propio título, sus grillas y sus botones. En varias vistas se
   ve el título dos veces, el del shell y el del respaldo (`suscripcion-negro.png`).
2. **Durante unos 2 s,** en la zona donde va a ir la vista web se ve:
   - **un rectángulo negro**, en «Mi suscripción», «Cambiar contraseña» y «Control de ingreso»;
   - **o el respaldo entero**, en el catálogo, Mis entradas, Reportes, Auditoría y Revisión.
3. **A los 2,1 a 2,6 s** la vista web reemplaza todo de una vez. En algunas vueltas, el reemplazo
   pasa por un fotograma negro de unos 30 ms.

**Esto explica las dos cosas que JC vio:**
- **«la pantalla en negro 1 o 2 segundos»** es el rectángulo negro del paso 2;
- **las pantallas «desactualizadas que desentonaban»** son el respaldo WinForms del paso 1, que se
  ve 2 s antes de cada vista web. No era un ejecutable viejo: se comprobó con el hash (ver
  `docs/INVENTARIO-PANTALLAS.md`).

## Tabla

| Rol | Pantalla | Tipo | Hasta el estado final (ms) | Negro (máx. de la ventana) | Duración del negro (ms) | Lo que se ve mientras tanto |
|---|---|---|---|---|---|---|
| Cliente | Eventos disponibles | mixta | 2549 a 2580 | 0 %; un fotograma de 26 % en 1 de 3 | 0 a 30 | blanco 0,5 s; después las tarjetas WinForms 2 s (`catalogo-respaldo.png`) |
| Cliente | Mis entradas | mixta | 2131 a 2161 | 3 a 28 % | 0 a 30 | grilla WinForms «Mis entradas» con franjas negras (`mis-entradas-respaldo.png`) |
| Cliente | **Mi suscripción** | web | 2110 a 2127 | **36 %** | **1966 a 1994** | respaldo WinForms sobre un rectángulo negro, con el título dos veces (`suscripcion-negro.png`) |
| Cliente | **Cambiar contraseña** | web | 2148 a 2157 | **41 %** | **1969 a 1997** | igual (`cambiar-clave-negro.png`) |
| Organizador | Mis locales | web | 2111 a 2131 | 0 a 29 % | 0 a 30 | respaldo WinForms |
| Organizador | **Control de ingreso** | mixta | 2117 a 2140 | **20 a 22 %** | **2002 a 2030** | respaldo WinForms sobre negro (`control-ingreso-negro.png`) |
| Organizador | Reportes | mixta | 2173 a 2252 | 0 % | 0 | respaldo con la grilla y su texto (`reportes-respaldo.png`) |
| Organizador | Listas de espera | WinForms | **90 a 114** | 0 % | 0 | — |
| Administrador | Reportes globales | mixta | 2186 a 2244 | 0 a 1 % | 0 a 61 | respaldo |
| Administrador | Registro de auditoría | web | 2186 a 2204 | 0 % | 0 | respaldo con la grilla WinForms (`auditoria-respaldo.png`) |
| Administrador | Eventos en revisión | mixta | 2122 a 2131 | 0 % | 0 | respaldo |
| Administrador | Solicitudes | WinForms | **59 a 71** | 0 % | 0 | — |

**Lo que dicen los números:**
- **Las WinForms puras** quedan listas en menos de 120 ms.
- **Toda vista web tarda unos 2,1 s.** Varía menos de 0,1 s entre vueltas y entre pantallas, así
  que no depende de los datos de cada una. El catálogo suma 0,4 s.
- **No medido:**
  - el acceso, que abre antes de la sesión;
  - el armador y el pago, que se llegan a través de la ficha. Por lo que muestran las otras vistas,
    se espera lo mismo.
  - «Crear administrador»: **con Esc se cierra toda la aplicación** (registrado en `errores.log`
    con `CloseReason=ApplicationExitCall`, a las 18:42:40). Va a T-52.

## Causa probable, leída en el código de `c82e945` (para Codex, a confirmar)

- **`PanelWeb.Cargar` pone `Visible = true`** antes de que el control WebView2 pinte su primer
  fotograma. Hasta entonces su superficie es negra.
- **Los formularios muestran el respaldo hasta `VistaLista`** y recién entonces lo ocultan. El
  respaldo debería aparecer solo con `VistaNoDisponible`.
- **Los ~2 s son constantes aunque el entorno (`entorno`) se comparte entre paneles.** El costo
  parece estar en crear un controlador WebView2 nuevo por vista, más la navegación y el primer
  `Renderizar`. Vale la pena medir cada etapa con un `Stopwatch`.

## Qué debería pasar después del arreglo

Es la vara para T-76:
- **ningún fotograma con negro** de más del 2 % de la ventana;
- **el respaldo WinForms no se ve** mientras la vista web carga;
- **algo neutro mientras carga:** el fondo de `sistema.css`, con un indicador si hace falta;
- **el estado final en 1 s o menos.** Si no se llega, que al menos sea sin negro ni respaldo.

**Para repetir la medición** se compila el commit del arreglo en `%TEMP%\eaclon` y se corren los
mismos scripts. La comparación va abajo, en «Después».

## Después

Pendiente: se mide cuando Codex suba T-76.
