# Verificación de `60e8b35` y recorrido exploratorio, 06/12/2026 (Fase 2 de `muestra-5`)

Hecho por Claude Code entre las 18:45 y las 20:10, con el escritorio tomado por `.escritorio.lock`. Se trabajó sobre un
clon limpio de `60e8b35` (el HEAD final de Codex, árbol limpio) en `C:\EA\n14`. La aplicación se compiló y se abrió con
`tools/IniciarDemostracion.ps1` contra `BddEventAura_Demostracion` en `.\SQLEXPRESS`; no se usó la instancia de Máximo.
Los clics y las teclas fueron reales, por UI Automation y con el guardián del escritorio, a 1200 × 760 y con la escala
de Windows al 100 %. Lo que se vio en pantalla se comparó con SQL. Las capturas están en
`docs/verificaciones/verificacion-60e8b35/`. **No se arregló nada.**

## Resultado: **sin tag `muestra-5`**

| Commit | Corrida | Total | Correctas | Duración |
|---|---|---|---|---|
| `60e8b35` | 1 | 506 | **506** | 19:52:19 a 19:59:49 |
| `60e8b35` | 2 | 506 | **506** | 19:59:56 a 20:07:22 |

Las dos corridas fueron seguidas, con la PC libre, desde el clon limpio (logs `C:\EA\m6\bat-60e8b35-1.log` y
`-2.log`, fuera del repositorio). Los siete tickets de Codex quedaron cerrados en pantalla. **No se etiqueta** porque
el ensayo del guion abrió **T-175 (P2)**; si JC lo baja a P3, se puede etiquetar `60e8b35` + estos documentos sin
volver a correr nada.

## 1. Tickets de Codex, verificados ejecutando

| Ticket | Qué se hizo | Resultado | Captura |
|---|---|---|---|
| T-162 | Organizador, Administrar evento de Brisa Norte (3 sectores, ventana de 856 × 547): **Habilitada**, fecha 15/01/2027 20:30, **Guardar preventa** | **Cerrado.** «Preventa para suscriptores hasta el 15/01/2027 20:30.» queda fijo arriba y a la vista (`IsOffscreen=False`). SQL: `FinPreventa` = 2027-01-15 20:30 | `a26-tras-guardar` |
| T-165 | Agregar evento con fecha 01/01/2025 21:00 y con una fecha dentro de un mes | **Cerrado.** Fecha pasada: «La fecha del evento debe ser futura.» bajo el campo, y SQL sin fila. Fecha futura: «Evento guardado como borrador. Agregale un sector para publicarlo.» y la fila en Borrador | `a22-fecha-pasada`, `a22-fecha-futura` |
| T-163 | Catálogo: `zzzz` (0), `jazz` (1), Danza + `jazz`, Concierto + `jazz`, búsqueda vacía | **Cerrado.** Con 0 resultados: solo «No encontramos eventos con esos filtros» y «Limpiar filtros»; no hay **Comprar** ni aviso verde. Con 1 resultado y con filtros combinados, nada del catálogo viejo | `a2-zzzz`, `a2-jazz`, `a3-danza-jazz` |
| T-164 | Paula y Oro piden el perfil de Organizador con todo válido (teléfono verificado con el SMS simulado y documentación adjunta) | **Cerrado.** El formulario avisa antes: «Si aprueban la solicitud, tu perfil cambia a Organizador y perdés acceso a tus entradas y a tu suscripción de Cliente. Cada cuenta tiene un solo perfil (RN-05).» **Sin marcar «Entiendo y quiero continuar»:** «Confirmá que entendés el cambio de perfil antes de enviar la solicitud.» y SQL con 0 solicitudes (probado aislado con Oro). Marcándolo: «Recibimos tu solicitud. Tu cuenta sigue siendo Cliente mientras esté pendiente.» y 1 solicitud | `a14-solicitud-vacia`, `a16-oro-sin-aceptar`, `a15-sin-aceptar` |
| T-169 | Mis entradas de Paula: **Ver QR** en el pedido de 1 entrada y en las 5 del de Gala; QR decodificado de la captura con `zxing-cpp` | **El QR, cerrado:** los 6 QR coinciden con `Entradas.CodigoQR` en SQL. «devuelto $ 0,00» ya no aparece (una devolución real muestra «Devuelto $ 7.600,00»). **Queda abierto** lo de la confirmación: sigue listando «Entrada 1», «Entrada 2», sin sector → **T-177** | `a5-qr-1`, `a7-gala-qr0`…`a11-gala-qr4` |
| T-167 | Buscar `raices`, `RAICES` y vacío | **Cerrado.** Los dos encuentran «Raíces: ballet contemporáneo». Búsqueda vacía: los 8 chips y 34 eventos. Con 0 resultados la sugerencia habla del nombre y la dirección | `a2-raices`, `a2-vacia` |
| T-168 | Paula, Copa de verano 3x3: pagar con la tarjeta 0000 y después con la 1111 | **Cerrado.** Tras el rechazo: «Pago rechazado… Cupo liberado. Podés reintentar si queda cupo.» y el reloj pasa a «Reintento: 09:46». SQL: `CantidadReservada` 1 → 0. El segundo pago se aprueba (EA-000565) | `a12-rechazo`, `a12-aprobado` |
| Barrido | Estático: todo texto de `Visual/` y `Repo/` (`.cs`, `.html`, `.js`, `.resx`, `.css`), sin `bin` ni `obj`. En pantalla: Mis locales, Eventos del local, Agregar evento y Administrar evento en su tamaño mínimo y maximizadas | **0 casos** de acento roto, «?» sin «¿» o texto de relleno visible (los `label1` que aparecen son nombres de control). En pantalla, 0 textos sospechosos en las 7 vistas leídas. Una captura maximizada («Eventos del local») la frenó el guardián porque había una ventana del sistema encima; sus textos se leyeron igual | `b-*` |

**No verificado en pantalla:** los P3 que Codex no tocó (T-166, T-170 a T-173). «Mi cuenta» y Agregar evento no se
maximizan (T-133), así que su barrido es solo en el tamaño de siempre.

## 2. Ensayo de los guiones

`docs/GUION-GRABACION.md` se recorrió completo y `docs/GUION-PRESENTACION.md` en lo que no comparte con él, sobre la base
recién rearmada. Diferencias encontradas y corregidas en los dos guiones:

- **El armador no tiene campo de cantidad ni botón «Ver servicios».** Campo llega con 1 (el sector elegido en el mapa) y
  los servicios son casillas en «Servicios y seguro». Con 2 entradas, Hospedaje y Traslado: **$ 111.625**, igual al
  cálculo (50.000 − 5 % + 15 % de cargo + 57.000) y a SQL.
- **El tope, confirmado:** Paula no tiene entradas de Brisa Norte en la semilla. Después de comprar 2, el armador dice
  «Podés comprar hasta 6 entradas por evento; ya tenés 2.», «Podés sumar hasta 4 en este evento» y, al llegar,
  «Llegaste al máximo de 4»; el **+** se apaga.
- **«Abrir carpeta»** abre el Explorador: no sale en una grabación de la ventana. Los dos PDF de la compra tienen un QR
  que coincide con SQL (`tools/VerificarQrTickets.py`).
- **El sector que supera la capacidad del local no avisa nada** (T-175). Se sacó la frase «el sistema me dice cuánto
  queda disponible».
- **«Publicar»** existe en Administrar evento y publica directo: «El evento ya está publicado y aparece en el catálogo.»
  Se agregó al guion.
- **Control de ingreso**, los tres mensajes tal como salen: «Ingreso válido. Bienvenido.», «La entrada ya ingresó el
  06/12/2026 19:12:11.» y «La entrada corresponde a otro evento.»
- **Panel de plataforma:** es el gráfico «Ventas por evento», no indicadores sueltos.

Tiempos medidos por tramo: sección 5 de `docs/GUION-GRABACION.md`. Clics: 4:33 en total; con la locución, unos 9:10.

## 3. Recorrido exploratorio

Duró unos 60 minutos. Cuentas de la semilla: Paula (`plata@`), Oro, el Organizador de demostración, Hernán Vidal
(organizador de Clásico Rosarino, de la semilla) y Ana (`admin@`).

| # | Prioridad | Rol y pantalla | Pasos | Esperado | Obtenido | Captura | Ticket |
|---|---|---|---|---|---|---|---|
| H-20 | **P2** | Organizador · Agregar sector | Galpón 17 (capacidad 3000), evento nuevo con Campo de 100. Agregar `Pullman` de 2950 (o `Campo` de 5000) | Un mensaje que diga que se supera la capacidad del local y cuánto queda | **No pasa nada:** el formulario queda igual, sin mensaje en esa ventana ni en Administrar evento al volver. SQL no guarda el sector (bien). Probable: `Avisos.Regla("Agregar sector", ex)` en `frmAgregarSector.cs:111`, la sobrecarga sin formulario, igual que T-165 antes de su arreglo. T-165 pedía revisar las demás pantallas web que llaman a `Avisos.*`: quedan 15 con llamadas | `g9-excede`, `g10-administrar-tras-sector` | T-175 |
| H-21 | P3 | Cliente · Inicio | Paula en la lista de espera de Clásico Rosarino; Hernán le agrega un sector de 10; Paula inicia sesión | Un aviso que se pueda leer y que quede en «Lista de espera» | «Hay lugares disponibles en Clásico Rosarino…» aparece y **se borra a los 6,5 s** (medido cada segundo). Después, la tarjeta solo dice «1 inscripción». Los avisos de error se borran a los 3 s (`AvisosEnPantalla.cs:15`) | `x17-paula-aviso`, `x18-aviso-disponible` | T-176 |
| H-22 | P3 | Cliente · Compra confirmada | Comprar 2 entradas de Campo | Evento y sector de cada entrada | «Entrada 1», «Entrada 2», sin sector (lo que quedó de T-169) | `g4-confirmada` | T-177 |
| H-23 | P3 | Organizador · Inicio | Crear y publicar «Noche de prueba» en Galpón 17 y volver al panel | El panel con el evento nuevo | Galpón 17 sigue en «4 eventos» y «Próximos eventos» no lo muestra. Al volver a iniciar sesión, «5 eventos» y «06/01 21:00 · 0 vendidas» | `g15-org-panel`, `x4-org-inicio` | T-178 |
| H-24 | P3 | Cliente · Mis entradas; Organizador · Listas de espera | Elegir una entrada para devolver; abrir la lista de Clásico | «Devolver 1 entrada»; «4 inscriptos» | «Devolver 1 entrada(s)», «¿Devolver 1 entrada(s)?» y «4 inscripto(s), 0 con suscripción» | `x10-devolver-elegida`, `x12-dialogo`, `x14-hernan-listas` | T-179 |
| H-25 | P3 | Organizador · Administrar evento | Marcar «Habilitada» en la preventa sin poner fecha y **Guardar preventa** | El mensaje de la aplicación, en castellano rioplatense | La validación del navegador: «Rellena este campo.» | `a24-tras-guardar` | T-180 |
| H-26 | P3 | Administrador y Organizador · Reportes | RPT-05 con las fechas que trae (1/10 a hoy) | Las listas de espera de la demostración | «Ningún evento del período tiene inscriptos en lista de espera.»: el período es por fecha del evento y las listas son de eventos futuros. Con «Hasta» en 2027: Clásico Rosarino, 3 inscriptos, 50 % | `x1-admin-rpt5`, `x3-rpt5-2027` | T-181 |
| H-27 | P3 | Administrador · Auditoría | Abrir el registro después del control de ingreso | Resultados en castellano | «Rechazado: YaUsado», «Rechazado: OtroEvento», «Rechazado: Inexistente» (nombres internos, misma familia que T-172) | `g17-auditoria` | T-172 |
| H-28 | P3 | Cliente · Pago → Ficha | Paula en Pago con una reserva, sin tocar nada desde las 19:26:01. La reserva vence a las 19:35:59 y la aplicación vuelve sola a la ficha | Que la sesión se cierre a los 15 minutos de la última entrada real (19:41) | Aviso a las 19:50:07 y cierre a las 19:51:08: **25 minutos sin entrada** (Windows marcaba 1511 s). El cambio automático de pantalla reinicia el reloj. Probable: las vistas web registran como actividad cualquier `pointermove` «confiable» (`Visual/Web/PanelWebMotor.cs:165-175`), y Chromium lo genera cuando la página cambia bajo un puntero quieto | `s3-193559`, `s3-195007`, `s3-195108` | T-182 |
| H-29 | P3 | Cliente · Ficha de Clásico Rosarino | Leer «Sobre el evento» | Que el texto coincida con lo que vende la aplicación | «Entradas numeradas en tres sectores»: la aplicación vende por sector, no por butaca, y la ficha dice «Venta general». El texto está en `BaseDatos/semilla-demostracion.sql`. Un jurado puede preguntarlo | `s3-195007` | T-183, cerrado el 07/12 |

### Observaciones sin ticket

- **Catálogo:** con 0 resultados quedan los chips de la búsqueda anterior (después de `RAICES`, «Todas» y «Danza»). Es
  lo que hace `60e8b35` a propósito («conserva los chips solo al quedar sin resultados»). «Buscar» vuelve la categoría a
  «Todas»: Danza + `jazz` da el evento de Concierto.
- **Números de pedido:** al rearmar la base, los pedidos vuelven a empezar (EA-000565 dos veces en el día) y los PDF del
  ensayo quedan en la misma carpeta, con el mismo nombre si coincide el sector. No afecta la demostración.
- **Control de ingreso** acepta el código en minúsculas y con espacios alrededor; con el campo vacío dice «Escaneá una
  entrada.» y no registra nada en la auditoría.

## 4. Lo que anduvo bien

- **Devolución (RN-29):** Ciencia divertida, 1 entrada General con seguro: «Devuelto $ 7.600,00» (8.000 − 5 %), sin el
  cargo ni el seguro; SQL: compra y entrada «Reembolsada», `MontoReembolsado` 7.600. El diálogo avisa que no se puede
  deshacer.
- **Listas de espera:** Paula se anota en Clásico Rosarino (agotado); «Ya estás en la lista de espera» y no se puede
  anotar dos veces (RN-36). Hernán ve el orden correcto: 3 de la semilla y Paula 4.ª (RN-35). Al agregar lugar, el
  aviso de disponibilidad sale al iniciar sesión (aunque dure poco, H-21).
- **Control de ingreso con varias entradas:** 9 lecturas, cada una con su mensaje y su fila en SQL y en la auditoría.
  El contador «Ingresos registrados» es por evento.
- **Reportes:** los cinco del Administrador y los cinco del Organizador se generan y se exportan a
  `Documentos\A1.Reportes EVENTAURA`. El Organizador no ve eventos de otros (con «Hasta» en 2027, RPT-01 trae Noches de
  jazz, Brisa Norte y Noche de prueba, y ninguno ajeno).
- **Aprobación del Administrador:** «Ciclo de cantautoras del río» pasa a Publicado y queda en la auditoría.

## 5. Sesión que vence a los 15 minutos

Paula quedó en la pantalla de Pago, con una reserva de Clásico Rosarino, sin ninguna entrada de teclado ni de mouse
desde las 19:26:01. Se observó solo leyendo la ventana (UI Automation) y SQL cada 3 segundos, sin mandar nada.

| Hora | Qué pasó |
|---|---|
| 19:26:01 | Última entrada real. «Reserva: 09:55»; SQL: compra 566 «Pendiente», vence 19:35:57 |
| 19:35:59 | La reserva vence: la aplicación vuelve sola a la ficha con «La reserva venció o cambió. Volvé a armar la compra desde eventos.» (se borra a los 6 s). SQL: compra «Vencida», cupo liberado |
| 19:41:01 | Tendría que cerrarse la sesión: **no pasa nada** |
| 19:50:07 | «Tu sesión se cerrará por inactividad dentro de 60 segundos. Usá la pantalla para continuar.» |
| 19:51:08 | Vuelve a Iniciar sesión con «Cerramos tu sesión por inactividad. Volvé a ingresar para seguir.» |

**Funciona:** el aviso previo, el cierre, el mensaje y el vencimiento de la reserva con el cupo liberado. **No
funciona:** la cuenta empieza de nuevo cuando la aplicación cambia de pantalla sola. La sesión duró 25 minutos sin
nadie (H-28, T-182). Con la aplicación quieta, sin cambios automáticos, el cierre a los 15 minutos lo cubren las
pruebas automáticas; no se volvió a medir en pantalla.
