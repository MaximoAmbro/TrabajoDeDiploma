# Tickets: lo pendiente hasta la entrega

**Lo escribe solo Claude Code. Codex lo lee y no lo modifica**: informa el avance en su reporte
final, JC se lo pasa a Claude Code y Claude Code actualiza el estado acá. JC puede corregir
cualquier ticket cuando quiera.

Última actualización: **26/11/2026, a la noche**, por Claude Code.
- Estados puestos al día con los commits `4c200ef` a `0a2d786`.
- Agregados T-27 a T-35: el encargo de las vistas web del 26/11 y la auditoría visual.
- **Verificación sobre el ejecutable del 26/11** (`docs/VERIFICACION-EJECUTABLE-2026-11-26.md`): cierran
  T-03, T-21, T-23, T-24 y T-25; se reabren T-22, T-26 y T-31; T-02 sigue abierto. Nuevos: T-36 y T-37.

**Fechas:** congelamiento del código el **01/12**; entrega el **10/12**. El alcance del documento no
se achica. Lo que tiene que estar cerrado para congelar está en `docs/CONGELAMIENTO-2026-12-01.md`.

**«Verificado»** quiere decir ejecutado por Claude Code sobre la aplicación compilada; no leído en el
código ni informado por Codex.

**Dueño:** quien hace el trabajo. Casi todos son de Codex o de Claude Code. Figuran JC o Máximo
solo cuando el ticket es una prueba manual, un dato o el Word, que no puede hacer un agente.

**Estados:**

| Estado | Qué significa |
|---|---|
| **abierto** | Nadie lo empezó |
| **en curso** | Alguien lo está haciendo |
| **bloqueado** | Espera a otro ticket o a una persona; se indica a cuál |
| **en revisión** | Hecho; falta que JC lo revise o autorice el commit |
| **cerrado** | Cumple el criterio de «Listo cuando» |

**Orden:**
1. Antes de congelar el código, las fallas: T-26 (la compra desde el menú), T-31 (CP-359), T-28 (el
   historial), T-22 (la exportación) y T-36 (el alto de Reportes). Después, T-27, T-29, T-02, T-05 y
   T-37. T-32 solo si todo eso cierra antes del 29/11.
2. T-06 congela el código.
3. De T-08 en adelante, con el código congelado.

---

## Resumen

| ID | Dueño | Qué | Estado |
|---|---|---|---|
| T-01 | Codex | Terminar y commitear la tanda visual en curso (gráficos y disponibilidad) | cerrado: `ff79658` (24/11) |
| T-02 | Codex | Prueba automática del respaldo de WebView2 | **cerrado 01/12, decidida por delegación; JC la revisa:** CP-359 pasa, `CapturarReforma.ps1` tiene `-Respaldo` (`1897a98`) y el respaldo a 144 DPI queda declarado **no verificado** |
| T-03 | Codex | **URGENTE, confirmado:** sin las DLL de WebView2 o sin `Newtonsoft.Json.dll`, error en lugar del respaldo | cerrado: verificado sobre el ejecutable el 26/11, las 14 pantallas caen al respaldo |
| T-04 | Codex | Carpeta de la aplicación para la defensa, completa y comprobada | abierto; ahora `Web\` tiene 27 archivos, no 11 |
| T-05 | Codex | Lo que la reforma visual dejó declarado como fuera de conformidad | **cerrado 30/11 por decisión de JC:** sin más cambios. Lo medido pasó; la regla del tercio libre queda afuera |
| T-06 | Codex | Congelar el código | bloqueado por T-02, T-05, T-22, T-26 a T-29, T-31, T-36 y la decisión de T-37 |
| T-07 | Claude Code | Las dos filas del catálogo con reglas distintas de su prueba | cerrado (24/11) |
| T-08 | Codex y Claude Code | Batería final, dos corridas | bloqueado por T-06 |
| T-09 | Claude Code | Valores de los marcadores `[[...]]` y las tres tablas | bloqueado por T-08 |
| T-10 | Claude Code o Codex | Capturas finales | bloqueado por T-06 |
| T-11 | Claude Code | Páginas de pantallas contra la interfaz final | bloqueado por T-10 |
| T-12 | Claude Code | Diagramas de clases 4, 5, 7 y 8d | bloqueado por T-06 |
| T-13 | Claude Code | WebView2 en la arquitectura (p. 57) y la bibliografía (p. 112) | bloqueado por T-06 |
| T-14 | JC | Los datos que faltan para el Word | abierto |
| T-15 | Claude Code, después JC | JC-R10: escanear dos tickets con el celular | abierto |
| T-16 | JC | JC-R12: las cuatro pantallas sin WebView2 | abierto: T-03 cerrado el 26/11 |
| T-17 | Máximo | La tarde en Word: marcadores, pausas e índice | bloqueado por T-09, T-11 a T-14 |
| T-18 | Claude Code | Commitear los documentos y herramientas del 24/11 | cerrado (`0ddc0c4`) |
| T-19 | Claude Code | `tools/VerificarReglasAgentes.ps1` no corre | abierto |
| T-20 | Codex | **URGENTE:** sin base, la pantalla de inicio muestra la contraseña y no avisa nada | cerrado: verificado el 24/11 sobre el ejecutable (sin config y con la instancia inexistente) |
| T-21 | Codex | El cartel de esquema sin `02-semilla.sql` pide correr `04` | cerrado: verificado sobre el `Visual.exe` real el 26/11 |
| T-22 | Codex | El ticket se genera sin `try` después del pago confirmado; mensajes de PDF que no corresponden | **cerrado 30/11 (`f73472b`):** sin `itext*.dll`, «Exportar PDF» dice qué archivo falta y `errores.log` crece 0 bytes |
| T-23 | Codex | **Para la defensa:** los rechazos de la solicitud de Organizador dicen «error inesperado» | cerrado: verificado el 26/11, los cinco casos muestran el mensaje de la regla |
| T-24 | Codex | «Agregar evento» no deja elegir la hora | cerrado: verificado el 26/11 (evento a las 21:00) |
| T-25 | Codex | El registro de auditoría muestra la hora UTC | cerrado: verificado el 26/11 (13:26 local) |
| T-26 | Codex | **Para la defensa:** el catálogo y la compra quedan cortados dentro de «Mi cuenta» | abierto, reabierto el 26/11: **la compra desde el menú no se puede terminar** («Continuar al pago» fuera de la ventana) |
| T-27 | Codex | Vistas web: copiar el encargo de diseño del 26/11 (resumen, selección neutra, muro y velo) | **cerrado 30/11 (`f73472b`):** remedido: el peor texto del panel da 4,51:1, en 4 pantallas y 3 tamaños |
| T-28 | Codex | **Falla:** en el historial, cada compra ocupa una pantalla entera (A-1) | **cerrado 30/11 (`f73472b`):** dos entradas y «Devolver» juntos, en y = 585, 628 y 662 de 799 |
| T-29 | Codex | Cuatro hallazgos de una línea de la auditoría visual (M-4, M-5, B-2 y B-3) | **cerrado 01/12 (`49e4976`):** M-4 y M-5 ya estaban; B-2 (etiquetas de 28 px de alto en las cinco tarjetas, 70 × 28) y B-3 (tres renglones en el detalle), vistos en la aplicación |
| T-30 | JC | Decidir M-1 (gráfico de barras), M-3 (más de cuatro trazos violeta) y B-5 (`compra.*` sin uso) | cerrado: `4ee3003` |
| T-31 | Codex | Corregir identificadores duplicados de pruebas y completar comentarios y matriz | abierto, reabierto el 26/11: la renumeración rompe CP-359 (filtro con el nombre viejo); cierra cuando CP-359 pasa |
| T-32 | JC | P4, una sola tabla: ¿antes del congelamiento o después de la entrega? | decidido (26/11): entra solo si todo lo demás que bloquea T-06 cierra antes del 29/11 |
| T-33 | Claude Code | Volver a medir A-1 y A-2 y anotar las pruebas manuales de las vistas web | bloqueado por T-27 y T-28 |
| T-34 | Claude Code | Revisar la transcripción de los casos nuevos desde el 24/11 | hecho en parte el 26/11 (filas de Codex revisadas y corregidas); cierra con T-31 |
| T-35 | Claude Code | Poner `docs/disenos/` al día con lo que Codex integró | abierto, baja prioridad |
| T-36 | Codex | `frmReportes` mide 960 px de alto, por encima del techo de 790 | abierto (26/11) |
| T-37 | JC | ¿El alta y la recuperación avisan «Vista web no disponible» como las demás? | **cerrado 30/11 (`f73472b`):** JC decidió avisar; el alta y la recuperación muestran el aviso sin las DLL. Aparte, T-105 |
| T-38 | Codex, después JC | Cierre inesperado en el pago | **cerrado el 27/11 como «no reproducible fuera del depurador»** (decisión de JC). La demo se corre desde el ejecutable, nunca desde Visual Studio (guion y README). Se mantiene el registro de cierres |
| T-39 | Codex | **P0:** una cuenta que sale del alta sin verificar no puede verificar después ni comprar | cerrado: `06a9451`, verificado en ejecución el 26/11 (detalles de título y desplazamiento en T-45) |
| T-40 | Codex | El aviso verde del catálogo tapa los filtros de categoría y fecha | cerrado: `bb93fd4`, verificado en ejecución el 26/11 |
| T-41 | Codex | Pago: texto de ayuda con la tarjeta de prueba y barra automática en el vencimiento | cerrado: `6bd5777` y `5d2c7de`, verificado en ejecución el 26/11 |
| T-42 | Claude Code | Semilla de demostración: 25 eventos futuros, 7 organizadores, un solo agotado | en revisión: hecha y probada el 26/11, sin commitear |
| T-43 | Codex | Quitar el checkbox «Mostrar contraseña(s)» de las vistas web y dejar solo el ojo | cerrado: `3100733` y `29ccb85`, verificado en ejecución el 26/11 en las cuatro pantallas |
| T-44 | Codex | Pedidos directos de JC del 26/11 a la tarde: cambio de contraseña dentro de Mi cuenta, suscripción web, armador y agotados al final | verificado en ejecución el 26/11: pasan el cambio de contraseña, la suscripción, el mapa y el catálogo; **el total del armador no se ve** (T-45) |
| T-45 | Codex | Armador: el total y «Continuar al pago» quedaban debajo del borde | **cerrado:** `b20c358` y `5717cf3`. Verificado en ejecución el 27/11 en 5 eventos de 1, 2, 3, 4 y 4 sectores, en 1200 × 760 de área cliente: siempre visibles. 1100 × 720 no se alcanza en esta pantalla (el mínimo de «Mi cuenta» es 1200 × 760); lo cubre CP-373. Queda T-53 |
| T-46 | Codex | «Mis entradas» con el título repetido; campos de Pago sin `Edit`; alineación del pago | **en revisión:** el Pago pasó a web (`9977314`) y sus campos ahora son `Edit` con nombre (verificado el 27/11). Los títulos se unificaron en `3be9960` (CP-379), sin mirar «Mis entradas» en pantalla |
| T-47 | Codex | **P1.** «Mi suscripción»: Esc en el modal lo cierra y además saca de la pantalla a «Inicio» | **cerrado 30/11:** Esc real cierra solo el diálogo, en `b01c347` |
| T-48 | Codex | **P1.** Se puede crear y **publicar** un evento con fecha pasada; el aviso dice «aparece en el catálogo» | **cerrado 30/11 (`f73472b`):** en pantalla: con fecha de ayer avisa y no crea nada; con fecha futura crea, agrega sector y publica |
| T-49 | Codex | **P1.** «Auditoría» y «Revisión de eventos» miden 823 px de alto: pasan el techo de 790 (RNF-03) | **cerrado 30/11:** 783 px las dos (`f066baa`) |
| T-50 | Codex | **P2.** «Mi suscripción»: el círculo de cada opción tapa el nombre del plan («M●nsual») | **cerrado 30/11:** el círculo ya no tapa el nombre |
| T-51 | Codex | **P2.** «Cancelar suscripción»: Enter confirma la cancelación; PA-12 pedía «No» por defecto | **cerrado 30/11:** Enter real deja la suscripción activa |
| T-52 | Codex, decide JC | **P2.** La X de una ventana secundaria del Administrador o del Organizador cierra toda la aplicación, sin preguntar | **cerrado 30/11 (`f73472b`):** la X vuelve al origen en las 10 ventanas que siguen siendo ventana (Reportes globales ahora va dentro del panel) y solo la principal cierra la app. El Esc sigue en T-80. **Repetido 01/12 (`49e4976`), X con el mouse desde cada pantalla:** 10 de Cliente, 9 de Organizador, 7 de Administrador y 4 antes de ingresar: vuelve al origen o termina el proceso |
| T-53 | Codex | **P2.** Armador: el aviso del seguro empuja «Continuar al pago» debajo del borde | **cerrado 30/11:** con el aviso, «Continuar» en y = 624 a 665 de 759, en 5 eventos |
| T-54 | Codex | **P2.** Alta de cuenta a 1100 × 720: «Volver» y «Crear cuenta» quedan cortados | **cerrado 01/12 (`64573ae`):** a 1100 × 720, «Volver» y «Crear cuenta» terminan en y = 622 de 730 |
| T-55 | Codex | **P3.** Detalles del Administrador y del Organizador (motivo que queda escrito, avisos que tapan, sector sin aviso, Enter en verificar correo) | abierto (27/11) |
| T-56 | Claude Code | **P2.** Semilla de demostración: ningún evento en revisión ni con ingreso abierto hoy; no se pueden mostrar esas dos pantallas | **cerrado el 27/11:** la semilla suma 2 eventos con el ingreso abierto y 2 en revisión, con fechas relativas, y 4 comprobaciones nuevas. Verificado en la aplicación: ingreso válido, repetido y de otro evento; los dos en «Eventos en revisión» |
| T-57 a T-64 | Codex | Las 8 brechas más grandes de la auditoría de pulido (`docs/AUDITORIA-PULIDO-2026-11-27.md`) | abierto (27/11) |
| T-65 | Codex | Los scripts de prueba matan solo sus propios procesos (decisión de JC, 27/11) | **cerrado 30/11:** un `Visual.exe` ajeno siguió vivo mientras corrían CP-156, CP-209, CP-359, CP-360 y CP-381 |
| T-66 | Codex | **P1.** Ficha del evento en WinForms entre el catálogo y el armador, que son web | **cerrado 01/12:** la ficha es web y T-81 cerró el 30/11; esta fila había quedado sin actualizar |
| T-67 | Codex | **P1.** «Mis entradas» mixta: hueco de 170 px arriba, botones WinForms, «1 entradas», sin detalle visible al elegir | **cerrado 01/12:** «Mis entradas» es web, sin el hueco y con un solo «Devolver» (T-85); esta fila había quedado sin actualizar |
| T-68 | Codex | **P2.** «Administrar evento» en WinForms | **migrada en `1928744`, fuera de `muestra-3` por T-146** (03/12). Funciona: preventa, sectores, Publicar y Esc. Entra cuando se arregle T-146 |
| T-69 | Codex | **P2.** «Agregar evento» y «Agregar sector» en WinForms | **migrada en `afa7f38` y `247d9ee` y verificada 03/12** con teclado real: evento 0 → 1 (Borrador, 20/12/2026 21:00, Concierto, conserva la hora), sector 0 → 1 (`Platea verificacion|120|15000.00`), Publicar → Publicado. **Fuera de `muestra-3`** porque va después de `1928744` (T-146); `docs/verificaciones/verificacion-b577803/` |
| T-70 | Codex | **P2.** «Crear administrador» en WinForms, con la casilla «Mostrar contraseña» que T-43 sacó de la web | **reducido a T-84 (03/12):** hay ojos; lo que falta es el ícono, que es T-84, fuera del congelamiento |
| T-71 | Codex | **P2.** «Listas de espera» del Organizador en WinForms | **fuera de la entrega (JC, 02/12):** no aparece en el guion de demostración. Funciona en Windows Forms; queda en «Trabajo futuro» |
| T-72 | Codex | **P3.** «Registrar local» en WinForms | abierto (27/11, inventario) |
| T-73 | Codex | **P2.** «Solicitar ser Organizador» en WinForms, encima del shell web | **migrada en `b9de1b4` y verificada 03/12:** foco inicial en «Responsable», campos alineados, CUIT `301` rechazado con «El CUIT no es válido…» debajo del campo y solicitudes 4 → 4. **Fuera de `muestra-3`** por T-146; `docs/verificaciones/verificacion-b577803/` |
| T-74 | Codex | **P3.** `Visual/Web/compra.html` no la carga nadie y enlaza `tema.css` en vez de `sistema.css` | **cerrado:** `7feea25` |
| T-75 | Codex | **P2.** «Control de ingreso» mixta: «Volver» WinForms a media altura y el mismo estilo para un ingreso válido y uno rechazado | **cerrado 30/11:** válido en verde, repetido, otro evento e inexistente en rojo; «Volver al panel» en la vista |
| T-76 | Codex | **P1.** Toda vista web tarda ~2,1 s y mientras tanto muestra el respaldo WinForms y, en tres, un rectángulo negro (~2 s, 20 a 41 % de la ventana) | **cerrado 30/11:** 2110–2580 ms → 133–588 ms, sin negro. Administrador remedido en `f73472b`: 56 a 267 ms |
| T-77 | Codex | **P2.** «Solicitar ser Organizador»: los errores salen en el shell, detrás del diálogo modal, y duran 3 s; el usuario no ve nada | **cerrado 02/12 (`3505dc9`):** CUIT corto, con letras y con dígito incorrecto: el mensaje aparece debajo del campo, dentro del diálogo; solicitudes 4 → 4; `docs/verificaciones/verificacion-abb785d/` |
| T-78 | Codex | **P0.** «Eventos del local»: Volver, Eliminar, Administrar y Agregar evento no responden, ni Esc | **cerrado 30/11 (`f73472b`):** Volver, Eliminar (cancelar y confirmar), Suspender, Administrar y Agregar responden, comprobado en la base. El Esc recién abierta, en T-80 |
| T-79 | Codex | **P1.** Compra confirmada: «Abrir carpeta» y «Volver a eventos» no responden | **cerrado 30/11 (`f73472b`):** «Abrir carpeta» abre el Explorador en la carpeta de los tickets y «Volver a eventos» vuelve (EA-000329) |
| T-80 | Codex | **P1.** Esc no cierra Control de ingreso ni Eventos en revisión; en el Pago no cancela | **cerrado 01/12 (`49e4976`):** Esc anda recién abiertas, sin tocar nada: Mis locales (3 de 3), Mis entradas, armador (pregunta antes de descartar) y las demás. Con teclado real |
| T-81 | Codex | **P1.** Ficha del evento: con 2 o más sectores «Armar paquete» queda debajo del borde | **cerrado 30/11 (`f73472b`):** «Armar paquete» en y = 675 a 715 de 799 con 1, 2, 3 y 4 sectores (5 eventos) |
| T-82 | Codex | **P1.** CP-357 falla siempre en `f066baa`: Tab cae en el respaldo mientras carga la vista | **cerrado 30/11 (`f73472b`):** CP-357 pasa en la batería, 403 de 403 |
| T-83 | Codex | **P2.** Los títulos del shell salen cortados abajo («Pago», «disponibles», «espacio») | **cerrado 01/12 (`0159779`):** lo arregló T-132, que es el mismo defecto y Claude Code abrió de nuevo por error |
| T-84 | Codex | **P2.** Crear administrador: los dos ojos de contraseña salen como un cuadro vacío | **fuera del congelamiento (JC, 30/11):** queda como mejora futura |
| T-85 | Codex | **P2.** «Mis entradas»: dos botones «Devolver», uno web y uno WinForms | **cerrado 30/11 (`f73472b`):** un solo «Devolver» en Mis entradas |
| T-86 | Codex | **P2.** Catálogo a 1200 × 760: «Ver entradas» queda cortado y hay un hueco de 95 px arriba | **cerrado 30/11 (`6261e43`):** «Ver entradas» en y = 616–657; la vista termina en 677 |
| T-87 | Codex | **P2.** Pago: la vista no ocupa el ancho; queda una barra de desplazamiento en el medio | **fuera del congelamiento (JC, 30/11):** queda como mejora futura |
| T-88 | Codex | **P2.** Armador: el desglose esconde el cargo por servicio detrás de una segunda barra | **fuera del congelamiento (JC, 30/11):** queda como mejora futura |
| T-89 | Codex | **P2 (era P3, 01/12).** Al cambiar el tamaño de la ventana, el nombre del usuario queda pintado dos veces | **cerrado 01/12 (`c9e3f8c`):** cuatro anchos, maximizar y restaurar; un solo nombre; `docs/verificaciones/verificacion-64573ae/` |
| T-90 | Codex | **P3.** Los controles del respaldo, tapados, siguen en el árbol de accesibilidad | abierto (30/11) |
| T-91 | Codex | **P3.** Si Windows cierra la ventana principal sin pasar por la X, el proceso queda vivo | abierto (30/11) |
| T-92 | Codex | **P2.** T-76: esquema claro, reputación apagada y motor en espera más de 1 s (receta) | **parcial:** esquema claro y reputación apagada, hechos (`a070d56`). El motor en espera dura 3 s, no los 60 pedidos: quien lee más de 3 s vuelve a arrancar en frío. Sigue en P3 |
| T-93 | Codex | **P1.** CP-74 (dos filas): sin sectores no se podía agregar el primero | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-94 | Codex | **P2.** CP-82: la misma causa que T-93 | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-95 | Codex | **P2.** CP-160: la prueba mide el estilo, no si el total se ve | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-96 | Codex | **P1.** CP-385: dos ventanas de 823 px | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-97 | Codex | **P1.** CP-359: el respaldo falla sin las DLL | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-98 | Codex | **P3.** CP-188: la prueba busca el aviso viejo | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-99 | Codex | **P3.** CP-391: deja un local sin borrar | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-100 | Codex | **P3.** CP-392: arrastra el local de CP-391 | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-101 | Codex | **P3.** CP-393: arrastra el local de CP-391 | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-102 | Codex | **P3.** CP-371: arrastra el local de CP-391 | **cerrado 30/11:** `f066baa`, la batería lo pasa |
| T-103 | Codex | **P1.** Cancelar el pago dice «La reserva se liberó» y no la libera: el cupo queda tomado hasta que vence. Salir por el menú, igual | **cerrado 30/11 (`6261e43`):** 1 → 0 en la base con Esc, Cancelar pago, Inicio, Mis entradas, Eventos disponibles, Cerrar sesión y la X |
| T-104 | Codex | **P1.** Después de cancelar el pago, el armador queda con «Reservando…» deshabilitado y no se puede reintentar | **cerrado 30/11 (`6261e43`):** «Continuar al pago» habilitado tras Esc y Cancelar; la compra siguiente queda Confirmada |
| T-105 | Codex | **P1.** Esc en «Crear cuenta» recién abierta cierra toda la aplicación, con la vista web y con el respaldo | **cerrado 30/11 (`6261e43`):** Esc vuelve a la bienvenida o al acceso, con la vista web y sin las DLL |
| T-106 | Codex | **P1.** Al abrir varias vistas el foco queda en un control WinForms tapado: en Control de ingreso se pierde el escaneo, en Pago lo que se teclea | **cerrado 30/11 (`6261e43`):** Pago y Control de ingreso reciben lo tecleado sin tocar nada; varios escaneos seguidos. Queda T-113 |
| T-107 | Codex | **P2.** Agregar evento, Agregar sector y Registrar local: rectángulos blancos detrás de los rótulos sobre el fondo gris | **cerrado 30/11 (`6261e43`):** las tres ventanas, sin rectángulos |
| T-108 | Codex | **P3.** Los botones del diálogo propio salen con el borde de abajo cortado | abierto (30/11, `f73472b`) |
| T-109 | Codex | **P3.** Detalles: título «Registrar evento», avisos que tapan campos o duran menos de 3 s, aviso de error en verde, tarjeta que no elige al tocar su cuerpo, CP-403 y CP-404 sin la forma pedida | abierto (30/11, `f73472b`) |
| T-110 | Codex | **P2.** En un clon limpio, la batería apunta por defecto a la instancia de Máximo: borra y recrea su `BddEventAura_Pruebas` si la alcanza | **cerrado 01/12 (`49e4976`):** `vstest` directo en un clon limpio se niega en la inicialización, sin abrir conexión; CP-409. CP-209 exige lo mismo de `Visual.exe`: `tools/Proyecto.ps1` la apunta y la restaura (`7cc5c99`) |
| T-111 | Codex | **P2.** La X de «Mi cuenta» desde cualquier sección que no sea Inicio deja el proceso vivo, sin ninguna ventana | **cerrado 01/12 (`49e4976`):** la X, con el mouse, desde las 9 secciones de Mi cuenta (incluidos ficha, armador y Pago): el proceso termina |
| T-112 | Codex | **P2.** Dos Esc en el Pago cierran la sesión sin preguntar y se pierde el paquete: el foco vuelve a «Inicio», y ahí Esc es «Cerrar sesión» | **cerrado 01/12 (`49e4976`):** dos Esc, despacio y seguidos: el primero libera el cupo (1 → 0 en la base) y vuelve al armador; el segundo pregunta antes de descartar. La sesión sigue |
| T-113 | Codex | **P2.** Control de ingreso: después de tocar «Registrar ingreso» con el mouse, el escaneo siguiente se pierde | **cerrado 01/12 (`49e4976`):** código y clic en «Registrar ingreso», y el escaneo siguiente queda en la base. Queda T-118 (clic con el campo vacío) |
| T-114 | Codex | **P1.** Evento agotado: desde las tarjetas no se llega a la lista de espera (RF-10). La ficha web deshabilita «Armar paquete»; solo se llega por «Ver como tabla» → Comprar | **cerrado 01/12 (`49e4976`):** tarjeta → ficha → «Ver lista de espera» → «Anotarme»: 3 → 4 inscriptos en la base |
| T-115 | Codex | **P2.** Solicitar ser Organizador: rectángulos blancos detrás de los rótulos, como T-107, y «DATOS DEL LOCA» cortado | **cerrado 01/12 (`49e4976`):** sin rectángulos y «DATOS DEL LOCAL» entero |
| T-116 | Codex | **P3.** Ficha: aparece una barra horizontal al elegir un sector o con un aviso arriba; restos de dibujo a la izquierda de Mis entradas y de la revisión después de un diálogo o un aviso | abierto (30/11); **fuera del congelamiento** |
| T-117 | Codex, decide JC | **P3.** `Pruebas/`: dos `u09-confirmacion.png` muestran la ruta con el usuario de Windows; «Juan Cruz» es el nombre de un usuario de prueba en varias capturas. El repositorio es público | **cerrado 01/12 (`8c291e9`):** las dos capturas, sin la ruta; 0 textos de `Pruebas/` con ella. «Juan Cruz» ya no está en ninguna semilla; en `CapturasTandaVisual.cs:69` (la herramienta de capturas) pasó a «Lucía Prueba» por decisión de JC. No lo usa ninguna comprobación |
| T-118 | Codex | **P2.** Control de ingreso: «Registrar ingreso» con el campo vacío deja el foco en el botón; el escaneo siguiente se pierde (0 en la base) y en pantalla sigue «Ingreso válido. Bienvenido.» del anterior. Resto de T-113. Arreglo: devolver el foco al código también cuando no hay nada que registrar | **cerrado 01/12 (`ea53a37`):** clic vacío, Enter vacío, tres clics y espacios devuelven el foco y borran el resultado; el escaneo siguiente queda en la base (0 → 1). El mismo recorrido sobre `muestra-2` falla |
| T-119 | Codex | **P3.** CP-408 busca `vstest` solo en `Microsoft Visual Studio\2022\BuildTools`: en una PC sin las Build Tools 2022 (¿la de Máximo?) falla sin que haya defecto | **cerrado 01/12 (`2b37bb6`):** busca en PATH y con `vswhere` en cualquier edición; si no hay, queda no concluyente (CP-411). Acá encuentra cuatro. No probado en una PC sin Build Tools |
| T-120 | Codex | **P1.** Seguridad SEG-01: un Organizador con un local de capacidad enorme deja vacío el panel del Administrador y hace fallar RPT-01 global (desborde de `int`) | **cerrado 01/12 (`feee1ee`):** local de 2.147.483.647 y de 1.000.001, y sector de 2.000.000.000, rechazados en pantalla y sin fila en la base; con el extremo puesto por SQL, el panel y los cinco reportes muestran datos; `docs/verificaciones/verificacion-64573ae/` |
| T-121 | Codex | **P2.** SEG-02: `GestorCompras.Iniciar` usa precio, nivel y cantidades del objeto que recibe; fuera de la interfaz se compra a $ 1 | **cerrado 01/12 (`8068a68`):** ocho paquetes alterados rechazados, con compras, entradas, reservas y pagos iguales antes y después; precio, servicio y nivel alterados se ignoran y se graban los de la base; `docs/verificaciones/verificacion-64573ae/` |
| T-122 | Codex | **P2.** SEG-03: el contador de intentos (RN-04) se pierde con intentos simultáneos: 24 malos, sin bloqueo | **cerrado 01/12 (`e0b8409`):** 24 simultáneos quedan en 5 y bloquean 15 min; en pantalla, bloquea al quinto y la clave buena no entra; `docs/verificaciones/verificacion-64573ae/` |
| T-123 | Codex, parámetro JC | **P2.** SEG-04: los códigos de recuperación y verificación no tienen límite de pedidos | **cerrado 01/12 (`732ab87`):** al sexto pedido no hay código nuevo (pantalla y 20 simultáneos); el quinto sigue sirviendo y a la hora se vuelve a emitir. El tope está en el código: T-141; `docs/verificaciones/verificacion-64573ae/` |
| T-124 | Codex | **P2.** SEG-05: crear un administrador y los QR rechazados no quedan en la auditoría | **cerrado 01/12 (`e37a92c`):** el alta en pantalla deja actor y cuenta creada; tres QR rechazados dejan el motivo y ninguno el código (auditoría y `errores.log`); `docs/verificaciones/verificacion-64573ae/` |
| T-125 | Codex | **P2.** SEG-06: WebView2 guarda y ofrece los mails y nombres escritos por otros usuarios | **cerrado 01/12 (`41ea5e5`):** con el perfil real, sin lista sobre la contraseña; en el disco, 0 valores de autocompletado (había 22) y 0 contraseñas; `docs/verificaciones/verificacion-64573ae/` |
| T-126 | Codex | **P1.** SEG-07: usar las vistas web no cuenta como actividad (RN-46) y, al vencer, la aplicación **se cierra entera** en lugar de volver al acceso | **cerrado 01/12 (`5c1da75`, `fb5431e`, `64573ae`):** 150 a 206 s de clics solo en la vista web y la sesión sigue; sin tocar nada, avisa, vuelve al acceso con el motivo, campos vacíos y el proceso vivo, en los tres perfiles y con el Pago abierto (la reserva se libera); `docs/verificaciones/verificacion-64573ae/` |
| T-127 | Codex | **P2.** SEG-08: «Reenviar código» del alta revela si el mail ya tiene cuenta y le suma un intento fallido | **cerrado 01/12 (`1a54aa1`):** recorrido **web** completo con cuenta nueva, existente y pendiente: mismo texto, 0 intentos sumados; el código reenviado verifica la cuenta; `docs/verificaciones/verificacion-64573ae/` |
| T-128 | Codex, decide JC | **P2.** SEG-09: se puede pagar un evento suspendido después de reservar | **cerrado 01/12 (`8d6b45b`):** recorrido **web**: pagos 349 → 349, reserva 1 → 0. El aviso no dice la causa: T-139; `docs/verificaciones/verificacion-64573ae/` |
| T-129 | Codex, partes JC | **P3.** SEG-10 a SEG-23: validaciones (CBU de ceros, CUIT, mail, largos), sesión, registro y auditoría | **parcial 01/12:** SEG-22 y SEG-23 hechos por Claude Code en `BaseDatos/` (abajo). SEG-10 a SEG-21, abiertos, de Codex |
| T-130 | Codex | **P2.** Teclado: Tab entra a controles tapados (Eventos del local, Mis locales y las tarjetas del Catálogo); en Eventos del local, con el foco ahí, **Esc no responde**. También en `muestra-2` | **cerrado 01/12 (`3e02f2f`):** Eventos del local con 3, 8 y 26 Tab: Esc vuelve; Mis locales y Catálogo, sin paradas tapadas. Queda el Armador: T-140; `docs/verificaciones/verificacion-64573ae/` |
| T-131 | Codex | **P2.** Teclado: cuando Tab sale de una vista web no puede volver; en Reportes y Auditoría no se llega al gráfico ni a la tabla | **cerrado 02/12:** la parte que faltaba era T-138, cerrado el 02/12 (`d8002ae`) |
| T-132 | Codex | **P2.** Los títulos del shell cortan las letras que bajan («Pago», «Reportes globales»): `Disposicion.cs:110` fija 32 px | **cerrado 01/12 (`0159779`):** «Pago», «Reportes globales» y «Eventos disponibles», enteros; `docs/verificaciones/verificacion-64573ae/` |
| T-133 | Codex, decide JC | **P3.** «Mi cuenta» y «Organizador» no se agrandan ni maximizan | abierto, **decidido 01/12 por delegación: entra como P3**, con el mínimo de 1000 × 680 que ya usa el panel del Administrador (recomendación de la auditoría). Es `Visual/`: lo hace Codex |
| T-134 | Codex | **P3.** Control de ingreso y Mis locales: 100 px vacíos arriba | **cerrado 02/12 (`89cb2ff`):** el título de Control de ingreso queda en y = 125, junto a la barra; Esc vuelve al Organizador; `docs/verificaciones/verificacion-abb785d/` |
| T-135 | Codex | **P3.** Solicitar ser Organizador: rótulos y campos desalineados | abierto (01/12) |
| T-136 | Codex | **P3.** Foco inicial en el documento o en el título en seis pantallas | abierto (01/12) |
| T-137 | Codex | **P3.** Enlaces de 19 a 21 px, sin letras de acceso y sin contraste alto | abierto (01/12) |
| T-138 | Codex | **P2.** Regresión de T-131: en «Mi cuenta» y en Reportes, **con Tab ni con Shift+Tab se llega al menú lateral** (Mi suscripción, Mis entradas, Cambiar contraseña, Catálogo, Ficha, Armador, Pago). Solo se sale con Esc | **cerrado 02/12 (`d8002ae`):** Tab y Shift+Tab reales llegan al menú lateral y vuelven a la vista en Catálogo, Mis entradas, Mi suscripción, Cambiar contraseña, Ficha, Armador, Pago y Reportes; Esc vuelve a Inicio y en Pago libera la reserva; `docs/verificaciones/verificacion-abb785d/` |
| T-139 | Codex | **P3.** Pago de un evento suspendido: no cobra y libera, pero dice «La reserva venció o cambió. Volvé a armar la compra desde eventos.» en lugar del mensaje de RN-09 | **cerrado 02/12 (`50a95ce`):** «El evento fue suspendido. Se liberó tu reserva y no se realizó ningún cobro.»; pagos 349 → 349, reserva 0; `docs/verificaciones/verificacion-abb785d/` |
| T-140 | Codex | **P3.** Armador: tres controles tapados en el recorrido de Tab («¿Cómo funcionan los niveles?», «Ver servicios» y el mapa). Ya estaba en `8f45226` | **cerrado 02/12 (`1a1576d`):** el Tab del Armador pasa de «¿Cómo funcionan los niveles?» al menú, sin controles tapados; `docs/verificaciones/verificacion-abb785d/` |
| T-141 | Codex | **P3.** El tope de 5 códigos por hora está escrito en `GestorCodigosCorreo.cs`: `CLAUDE.md` pide leerlo de `Parametros`. Cuando se haga, agregar también la comprobación del disparador de auditoría en `VerificadorEsquema` y numerar el script (CP-197) | abierto (01/12) |
| T-142 | Codex | **P3.** Agregar sector: el mensaje de la capacidad tapa el rótulo «Precio» | **cerrado 02/12 (`37ae79f`):** el mensaje termina en y = 338 y «Precio» empieza en 346; 0 filas; `docs/verificaciones/verificacion-abb785d/` |
| T-143 | Codex | **P3.** Solicitudes con la imagen dañada (puesta por SQL): no se cierra, pero la vista previa queda en blanco y dice «imagen validada» | **cerrado 02/12 (`02c6b42`):** «No se pudo abrir la imagen adjunta…» y «Aprobar» deshabilitado; la aplicación sigue; `docs/verificaciones/verificacion-abb785d/` |
| T-144 | Codex | **P2.** Regresión: el acceso abre con el foco en «← Bienvenida», no en «Mail»; lo que se escribe se pierde. En `8f45226`, foco en «Mail»; falla en `64573ae` y en `abb785d` (tanda de T-131/T-138, no el pulido). Probable: el foco inicial de `PanelWebMotor.EnfocarVista`. **Frena `muestra-3`** | **cerrado 03/12 (`e1bd119`):** sin hacer clic, lo escrito queda en «Mail» en Acceso y Recuperar y en «Nombre» en el paso 2 del Alta (en el paso 1, el foco está en la opción de perfil); verificado en `b577803` y `b9de1b4`; `docs/verificaciones/verificacion-b577803/` |
| T-145 | Codex | **P3.** No verificable a 1100 × 720: «Mi cuenta» no baja de 1216 × 799 (T-133), así que la barra horizontal de la Ficha con 4 sectores que informó Codex no aparece con la ventana real (a 1216 × 799, sin barra). Se revisa cuando se haga T-133 | abierto (02/12) |
| T-146 | Codex | **P2.** Administrar evento (vista web, `1928744`): en un evento sin sectores, se ve «Este evento todav?a no tiene sectores. Agreg? uno para ofrecer entradas.». Las tildes se perdieron en `Visual/Web/administrar-evento.html:36`; el resto de los archivos migrados están bien. Aparece en el guion: es lo primero que ve un Organizador nuevo. **Deja fuera de `muestra-3` a T-68, T-69 y T-73** | **cerrado 03/12, verificado en `db7904a`:** en un evento nuevo sin sectores se lee «Este evento todavía no tiene sectores. Agregá uno para ofrecer entradas.», con sus tildes |
| T-147 | Codex | **P3.** Administrar evento (web): el aviso verde «El evento ya está publicado…» tapa la mitad de «Cambiar portada» mientras se muestra | **cerrado 03/12, verificado en `db7904a`:** al publicar, el aviso verde queda debajo de la cabecera y «Cambiar portada» se ve entera |
| T-148 | Codex | **P3, existía antes.** CP-125 «Reserva vencida activa prioridad» falló 1 de 4 corridas sobre `b577803`. `MarcarVencidas` guarda `CupoLiberadoEl=@Ahora`, la hora de la aplicación redondeada por `datetime` (`Datos/RepositorioCompras.cs:486`), y la ventana exige `CupoLiberadoEl <= GETDATE()` (`RepositorioSectores.cs:123`): si la compra siguiente llega en el mismo milisegundo, la ventana de prioridad todavía no empezó. Viene de `1525202`. No se alcanza con un uso real. Arreglo probable: `GETDATE()` en el `UPDATE`. **No se cambia la prueba** | **arreglado por Codex en `86693aa` (CP-443).** Se da por cerrado con las dos corridas de la batería de `muestra-4`: ver la verificación del 03/12 |
| T-149 | Codex | **P2.** La aplicación acepta cuatro categorías (`Repo/GestorEventos.cs:21`: Concierto, Deportivo, Teatro y Cultural) y la semilla de demostración del 03/12 usa ocho: Concierto, Teatro, **Stand-up**, Deportivo, **Festival**, **Infantil**, **Danza** y **Gastronomía**. Hoy esos eventos se ven en el catálogo, pero el filtro por categoría (`frmEventosCliente.cs:104`, `catalogo.js`), el alta de eventos (`frmAgregarEvento.cs:56`) y el reporte por categoría (`frmReportes.cs:145`) no los ofrecen, y editar uno de ellos falla en `ValidarEvento` (`GestorEventos.cs:368`). Pedido: sumar las cuatro a `GestorEventos.Categorias` sin quitar Cultural (la usan pruebas y un evento en revisión), y un ícono o color por categoría si el catálogo los usa. `Eventos.Categoria` es `VARCHAR(20)`: alcanza. Caso de prueba nuevo | **cerrado 03/12 (`db7904a`, CP-451 y CP-452), verificado en pantalla:** el alta ofrece las nueve categorías; un evento creado en Stand-up se pasó a Gastronomía y SQL lo guardó; los chips del catálogo y el reporte «Por categoría» muestran las ocho de la semilla |
| T-150 | Codex | **P3.** `Eventos.Descripcion` (`NVARCHAR(400)`, `BaseDatos/17-descripcion-eventos.sql`, también en `01-esquema.sql`) tiene una descripción breve por evento en la semilla de demostración. Mostrarla en la ficha del evento (y, si entra, en la tarjeta del catálogo) y leerla en `RepositorioEventos`. Sumar la migración 17 a `Datos/VerificadorEsquema.cs` y a `Pruebas/BaseDePrueba.cs` | **cerrado 03/12, verificado en `deab854`:** la ficha de Brisa Norte muestra la descripción guardada en SQL; CP-197 vuelve a pasar porque `840d023` registra la migración 17 |
| T-152 | Codex | **P3.** Los comentarios de CP-444 a CP-447 no llevan RF ni regla (`// CP-444 - Catalogo: …`), así que `tools/Matriz/Extraer.py` no los cuenta en la matriz; CP-447 cubre RN-55. Agregar `RF-03` (444, 445), `RF-04, RN-08` (446) y `RF-04, RF-05, RN-12, RN-55` (447), como pide la definición de terminado. **Sumado el 03/12:** las filas de CP-451 y CP-452 no llevan `DisplayName` con el ID | **comentarios de CP-444 a CP-447 arreglados por Codex en `deab854`.** Queda abierto solo el `DisplayName` de CP-451 y CP-452 |
| T-151 | Codex | **P3.** Nombres fijos de un artista real en la interfaz: «Duki en Rosario» en `Visual/Web/armador-paquete.html:23`, `armador-paquete.js:326` (datos de vista previa) y `muro.js:9-16` (muro de la bienvenida, con nombres de la semilla vieja). La semilla de demostración lo renombra «Brisa Norte en Rosario» y cambió casi toda la agenda: tomar los nombres de la base o usar los de la semilla nueva. La semilla base (`02-semilla.sql`) y las pruebas pueden seguir con el nombre viejo: no se ven en la demostración | **cerrado 03/12, verificado en `deab854`:** el armador y la bienvenida ya no dicen «Duki»; CP-454 pasó en la batería |
| T-153 | Codex | **P2.** Catálogo del cliente (`Visual/Cliente/frmEventosCliente.cs`, `DisponerBusqueda`): con el catálogo web visible, la barra vieja de Windows Forms queda arriba con el buscador, el combo de categoría «Todas», la fecha y «Buscar», y **debajo asoman los bordes de una segunda fila de cuadros**, cortados por el panel web (y ≈ 248 a 258, a 1200 × 760 y a pantalla completa; capturas `p1-catalogo` y `p5-catalogo-grande` de la verificación del 03/12). Además hay **dos filtros de categoría y dos de fecha** que no se enteran uno del otro: el combo «Todas» y los chips, el selector de fecha y «Fecha» de «Más filtros». Con el combo en Teatro y el chip en Concierto da 0 eventos. Pedido: que no asome nada detrás del panel, y dejar en la barra solo el buscador de texto y «Buscar» (el guion busca `jazz` y `Brisa` ahí) | **cerrado 04/12, verificado en `7c51812`:** un solo juego de filtros (buscador, «Buscar» y chips); no asoma nada de la barra vieja (`q2-catalogo-1200`). «Mi cuenta» sigue sin agrandarse (T-133), así que la ventana mínima y maximizada se tomaron de CP-455 a 96 y 144 DPI |
| T-154 | Codex | **P2.** «Nunca una letra» (pedido de JC para `muestra-4`): el armador de paquete muestra en la cabecera un cuadro con la **inicial del evento** («F» en Festival Cumbre del Litoral, captura `p11-tope-4-mas-3`) aunque el evento tiene foto (`armador-paquete.js`, `#evento-inicial`). Lo mismo en «Agregar evento» antes de elegir imagen: un cuadro oscuro con la «V» (`p15-registrado`). Pedido: la portada del evento en el armador, y en el alta la portada generada por categoría (la del catálogo sin foto) | **cerrado 04/12, verificado en `7c51812`:** el armador muestra la foto del evento y «Agregar evento», un ícono por categoría (`q3-armador`, `q4-agregar`) |
| T-155 | Codex | **P3.** Ficha del evento, mapa de sectores: «1 disponibles» (`Visual/Web/ficha-evento.js`, `${s.disponibles} disponibles`). Con 1 tiene que decir «1 disponible». Se ve en «Noches de jazz en el puerto», sector «Mesas frente al escenario», en la semilla de demostración | **cerrado 04/12, verificado en `7c51812`:** «Mesas frente al escenario 1 disponible», igual que SQL (`q3-ficha-jazz`) |
| T-156 | Codex | **P3.** Catálogo: el chip «Cultural» aparece aunque no haya ningún evento de esa categoría en cartelera (en la semilla de demostración, el único Cultural está en revisión) y lleva a «No encontramos eventos con esos filtros». Mostrar solo las categorías con eventos, o dejarlo como está y avisarlo en el guion: decide JC | **cerrado 04/12, verificado en `7c51812`:** solo chips con eventos; con la semilla de demostración no aparece Cultural, y con una base de 2 eventos quedan Todas, Concierto y Deportivo (`q14-dos-eventos-catalogo`) |
| T-157 | Codex | **P1.** Batería de `deab854` (y de `db7904a`): **CP-104 «Diez ingresos simultáneos admiten exactamente uno durante cien rondas» falla en las 4 corridas** con `ReglaNegocioException: Podés comprar hasta 6 entradas por evento; ya tenés 6.` (`GestorCompras.ValidarTopeEntradasParaEvento`, `Repo/GestorCompras.cs:46`). La prueba prepara sus entradas comprando más de 6 para un mismo cliente y evento, y RN-55 (`84dd13a`) ahora lo impide. Decidir con JC si se ajusta la preparación (otro cliente por ronda) sin tocar lo que la prueba comprueba | **cerrado 04/12 (`b2b2f10`):** un titular distinto por ronda; la contienda por el mismo QR y el conteo SQL no cambiaron. Pasó en las dos corridas de `7c51812` |
| T-158 | Codex | **P1.** **CP-16 «Búsqueda sin filas editables» falla en las 4 corridas** con `TargetParameterCountException`: la prueba llama por reflexión a `CargarEventos` con 3 argumentos (`Pruebas/PruebasInterfaz.cs:126`) y `ba403c3` le agregó un cuarto, `reiniciarFiltros` (`frmEventosCliente.cs:248`). Un parámetro opcional no se completa por reflexión | **cerrado 04/12 (`2a906be`, `60de9ce`):** pasa el cuarto argumento y fija el respaldo nativo; conserva las mismas aserciones. Pasó en las dos corridas de `7c51812` |
| T-159 | Codex | **P1.** **CP-437 «Administrar evento conserva preventa, sectores y Escape en la vista web» falla en las 4 corridas:** «Guardar preventa debe mostrar el aviso de confirmación sin salir de la vista web» (`PruebasInteraccionPantallas.cs:720`, desde la línea 1804). Probable origen, a confirmar: `fa03441` (T-147, avisos) o `db7904a` (T-149). No se verificó a mano | **cerrado a medias 04/12:** CP-437 pasa en las dos corridas de `7c51812`, pero en la ventana real con tres sectores el aviso queda fuera de la vista: sigue en **T-162** |
| T-160 | Codex | **P3, intermitentes.** En la primera corrida de `deab854` fallaron además CP-440 («La interfaz no terminó en 120 segundos») y CP-382 («Escape del modal no debe abrir ni volver a Inicio»); en la segunda pasaron. En la primera corrida de `db7904a` falló CP-408 (`btnHistorial`) y en la segunda pasó. No se sabe si hubo uso de la PC durante esas corridas: repetirlas con el escritorio libre antes de buscar una causa | **cerrado 04/12:** CP-408, CP-440 y CP-382 pasaron en las dos corridas de `7c51812` (500/500 y 500/500) |
| T-161 | Codex | **P2, proceso.** JC abrió la aplicación con su cuenta y vio 2 eventos: estaba en su base de trabajo, no en la de demostración, y **nada en la pantalla dice a qué base está conectada**. Máximo o un jurado pueden tropezar igual. La conexión se lee solo de `Visual.exe.config` (`Datos/Conexion.cs:30`); por eso `tools/IniciarDemostracion.ps1` copia el ejecutable a `%LOCALAPPDATA%\EventAura\Demostracion` y apunta esa copia. Pedido: (a) que la barra de título diga la base cuando no es la de trabajo, por ejemplo «EventAura · Demostración» si `Initial Catalog` termina en `_Demostracion` y «EventAura · Pruebas» si termina en `_Pruebas`, sin mostrar la instancia; (b) opcional: que `Conexion` acepte una variable de entorno del proceso, `EVENTAURA_BASE`, que reemplace solo `Initial Catalog` y únicamente si termina en `_Demostracion`, para que el lanzador no necesite la copia. Caso de prueba nuevo para (a) | **cerrado 04/12, verificado en `7c51812`:** la barra dice «Bienvenida · Demostración», «Mi cuenta · Demostración», etc., en la copia que abre `tools/IniciarDemostracion.ps1`. `EVENTAURA_BASE` quedó fuera (era opcional) |
| T-162 | Codex | **P2, T-159 cerrado a medias.** Administrar evento (web), en la ventana real de 840 × 540 con un evento de tres sectores (Brisa Norte en Rosario, semilla de demostración): para llegar a «Guardar preventa» hay que desplazarse, y el aviso «Preventa para suscriptores hasta el 15/01/2027 20:30.» aparece arriba, fuera de la vista (`#aviso-publicacion` después del `header`; UI Automation lo informa con `IsOffscreen=True`). Se guarda bien en SQL, pero **el usuario no ve ninguna confirmación**. CP-437 pasa porque prueba un evento de un solo sector, sin desplazamiento. Pedido: que el aviso se vea donde está el botón (junto al formulario o fijo arriba del área visible) y que CP-437 lo compruebe con tres sectores y la preventa habilitada. Capturas `q6-preventa-guardada` y `q8-tras-guardar` de la verificación del 04/12 | **cerrado 06/12, verificado en `60e8b35` (Claude Code, clon limpio):** con Brisa Norte (3 sectores) en 856 × 547, «Preventa para suscriptores hasta el 15/01/2027 20:30.» queda fijo arriba y a la vista; SQL lo guarda (`docs/AUDITORIA-RECORRIDO-2026-12-06.md`, `a26-tras-guardar`) |
| T-163 | Codex | **P2.** Catálogo con 0 resultados (buscar `zzzz`): aparece el botón **Comprar** de la vista nativa y, al tocarlo, un aviso verde «Elegí un evento de la lista para ver sus entradas.» que empuja el contenido. Con el catálogo web no debe verse ninguno de los dos (misma familia que T-153). H-04. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **cerrado 06/12, verificado en `60e8b35`:** con 0 resultados, 1 resultado y filtros combinados no aparece **Comprar** ni el aviso verde (`a2-zzzz`, `a3-danza-jazz`) |
| T-164 | Codex | **P2, decide JC.** Por RN-05 (perfil único), un Cliente aprobado como Organizador pierde «Mis entradas» y «Mi suscripción»: la entrada y la suscripción pagadas quedan inaccesibles, y la solicitud no lo advierte. Opciones: avisarlo en «Solicitá ser Organizador» y en la aprobación, o dejar acceso de lectura a sus entradas. Cualquiera de las dos toca la documentación de RN-05. H-10. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **Decidido por JC (06/12): aviso con confirmación; RN-05 no cambia. Cerrado 06/12, verificado en `60e8b35`:** el formulario avisa la pérdida de entradas y suscripción (RN-05); sin marcar «Entiendo y quiero continuar» sale «Confirmá que entendés el cambio de perfil…» y SQL no crea la solicitud (probado con Oro, con todo lo demás válido); marcándolo, se crea (`a16-oro-sin-aceptar`, `a15-sin-aceptar`) |
| T-165 | Codex | **P2.** Agregar evento (web): con fecha pasada, «Registrar» no muestra nada y no guarda; con fecha futura tampoco se ve «Evento guardado como borrador…». Probable: `Avisos.Regla` y `Avisos.Informativo` en `frmAgregarEvento.cs:178-189` muestran el aviso en la parte Windows Forms tapada por la vista web. Revisar las demás pantallas web que llaman a `Avisos.*`. H-11. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **cerrado 06/12, verificado en `60e8b35`:** fecha pasada: «La fecha del evento debe ser futura.» y sin fila en SQL; fecha futura: «Evento guardado como borrador. Agregale un sector para publicarlo.» (`a22-fecha-pasada`, `a22-fecha-futura`). Agregar sector sigue mudo ante una regla: **T-175** |
| T-166 | Codex | **P3.** Validación de a un error: Pago (vencimiento y código), Solicitar ser Organizador (CUIT, teléfono, documentación) y Agregar evento (categoría y fecha) marcan uno por vez. En Crear cuenta, el correo inválido no queda marcado y el resumen cuenta 2 de 3. H-01, H-06. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | abierto (04/12) |
| T-167 | Codex | **P3.** Búsqueda del catálogo: distingue tildes (`raices` no encuentra «Raíces»). Con 0 resultados por texto, la sugerencia habla de categoría, ciudad o fechas, y los chips desaparecen salvo «Todas». H-02, H-03. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **cerrado 06/12, verificado en `60e8b35`:** `raices` y `RAICES` encuentran «Raíces»; búsqueda vacía con los 8 chips; la sugerencia con 0 resultados habla del nombre y la dirección (`a2-raices`, `a2-vacia`) |
| T-168 | Codex | **P3.** Pago rechazado: «Se liberaron las entradas. Podés reintentar antes de que venza la reserva.» mientras el reloj «Reserva» sigue corriendo y SQL ya liberó el cupo. Unificar el mensaje con lo que pasa. H-05. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **cerrado 06/12, verificado en `60e8b35`:** «Pago rechazado… Cupo liberado. Podés reintentar si queda cupo.» con el reloj «Reintento», SQL libera el cupo y el segundo pago se aprueba (`a12-rechazo`, `a12-aprobado`) |
| T-169 | Codex | **P3.** Compra confirmada lista «Entrada 1» sin sector; Mis entradas muestra el código en texto pero no el QR ni un acceso al PDF, y «devuelto $ 0,00» en compras sin devolución. H-07. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | **QR cerrado 06/12, verificado en `60e8b35`:** **Ver QR** en Mis entradas; los 6 QR decodificados coinciden con `Entradas.CodigoQR`; ya no sale «devuelto $ 0,00». Lo de «Entrada 1» sin sector en Compra confirmada sigue: **T-177** |
| T-170 | Codex | **P3.** Solicitar ser Organizador: el responsable se guarda sin normalizar (`juan  cruz riggio`) y el campo no se completa con el nombre de la cuenta. H-08. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | abierto (04/12) |
| T-171 | Codex | **P3.** Confirmaciones y títulos: en Solicitudes de Organizador, «Solicitud aprobada y local creado.» sale chico y gris al pie y la selección salta. Barra de título distinta del título de la pantalla en Agregar evento, Solicitar ser Organizador, Solicitudes y Ficha/Armador. H-09, H-13. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | abierto (04/12) |
| T-172 | Codex | **P3.** Auditoría: nombres internos («Código emitido: TelefonoOrg», «Verificacion» sin tilde, «SolicitudOrganizador») y un teléfono en la columna «Correo». También «Rechazado: YaUsado», «Rechazado: OtroEvento» y «Rechazado: Inexistente» en el control de ingreso (H-27, 06/12). H-12. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | abierto (04/12) |
| T-173 | Codex | **P3.** Estados vacíos y foco: Inicio del cliente con «Ver eventos» y «Explorar eventos» al mismo destino; Inicio del Organizador nuevo sin «Crear evento»; «Eventos del local» vacío con «Agregar evento» dos veces; doble marco de foco en Mis entradas y Mi suscripción, y el círculo pegado a «Mensual». H-14, H-15. Recorrido del 04/12, `docs/AUDITORIA-RECORRIDO-2026-12-04.md` | abierto (04/12) |
| T-174 | Codex, después de que decida JC | **P3, decide JC.** Desde T-161, la barra de título dice la base con cualquier catálogo: «· Demostración», «· Pruebas» o «· Trabajo» (`Visual/FormularioEventAura.cs`, `EtiquetaDeBase`). Las capturas del documento se toman con una base de demostración, así que todas las figuras van a llevar «Mi cuenta · Demostración». Opciones: (a) aceptarlo; (b) recortar la barra de las figuras; (c) que una base terminada en `_Capturas_Demostracion` no lleve etiqueta, con su caso de prueba. Salió del plan del documento del 06/12 (`docs/PLAN-DOCUMENTO.md`, (a) dato 4) | **cerrado 06/12, decidido por JC: (a) se acepta.** Las capturas llevan «· Demostración» en la barra de título; no se cambia |
| T-175 | Codex | **P2** (JC lo mantiene en P2, 07/12; encargado a Codex con T-176 a T-182). Agregar sector (vista web): si la suma de los sectores supera la capacidad del local (Galpón 17, 3000: Campo de 100 y después `Pullman` de 2950, o un sector de 5000), **Agregar sector no muestra nada**; no guarda (bien), pero el organizador no sabe por qué ni cuánto queda. Probable: `Avisos.Regla("Agregar sector", ex)` en `Visual/Propietario/frmAgregarSector.cs:111`, la sobrecarga sin formulario, igual que T-165 antes de su arreglo. Revisar las demás pantallas web con `Avisos.Regla` sin formulario (quedan 15 archivos con llamadas a `Avisos.*`). H-20, `docs/AUDITORIA-RECORRIDO-2026-12-06.md`, `g9-excede` | **cerrado (08/12)**: `127c6f8`. Verificado en pantalla sobre `67145db`: 5000 y luego 2950 muestran «La capacidad del local es 3000; ya asignaste 0 (100); quedan 3000 (2900).» bajo el campo, con foco en Capacidad, y SQL no crea el sector; 2900 suma 3000 |
| T-176 | Codex | **P3.** Avisos efímeros: «Hay lugares disponibles en Clásico Rosarino…» al iniciar sesión se borra a los 6,5 s y no queda en la tarjeta «Lista de espera» de Inicio, que solo dice «1 inscripción». Los avisos de error de `AvisosEnPantalla` se borran a los 3 s (`Visual/AvisosEnPantalla.cs:15`). Que el de disponibilidad quede en Inicio hasta que se lo cierre. H-21 | **cerrado (08/12)**: `a115692`, `72477c1`. El aviso sigue en Inicio a los 40 s y se va con **Cerrar aviso** |
| T-177 | Codex | **P3.** Compra confirmada lista «Entrada 1», «Entrada 2», sin sector (resto de T-169). H-22 | **cerrado (08/12)**: `a606d03`. «Entrada 1 · Platea», «Entrada 2 · Campo», igual que SQL (pedido de la verificación) |
| T-178 | Codex | **P3.** Inicio del Organizador no se actualiza al volver: después de crear y publicar un evento, Galpón 17 sigue en «4 eventos» y «Próximos eventos» no lo muestra hasta volver a iniciar sesión. H-23 | **cerrado (08/12)**: `70c38d5`. Al volver, Galpón 17 pasa de «4 eventos» a «5 eventos» y aparece «08/01 21:00 · 0 vendidas» |
| T-179 | Codex | **P3.** Plurales con paréntesis: «Devolver 1 entrada(s)», «¿Devolver 1 entrada(s)?» (Mis entradas) y «4 inscripto(s), 0 con suscripción» (Listas de espera). H-24 | **cerrado (08/12)**: `4ef4302`. «Devolver 1 entrada», «Devolver 2 entradas», «¿Devolver 2 entradas?», «4 inscriptos»; sin «(s)» en el código. Queda T-185 |
| T-180 | Codex | **P3.** Administrar evento: con la preventa «Habilitada» y sin fecha, **Guardar preventa** muestra la validación del navegador, «Rellena este campo.» (castellano de España), en vez del mensaje de la aplicación. H-25 | **cerrado (08/12)**: `d78370b`. «Ingresá la fecha y hora de fin de la preventa.» junto al campo, foco en el día, SQL NULL |
| T-181 | Codex | **P3. Decisión de JC (07/12): RPT-05 arranca con todo el historial** (el período por defecto cubre desde el primer evento hasta el último, incluidos los próximos). RPT-05 con el período que trae (1/10 a hoy) sale vacío en la demostración: el período es por fecha del evento y las listas de espera son de eventos futuros. Con «Hasta» en 2027 aparece Clásico Rosarino. Opciones: que RPT-05 traiga por defecto un período que incluya los eventos próximos, o dejarlo y decirlo en las guías (ya está en `GUION-PRESENTACION.md`). H-26 | **cerrado (08/12)**: `c7969e4`. Organizador: 04/01/2027 a 26/02/2027, su primer y su último evento; Administrador: 08/11/2026 a 22/03/2027, los 43 eventos. Clásico Rosarino aparece sin tocar las fechas |
| T-182 | Claude Code | **P2** (decisión de JC, 10/12). Sesión inactiva: un cambio de pantalla automático reinicia el reloj de los 15 minutos. Paula en Pago sin tocar nada desde las 19:26:01; la reserva vence a las 19:35:59 y la vista vuelve sola a la ficha; el aviso sale a las 19:50:07 y el cierre a las 19:51:08 (25 minutos sin entrada; `GetLastInputInfo` daba 1511 s). Probable: `PanelWebMotor.cs:165-175` registra como actividad un `pointermove` con `isTrusted`, que Chromium genera cuando la página cambia bajo un puntero quieto. Que cuente la entrada real (`ControlSesionInactiva` ya usa `GetLastInputInfo`) o solo `keydown`/`pointerdown`/`wheel` y movimientos con desplazamiento. H-28, `docs/AUDITORIA-RECORRIDO-2026-12-06.md`, sección 5 | **cerrado 10/12 (`323c1dd`):** la causa no era la Ficha sino cualquier vista web que reaparece sola: Windows le envía un movimiento sintético que Chromium entrega como confiable. Ahora el aviso de actividad de una vista cuenta solo si `GetLastInputInfo` registró mouse o teclado reales en los últimos 1,5 s. CP-475 (nuevo, reutiliza la vista ya usada) falla sin el arreglo; CP-474 ahora mueve el mouse con SendInput. En la aplicación real, con reserva de 1 min y sesión de 3: última entrada 16:30:39, la Ficha vuelve 16:31:42 y la sesión cierra **16:33:42**; `docs/verificaciones/t182-reabierto/` |
| T-183 | Claude Code (autorizado por JC, 07/12) | **P3.** Semilla de demostración: la descripción de Clásico Rosarino decía «Entradas numeradas en tres sectores», y la aplicación vende por sector. Ahora dice «El partido más esperado del año. Entradas por sector: los tres se agotaron en la preventa.» (`BaseDatos/semilla-demostracion.sql`). Comprobación por SQL con `IniciarDemostracion.ps1 -SinAbrir`: «Problemas: ninguno». H-29 | **cerrado (07/12)** |
| T-184 | Claude Code | **P3.** Reportes (Organizador y Administrador): para UI Automation, el selector de reporte se llama «Hasta» y el de evento también; un lector de pantalla anuncia «Hasta» en el combo de RPT-01…05. Visto el 08/12 sobre `67145db` (`frmReportes`); a confirmar si viene de antes de T-181 | **cerrado (09/12):** `cb03a81`. CP-473: el selector de reporte se anunciaba «Hasta» (rojo); ahora «Reporte», «Desde», «Hasta» y el filtro con su rótulo (Categoría, Evento o Corte) |
| T-185 | Claude Code | **P3.** RPT-05, lectura: «1 de los 1 eventos no están agotados según RN-10…» cuando el único evento con lista tiene cupo (Clásico Rosarino con un sector agregado). Concordancia en `Repo/ReporteDemandaInsatisfecha.cs:85`, texto de la Sección 9 que el barrido de T-179 no alcanzó | **cerrado (09/12):** `c5918b8`. CP-472 con 0, 1 y N eventos e inscriptos (rojo 4 de 6). Barrido de los demás contadores de `Repo/` y `Visual/`: RPT-01, Mis entradas, Inicio, catálogo y ficha ya concordaban |
| T-186 | Claude Code | **P3.** Reportes globales en el tamaño mínimo (1000 × 680): el selector «Hasta» queda cortado con un recuadro suelto a su derecha y la casilla dice «Solo eventos» (falta «agotados (RN-10)»). Maximizado se ve bien. Captura `b-admin-reportes-min` de la verificación de `67145db` | **cerrado (09/12):** `8028cbf`. CP-473, achicando desde maximizado: la casilla necesitaba 213 px y tenía 148 (rojo); ahora entra entera y el filtro cede ancho. Reportes entra en el panel al mínimo y maximizado |
| T-187 | Claude Code | **P3.** Eventos en revisión (Administrador), **Rechazar y devolver** sin motivo: «Escribí el motivo del rechazo.» sale con el estilo verde de los avisos informativos y tapa el título del evento elegido. Captura 49 de `docs/capturas/final/` (08/12, `muestra-5`) | **cerrado (09/12):** `8190755`. CP-471 con clic real: el motivo vacío marca el campo con el color de error, debajo del campo, con el foco en él, sin aviso flotante ni tapar título o acciones; SQL sigue en revisión. Los demás errores de la pantalla salen en rojo (`Avisos.Error`) |
| T-188 | Codex (`Pruebas/`) | **P3.** `Pruebas\CapturarReforma.ps1 -Respaldo` no corre: «No se encontró SistemaEntradas.sln subiendo desde %TEMP%\EventAura-Capturas-Respaldo-…» (`BaseDePrueba.RaizDelRepositorio`). Sin `-Respaldo` termina en 0. Frena la línea 2 del paso 2 de `docs/PROCEDIMIENTO-150.md` (JC-R12). Visto el 08/12 a 100 % sobre `muestra-5` | abierto (08/12) |
| T-189 | Claude Code (`tools/`) | **P3.** `tools\CapturasInstructivo\VerificarEscala.ps1` quedó viejo: `Captura.cs` arma la compra nativa con un usuario propio, la aplicación responde «Solo puede operar sobre los datos de tu propia cuenta» y la comprobación busca `btnComprar` y `btnVolver`, ocultos con la vista web. Además la imagen copia la pantalla entera, con las ventanas de atrás. Rehacerlo sobre el armador web; mientras tanto, el procedimiento del 150 % usa las capturas 51 y 52 y el paso a mano | **cerrado (09/12):** a 100 % termina en 0: entra como Paula, arma 6 entradas, los cuatro servicios y el seguro ($ 458.125, igual que la cuenta a mano) y comprueba la ventana, «Continuar al pago», «Volver a eventos» y el total. Captura solo la ventana (reintenta si una notificación de Windows queda encima). La ventana del cliente no se maximiza (T-133): lo anota y no lo cuenta como falla. `docs/verificaciones/t189/` |
| T-190 | Claude Code | **P3.** Evidencia de CP-428: desde `57fa8e9` compara el cuadro ya presentado por DWM (`DwmFlush`) con el repintado completo, en lugar del tomado apenas después del cambio de tamaño. Mostrar que la versión nueva sigue en rojo sin el arreglo de T-89 (`ResizeRedraw`, `c9e3f8c`) y en verde con él. `docs/REVISION-PRUEBAS-MODIFICADAS-2026-12-08.md` | **cerrado (09/12):** sin `ResizeRedraw` falla 3 de 3 con el mensaje de T-89; con el arreglo pasa 3 de 3. Clon `C:\EA	190`; evidencia en `docs/verificaciones/t190/` |
| T-191 | Claude Code | **P3.** Reportes globales: achicada al mínimo y después maximizada, los selectores de Reporte y Categoría quedan dibujados en tramos (bordes viejos de la disposición del mínimo), aunque se navegue y se vuelva. Abierta ya maximizada se ve bien. **Ya estaba en `muestra-5`.** Una vez, al achicar, quedaron recuadros sueltos que se fueron al repintar. Capturas `pantalla-max*.png`, `m5-min-max.png`, `t186-minimo.png` de `docs/verificaciones/sesion-b-2026-12-09/` | **limitación** (10/12): no entra antes del congelamiento; se ve bien si la ventana se abre ya maximizada |
| T-192 | Claude Code | **P3.** Accesibilidad de Reportes: los selectores de fecha se exponen a UI Automation con su valor («9/12/2026») y no como «Desde» o «Hasta». CP-473 lo mide con `AccessibilityObject` dentro del proceso, que no es lo que ve un lector de pantalla | **limitación** (10/12): el nombre accesible del selector de fecha nativo lo arma Windows con el valor; corregirlo pide un objeto accesible propio |
| T-193 | Claude Code | **P3.** RPT-05, lectura: el «$» queda al final de un renglón y el importe en el siguiente («($» / «24.498)»). Falta un espacio duro entre el signo y el número | **cerrado 10/12 (`ce44d61`):** `Pesos` une el «$» con un espacio duro. CP-481 falla sin el arreglo |
| T-194 | Claude Code (`Pruebas/`) | **P3.** Arnés: entre `ExigirVentanaEventAura` y el `SendInput` o `SendKeys` puede colarse otra aplicación, y la tecla le llega a ella (2 Escape a una ventana que retenía el frente cada 10 ms, durante CP-357). No da falsos verdes: la prueba falla igual | **limitación** (10/12): no da falsos verdes; correr la batería con la PC libre |
| T-195 | Claude Code | **P3.** `errores.log`: «[carga] pantalla=pago etapa=dom» se escribe una vez por segundo mientras el Pago está abierto (663 líneas en una reserva de 10 minutos) | **cerrado 10/12 (`744b237`):** la etapa «dom» se anota solo en el primer dibujo. CP-483 falla sin el arreglo (8 líneas en 5 s) |
| T-196 | Claude Code | **P3.** Textos: «seguro No» en Mis entradas; «Concierto · EnRevision» en Administrar evento; el código de correo errado dice «Solicitá uno nuevo» aunque el mismo código sigue sirviendo, y no dice cuántos intentos quedan; el error de CUIT en Solicitar ser Organizador sale en gris; «Ya podés asignarle entradas» al agregar un sector | **cerrado en parte 10/12 (`4815c95`):** «En revisión» y «con seguro / sin seguro» (CP-482, rojo sin cada arreglo). **Quedan como limitación:** el aviso del código de correo errado, el color del error de CUIT y el aviso al agregar un sector |
| T-197 | Claude Code | **P3.** Catálogo: con 0 resultados (`zzzz` después de `raices`) queda el chip «Danza» de la búsqueda anterior | **limitación** (10/12): el arreglo se revirtió antes del congelamiento. Choca con T-167 (CP-463 pide los chips con 0 resultados) y, si con 0 resultados se dibujan todas las categorías, CP-357 encuentra que Tab repite un elemento del catálogo vacío reciclado (reproducido corriendo CP-479 y CP-357 juntas). Queda el comportamiento de `muestra-5`; la evidencia está en `docs/verificaciones/pulido-2026-12-10/t197-*` |
| T-198 | Claude Code | **P3.** Armador, cliente con entradas previas (Oro, Noches de jazz): el contador «0 de 5» se parte en tres renglones junto al texto de los topes | **cerrado 10/12 (`aa18116`):** el contador no se parte. CP-480 falla sin el arreglo (54 px, tres renglones) |
| T-204 | Claude Code | **P2** (Sesión B2, 11/12; bloquea `muestra-6`). CP-475 falla en las 4 baterías y 3/3 aislada sobre `55b4c1d`: `Assert.IsTrue(SetCursorPos(...))`, línea 3906 | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`9b724a2`). Mientras Mis entradas está oculta, CP-475 muestra en su lugar una ventana propia (la «otra pantalla», como el Pago), espera a tenerla al frente y recién entonces mueve el puntero. La exigencia no cambia. Verde 3/3 junto con CP-474. Sin el arreglo de T-182 falla en la aserción correcta: la vista que reaparece renovó la sesión (`docs/verificaciones/t204/`). Las otras llamadas a `SetCursorPos` y `SendInput` (`ClicReal`, `MoverReal` y CP-474) ya exigían el primer plano |
| T-205 | Claude Code | **P2** (Sesión B2, 11/12). Alta con el correo caído: sale «No pudimos enviar el correo. Revisá tu conexión y reintentá.», pero **la cuenta ya quedó creada** (SQL: `CorreoVerificado=0`, sin código). Al reintentar, como pide el mensaje, sale «Ya existe una cuenta con ese correo.» | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`15dc7d1`). Si el correo es de un cliente **sin verificar**, el reintento retoma el alta: guarda los datos y la contraseña nuevos y envía otro código. Con la cuenta verificada sigue «Ya existe una cuenta con ese correo.», sin enviar ni gastar código. Riesgo evaluado: cualquiera puede retomar un alta sin verificar ajena y cambiarle la contraseña, pero no puede verificarla sin acceso al correo; una cuenta sin verificar no compra (RN-43), y el dueño la recupera repitiendo el alta. Nadie puede bloquear un correo ajeno. CP-491 falla sin el arreglo; CP-492 protege la regla vigente. CP-485, CP-486 y CP-203 se ajustan a la regla nueva de JC |
| T-206 | Claude Code | **P2 por el criterio de JC** (error a la vista en la ruta del guion; si no, P3). Eventos en revisión: después de **Aprobar y publicar**, en el margen izquierdo asoma un control nativo, un borde de 400 px con una «E» seleccionada, que antes de aprobar no estaba | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`3749dd5`). Causa: `Cargar()` volvía a mostrar `lstEventosEnRevision` (el respaldo nativo, en X=24) en cada recarga sin mirar si la vista web estaba activa. Después de aprobar se recargaba y la lista asomaba junto a la vista web. Ahora decide `ActualizarVistaRevision`. CP-493 falla sin el arreglo (`lstEventosEnRevision {X=24,…}`); CP-359, el respaldo sin WebView2, sigue pasando |
| T-207 | Claude Code | **P3** (Sesión B2). Auditoría, paso 8:30 del guion: la columna Resultado muestra «Rechazado: OtroEvento» y «Rechazado: YaUsado», nombres internos sin espacios ni tildes | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`e133b79`). `GestorAuditoria` muestra todos los `MotivoIngreso` en castellano («ya utilizada», «otro evento», «fuera de horario», «no confirmada», …), también en los registros ya guardados. En la base de demostración no aparecen otros nombres internos (Resultado: «Correcto» y estos dos). CP-494 falla sin el arreglo |
| T-208 | Claude Code | **P3, privacidad** (Sesión B2). `Pruebas/EVIDENCIA-CIERRE-DEFINITIVO-2026-11-16/bateria-final.trx`, línea 5: `runDeploymentRoot` con el nombre de usuario de la PC seguido de guion bajo. El enmascarado de `ef53ca0` no cubrió la variante con guion bajo | **cerrado por el autor 11/12 (`1091f65`).** `git grep` no encuentra el usuario ni el nombre del equipo en ningún otro archivo versionado |
| T-210 | Claude Code | **P3** (Sesión B2). Resumen del armador a 1200×790: el último renglón del desglose queda cortado al pie de su lista con desplazamiento | **limitación** (11/12): el contenido se alcanza con la barra de la lista. Corregirlo pide rehacer la altura del panel fijo del resumen y verificarlo a ojo en varias escalas; no entra antes del congelamiento 14/12 (`JC-ajustes`): **no se tocó**; pide cambiar la altura del panel del resumen, que mueve controles, y la regla de esta tanda es descartar lo que mueva un control |
| T-211 | Claude Code | **P3** (Sesión B2). Compra confirmada: el foco inicial caía en «Abrir carpeta», y un Enter abría el Explorador encima | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`dcdeca6`). «Volver a eventos» lleva `data-foco-inicial`. CP-495 falla sin el arreglo |
| T-212 | Claude Code | **P2** (11/12, arnés). Cada testhost dejaba un perfil `WebView2-Pruebas-<PID>` de varios cientos de MB en `%TEMP%\EventAura` y nadie los borraba: 777 perfiles llenaron el disco C a media batería (CP-89/CP-90 fallaron al exportar PDF y otras quedaron en 20 s). En la PC de Máximo, varias baterías podrían llenarle el disco | **cerrado: en `muestra-6`, verificado por B3.** Hecho por el autor 11/12 (`c8c86d0`). Al iniciar la batería se borran los perfiles de procesos terminados; los de procesos vivos no. CP-496 falla sin el arreglo y pasa con él. Cambio de arnés, sin tocar aserciones |
| T-213 | JC + terminal de código | **P2, bloquea `muestra-6`** (Sesión B3, 12/12). Sobre `c8c86d0` en clon limpio `C:\EA\vb7`, **4 baterías seguidas dieron 544/545**: en las cuatro falla solo CP-148 con «Primer plano ajeno a EventAura. No se envio ninguna entrada.» (`CapturasUltimasUI.cs:60`). Aislada pasa 3/3. Un monitor del frente (`docs/verificaciones/b3/frente-b3.txt`) muestra que cada vez que se cierra una ventana de prueba el frente pasa a la consola visible «Auditoría del documento EventAura» (la otra terminal, que no estaba minimizada y no se pudo minimizar desde afuera). En CP-148 el Pago se cierra por `PerformClick`, sin entrada real, y la Confirmación ya no puede pedir el frente. **En la aplicación no se reproduce:** con clic real en Pagar y esa misma consola detrás, «Compra confirmada» queda al frente (`pantallas/compra-confirmada-al-frente.png`). | **cerrado por el autor 12/12 (`8a1e0e1`), **verificado por la B3 el 13/12 (`muestra-6`)**: rojo con el pago roto a propósito; 546/546 ×2. ** CP-148 escribe la tarjeta con teclas reales en la vista web y pulsa `#pagar` con un clic real (como CP-431); suma el contraste con SQL (compra Confirmada, un pago). Pasa 3/3 con la terminal ajena al frente y falla si se rompe el pago a propósito (`docs/verificaciones/t213/`). En 8 baterías solo CP-148 tenía esa dependencia |
| T-214 | Claude Code (documentos) | **P2, error a la vista en la presentación** (Sesión B3, 12/12). Con la semilla de `4894562` el catálogo tiene **52** eventos futuros (SQL y la pantalla: «52 eventos»), pero lo que Máximo lee y dice sigue con **34**: `docs/GUION-PRESENTACION.md` líneas 25 y 110 («Solo aparecen los eventos publicados y futuros: 34, en ocho categorías»), `docs/GUIA-PRUEBA-MAXIMO.md:54`, `README.md:94` y `Pruebas/GUION-DEMOSTRACION.md` 51, 65 y 275. «jazz» y «Brisa» siguen dando un resultado cada una (Noches de jazz en el puerto, Brisa Norte en Rosario); 6 ciudades. Además, en el guion (4:15) «ya tenés 2» en Brisa Norte: con la semilla actual Paula no tiene entradas de Brisa (el armador dice «1 de 6»), hay que recontar ese paso | **cerrado por el autor 12/12 (`1647db8`, evidencia `4f91e25`), **verificado por la B3 el 13/12 (`muestra-6`)**: cifras recalculadas con SQL y dichas en pantalla (52, 8, jazz 1, Brisa 1, $ 111.625, «ya tenés 2», máximo 4). ** «34» → 52 en el guion, la guía de Máximo, el README y `Pruebas/GUION-DEMOSTRACION.md`. El historial de Paula **no cambió en lo que el guion usa**: con la semilla anterior tampoco tenía entradas de Brisa Norte; el «ya tenés 2» sale de las 2 que compra en vivo a las 3:00 (la B3 abrió el armador sin esa compra). Ensayo en pantalla: «52 eventos», «Brisa» 1 evento, total $ 111.625,00, pedido confirmado (SQL: Plata, 2 entradas, 1 pago, 2 servicios), «ya tenés 2» y «Llegaste al máximo de 4». CP-497 fija las cifras contra una base armada con la semilla (rojo con la semilla anterior) |
| T-215 | terminal de código | **P3** (B3, 13/12; fuera del guion). Mis entradas, después de **Confirmar devolución**: a la izquierda de la lista asoman una «E» y un «(» recortados (control nativo detrás de la vista, la misma clase que T-206). SQL correcto (reembolso $ 11.000, 1 entrada Reembolsada). Evidencia: `docs/verificaciones/b3/pantallas/t215-devolucion-margen.png` | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Causa: `CargarCompras` (que corre después de devolver) volvía a mostrar las grillas nativas sin mirar la vista web, como T-206. Ahora decide `ActualizarVistaHistorial`. CP-510 rojo sin el arreglo (asomaban `dgvCompras`, `dgvEntradas`, `lblDetalle`, `lblAyuda` y `btnDevolver`), verde con él; las 7 clases que abren Mis entradas, 232/232. Evidencia: `docs/verificaciones/t215/` |
| T-216 | terminal de código | **P3, arnés** (B3, 13/12). En 1 de 4 baterías sobre `8a1e0e1` CP-148 quedó 2 min en el Pago propio al frente (sin ventana ajena) y venció a los 120 s; las ventanas que dejó abiertas hicieron fallar 10 casos más (CP-79, CP-81, CP-114, CP-157, CP-357, CP-446). Aislada 5/5 y las dos baterías siguientes 546/546. En pantalla, con clic real, el pago funciona siempre | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Si el pago no llega a la Confirmación 45 s después del clic en «Pagar», CP-148 falla y cierra sus ventanas por su camino de error, en vez de quedar abierta hasta el límite de 120 s de `EnSta` con el hilo vivo. Verificado con una falla forzada (`EVENTAURA_FORZAR_FALLA_CP148=1` omite el clic): sin el arreglo CP-148 vence a los 120 s y arrastra 10 casos (CP-79, CP-81, CP-114, CP-157, CP-357, CP-446, como en la B3); con el arreglo falla en 46 s y los 11 siguientes pasan. Evidencia: `docs/verificaciones/t216/` |
| T-217 | terminal de código | **P3** (B3, 13/12). Armador a 1200×790: la tarjeta de servicio de la columna derecha («Merchandising», «VIP») queda unos píxeles debajo del panel fijo «Tu paquete»: se corta su borde derecho y roza el interruptor. Se puede usar. Evidencia: `docs/verificaciones/b3/pantallas/t217-servicios.png` | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Causa: la grilla de servicios era `1fr 1fr`; a 1200×790 (área interior) cada tarjeta no bajaba de su ancho mínimo y la columna derecha se metía debajo del panel. Ahora hay dos columnas solo si cada tarjeta entra (mínimo 272 px), con tope de dos. CP-511 rojo sin el arreglo («Merchandising» y «VIP» llegaban a x=552 con el panel en 529), verde con él; 18 clases que abren el armador, 300/300. Evidencia: `docs/verificaciones/t217/` |
| T-209 | Claude Code | **Mejora, IS** (patrón GoF estructural: con Singleton, Composite y Observer completa ≥3 con uno estructural). Decorator real sobre `IEnviadorCodigos` | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras` (`26f9479`). `EnviadorConRegistro` envuelve al SMTP real o al simulado; `SeleccionEnviadorCodigos.Para` lo devuelve siempre y los dos envíos de recuperación pasan por ahí. Cada intento queda en Auditoría («Enviado: <propósito> (<canal>)» / «Falló: …») sin código ni contraseña; el error se relanza igual. CP-498 con el SMTP falso (rojo sin el cableado) |
| T-220 | terminal de código | **P2, bloquea `muestra-7`** (B3, 13/12; texto visible). T-209 escribe en Auditoría «Enviado: Recuperacion (correo real)» y «Falló: Recuperacion (correo real, EnvioCorreoException)»: en Administrador → Auditoría se ve «Recuperacion» sin tilde (también «Verificacion») y el nombre de una clase en inglés. Lo arrastra de «Código emitido: Recuperacion», que ya estaba en `muestra-6` (Acción). SQL correcto y sin código ni contraseña. Evidencia: `docs/verificaciones/b3/mejoras/t209-t218-auditoria-plata.png` | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Se guarda y se muestra en castellano: «Enviado: Recuperación de contraseña (simulado)», «No se pudo enviar: Verificación de correo (correo real · servidor de correo sin respuesta)», «Código emitido: Código por SMS», «Falló: error de la base de datos». Los registros ya guardados con el formato viejo se traducen al mostrarlos, como en T-207; un error no previsto se dice «error inesperado», nunca con el nombre de la clase. CP-512 (pantalla real, rojo sin el arreglo, verde con él, barrido de nombres internos); CP-498 y otras dos pruebas comparan el texto nuevo. Evidencia: `docs/verificaciones/t220/` |
| T-221 | Claude Code | **P3** (revisión del autor, 13/12, pantallas nuevas de T-218 y T-219). Auditoría al tamaño mínimo: el correo se partía en mitad del dominio («eventaura.c / om») y la fecha en dos renglones; el estado vacío no decía qué hacer; un período con «Hasta» antes de «Desde» terminaba en el error de Negocio. Resguardo: «Prepárala» sin voseo. A 1200×790 y maximizada no había defectos | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. CP-514 (pantalla real en tres tamaños, rojo sin el arreglo) y CP-515 (rojo con «Prepárala»); verdes con el arreglo, 20/20 con las vecinas. Evidencia: `docs/verificaciones/t221/` |
| T-222 | Claude Code | **Mejora** (pedido de JC, 13/12). Tramo opcional «Auditoría y Resguardo» de 1 a 2 minutos en `docs/GUION-PRESENTACION.md` y `docs/GUIA-PRUEBA-MAXIMO.md`, sin tocar el guion de `muestra-6` | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Cada cifra contrastada con SQL: CP-516 (rojo por mutación del «antes», verde con el código) y el script corrido sobre una base de demostración recién rearmada (20 tablas, 4536 filas, verificación correcta). Evidencia: `docs/verificaciones/t222/` |
| T-223 | Claude Code | **P3** (B3, 13/12; también en `muestra-6`). Reportes (Organizador) y Reportes globales al tamaño mínimo: el selector «Hasta» parecía cortado y junto a «Categoría» asomaba una caja vacía. Causa: el marco de cada campo se pinta sobre el contenedor y, al achicar la ventana, quedaba pintado en el lugar viejo | **cerrado: verificado por B3 en `muestra-8`** (13/12; rojo con su arreglo roto, en pantalla y 570/570 ×2). Hecho por el autor en `e116b65`. El marco se borra cuando el campo se mueve, cambia de tamaño o se oculta (`Tema`). CP-519 en pantalla real, Organizador y Administrador: rojo con 178 píxeles de marcos sueltos, verde con 0. Evidencia: `docs/verificaciones/final/` |
| T-224 | Claude Code | **P3** (B3, 13/12; también en `muestra-6`). Crear administrador: junto a «Contraseña» y «Confirmar Contraseña» había dos cuadrados vacíos (el relleno del tema no dejaba lugar al texto del botón de mostrar) y «Contraseña» iba con mayúscula en el segundo rótulo | **cerrado: verificado por B3 en `muestra-8`** (13/12; rojo con su arreglo roto, en pantalla y 570/570 ×2). Hecho por el autor en `75fe0ce`. El ícono (ojo / ojo tachado) se dibuja centrado; rótulo «Confirmar contraseña». CP-517 a 1100×720 y maximizado, con clic real: rojo «0 píxeles de ícono», verde |
| T-225 | Claude Code | **P3** (B3, 13/12; `muestra-7`). Auditoría a 1200×790: en «Antes → después» de una devolución el renglón se cortaba entre «$» y el importe | **cerrado: verificado por B3 en `muestra-8`** (13/12; rojo con su arreglo roto, en pantalla y 570/570 ×2). Hecho por el autor en `f835714`. Al mostrar, el «$» va unido al importe por un espacio que no corta (también en registros viejos; lo guardado no cambia). CP-518 con una devolución real y SQL, en tres tamaños: rojo «espacio que corta: $ 11.000,00», verde |
| T-226 | Claude Code | **P3** (barrido del autor, 13/12). «Nueva Contraseña» y «Confirmar Contraseña» con mayúscula en el medio en los rótulos nativos de Cambiar/Recuperar contraseña | **cerrado: verificado por B3 en `muestra-8`** (13/12; rojo con su arreglo roto, en pantalla y 570/570 ×2). Hecho por el autor en `912ab56`. CP-520: rojo con los cuatro rótulos, verde |
| T-227 | Claude Code | **P3** (B3, 13/12). `docs/capturas/final/revision.png` mostraba «Crear administrador»: el script de capturas abría las opciones del Administrador por altura fija y el lateral se había compactado | **cerrado: verificado por B3 en `muestra-8`** (13/12; rojo con su arreglo roto, en pantalla y 570/570 ×2). Hecho por el autor en `0ff68df` y `6c8cebb`. Las opciones del Administrador se abren por su nombre; capturas rehechas desde la rama |
| T-228 | autor (guía y README) | **P2** (B3, 13/12; instalación limpia desde `muestra-7`). La guía y el README que trae una etiqueta nombraban la etiqueta anterior (`muestra-7` decía «se usa `muestra-6`» y clonaba `-b muestra-6`), porque la etiqueta se creaba antes del commit que actualiza la guía | **cerrado en `muestra-8`**: la etiqueta se puso sobre el commit que ya dice `muestra-8` |
| T-229 | Claude Code | **P3** (B3, 13/12). Iniciar sesión: Tab va de Mail a «¿La olvidaste?» y recién después a Contraseña; Mail, Tab, contraseña y Enter abre «Recuperar contraseña». La guía ya dice «hacé clic en Contraseña» | **cerrado** (14/12, `JC-ajustes`): «¿La olvidaste?» va en el HTML después del campo y la hoja lo muestra en el mismo lugar (`acceso.html`, `sistema.css`). CP-522 rojo sin el arreglo («se esperaba contrasena, es recuperar») y verde con él; 118/118 pruebas vecinas de acceso e historial (`docs/verificaciones/ajustes/`) Corrección (14/12, 04:10): la comparación de capturas mostró que el formulario se corría 2 a 3 px porque el renglón del rótulo perdió el alto del enlace (24 px → 18 px); se le reserva ese alto. CP-522 suma esa comprobación: rojo «renglón 18, enlace 24», verde con el arreglo (`cp522-alto-*.log`) |
| T-230 | autor (guía) | **P3** (B3, 13/12). La guía no listaba requisitos ni avisaba de `warning NU1903/NU1902` en la primera compilación | **cerrado en `muestra-8`** (párrafo «Antes de empezar») |
| T-231 | autor (guion) | **P2** (B3, 13/12, revisión del texto dentro de `muestra-8`). `docs/GUION-PRESENTACION.md:7-10` dice «ensayado sobre el candidato a `muestra-5`… Cuando exista `muestra-5`, usá esa»; `:153-156` «solo con `JC-mejoras`… No forma parte del guion de `muestra-6`»; `docs/GUION-GRABACION.md:8,12` «Grabalo desde `muestra-5`». Texto del tag que nombra otra versión como la que se usa | cerrado (14/12, `JC-final`, solo documentos): guion y guion de grabación dicen `muestra-9` (tag final, mismo código que `muestra-8`) |
| T-232 | autor (guion) | **P2** (B3, 13/12). `docs/GUION-PRESENTACION.md:64,85` dicen «513 pruebas»; `muestra-8` tiene **570** (570/570 ×2). `:179` manda no achicar Reportes globales porque «se cortan Hasta y RN-10 (T-186)», pero con T-223 ya no se corta (B3 lo vio al mínimo; la guía ya quitó esa fila). `:205` el plan B apunta a capturas de `60e8b35`, no a `docs/capturas/final/` | cerrado (14/12, `JC-final`): 570 pruebas; fila de «Hasta» fuera; plan B con `docs/capturas/final/` |
| T-233 | autor (guía) | **P3** (B3, 13/12). `docs/GUIA-PRUEBA-MAXIMO.md`: `:140` «desde `muestra-7`» se puede leer como «usá `muestra-7`» (decir «incluido en `muestra-8`»); `:158` remite a `NOTAS-MUESTRA-5.md`; `:4-5` tiempos medidos el 01/12; `:116` pide tocar **Abrir carpeta** y el guion (`:114`, `:177`) pide no tocarlo; el armador de la guía (`jazz`) no da cifra y el del guion (`Brisa`, $ 111.625) sí. `docs/REANUDAR.md:5,13` termina en «se usa `muestra-6`» | cerrado (14/12, `JC-final`): guía con `muestra-9`, sin `muestra-7`/`NOTAS-MUESTRA-5`; «Abrir carpeta»: no tocarlo en los tres textos; armador de la guía = el del guion (Brisa, $ 111.625, `docs/verificaciones/final/armador-sql.log`); REANUDAR al día |
| T-234 | autor | **P3** (B3, 13/12, escaneo de datos). Sin claves, tokens, correos reales ni usuarios de Windows en `muestra-8`. Quedan: `Visual/App.config:` y `Pruebas/App.config:` con el nombre del equipo y la instancia de Máximo (`DESKTOP-…\AMBRO…`, por diseño, sin contraseña); 20 archivos con la ruta `<repo>` (logs y `.trx` viejos, `Pruebas/RESULTADOS-TAREAS-CODEX-2026-11-16.md` 22 veces). Nombres: solo los dos autores | cerrado en documentos (14/12, `JC-final`): la ruta local se reemplazó por `<repo>` en 20 archivos de texto (627 apariciones, incluido el `.trx`, que sigue siendo XML válido). Queda una en `docs/verificaciones/ejecutable-2026-11-26/Preparar.ps1`, que es un script y no se tocó (regla: sin código). Los `App.config` quedan como están, por diseño |
| T-235 | autor (LO-DESTACADO) | **P2** (B3, 14/12, revisión de `docs/LO-DESTACADO-EVENTAURA.md` sobre `02ec247`). Línea 60 «570 ejecuciones (**551 métodos** MSTest)»: es **falso**. `Pruebas.dll` de `02ec247`, por reflexión: **366 métodos** con `[TestMethod]`/`[DataTestMethod]`, que con sus `DataRow` dan las 570 ejecuciones. Lo mismo en `docs/REANUDAR.md:24` | cerrado (14/12, `JC-final`): por reflexión sobre `Pruebas.dll`, 366 métodos (67 con `DataRow`) = 570 ejecuciones, igual que la B3; «551» era la cantidad de entradas de `vstest --ListTests`. Corregido en LO-DESTACADO, REANUDAR y `conteos.log`; no queda otro «551» con ese sentido |
| T-236 | autor (LO-DESTACADO) | **P2** (B3, 14/12). Línea 62, exagerado: «cada resultado se compara con una consulta a la base; las de pantalla usan clics y teclas reales (SendInput)». Hay pruebas sin SQL (CP-107 hashes, CP-85 sin SQL en `Visual`) y las de pantalla usan sobre todo `PerformClick` (108 usos en `Pruebas/*.cs`); SendInput lo usan las de entrada real (CP-508, CP-517 a CP-520, etc.) | cerrado (14/12): LO-DESTACADO dice «la mayoría» de integración y da los conteos por grep: 98 de 366 con SQL escrito en su bloque, 70 con entrada real (SendInput), 58 con `PerformClick` (`conteos.log`) |
| T-237 | autor (LO-DESTACADO) | **P3** (B3, 14/12). Línea 64 «**cada** arreglo tuvo primero su prueba fallando… **nunca** se aflojó una prueba»: la regla rige desde el 09/12; antes no hay log rojo para cada arreglo. Línea 13: CP-367 no comprueba que el código se guarde con hash (prueba el reenvío de un código vencido); el hash está en `GestorCodigosCorreo.CalcularHash`, sin caso que lo afirme. Línea 86: la foto de cada evento la controla `IniciarDemostracion.ps1` («Problemas: ninguno… portadas»), no CP-497 | cerrado (14/12): «desde el 09/12, cada arreglo…»; CP-367 citado solo para el reenvío y quitada la frase del hash del código; CP-497 «no controla las fotos». Además se quitaron otras frases sin caso (contraseña de Gmail en memoria, aprobación del Organizador) |
| T-238 | autor | **P3** (B3, 14/12, escaneo de `JC-final`). Queda una ruta local: `docs/verificaciones/ejecutable-2026-11-26/Preparar.ps1:5` (`D:\proyectos\TrabajoDeDiploma`, sin usuario de Windows). Sin correos reales, claves, tokens ni usuarios de Windows | cerrado (14/12): `Preparar.ps1` usa `<repo>` con un comentario de evidencia histórica; sin otros cambios |
| T-239 | Claude Code | **P2** (JC, 14/12). Mis entradas con 2 o más pedidos: un clic en otro pedido de «Compras recientes» no cambiaba las entradas; solo el nombre del evento era el botón y el resto de la tarjeta no respondía, aunque se resaltaba al pasar el mouse | **cerrado** (14/12, `JC-ajustes`): toda la tarjeta elige el pedido (`Visual/Web/gestion.js`); el teclado sigue por el botón. CP-521 rojo sin el arreglo (se seguían viendo las 3 entradas del otro pedido) y verde con él: `docs/verificaciones/ajustes/cp521-*.log` |
| T-240 | Claude Code | **Mejora visual** (JC, 14/12). Botones más actuales solo por CSS: radio y borde sutiles, relieve suave, hover, foco, apretado y deshabilitado | **hecho** (14/12, `JC-ajustes`): `sistema.css`, radio 3→4 px (controles) y 4→6 px (tarjetas) y sombra `--relieve` en los botones de las vistas web; hover, foco y deshabilitado ya existían y se conservan. Sin cambios de medidas. 50 capturas antes y después, dos pasadas: solo esquinas y horas (`docs/verificaciones/ajustes/t240-capturas.txt`). **No se tocó `Tema.cs`**: los botones de Windows Forms siguen rectos. Descartado: espaciados y alineaciones (mueven controles) y T-210 (ver su fila) |
| T-218 | Claude Code | **Mejora, TD** (anexo de Auditoría): inicio y cierre de sesión, valor anterior y nuevo en cada modificación, consulta por usuario, fecha y acción con nombres legibles | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 en `JC-mejoras`. Datos y negocio: CP-499 a CP-502 y CP-509 (rojo sin el cambio, verde con él, contraste con SQL). Pantalla de Auditoría: CP-508 con clic y teclas reales, rojo si el filtro no llega a la consulta. Evidencia: `docs/verificaciones/t218/` |
| T-219 | Claude Code | **Mejora, TD** (anexo de Resguardo y Restauración) | **cerrado: en `muestra-7`, verificado por B3.** Hecho por el autor 13/12 (`8e4e718`). `GestorResguardo` (solo Administrador) y `tools/Resguardo.ps1`: BACKUP con CHECKSUM, VERIFYONLY, registro de filas por tabla, retención y verificación restaurando en una base aparte; restauración por script con `-Reemplazar` y la aplicación cerrada. Política e instructivo en `docs/RESGUARDO-Y-RESTAURACION.md`. CP-503 a CP-507 sobre la base de pruebas (SQL antes y después), todos rojos sin su parte. Sin pantalla en la aplicación (por ahora, script) Observación de la B3 (13/12), resuelta: el script exige por defecto una base `*_Pruebas`; `-Demostracion` y `-Produccion` habilitan las otras de forma explícita. CP-513 rojo sin la guarda, verde con ella |
| T-203 | Claude Code | **P2** (11/12, confirmación de T-202). CP-408 falló en una batería con `ObjectDisposedException` de `frmMenuCliente` dentro de `TraerAlFrente` | **cerrado 11/12. Causa: reentrada en el arnés.** Al pedir el primer plano se llama a `Application.DoEvents()`, que despachaba otro tick del temporizador de la prueba. El tick anidado hacía clic en la X y cerraba el menú, y el de afuera tocaba el formulario desechado. Lo prueba la traza: el menú solo se cierra con ese clic y apareció desechado antes de que el tick de afuera hiciera clic. Arreglo: un tick no corre mientras otro está en curso. La exigencia no cambia. Con una ventana que retiene el frente, la prueba sigue fallando limpio con «Primer plano ajeno» y sin enviar entrada (`docs/verificaciones/t202/t203-*`) |
| T-202 | Claude Code | **P2** (Sesión B, 10/12). CP-357 fallaba de forma intermitente: «Tab repitió un elemento del documento» en `frmEventosCliente` | **cerrado 11/12 (`8648c72`). Causa: defecto del arnés, no del producto.** Después de enviar Tab, la prueba leía el foco del documento antes de que WebView2 procesara la tecla. Traza: el mismo índice leído enseguida y el siguiente 400 ms después, con el DOM estable y el frente propio. Ya pasaba en `muestra-5` (1/30 aislada). Arreglo: después de cada Tab, el arnés espera hasta 3 s a que el foco cambie y aplica la misma comprobación. Con el orden de Tab roto a propósito (vuelve a un elemento visitado o el foco se traba), CP-357 sigue fallando. CP-420: su única falla fue de primer plano, sin enviar entrada. Tasas y evidencia en `docs/verificaciones/t202/` |
| T-200 | Claude Code | **P1** (JC, 10/12). Con correo real, «Recuperar contraseña» no manda el código: pasa al paso del código y nunca llega | **cerrado 10/12 (`4f93136`):** la recuperación ya salía por SMTP para una cuenta existente (CP-484, de punta a punta por la pantalla). El caso de JC era un correo **sin cuenta en esa base**: el lanzador rearma la base y borra las altas anteriores, y en modo real no salía nada. Ahora esa dirección recibe un aviso real sin código (CP-488, rojo sin el arreglo); la pantalla responde igual. Todos los flujos con código pasan por `IEnviadorCodigos` (inventario en `docs/verificaciones/correo-real-2/LEEME.md`) |
| T-201 | Claude Code | **P1** (JC, 10/12). Se puede «crear» una segunda cuenta con el mismo correo | **cerrado 10/12 (`a0f26a2`):** la base nunca admitió el duplicado (`UQ_Usuario_Mail`, CP-487), pero `RegistrarCliente` lo atrapaba, reenviaba la verificación en silencio y la pantalla seguía como si la hubiera creado. Ahora avisa «Ya existe una cuenta con ese correo.» (CP-485 con mayúsculas y espacios, CP-486 con altas simultáneas; rojos sin el arreglo; comprobado en la aplicación). CP-203 cambia por decisión de JC (antes, anti-enumeración). Además, el rearmado del lanzador borra las cuentas de ejecuciones anteriores |
| T-199 | Claude Code | **P2** (pedido de JC, 10/12). Correo real de verificación: el código tiene que llegar al correo de cada persona y funcionar en la PC de la presentación, con aviso claro si falla el SMTP | **cerrado en código 10/12 (`647da99`, `e16c68e`, `3c1b115`):** `EnviadorSmtp` en texto y HTML, remitente «EventAura», aviso «No pudimos enviar el correo. Revisá tu conexión y reintentá.» sin gastar el código ni el límite; lanzador `-CorreoReal -Remitente` / `-Simulado`. CP-476 a CP-478 (rojos con el enviador anterior). **Falta la evidencia manual de JC** con dos direcciones reales (`docs/verificaciones/correo-real/LEEME.md`). El SMS sigue simulado (limitación) |

---

## Verificación de `64573ae`, 01/12

Claude Code, ejecutando sobre un clon limpio; detalle en `docs/verificaciones/verificacion-64573ae/`.

**T-138 · P2 · El menú lateral quedó fuera del alcance de Tab.** Pasos: como Paula, Mi suscripción, Tab 30 veces: solo «Mensual» y «Contratar». Con Shift+Tab, igual. Lo mismo en
Mis entradas (60), Cambiar contraseña (30), Catálogo (70), Ficha, Armador y Pago, y en Reportes globales del Administrador. El panel del Administrador, que no es una pantalla hospedada, sí llega.
En `8f45226`, con el mismo recorrido, Mi suscripción llega en 3 Tab y Mis entradas en 6. Esc vuelve a Inicio.
- **Causa (leída):** `Form.ProcessTabKey` recorre en círculo los controles del formulario hospedado (`HostFormularioCliente`, `TopLevel = false`). Antes `PanelWeb` no era parada y el foco subía al menú;
  desde `a46376f`, `TabStop = true` (`PanelWeb.cs`) y el círculo se cierra adentro. Catálogo y Reportes ya lo tenían antes por sus filtros nativos (Reportes se midió el 01/12).
- **Cambio mínimo:** en `FormularioEventAura`, si `!TopLevel`, redefinir `ProcessTabKey`: `SelectNextControl(ActiveControl, forward, true, true, false)`; si no hay siguiente, pasar el foco al control que sigue al host en la ventana principal.
- **Prueba que hoy falla:** con Tab real desde Mi suscripción y desde Mis entradas, en menos de 60 pulsaciones el foco tiene que estar en «Inicio» del menú lateral, y con Shift+Tab también.

**SEG-22 (hecho).** `01-esquema.sql` crea `TR_Auditoria_SoloAltas`: `UPDATE` y `DELETE` sobre `Auditoria` fallan con «La auditoría no se puede modificar ni borrar.», también con la cuenta de conexión. Para una base
que ya existe, `BaseDatos/opcional-auditoria-solo-altas.sql`. **Por qué sin número:** CP-197 exige que todo script numerado esté en `VerificadorEsquema` (`Datos/`, de Codex): T-141. Ninguna prueba ni pantalla borra auditoría.
**SEG-23 (hecho, opcional).** `BaseDatos/opcional-rol-minimo.sql` crea el rol `eventaura_app` con lo que usa `Datos/`. Probado con un usuario sin cuenta: lee y escribe lo necesario; no puede modificar `Auditoria`, `Pagos` ni
`Parametros`, vaciar, quitar el disparador ni borrar tablas. **No verificado:** la aplicación corriendo con una cuenta de Windows dentro del rol (exige crear otra cuenta de Windows).

---

## Seguridad, 01/12 (T-120 a T-129)

Detalle, evidencia y arreglos: `docs/AUDITORIA-SEGURIDAD-2026-12-01.md`. Acá, lo que Codex necesita para el P1.

**T-120 · P1 · Desborde de capacidad.** Pasos: como Organizador, Registrar local con capacidad `2147483647`; Agregar evento; dos
sectores de `2000000000`. Los dos se aceptan. Como Administrador, RPT-01: «Arithmetic overflow error converting expression to data type int».
- **Causa:** `Repo/GestorEventos.cs:334` suma en `int`; `Repo/GestorLocales.cs:60` no pone tope; `Datos/RepositorioReportes.cs:45, 47 y 193`
  hacen `SUM(s.Capacidad)` en `int`.
- **Cambio mínimo:** tope de 1.000.000 en `GestorLocales.Registrar` y en `GestorSolicitudesOrganizador.Solicitar`; sumar en `long` en
  `VerificarCapacidadLocal`; `SUM(CAST(s.Capacidad AS BIGINT))` en los tres lugares. Nada más.
- **Pruebas que hoy fallan:** (a) `GestorLocales.Registrar` con `int.MaxValue` tiene que rechazar; (b) con el local puesto por SQL en
  `int.MaxValue`, el segundo sector de 2.000.000.000 tiene que dar RN-38; (c) con los dos sectores puestos por SQL, RPT-01 del Administrador
  tiene que ejecutarse.

**T-126 · P1 · Inactividad.** Pasos: `UPDATE Parametros SET Valor='2' WHERE Clave='SESION_INACTIVIDAD_MIN'` (y `SESION_AVISO_SEG` en 30); entrar como Paula,
Eventos disponibles, Ver entradas, y tocar la ficha cada 10 s. A los 88 s avisa y a los 117 s **el proceso termina**.
- **Causa:** `Visual/ControlSesionInactiva.cs:26-33` solo ve mensajes WinForms (WebView2 recibe la entrada en otro proceso) y `:50` cierra también `frmBienvenida`,
  la ventana principal de `Application.Run`.
- **Cambio mínimo:** en el reloj, contar la última entrada de Windows (`GetLastInputInfo`) cuando el frente es de la aplicación; al vencer, mostrar el acceso primero y no
  cerrar `frmBienvenida` (ocultarla).
- **Pruebas que hoy fallan:** (a) actividad solo dentro de una vista web no cierra la sesión; (b) al vencer sin actividad, el proceso sigue, queda visible el acceso, con el
  aviso, y `GestorSesion.UsuarioActual` es nulo. Con el ejecutable, como CP-408: en el proceso de pruebas `Application.MessageLoop` es falso y la falla no se ve.

---

## Verificación del 30/11 sobre `b01c347` (tickets T-78 a T-102)

Claude Code, sin JC, sobre un clon limpio en `<TRABAJO>\head` (`b01c347`; último código, `f066baa`). Ventana de 1200 × 760,
96 DPI, base `BddEventAura_T56_Demostracion`. Capturas en `docs/verificaciones/verificacion-2026-11-30/`.

**T-78 · P0 · «Eventos del local» no responde.** Con la vista web no hace nada: **Volver, Eliminar,
Administrar, Agregar evento y Esc**. Solo sale la X. El Organizador no puede crear ni administrar eventos.
- **Causa:** `ActualizarVistaWeb` oculta los botones WinForms (`frmEventosLocal.cs:191`) y `RecibirMensajeEventos`
  los llama con `PerformClick()` (líneas 218 a 229). `Button.PerformClick` no hace nada si el botón está oculto.
  Entró en `ca3b141`; no está en `muestra-1`.
- **Cambio mínimo:** llamar al método, no al botón: `btnVolver_Click(this, EventArgs.Empty)`, etc. Hacer lo mismo en la
  línea 47 (doble clic), la 53 (estado vacío) y la 229.
- **Prueba que falta:** tocar el botón de la vista y esperar la ventana, con el formulario mostrado.
- Captura: `t78-eventos-local-botones.png`.

**T-79 · P1 · Compra confirmada.** `frmConfirmacion.cs:149-150`: `PerformClick` sobre botones ocultos por
`ActualizarVistaWeb`. «Abrir carpeta» no abre el explorador y «Volver a eventos» no vuelve: hay que salir por la barra lateral.
Cambio mínimo: el de T-78. Captura: `t79-*.png`. La compra y el PDF están bien (EA-000327, $ 13.656,25).

**T-80 · P1 · Esc.** En `frmRevisarEventos.cs:57` y en `frmControlIngreso.cs:22` (el `CancelButton`, `btnVolver`, se
oculta en la línea 97). Son los dos casos que fallan de T-52. En el Pago (`frmPago.cs:41`, `btnCancelar`), Esc tampoco
hace nada. Cambio mínimo: `Close()` o el método de cancelar, no `PerformClick`.

**Auditar todos los `PerformClick()` del mismo patrón** (24 llamadas en `Visual/`). Los que se llaman desde una vista
web con sus botones ocultos son los de T-78, T-79 y T-80. **Por qué la batería no los vio:** CP-391 y CP-395 comprueban que
el botón web existe y el WinForms no se ve, pero no lo tocan.

**T-81 · P1 · Ficha.** Con 1 sector, «Armar paquete» se ve. Con 2, 3 o 4 queda debajo del borde. Es el renglón 2 del congelamiento. Cambio mínimo: en `ficha-evento.css`, `.acciones` con
`position: sticky; bottom: 0; background: var(--superficie)` y `.portada` de 120 px de alto. Capturas:
`t81-*.png`. Al elegir un sector, la página se redibuja entera y el foco del teclado vuelve al principio.

**T-82 · P1 · CP-357.** Falla siempre en `f066baa` (3 de 3) y pasa en `145a502`. Cinco ventanas: Cambiar contraseña, Compra
confirmada, Crear usuario, Pago y Mi suscripción: «Tab dejó el foco nativo en un control no navegable». **Es una carrera de
la prueba:** con T-76 la vista termina de cargar mientras la prueba recorre el respaldo con Tab. **Cambio mínimo:** en
`VerificarFoco`, esperar `panel.InicializacionTerminada` antes de elegir el camino nativo. **Para el producto:** mientras
carga, el foco queda en un campo del respaldo, tapado; lo que se teclea en ese medio segundo se pierde. Codex tiene
sin commitear un cambio en `PanelWeb.SetVisibleCore` que puede tocarlo.

**T-83 · P2 · Títulos cortados.** La etiqueta del título del shell mide menos que la letra: «Pago» pierde la cola de la g y
«disponibles» la de la p. Captura: `t83-t87-pago.png`.

**T-84 · P2 · Ojos de Crear administrador.** Salen como un cuadro vacío (`frmCrearUsuario.cs:124`). Captura: `t84-*.png`.

**T-85 · P2 · Mis entradas.** Hay un «Devolver» en la vista y otro WinForms abajo. Captura: `t85-*.png`. Codex lo tiene a medio hacer, sin commitear.

**T-86 · P2 · Catálogo.** Entra una fila y «Ver entradas» queda cortado por el borde de la vista (`t86-catalogo.png`).

**T-87 · P2 · Pago.** El panel termina a 1000 px y deja 200 a la derecha; la barra queda en el medio.

**T-88 · P2 · Armador.** En «Tu paquete» el desglose tiene 100 px de alto con barra propia y tapa el cargo por servicio,
que suma al total. Debajo hay espacio. Captura: `armador-2-sectores.png`.

**T-89 · P3 · Encabezado.** Al mover la ventana a 1200 × 760, «Organizador Demostración» se ve dos veces (`t89-encabezado.png`).

**T-90 · P3 · Accesibilidad.** En «Eventos del local» UI Automation lista la grilla del respaldo, tapada por la vista.

**T-91 · P3 · Proceso vivo.** Con `WM_CLOSE` a secas (el pedido de cierre de otro programa) la ventana principal se cierra y
`Visual.exe` seguía vivo a los 20 s, sin ventanas. Con la X (`SC_CLOSE`) sale en 0,1 a 1,7 s.

**T-92 · P2 · Resto de T-76.** Receta completa en `docs/verificaciones/carga-webview2-20261130.md`.

**Las 11 fallas de `145a502`.** Repetidas en un clon limpio (11 de 15 ejecuciones fallan): `once-145a502.log`. Todas
pasan en `f066baa`: la batería completa da 397 de 398, con solo CP-357 (T-82). `bateria-head.log`.

| Ticket | Caso | Clase | Causa | Cambio mínimo (ya hecho en `f066baa`) |
|---|---|---|---|---|
| T-93 | CP-74 ×2 | **Producto** y prueba vieja | T-68 ocultó `btnAgregarSector` y el estado vacío llamaba a `btnAgregarSector.PerformClick()`: **el Organizador no podía agregar el primer sector**. La prueba buscaba el botón oculto | `AbrirAltaSector()`; la prueba toca el estado vacío |
| T-94 | CP-82 | **Producto** (T-93) y prueba vieja | La misma. El cambio de producto (T-68) está aprobado por el inventario | Ídem |
| T-95 | CP-160 | Prueba frágil | El total **se ve**: medido, y CP-373 pasa. Además de la geometría, pedía `max-height` ≤ 440, que `7ed5d82` quitó. No es T-45 | `max-height: 440px` y la prueba mira los bordes visibles |
| T-96 | CP-385 | **Producto** | `MinimumSize` de 759 px obliga a la ventana de 823 | `MinimumSize` 1000 × 680 |
| T-97 | CP-359 | **Producto** | El `Dispose` de `PanelWebMotor`, con un campo de tipo WebView2, carga la DLL que no está (entró en `3d5fa36`). **No es T-65** | Quitar esa sobrescritura |
| T-98 | CP-188 | Prueba frágil | Buscaba `avisoSistema`; el texto pasó a `estadoRevisionSolicitud` | Buscar el nuevo |
| T-99 | CP-391 | Datos de prueba | Crea «Local revisión», sin el prefijo `test`, y la limpieza no lo borra | Borrar los locales de los usuarios de prueba |
| T-100 a T-102 | CP-392, CP-393, CP-371 | Datos de prueba | La limpieza choca con ese local | Lo mismo |

## Segunda verificación del 30/11 sobre `f73472b` (T-103 a T-109)

Claude Code, sin JC, sobre un clon limpio en `<TRABAJO>\fin`. Área cliente de «Mi cuenta» de 1200 × 760, 96 DPI, base
`BddEventAura_T56_Demostracion`. Evidencia en `docs/verificaciones/verificacion-2026-11-30-b/`. Batería: **403 de 403**
(`bateria-f73472b.log`).

**T-103 · P1 · Cancelar el pago no libera la reserva.** «Cancelar pago» y Esc muestran «Cancelaste el pago. La reserva
se liberó». En la base no: `Sectores.CantidadReservada` de «Muestra de cine rosarino» pasó de 0 a 1, 2 y 3 con tres
salidas (Esc, «Cancelar pago» y el menú lateral) y las compras 327, 328 y 330 siguen Pendiente con su reserva.
- **Causa:** `GestorCompras.Instance.Liberar` solo se llama en `frmPago_FormClosing` (`frmPago.cs:272`). Dentro de «Mi
  cuenta» el Pago es una página: `frmMenuCliente.Mostrar` la quita y la descarta (`DiferirDescarte`) y **`FormClosing` no
  ocurre**. Entró en `9977314` (27/11): **está en `muestra-1`**.
- **Consecuencia:** el cupo vuelve recién cuando vence la reserva y alguien entra a una compra (RN-15).
- **Cambio mínimo:** en `frmPago.Terminar`, si el resultado no es `OK` y `!cerrada`: `Liberar(Compra)`, `cerrada = true` y
  frenar el temporizador antes de avisar. Y lo mismo cuando la página se descarta sin terminar (menú lateral): en
  `Dispose` o en el descarte del host.
- **Prueba que falta:** «Mi cuenta» → Pago → cancelar, y `CantidadReservada` vuelve a su valor. CP-404 mira que la
  pantalla se cierre, con el formulario suelto. CP-33 cubre el rechazo, no la cancelación.
- Capturas: `t103-aviso-falso.png`.

**T-104 · P1 · «Reservando…».** Al volver del Pago, el botón del armador queda deshabilitado con «Reservando…», con Esc y
con «Cancelar pago», aunque el aviso dice que se puede reintentar. Se destraba al cambiar la cantidad.
- **Causa:** `armador-paquete.js:290` lo pone y solo lo quita el próximo modelo. `ResolverResultadoPago`
  (`FrmCompraCliente.cs`) llama a `RecargarDisponibles`, que actualiza la grilla y el mapa nativos y no manda nada a la web.
- **Cambio mínimo:** al volver de un pago no aprobado, mandar el modelo a la vista (lo mismo que `ActualizarResumen`).
- Captura: `t103-reservando.png`.

**T-105 · P1 · Esc en «Crear cuenta» cierra la aplicación.** Bienvenida → Crear cuenta → Esc, sin tocar nada: el proceso
termina. Pasa con la vista web y sin las DLL. En la recuperación no pasa. `errores.log`: `frmCrearUsuario`
(`UserClosing`) y después `ApplicationExitCall`.
- **Causa:** el foco queda en un control nativo (T-106), así que el Esc llega a `FormularioEventAura.ProcessCmdKey`
  (línea 95), que hace `Close()` porque no hay `CancelButton`. Al ser la última ventana visible, la aplicación termina.
- **Cambio mínimo:** en `frmCrearUsuario`, que el Esc nativo haga lo de la vista (`VolverAlAcceso`, o `VolverDeVerificacionSesion`).
- No es el cierre de T-38, que fue en el Pago.

**T-106 · P1 · El foco inicial queda detrás de la vista.** Medido con UI Automation al abrir cada ventana: Control de
ingreso, en el `ComboBox` nativo; Eventos en revisión, en el botón nativo «Aprobar y publicar»; Pago, en el `Edit` nativo;
Crear cuenta, en la barra de fortaleza.
- **Control de ingreso:** escanear recién abierta no registra nada (8 entradas sin usar antes y después). Con un clic en el
  campo registra una; **después de cada ingreso el foco sale del campo y el segundo escaneo se pierde** (7 → 6, uno de dos).
- **Pago:** lo tecleado va al campo tapado y Tab pasa al menú lateral.
- **Esc (T-80):** no llega a la página, y el `CancelButton` nativo está oculto.
- **Cambio mínimo, en un solo lugar:** cuando la vista queda lista (`PanelWeb`, junto a `VistaLista`), si el formulario es el
  activo, `EnfocarVista()` y `focus()` en el primer campo (`#codigo` en el ingreso). Y en `FormularioEventAura.ProcessCmdKey`, si hay un
  `PanelWeb` visible y listo, entregarle el Escape a su evento antes que a `CancelButton`. En el ingreso, devolver el
  foco al campo después de cada resultado.
- **Prueba que falta:** Escape y tecleo reales, no `dispatchEvent`. CP-404 no lo ve por eso.
- Captura: `t106-ingreso-sin-foco.png`.

**T-107 · P2 · Rótulos con fondo blanco.** `30c17e7` pone `BackColor = Tema.Fondo` en las tres ventanas y los rótulos
quedan con el fondo blanco anterior. Cambio mínimo: fondo transparente en los rótulos, o volver al fondo blanco.
Capturas: `t107-*.png`.

**T-108 · P3 · Diálogo propio.** En «Eliminar evento» y «Suspender evento» falta el borde inferior de los botones
(`t108-dialogo.png`).

**T-109 · P3 · Detalles.**
- «Agregar evento» se titula «Registrar evento» en la barra.
- El aviso de fecha pasada tapa el título y desaparece antes de los 3 s; el del sector agregado tapa «Nombre»; el de
  Reportes tapa las fechas. Sin las DLL de iText, el aviso de error sale en verde.
- En Mis entradas solo elige el título de la tarjeta, no su cuerpo.
- CP-404 no lleva `DisplayName` en sus `DataRow` ni las reglas en el comentario; CP-403 tiene un carácter roto.

**T-110 · P2 · La batería y la instancia de Máximo.** `Pruebas/App.config` del repositorio dice
`Data Source=<INSTANCIA>`. La guarda de `BaseDePrueba` mira el nombre de la base, no el servidor.
- **Pasó:** el 30/11, en un clon limpio, la batería intentó conectarse ahí. No la alcanzó.
- **Hecho (zona de Claude Code):** `tools/ServidorSql.ps1`; `Proyecto.ps1 -Accion Probar` y los siete scripts de `tools/` que
  heredaban esa cadena usan `EVENTAURA_SQL` o `.\SQLEXPRESS`. El README lo dice. Los `.sql` de `BaseDatos/` no nombran servidor
  ni base: corren donde uno se conecta.
- **Falta (zona de Codex):** que `BaseDePrueba.Preparar` use `EVENTAURA_SQL`, si está, y que **se niegue** a correr si el servidor no es
  local (`.`, `(local)`, `localhost`, `(localdb)`, el nombre del equipo) y la variable no lo pide. Cubre a `vstest` directo y a los once
  `Pruebas/*.ps1` que copian `Pruebas.dll.config`. El `App.config` no se toca (regla de `CLAUDE.md`).

### Tercera verificación del 30/11, sobre `6261e43`

Clon limpio en `C:\EA
1`, teclas y clics reales, base `BddEventAura_T56_Demostracion`. Batería 407/407. Evidencia:
`docs/verificaciones/verificacion-2026-11-30-c/`. «Abrir carpeta» abre el Explorador en la carpeta de los tickets (EA-000335, Confirmada).

**T-80 · P1, parcial · Mis locales.** Recién abierta, Esc no hace nada, ni la segunda vez (`t80-mis-locales-esc.png`). En `f73472b` cerraba.
- **Causa:** el foco ahora entra en la vista, y `localesWeb.Escape` llama a `ProcessCmdKey` (`frmMisLocales.cs:44`), que solo
  cierra si **no** hay `CancelButton`. Con `CancelButton`, WinForms lo resuelve en `ProcessDialogKey`, y nadie lo llama. La misma línea está en
  `frmHistorialCliente.cs:40`, `FrmCompraCliente.cs:117`, `frmEventosCliente.cs:42`, `frmReportes.cs:47` y `frmAuditoria.cs:34`. Medido sin efecto en
  Mis locales, Mis entradas y armador; los otros tres no los probé con el foco en la vista.
- **Cambio mínimo:** en `FormularioEventAura`, un método que haga `(CancelButton as Button)?.PerformClick()` o `Close()`, y las seis líneas a él.
- **Prueba que falta:** sumar `frmMisLocales`/`localesWeb` a las filas de CP-404.

**T-111 · P2 · Proceso sin ventanas.** «Mi cuenta» → Eventos disponibles, ficha, armador, Pago, Mis entradas o Mi suscripción → X: la ventana se va y el
proceso sigue, 28 s después de cerrarla. Desde Inicio termina bien. **Mi verificación de T-52 solo lo había probado desde Inicio.**
- **Causa:** `DebeTerminarAplicacion` (`FormularioEventAura.cs:196`) cuenta las páginas embebidas, que están en `OpenForms` y siguen visibles.
- **Cambio mínimo:** `f.TopLevel` en el filtro. Cada cierre así deja un Visual.exe y su WebView2 en memoria.

**T-112 · P2 · Esc cierra la sesión.** Pago → Esc (cancela y vuelve al armador; el foco va al botón «Inicio» del menú) → Esc: queda en el acceso, con el paquete
perdido. Con los dos Esc seguidos, igual. También recién entrado en Mi cuenta.
- **Cambio mínimo:** al volver del Pago, `EnfocarVista()` en el armador; y que «Mi cuenta» no tome «Cerrar sesión» como `CancelButton`, o pregunte.

**T-113 · P2 · Escaneo después de un clic.** Escribir un código, tocar «Registrar ingreso» con el mouse (registra) y escanear: EA-HOY-1-08 no
quedó registrado. El foco pasa al documento, porque `volverAlCodigo` (`gestion.js:73`) solo lo devuelve si estaba en el campo.
- **Cambio mínimo:** devolverlo siempre después de un resultado de ingreso.

**T-114 · P1 · Lista de espera.** Eventos disponibles → Clásico Rosarino (Agotado) → Ver entradas: los tres sectores y «Armar paquete» están deshabilitados y
no hay nada que ofrezca la lista (`t114-agotado.png`). El ofrecimiento está en el armador, al que solo se llega con «Ver como tabla» → «Comprar»
(`t114-por-tabla.png`). Por ahí anotarse funciona: Paula, con suscripción, quedó en la posición 1.
- **Causa:** `puedeComprar = sectores.Any(s => s.disponibles > 0)` (`FichaEvento.cs:74`). En la ficha nativa nadie deshabilitaba ese botón. Está después de `muestra-1`.
- **Cambio mínimo:** con todo agotado, habilitar el botón con el texto «Ver lista de espera» y el mismo mensaje.
- **Prueba que falta:** tarjeta agotada → ficha → armador → «Anotarme», y la fila en la base.
- **Fuera de la lista que JC fijó para el congelamiento:** decide JC. Recomiendo que entre: es un requerimiento, y son dos líneas.

**Pruebas nuevas contra el producto de `5f94024`:** fallan las diez (CP-404 ×4, CP-405 ×2, CP-406 ×2, CP-160 y CP-357), cada una por su defecto
(`pruebas-nuevas-sobre-producto-viejo.log`). Detectan lo que tenían que detectar.

**Lo que sigue abierto de antes:** T-83, T-84, T-87 y T-88, como mejoras futuras (JC, 30/11).

**T-76, Administrador** (`carga-adm.csv`, tres vueltas, hasta el final): Reportes globales 240–267 ms, Auditoría 193–200,
Eventos en revisión 142–145, Crear administrador 75–86 y Solicitudes 56–83. Sin negro: el 36 % de Crear administrador es un solo
fotograma al cambiar de ventana, con el escritorio oscuro detrás (deducido). El panel, en `errores.log`: 292 a 306 ms.

**Las animaciones,** sobre el HTML con Playwright (Edge sin ventana; `animaciones.json`). Con `no-preference`: éxito 240 ms,
modal de la suscripción 180 ms, aviso 160 ms y resultado del ingreso 160 ms, todas `ease-out`, terminan y quedan en su estado
final. Con `reduce` no corre ninguna. **No** se vieron dentro de la aplicación: Windows las tiene apagadas en esta PC.

## Antes de congelar el código

### T-01 · Codex · Terminar y commitear la tanda visual en curso

**Qué:** hay ocho archivos sin commitear en tu zona:
- `Pruebas/BaseDePrueba.cs`: `PrepararDemostracion`, que carga `semilla-demostracion.sql` en
  `BddEventAura_Capturas_Demostracion`;
- `Pruebas/CapturarReforma.ps1`: parámetro `-Demostracion`;
- `Pruebas/PruebasInteraccionPantallas.cs`;
- `Visual/Propietario/frmReportes.cs`: `altoExtra` en `Shown`;
- `Visual/Tema.cs`: tres variables CSS nuevas;
- `Visual/Web/catalogo.css`, `Visual/Web/datos.css` y `Visual/Web/datos.js`.

JC pidió commitearlos como «wip(ui): graficos con eje y estados de disponibilidad». No se
commitearon el 24/11 porque estabas trabajando.

**Listo cuando:**
- la batería completa pasa;
- `git status` no muestra nada en `Visual/`, `Repo/`, `Datos/` ni `Pruebas/` (salvo los `App.config`,
  que nunca se publican);
- tu reporte dice el commit y la cantidad de ejecuciones.

**Estado:** cerrado. Se commiteó como `ff79658` el 24/11 a las 15:49, con el mensaje que pidió JC.

### T-02 · Codex · Prueba automática del respaldo de WebView2

**Qué:** hallazgos H-1, H-4, H-5 y H-6 de `docs/AUDITORIA-RESPALDO-WEBVIEW2.md`. Un caso nuevo, con
número CP correlativo, que fuerce la falla de la vista web en el catálogo, la compra, los reportes y
el panel del Administrador, y compruebe en cada uno:
- el panel web oculto y el aviso visible;
- los controles de Windows Forms visibles y con datos;
- ninguna superposición, con el control de CP-357;
- todo lo anterior a 96 y a 144 DPI.

Opcional, si sale con el mismo mecanismo: la falla después de que la web ya se veía (H-6).
**Cuidado:** el entorno de `PanelWeb` es `static` y queda en caché (ver H-1).

**Listo cuando:**
- el caso está en la batería y pasa;
- tiene su fila en `docs/04-casos-prueba.md` (Claude Code la transcribe desde tu reporte);
- `CapturarReforma.ps1` puede generar las capturas del respaldo con un parámetro.

**Estado:** en revisión. Según el reporte del 24/11, en `5b6fd5a`:
- H-3: el aviso «Cargando vista…»;
- H-4: el aviso de Reportes, debajo de «Generar»;
- H-5: CP-357 revisa la geometría y que los indicadores vuelvan a verse;
- H-6: la falla forzada después de preparar WebView2.

`b34b022` amplió la verificación a las seis migraciones del 24/11 a la tarde.

**Ejecutado el 26/11 (Claude Code), no pasa del todo:**
- con `vstest.console` sobre el árbol de trabajo, CP-357, CP-358 y CP-360 pasan y **CP-359 falla**:
  «Ninguna prueba coincide con el filtro… `FullyQualifiedName~CP199_RespaldoConDependenciasAusentesEnCopia`»
  (`TestResults/claude-verif-t02.trx`). Se arregla en T-31;
- `Pruebas/CapturarReforma.ps1` no tiene parámetro para capturar el respaldo; sí tiene uno de escala;
- 144 DPI, sin probar.

**Estado:** abierto. Falta: CP-359 pasando (T-31), el parámetro de capturas y una corrida a 144 DPI, o
que JC acepte declarar 144 DPI como no probado.

### T-03 · Codex · Que la falta de las DLL caiga al respaldo, no a un error

**URGENTE: es lo primero, antes que T-01.** Hallazgo H-2 de la auditoría, **confirmado sobre el
ejecutable el 24/11 a las 14:35** (Claude Code). Se probó una copia de `bin\Debug` sin
`Microsoft.Web.WebView2.*` ni `WebView2Loader.dll`, y las cuatro pantallas fallaron:
- `FileNotFoundException` en `PanelWeb.Cargar`, fuera del `try`;
- el panel del Administrador queda sin dibujar;
- reportes, catálogo y compra muestran el aviso rojo de error inesperado;
- catálogo y compra quedan además con la disposición sin ajustar.

Evidencia: `docs/verificaciones/sin-dll-webview2-2026-11-24/`. Detalle y forma de arreglarlo: la
auditoría, H-2. **`Cargar` no asíncrono y sin tipos de WebView2**, que llama dentro de un
`try/catch` a un método asíncrono que sí los tiene.

**Listo cuando:**
- sin las DLL (`Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` y los
  `WebView2Loader.dll`), las cuatro pantallas abren en su versión de Windows Forms, con el aviso
  «Vista web no disponible…»;
- no aparece el aviso de error ni se agrega nada a `%LOCALAPPDATA%\EventAura\errores.log`;
- la disposición es la misma que con la web.

Si se puede, que T-02 cubra también este caso.

**Ampliado el 24/11 (auditoría de riesgos, sección 4):** sin `Newtonsoft.Json.dll` pasa lo mismo.
Hay un `FileNotFoundException` en `PanelWeb.<Renderizar>`, fuera de su `try`, y el panel del
Administrador muestra el aviso rojo de error. Mismo arreglo: los tipos de Newtonsoft fuera del método
que tiene el `try`. **Listo cuando** también sin `Newtonsoft.Json.dll` las cuatro pantallas caen al
respaldo con su aviso.

**Estado:** en revisión. Según el reporte del 24/11, en `5b6fd5a`:
- `PanelWeb` carga `PanelWebMotor` por reflexión dentro de un `try`;
- la prueba borra las DLL de una copia y verifica `PanelWeb` aislado, **no las pantallas**.

Esa prueba quedó numerada CP-359.

**Cerrado el 26/11, verificado sobre el ejecutable** (Claude Code). En una copia de `bin\Debug` sin
`Microsoft.Web.WebView2.*`, los tres `WebView2Loader.dll` ni `Newtonsoft.Json.dll`, las **14** pantallas con
vista web abren su versión de Windows Forms con datos, sin aviso de error y sin entradas en `errores.log`.
El panel del Administrador muestra los 8 indicadores. Once muestran «Vista web no disponible»; el alta y la
recuperación no muestran aviso (decide JC en T-37). Evidencia: `docs/verificaciones/ejecutable-2026-11-26/`,
capturas `t03-*` y `log-sindll.txt`.

### T-04 · Codex · Carpeta de la aplicación para la defensa

**Qué:** dejar escrito, en `Pruebas/GUIA-PUESTA-EN-MARCHA-MAXIMO.md` o en el reporte, qué lleva la
carpeta del programa que se usa en la defensa:
- `Visual.exe` y su `.config`, y las DLL del proyecto;
- `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` y `Newtonsoft.Json.dll`;
- las carpetas `runtimes\` (con `WebView2Loader.dll`) y `Web\`. Al 26/11 son 27 archivos, sin
  contar los tres `.cs`; el 24/11 eran 11.

Comprobar que una copia de esa carpeta, en otra ubicación, abre las vistas web. Al 26/11 son 14
pantallas que cargan 8 páginas.

**Listo cuando** la lista está escrita y la comprobación figura en el reporte.

**Estado:** abierto. Se hace con el código congelado: cada pantalla migrada cambia la lista.

### T-05 · Codex · Lo que la reforma declaró fuera de conformidad

**Qué:** tu reporte del 24/11 (`Pruebas/RESULTADOS-TAREAS-CODEX-2026-11-24-REFORMA.md`, «Límites
del cotejo») deja tres cosas fuera:
1. los tamaños nativos de los selectores de Reportes y Auditoría;
2. márgenes y acciones heredados que no siguen la plantilla de formulario;
3. el límite de un tercio de espacio libre, no certificado en las 25 vistas.

Enter en Suscripción sigue como verificación manual porque abre un modal.

**Decide JC** si se hace antes de congelar o si queda declarado así. Hasta entonces, no se empieza.

**Listo cuando** JC decidió. Si decide hacerlo, cuando la batería pasa y las capturas a 96 y
144 DPI no muestran regresiones.

**Estado:** abierto. **Decisión de JC (26/11):** Codex lista primero los puntos concretos de cada uno de
los tres; con esa lista, JC decide cuáles se hacen antes del 01/12.

### T-06 · Codex · Congelar el código

**Qué:** cuando T-01 a T-05 estén cerrados, avisar que no hay más cambios de código y dar el hash
del commit congelado. Desde ese momento, en `Visual/`, `Repo/`, `Datos/` y `Pruebas/` solo entran
correcciones de fallas, y cada una se anota acá como ticket nuevo.

**Listo cuando** JC confirma el congelamiento y el hash queda anotado en `docs/ESTADO-AGENTES.md`.

**Estado:** bloqueado. Lo que tiene que estar cerrado está en `docs/CONGELAMIENTO-2026-12-01.md`.

### T-07 · Claude Code · Las dos filas del catálogo con reglas distintas de su prueba

**Qué:** el 24/11 se habían contado siete. Son dos; las otras cinco eran un error del script de
comparación (ver `docs/CIERRE-DOCUMENTO.md`, sección 5, punto 5).
- **CP-44:** `docs/04-casos-prueba.md` y la tabla caso → reglas de la p. 108 dicen «—» en reglas;
  el comentario de la prueba cita RN-05. Pasar a «RN-05». La cobertura no cambia: RN-05 ya la
  cubre CP-55.
- **CP-55:** la tabla de la versión 2.6 de la p. 108 dice «RF-01, RF-02»; la prueba, RF-01. Pasar
  a «RF-01».

**Listo cuando** el script de comparación, corrido contra el commit congelado, no da diferencias
entre el catálogo, las tablas de la p. 108 y los comentarios `// CP-xx`.

**Estado:** cerrado el 24/11.
- CP-44: «RN-05» en `docs/04-casos-prueba.md` y en la tabla caso → reglas de la p. 108.
- CP-55: «RF-01» en la tabla de la versión 2.6 de la p. 108.

El script de comparación no encuentra ninguna otra diferencia entre el catálogo y los comentarios.
La cobertura no cambia.

---

## Con el código congelado

### T-08 · Codex y Claude Code · Batería final, dos corridas

**Qué:** decisión de JC del 24/11, dos corridas completas sobre el commit de T-06:
1. **Codex**, fuera del sandbox, con la tarea «Probar»;
2. **Claude Code**, con `tools/Proyecto.ps1 -Accion Probar`, sin Codex trabajando.

**Listo cuando** las dos dan el mismo total de ejecuciones, todas correctas, sobre el mismo hash.
Ese total es el valor de `[[EJECUCIONES-LETRAS]]`.

**Estado:** bloqueado por T-06.

### T-09 · Claude Code · Valores de los marcadores y las tres tablas

**Qué:**
- completar la columna «Final» de la tabla «Marcadores de cierre» de `docs/LISTA-PARA-MAXIMO.md`
  (19 marcadores);
- rehacer la matriz de la p. 107 con `tools/Matriz/Extraer.py <commit>`;
- rehacer las dos tablas de casos de la p. 108;
- comprobar los 11 lugares que dicen la cobertura («50 de 52»).

Detalle en `docs/CIERRE-DOCUMENTO.md`, secciones 1.1 a 1.3. El hueco CP-212 a CP-353 se deja como
está (decisión de JC del 24/11).

**Listo cuando:**
- cada marcador tiene su valor final;
- `py -3 -X utf8 tools/Cierre/Inventario.py --resumen --commit <hash>` no da ninguna cifra
  escrita a mano (B, R y C en cero, salvo el rango histórico de la versión 2.5);
- las tres tablas salen de `Extraer.py` sobre ese hash.

**Estado:** bloqueado por T-08.

### T-10 · Claude Code o Codex · Capturas finales

**Qué:** rehacer unas 60 imágenes de `docs/capturas/`:
- las figuras 1 a 4 del instructivo;
- las tres del guion;
- las 56 del anexo «Pantallas del sistema».

Se hacen sobre el código congelado. Las rehace Codex, o Claude Code con
`tools/CapturasInstructivo/` si Codex no está trabajando.

**Más grande desde el 24/11:** la bienvenida, el acceso, el alta, la recuperación, el armador y seis
pantallas de gestión son ahora vistas web. Casi todas las figuras del instructivo y del guion muestran
alguna.

**Además, las herramientas de capturas probablemente ya no sirven.** Esto lo leí en el código; no lo
ejecuté. `tools/CapturasInstructivo/Captura.cs` y `tools/Usabilidad/Medicion.cs` arman la compra
escribiendo en controles de Windows Forms: `dgvSectores`, `chkHospedaje`, `lblResumen`, `pnlResumen` y
`btnComprar`. Desde `c2f80ca`, la compra es el armador web, y esos controles quedaron como adaptadores
ocultos (lo dice una prueba de `4b8d2d5`). Lo más probable es que las figuras salgan con la pantalla
vieja, o vacías, porque una captura de Windows Forms no dibuja el contenido de WebView2. Hay que probarlo
antes de contar con ellas.

**Listo cuando** las 60 se rehicieron sobre el hash de T-06 y JC las aprobó.

**Estado:** bloqueado por T-06.

### T-11 · Claude Code · Páginas de pantallas contra la interfaz final

**Qué:** las páginas en pausa (⏸) de la lista:
- p. 45, pp. 47 a 49, pp. 51 a 53 y 55;
- las especificaciones CU-01 a CU-21;
- el párrafo de usabilidad de las pp. 90 a 97;
- el anexo «Pantallas del sistema».

En cada una hay que revisar los nombres de botones y menús, los controles y los mensajes. En las
vistas web, las tablas de controles se redactan de nuevo. Eran 4 el 24/11 a la mañana; al 26/11 son
14 pantallas. Incluyen el inicio de sesión, el alta y el armador, que son el corazón del instructivo
(pp. 51 a 55).

**Listo cuando:**
- ninguna página de la lista sigue con ⏸;
- cada nombre entre comillas de esas páginas existe en la interfaz congelada (se comprueba con
  `tools/Pantallas/`).

**Estado:** bloqueado por T-10.

### T-12 · Claude Code · Diagramas de clases 4, 5, 7 y 8d

**Qué:** agregar los métodos públicos nuevos desde el 19/11:
- `GestorEventos.VendidasDeEvento`;
- `GestorListaEspera.EventosEnEspera`;
- `RepositorioEntradas.EntradasVendidas`;
- `RepositorioListaEspera.EventosEnEspera`;
- `SeleccionEnviadorCodigos.Para`.

Revisar también la vista 6 y las tres secuencias de la compra. Detalle en
`docs/CIERRE-DOCUMENTO.md`, sección 3.3.

**Listo cuando:**
- los diagramas se regeneraron con `py -3 tools/Diagramas/Renderizar.py`;
- cada operación pública de esas clases en el código congelado figura en su diagrama.

**Estado:** bloqueado por T-06.

### T-13 · Claude Code · WebView2 en la arquitectura y la bibliografía

**Qué:** pegar en la lista, con la cantidad de vistas web del código congelado:
- la fila Presentación de la tabla de capas (p. 57);
- el párrafo «Vistas web locales» (p. 57);
- la entrada de WebView2 en la bibliografía (p. 112, con el año 2026).

Redacción en `docs/CIERRE-DOCUMENTO.md`, sección 4. Las pp. 18 y 24 ya están aplicadas: opción (a),
decisión de JC del 24/11. Agregar WebView2 a la tabla «Stack» de `CLAUDE.md`.

**Listo cuando** los tres textos están en la lista sin ⏸ y la cantidad de vistas coincide con los
`PanelWeb` del código congelado.

**Estado:** bloqueado por T-06.

### T-20 · Codex · URGENTE · Sin base, la pantalla de inicio muestra la contraseña

**Qué:** `docs/AUDITORIA-RIESGOS-DEFENSA.md`, R-01 y secciones 1 y 4. **Ejecutado.**

Si la aplicación no llega a la base, `frmInicio_Load` se corta en `VerificadorEsquema.PrimerFaltante()`
(línea 34). Las causas pueden ser:
- una instancia o base inexistente o vacía;
- falta de permisos;
- que falten `Visual.exe.config`, `Datos.dll`, `Microsoft.Data.SqlClient.dll` o los SNI.

Lo que ve el usuario:
- `txtContraseñaLogin.PasswordChar` nunca se pone, así que **la contraseña se escribe a la vista**
  (`docs/verificaciones/defensa-2026-11-24/1-sin-sql-contrasena-visible.png`);
- no aparece ningún mensaje, porque la ventana todavía no es visible cuando `ManejadorErrores`
  busca dónde mostrarlo;
- con la instancia inexistente, la ventana tarda 15 s.

**Qué hacer:**
1. `PasswordChar` en el Designer, o al principio de `Load`.
2. La verificación dentro de un `try` que, ante un error de base o de configuración, muestre en la
   pantalla de inicio un aviso fijo que diga qué instancia y qué base se intentaron (de la cadena,
   sin credenciales) y deshabilite «Iniciar sesión».

**Listo cuando,** con `Data Source=.\NOEXISTE`, la contraseña sale oculta, el aviso fijo está visible
desde que se abre la ventana y hay una prueba automática que lo comprueba.

**Estado:** cerrado. Se verificó el 24/11 sobre el ejecutable, sin configuración y con la instancia
inexistente. La prueba quedó numerada CP-358.

### T-21 · Codex · El cartel de esquema sin `02` pide la migración equivocada

**Qué:** auditoría de riesgos, 2.4. **Ejecutado.** Con `01-esquema.sql` y sin `02-semilla.sql`, el cartel
dice «falta el parámetro INGRESO_HORAS_ANTES. Corré 04-seguridad-ingreso.sql», pero lo que falta es
`02`. `VerificadorEsquema` debería comprobar primero que existan los parámetros base y un
Administrador, y pedir `02-semilla.sql`.

**Listo cuando,** sobre una base con solo `01`, el cartel pide `02-semilla.sql`, y hay una prueba en
`PruebasEsquemaInicio`.

**Estado:** cerrado el 26/11, verificado. Sobre una base nueva con solo `01-esquema.sql`, el `Visual.exe`
real dice «…falta la semilla inicial con los parámetros y la cuenta Administrador. Corré
BaseDatos/02-semilla.sql y volvé a abrir EventAura.» Leído con UI Automation; no quedó captura.

### T-22 · Codex · El ticket después del pago y los mensajes del PDF

**Qué:** auditoría de riesgos, secciones 4 y 6.2. Leído en el código, **sin ejecutar**:
- **El ticket.** `FrmCompraCliente` llama a `GenerarTicket(compra)` (línea 421) sin `try`, después
  de que el pago quedó confirmado. Si falla la escritura en `Documentos` (Acceso controlado a
  carpetas, OneDrive) o falta iText o QRCoder, el usuario ve el aviso de error general con la compra
  ya pagada y sin ticket.
- **El PDF del reporte.** En `frmReportes.btnExportar_Click`, una DLL faltante
  (`FileNotFoundException`, que es una `IOException`) muestra «Cerrá el archivo si está abierto», y
  `UnauthorizedAccessException` no se captura.

**Qué hacer:**
1. Capturar la falla del ticket con un mensaje que diga que la compra está confirmada y dónde
   recuperar el ticket, si existe ese camino.
2. Distinguir esos casos en la exportación del reporte.

**Listo cuando** hay una prueba para cada caso (carpeta sin permiso de escritura) y el mensaje
corresponde a la causa.

**Estado:** en revisión. Codex lo informa hecho en `5b6fd5a`:
- el ticket conserva el pedido y remite a «Mis entradas»;
- la exportación distingue tres casos: sin permiso, dependencia ausente y archivo bloqueado.

La prueba del ticket quedó numerada CP-360. Según el reporte de Codex,
**no se simularon por separado** iText, QRCoder y los permisos de Documentos; los tres pasan por el
mismo `catch`.

**Ejecutado el 26/11 en una copia sin las DLL de iText (Claude Code):**
- **El ticket pasa.** La compra EA-005846 queda Confirmada; la pantalla dice que no se pudo crear el PDF y
  que las entradas están en «Mis entradas»; no se crea ningún archivo (`t22-2-confirmacion-sin-pdf.png`).
- **La exportación del reporte no pasa.** Muestra «Ocurrió un error inesperado y la operación no se
  completó…» (`t22-1-exportar-sin-itext.png`), y `errores.log` registra
  `System.IO.FileNotFoundException en Visual.ExportadorPDF..cctor()`.
  - **Causa:** `ExportadorPDF` tiene campos `static readonly` de tipos de iText (`DeviceRgb`, líneas 29 a
    33). Sin la DLL falla el constructor estático y .NET lo envuelve en una `TypeInitializationException`,
    que el `catch (FileNotFoundException)` de `frmReportes.btnExportar_Click` no atrapa.
  - La prueba de Codex pasa porque inyecta una `FileNotFoundException` directa.

**Qué hacer ahora:** atrapar también `TypeInitializationException` en la exportación, o sacar los
`static readonly` de iText de `ExportadorPDF`. La prueba tiene que quitar la DLL de verdad, como CP-359,
no inyectar la excepción.

**Listo cuando,** sin `itext*.dll`, «Exportar PDF» muestra el mensaje de dependencia ausente y no el de
error inesperado, y la prueba lo comprueba quitando la DLL.

**Estado:** abierto, reabierto el 26/11 por la exportación.

### T-23 · Codex · Los rechazos de la solicitud de Organizador muestran «error inesperado»

**Qué:** encontrado al recorrer el guion el 24/11 (`Pruebas/GUION-DEMOSTRACION.md`, secciones 7 y 8). **Ejecutado.**
`frmSolicitudOrganizador` (líneas 101, 113 y 118) y `frmRevisarSolicitudesOrganizador` (línea 62) capturan
`Exception` y muestran `ManejadorErrores.MensajeParaUsuario(ex)`, que para una `ReglaNegocioException`
devuelve el mensaje genérico. El usuario ve «Ocurrió un error inesperado y la operación no se completó…» en
lugar del mensaje de la regla. Comprobado con:
- CUIT inválido;
- teléfono sin confirmar;
- código de teléfono incorrecto;
- rechazo de una solicitud con el motivo vacío («Escribí el motivo del rechazo.»).

Por el mismo código, también el CBU inválido y el adjunto inválido. `frmRevisarEventos` sí muestra el
mensaje de la regla.

**Qué hacer:** capturar `ReglaNegocioException` antes del `catch` general y mostrar su mensaje, como en las
demás pantallas.

**Listo cuando** los cuatro casos muestran el mensaje de la regla (los textos están en la sección 8 del
guion) y hay una prueba que lo comprueba.

En `4b8d2d5`, `ManejadorErrores.MensajeParaUsuario` devuelve el mensaje de la `ReglaNegocioException`, y
`PruebasSolicitudesOrganizador` afirma el texto de la regla en `avisoSistema`.

**Estado:** cerrado el 26/11, verificado. CUIT inválido, CBU inválido, teléfono sin confirmar, código
incorrecto y rechazo sin motivo muestran el mensaje de la regla, sin entradas en `errores.log` (capturas
`t23-*`). Detalle menor, no bloquea: el aviso rojo tapa el campo CUIT durante 3 segundos.

### T-24 · Codex · «Agregar evento» no deja elegir la hora

**Qué:** ejecutado el 24/11. `frmAgregarEvento` usa `dtEvento.Value`, un selector con formato de fecha
larga y sin hora. El evento queda con la hora en que se abrió el formulario. Consecuencias:
- no se puede crear un evento a las 21:00;
- un evento creado para hoy queda en el pasado a los pocos minutos y no se puede vender;
- sin un evento a pocas horas, el control de ingreso (que abre 6 horas antes) no se puede mostrar en la
  defensa sin tocar la base.

**Qué hacer:** que el selector tome fecha y hora (por ejemplo, `CustomFormat = "dd/MM/yyyy HH:mm"`, como
`dtpFinPreventa`), con la hora inicial en una hora redonda futura.

**Listo cuando** el Organizador puede elegir día y hora, y hay una prueba que registra un evento a una hora
elegida.

**Estado:** en revisión, según el código. En `4b8d2d5`:
- el selector usa `dd/MM/yyyy HH:mm` y propone la próxima hora en punto;
- `PruebasGrupoAPropietario` afirma que la hora elegida se guarda.

**Estado:** cerrado el 26/11, verificado. Abierto a las 13:26, el selector propone 14:00; un evento cargado
para el 29/11/2026 a las 21:00 queda guardado a las 21:00:00 (evento 160 de `BddEventAura_Pruebas`,
`t24-1-hora-elegida.png`).

### T-25 · Codex · El registro de auditoría muestra la hora UTC

**Qué:** ejecutado el 24/11. La tabla `Auditoria` guarda la fecha en UTC: 19:52:24 cuando la PC marcaba
16:52. `frmAuditoria` la muestra sin convertirla a la hora local. El jurado ve tres horas de diferencia
con el reloj de Windows.

**Qué hacer:** convertir a hora local al mostrar (los filtros ya convierten de local a UTC desde `cfdad75`).

**Listo cuando** una acción hecha a las HH:mm locales figura a las HH:mm, y hay una prueba que lo comprueba.

**Estado:** en revisión, según el código. En `4b8d2d5`:
- `frmAuditoria` convierte de UTC a la hora local;
- una prueba registra un movimiento y afirma que se ve con menos de un minuto de diferencia con
  `DateTime.Now`.

`b34b022` volvió a tocar `frmAuditoria`, que desde el 24/11 es vista web.

**Estado:** cerrado el 26/11, verificado. Un inicio de sesión a las 13:26 locales (16:26 UTC) figura
a las 13:26, en la página web y en la grilla de respaldo (`t25-1-auditoria-hora-local.png`).

### T-26 · Codex · El catálogo y la compra quedan corridos dentro de «Mi cuenta»

**Qué:** ejecutado el 24/11, a 96 DPI con la ventana a 1216 × 799. En la navegación del cliente (de
**Eventos disponibles** a la compra):
- el título «Mi cuenta» del inicio sigue arriba;
- el contenido del catálogo queda corrido hacia abajo y a la derecha;
- en el catálogo, los botones **Ver entradas** de la primera fila de tarjetas quedan cortados por el
  borde inferior del área visible.

La compra funciona, pero se ve como dos pantallas encimadas.

Evidencia: las capturas `g3-01-catalogo.png` y `g3-06-dos-campo.png` del recorrido (descriptas en el
guion, sección 3).

**Listo cuando,** dentro de la navegación, el título corresponde a la pantalla abierta y la primera fila
de tarjetas se ve completa, a 96 y a 144 DPI.

**Estado:** en revisión, según el código. En `4b8d2d5`:
- `frmMenuCliente` pone en el título el nombre de la pantalla abierta;
- una prueba afirma «Eventos disponibles».

**Ejecutado el 26/11 (Claude Code), a 96 DPI: no pasa, y está peor que el 24/11.** El título sí cambia.
Pero la ventana «Mi cuenta» es fija (`FixedSingle`, sin maximizar, 1200 × 760) y las pantallas que aloja
quedan más grandes que ella:
- **catálogo:** la vista web va de X 304 a 1240 en un área de 1200; la segunda tarjeta queda cortada 40 px
  y «Volver» y «Ver como tabla» quedan debajo del borde (`t26-1-catalogo-en-mi-cuenta.png`);
- **ficha:** de «Armar paquete» se ven 16 px (Y 744 a 780 en 760), sin barra de desplazamiento
  (`t26-2-ficha-sin-armar-paquete.png`);
- **armador:** la vista mide 1280 de ancho y arranca en X 272; el total y «Continuar al pago» (x 930 de la
  página) quedan enteros fuera de la ventana, y la página no se desplaza
  (`t26-3-armador-sin-total-ni-continuar.png`);
- sin las DLL pasa lo mismo: «Comprar» queda en Y 814 y X 1368.

**El recorrido de compra de la sección 3 del guion no se puede completar desde el menú.**

**Causa:** `0160b55` («ampliar ventanas de pantallas migradas») puso `MinimumSize` de 1280 × 720 en
`FrmCompraCliente` y de 1000 × 680 en `frmEventosCliente` y `frmHistorialCliente`. Dentro de «Mi cuenta»,
`HostFormularioCliente` les da unos 960 de ancho y el mínimo le gana. Sueltas se ven bien: por eso CP-357,
que las abre como ventanas, pasa.

**Qué hacer ahora:** que `HostFormularioCliente` anule el `MinimumSize` de la pantalla que aloja, o que esas
tres lo pongan solo cuando son ventanas sueltas. Después, que el armador reparta su ancho en unos 960 px.

**Listo cuando,** en la ventana de 1200 × 760, se ven completos: las tarjetas del catálogo con «Volver» y
«Ver como tabla»; «Armar paquete» en la ficha; el total y «Continuar al pago» en el armador. Y hay una
prueba que lo afirma **abriendo las pantallas desde el menú**, no sueltas. 144 DPI va en la verificación
manual de T-33.

**Estado:** abierto, reabierto el 26/11. **Es el más importante para la defensa.**

---

## Vistas web del 25 y 26/11 y auditoría visual

Origen:
- el encargo de diseño del 26/11, `docs/BORRADOR-ENCARGO-CODEX-2026-11-26.md`. **No se borra hasta que
  Codex confirme que terminó:** lo está usando de referencia;
- la auditoría visual, `docs/AUDITORIA-VISUAL-2026-11-26.md`. Sus IDs (A-1, M-3…) son de ese
  informe.

### T-27 · Codex · Copiar el encargo de diseño del 26/11 a `Visual/Web/`

**Qué:** las secciones 1, 2 y 2 bis del borrador. Decisiones de JC del 26/11:

| Propuesta | Decisión |
|---|---|
| P1: resumen del armador por contenedor | **No va a la aplicación.** El bloque WebView2 de Codex queda como está (PRINCIPIOS-DISENO.md §4) |
| P2: selección neutra (`--seleccion`) | Va |
| P3: rótulos N6 en minúscula | Afuera |
| P4: una sola tabla | Ver T-32 |
| P5: muro rehecho, con el velo detrás de los textos en `--lateral-seccion` | Va |

**No se copian encima** `armador-paquete.css`, `armador-paquete.js`, `armador-paquete.html` ni
`alta-cuenta.js`: las copias de Codex tienen trabajo de integración que la maqueta no tiene (borrador,
«Antes de empezar»).

**Estado:** en revisión, salvo una línea.
- Ya están: `b4ae003` (resumen de 320 px), `756d106` (selección neutra) y `b3a0d1b` (muro y velo del N6
  y el pie). Claude Code midió el velo de `b3a0d1b` y cumple.
- **Falta** el bloque `.pasos` en `Visual/Web/alta-cuenta.css`, en el borrador, sección 2 bis. Sin él,
  los pasos pendientes del alta quedan entre 3,75 y 4,44:1 (A-2).

**Listo cuando:**
- se cumple «Cómo se da por hecho» del borrador: la batería pasa y hay capturas de las cuatro pantallas
  de entrada y del armador a 96 y a 144 DPI;
- la nueva medición de T-33 da 4,5:1 o más en los pasos.

### T-28 · Codex · El historial: cada compra ocupa una pantalla entera

**Qué:** A-1 de la auditoría, **ejecutado**.
- `sistema.css:166` define `.entrada { min-height: 100vh }` para la estructura de las pantallas de
  entrada.
- `gestion.js:25` usa la misma clase para cada renglón del historial, y `gestion.css` no pisa el alto.
- Al elegir un pedido, el usuario ve un hueco en blanco y la casilla «Devolver» queda abajo o fuera de
  la vista.
- Está en lo commiteado desde `b6d05bf`.

**Qué hacer:** renombrar la clase del historial (por ejemplo, `entrada-ticket`) o fijar `min-height: 0`
en `gestion.css`. Lo primero evita que vuelva a pasar.

**Listo cuando:**
- con una compra de dos entradas, los dos renglones y «Devolver» se ven juntos sin desplazar;
- hay una prueba que afirma el alto del renglón.

**Estado:** en curso: JC se lo pasó a Codex el 26/11.

### T-29 · Codex · Cuatro hallazgos de una línea

**Qué:** de la auditoría, todos ejecutados:
- **M-4:** «Ya tengo una cuenta.» de la bienvenida da 4,3:1 (`sistema.css:158`). Con `#fff` da 5,7.
- **M-5:** los marcadores de los campos del alta dan 3,35:1 (`sistema.css:112`). Con
  `--texto-secundario` dan 6,4.
- **B-2:** las etiquetas de estado de «Eventos del local» se estiran. Se arregla con
  `align-content: start` en `.tarjeta` (`gestion.css:7`).
- **B-3:** el detalle de la revisión de eventos pierde los saltos de línea. Se arregla con
  `white-space: pre-line`.

**Listo cuando** T-33 los vuelve a medir y dan bien.

**Estado:** a confirmar. JC le pasó la auditoría a Codex el 26/11; no está dicho si estos cuatro
entran.

### T-30 · JC · Tres decisiones de la auditoría

- **M-1, el gráfico de barras** de los reportes y del panel del Administrador:
  - corta el último renglón;
  - los rótulos se ven a 17-18 px, fuera de la escala;
  - el interlineado es 1,0.

  Arreglarlo es rehacer la escala del SVG en `datos.js` (22-55). **Es lo que más se ve en la defensa**
  de los tres.
- **M-3, más de cuatro trazos violeta**: los 8 botones del catálogo, las 9 barras de los reportes y lo
  elegido en gestión (en violeta suave; la regla dice neutro).
- **B-5:** `compra.html`, `compra.css` y `compra.js` no los carga ninguna pantalla desde `c2f80ca`. Solo
  los nombra una prueba (`PruebasInteraccionPantallas.cs:196`). Hay que decidir si se borran.

Quedan como están, salvo que JC diga otra cosa:
- **M-2:** el desglose del armador no entra entero a 1280 × 720. El total y el botón sí; JC decidió no
  tocar ese diseño.
- B-1, B-4 y B-6.

**Estado:** cerrado: resuelto en `4ee3003` («reservar el acento para acciones»).

### T-31 · Codex · Números de caso repetidos

**Qué:** encontrado por Claude Code el 26/11, leyendo el código.

| Número | Caso existente (se conserva) | Caso agregado el 24/11, ya renumerado |
|---|---|---|
| CP-198 | `PruebasPublicacionEventos`: el Organizador no rechaza eventos y el Administrador debe justificar | — |
| CP-199 | `PruebasPublicacionEventos`: el rechazo devuelve a borrador | — |
| CP-200 | `PruebasSeguridadCuenta`: la recuperación no enumera correos | — |
| CP-358 | — | `PruebasEsquemaInicio`: sin conexión, el inicio avisa y oculta la contraseña (T-20) |
| CP-359 | — | `PruebasInteraccionPantallas`: sin las DLL, respaldo (T-03) |
| CP-360 | — | `PruebasInteraccionPantallas`: falla del ticket después del pago (T-22) |

CP-364 y CP-365 ya tienen comentario `// CP-xx — RF-yy, RN-zz: …` y fila en `docs/04-casos-prueba.md`.

**Por qué importa:**
- la matriz y las tablas de la p. 108 salen de esos comentarios (`tools/Matriz/Extraer.py`): con
  números repetidos, el documento cuenta mal los casos;
- el jurado puede buscar un CP y encontrar dos.

**Resolución (26/11):** se conservaron CP-198 a CP-200 para sus pruebas originales y las tres pruebas
nuevas pasaron a CP-358, CP-359 y CP-360. CP-364 y CP-365 tienen comentarios y filas con RF, RN y
resultado esperado en `docs/04-casos-prueba.md`; la matriz de `docs/LISTA-PARA-MAXIMO.md` también se
actualizó. El rango CP-361 a CP-363 sigue libre.

**Listo:** cada `CP-xx` aparece en un solo `[TestMethod]`; se comprobó sin ejecutar la aplicación.
`Extraer.py` no detecta duplicados, así que el barrido de nombres se hizo por separado.

**Reabierto el 26/11 (verificación de Claude Code; JC lo deja abierto hasta que CP-359 pase).** La
renumeración está bien en los números y en `docs/`, pero rompe CP-359. La prueba se copia a una carpeta
temporal y se vuelve a lanzar a sí misma filtrando por el nombre del método, y el filtro quedó con el nombre
viejo: `Pruebas/PruebasInteraccionPantallas.cs:204`,
`FullyQualifiedName~CP199_RespaldoConDependenciasAusentesEnCopia`; el método ahora es `CP359_…`.
Resultado: «Ninguna prueba coincide con el filtro» (`TestResults/claude-verif-t02.trx`).

El registro `TestResults/bateria-365-2026-11-26.md` es de antes de renumerar y dice que los cambios
posteriores «solo modifican identificadores y comentarios». No es así: con la renumeración, la batería da
364 de 365.

**Qué hacer ahora:** el filtro con `nameof(CP359_RespaldoConDependenciasAusentesEnCopia)`. Mejor renombrar
también `EVENTAURA_CP199_HIJO` y la carpeta `EventAura-CP199-`. Volver a correr la batería completa
**después** de renumerar, y que el registro diga sobre qué commit se corrió.

**Listo cuando** CP-359 pasa y hay un registro de batería completa, posterior a la renumeración, con 365 de
365.

**Estado:** abierto.

### T-32 · JC · P4, una sola tabla

**Qué:** `docs/disenos/PROPUESTA-TABLA.md`. Toca `sistema.css`, `datos.css`, `datos.js` y `gestion.css`,
es decir, las vistas de reportes, del panel del Administrador y las seis de gestión.

**Recomendación de Claude Code: después de la entrega.** No arregla ninguna falla. Cambia la mitad de
las vistas web, así que obliga a rehacer sus capturas (T-10) y sus páginas (T-11). Si JC la quiere,
tiene que entrar antes de T-06.

**Estado:** decidido por JC el 26/11: entra solo si todo lo demás que bloquea T-06 cierra antes del
29/11. Si no, queda para después de la entrega.

### T-33 · Claude Code · Volver a medir A-1 y A-2, y anotar las pruebas manuales

**Qué:**
- cuando Codex termine T-27 y T-28, medir de nuevo en `Visual/Web/` con Playwright sin ventana: el alto
  de los renglones del historial y el contraste de los pasos del alta;
- pasar a `docs/PRUEBAS-PENDIENTES.md` las pruebas manuales del borrador:
  - el armador dentro de la aplicación, a 100 % y a 150 %;
  - las cuatro pantallas de entrada, a 100 % y a 150 %;
  - el historial con una compra de dos entradas.

**No se usa Playwright mientras Codex trabaja con ventanas.**

**Estado:** bloqueado por T-27 y T-28.

### T-34 · Claude Code · Los casos nuevos en el catálogo

**Qué:** transcribir a `docs/04-casos-prueba.md` los cuatro casos de T-31, ya renumerados, y cualquier
otro que Codex haya agregado desde el 24/11 (los de `b34b022` y `9b36ac6` se revisan en el código).

**26/11:** Claude Code revisó lo que Codex escribió en `docs/04-casos-prueba.md` y
`docs/LISTA-PARA-MAXIMO.md` para CP-358 a CP-360, CP-364 y CP-365. Números, textos y RF están bien. Se
corrigieron dos cosas: RNF-02 estaba en la columna de reglas de CP-358 a CP-360 (va con los RF, como en
CP-354), y un párrafo decía que los cinco casos pasaron en la corrida de 365, cuando CP-359 falla desde la
renumeración.

**Estado:** cierra con T-31, cuando haya una batería posterior a la renumeración para citar.

### T-35 · Claude Code · `docs/disenos/` al día

**Qué:** traer a la maqueta lo que Codex integró en `armador-paquete.js` y `alta-cuenta.js`. Así la
referencia no vuelve a quedar vieja (borrador, «Para Claude Code, después»).

**Estado:** abierto, baja prioridad. No es para la entrega.

### T-36 · Codex · `frmReportes` supera el alto máximo

**Qué:** encontrado en la verificación del 26/11. `frmReportes` mide **1100 × 960** de área cliente, con o
sin vista web (`t03-11-reportes-sin-dll.png`). `CLAUDE.md` («Alto máximo de un formulario») pone el techo en
790. Lo cambió `0160b55`. En la pantalla de desarrollo (1032 px útiles) entra; en una de 768, o a 125 %,
los controles de abajo quedan fuera.

**Qué hacer:** bajar el `ClientSize` a 790 de alto como máximo, compactando, sin agrandar nada.

**Listo cuando** `ClientSize.Height` ≤ 790 y CP-357 lo afirma para `frmReportes`.

**Estado:** abierto.

### T-37 · JC · El aviso del respaldo en el alta y la recuperación

**Qué:** sin las DLL de WebView2, once pantallas muestran «Vista web no disponible» y dos no: el alta de
cuenta y la recuperación de contraseña. Las dos funcionan en su versión de Windows Forms.

**Decide JC** si avisan igual que las demás (sería un ticket de Codex) o si quedan así, declarado.

**Estado:** abierto.

### T-38 · Codex, después JC · Cierre inesperado en el pago · **cerrado el 27/11**

> **Cerrado como «no reproducible fuera del depurador»** (decisión de JC del 27/11). La demostración se
> corre desde `Visual\bin\Debug\Visual.exe`, nunca desde Visual Studio: está escrito en el guion y en
> el README. El registro de cierres (`52cba8e`, `9963ef6`) se mantiene. El 27/11 ese registro anotó con su
> origen todos los cierres de la verificación, incluido el de la X de T-52.

**Antes:** P0, sin reproducir.

**Qué contó JC (26/11):** con la aplicación abierta en el método de pago, se cerró sola a los ~20 s, y
después volvió a cerrarse. Por la base, fue en `BddEventAura` (no en una `_Demostracion`): la cuenta
`test0001@pruebas.eventaura.com` inició la compra 12 a las 16:44:56, que quedó Pendiente. El build de las
16:28 lo hizo Visual Studio, y a las 16:30:38 hay un aviso de .NET (1022) típico de un proceso lanzado con
el depurador.

**Qué hizo Claude Code el 26/11, sobre el `Visual.exe` real** (copia de `bin\Debug` del build de las
16:28, contra `BddEventAura_Pruebas`, manejada con UI Automation; capturas 1, 2, 3 y 7 en
`docs/verificaciones/pago-y-verificacion-2026-11-26/`):
- Paula: catálogo → Duki → Armar paquete → una Platea → Continuar al pago → Seguir sin seguro → **Pago
  seguro** abierto **3 minutos sin tocar**, después con los cuatro campos cargados un minuto más, y hasta
  que **venció la reserva** (10 min). La aplicación no se cerró: al vencer volvió al catálogo con «La
  reserva venció o cambió…». `errores.log` no creció.
- Con una cuenta nueva verificada, la compra completa hasta «Pedido EA-000072». Tampoco se cerró.
- **Con el depurador de Visual Studio no se probó:** un agente no puede manejar el depurador.

**Qué se descartó, con evidencia:**
- **Una excepción .NET no controlada:** no hay evento 1026 de .NET Runtime ni entrada en `errores.log`
  después de las 15:44. `ManejadorErrores` registra antes de mostrar.
- **La batería de Codex:** `Pruebas/EjecutarBateriaSegura.ps1` mata todo `Visual.exe` del repositorio y
  CP-209 mata el de `bin\Debug`, pero no hubo ninguna corrida ni archivo nuevo entre las 16:20 y las 16:52.
- **El vencimiento de la reserva (`frmPago.tmrReserva`):** al vencer, el pago se cierra con `Abort` y la
  compra vuelve al catálogo; la aplicación sigue abierta. Además, a los 20 s faltan 9:40.
- **El cierre por inactividad (`ControlSesionInactiva`):** son 15 min (JC llevaba 4 desde el inicio de
  sesión) y no termina el proceso: muestra el acceso.
- **`FormularioEventAura.OnFormClosed` → `Application.Exit()`:** solo con `UserClosing` y ninguna otra
  ventana visible; con el pago abierto, «Mi cuenta» sigue visible.
- **La caída del proceso de WebView2 (`PanelWebMotor.cs:67`, `ProcessFailed` → `Desactivar`):** pasa al
  respaldo, no cierra la aplicación.

**Lo que no se puede descartar, y por qué no hay rastro:** `ManejadorErrores.Instalar` llama a
`SetErrorMode(SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX)` (`Visual/ManejadorErrores.cs:28`). Con
`SEM_NOGPFAULTERRORBOX`, una caída **nativa** (un desbordamiento de pila, un acceso inválido en el
cargador de WebView2) no pasa por el Informe de errores de Windows y **no deja ni el evento 1000**. Tampoco
queda registro de un cierre ordenado: nada anota quién llamó a `Application.Exit`.

**Qué hacer (Codex, cambio mínimo, solo diagnóstico):**
1. En `ManejadorErrores.Instalar`, registrar en `errores.log` cada cierre: `Application.ApplicationExit`
   y `AppDomain.CurrentDomain.ProcessExit` con la hora, la última ventana que se cerró y su
   `CloseReason`, y `Environment.StackTrace` cuando el cierre viene de `Application.Exit`.
2. Quitar `SEM_NOGPFAULTERRORBOX` (dejar `SEM_FAILCRITICALERRORS`), para que una caída nativa deje el
   evento 1000 en el Visor de eventos.

**Qué hace JC después:** repetir con el ejecutable, sin Visual Studio, y anotar la cuenta, el evento, qué
tocó y la hora. Si se cierra, `errores.log` y el Visor de eventos dicen por qué.

**Listo cuando:** o hay una causa con archivo y línea y está corregida, o JC repitió el recorrido dos veces
con el registro de cierre y no se cerró.

**Commits:** `52cba8e` y `9963ef6` (registro del origen de cada cierre en `errores.log`, y `SetErrorMode` sin
`SEM_NOGPFAULTERRORBOX`). Antes, al 26/11 a las 17:20, no había ninguno. Cuando exista, Claude Code repite el recorrido de JC diez veces con
el registro de cierre (encargo de JC del 26/11).

**Ejecutado el 26/11 a las 18:31, con el registro nuevo** (`docs/VERIFICACION-EJECUCION-2026-11-26-TARDE.md`):
10 vueltas con el pago abierto 45 s, en `BddEventAura`, con `bronce@` (la contraseña de `test0001` es de JC). No se
cerró; no hubo evento 1000 ni 1026. `errores.log` registró cada cierre del pago con su `CloseReason`.

**Tercer cierre, contado por JC (26/11, entre las 20:30 y las 20:45).** Las dos veces fue al cambiar de ventana: al
pasar de Visual Studio a la ventana de Claude, y al tomar una captura con Win+Shift+S.

**Qué hay en los registros (leído a las 20:46):**
- **`errores.log` no tiene ninguna línea después de las 18:43:11,** que es mi cierre de la tarde. El ejecutable
  de `bin\Debug` es de las 18:15:59 y ya trae el registro de `52cba8e` y `9963ef6`; Visual Studio no lo
  recompiló.
- **El Visor de eventos no tiene ningún 1000, 1001 ni 1026** entre las 20:20 y las 20:50. Sí hay un
  «Starting up database 'BddEventAura'» a las 20:38:42: es la primera conexión después de que la base se cerró
  sola, y concuerda con que la aplicación arrancó a esa hora.
- **Qué significa:** con el registro nuevo, cualquier cierre que pase por .NET deja una línea:
  - el cierre de una ventana, `Application.ApplicationExit` o `AppDomain.ProcessExit`;
  - una excepción no controlada.

  Una caída nativa deja el evento 1000. **Que no haya nada** es lo que pasa cuando otro proceso termina la
  aplicación con `TerminateProcess`: no corre ningún código administrado. Con la aplicación lanzada desde Visual
  Studio, eso es lo que hace el **depurador al terminar la sesión** (Detener depuración, o el depurador que se
  cae). **Es una deducción, no una prueba:** no hay un registro de Visual Studio que lo confirme.

**Reproducción sin depurador, 26/11 de 20:48 a 20:57** (`docs/verificaciones/cierre-al-cambiar-de-ventana-2026-11-26/`):
- el `Visual.exe` de `bin\Debug` lanzado directo, contra `BddEventAura`, con `bronce@`;
- en cada vuelta:
  1. con **Pago seguro** abierto, pasar al **Bloc de notas** y quedarse 40 s;
  2. **Win+Shift+S**, recortar un rectángulo con el mouse;
  3. volver con **Alt+Tab**;
  4. **Cancelar pago**;
- se comprobó en cada vuelta qué proceso tenía la ventana activa: el Bloc de notas al salir y Visual al volver;
- **5 vueltas, ningún cierre.** `errores.log` anotó solo los cinco cierres del pago (`CloseReason=None`). Ningún
  evento 1000 ni 1026.
- **No reproduce sin depurador.** Con el depurador de Visual Studio no lo probé: Visual Studio no estaba abierto y
  un agente no puede manejarlo.

**Qué hace JC:**
1. Repetir con el depurador. Antes, en Visual Studio, abrir **Depurar → Ventanas → Configuración de
   excepciones** y marcar **Common Language Runtime Exceptions**. Si el depurador se detiene en una excepción,
   esa es la causa y la ventana **Salida** la nombra.
2. Si el cierre se repite con el depurador y no sin él, **no es un error de EventAura:** se documenta y se cierra
   T-38.
3. Si se cierra sin el depurador, mirar `errores.log`: el registro nuevo dice el origen.

**Estado:** en revisión. No reproduce sin depurador; con el depurador, a cargo de JC.

**30/11 · ¿T-52 explica los cierres de JC?** Es una explicación probable, no probada. Hasta `c82e945`, cerrar
una ventana secundaria del Administrador o del Organizador con la X (y con Esc en «Crear administrador», registrado en
`errores.log` el 27/11 a las 18:42:40 con `ApplicationExitCall`) cerraba toda la aplicación sin preguntar.
Encaja con «se cerró sola» y con que no quedara un error. **No encaja** con el cierre en el Pago, que es del Cliente
y no abre una ventana aparte. Con T-52 corregido en `f066baa` no volvió a pasar: 11 ventanas, X y Esc.

### T-39 · Codex · P0: una cuenta sin verificar queda trabada

**Qué (ejecutado el 26/11 sobre el `Visual.exe` real):**
- **RN-43** exige el correo verificado para comprar. Lo aplican `GestorPaquetes.Nuevo` (`Repo/GestorPaquetes.cs:43`)
  y `GestorCompras.Iniciar` (`Repo/GestorCompras.cs:40`) con el mensaje «Verificá tu correo antes de
  iniciar una compra.» (`Repo/GestorUsuarios.cs:49`).
- **El único lugar donde se verifica es el paso 3 del alta.** `EnviarVerificacion` solo se llama al crear
  la cuenta, y en la interfaz `ConfirmarVerificacion` solo está en `frmCrearUsuario`.
- **Camino completo, sin salir del alta: funciona.** Alta → código en la bandeja → «Correo verificado» →
  inicio de sesión → Duki → pago → «Pedido EA-000072».
- **Camino roto:** crear la cuenta, pulsar **Volver al acceso** en «Verificá tu correo», e iniciar sesión.
  La cuenta entra; al pulsar **Armar paquete** aparece el aviso «Verificá tu correo antes de iniciar una
  compra.» y **no hay ningún botón ni pantalla para verificar ni para pedir otro código**. Lo mismo si el
  código venció (10 min): el alta dice «Solicitá uno nuevo», pero no hay botón para pedirlo. Captura:
  `docs/verificaciones/pago-y-verificacion-2026-11-26/8-sin-verificar-trabada.png`.
- **La semilla deja verificadas a las cuentas de la demostración:** `CorreoVerificado` tiene `DEFAULT (1)`
  (`01-esquema.sql:96`); solo las altas nuevas de Cliente entran en 0 (`RepositorioUsuarios.cs:110`).

**Qué hacer, mínimo:**
1. En el aviso de RN-43, un botón **Verificar mi correo** que llame a
   `GestorCodigosCorreo.EnviarVerificacion` con la cuenta de la sesión y abra el paso de código (el mismo
   del alta).
2. En el paso de código, un botón **Enviar otro código**.
3. **El texto de la bandeja, con cuidado.** El guion (sección 2) dice que la pantalla no muestra la ruta
   **a propósito**, porque la recuperación de una cuenta ajena podría leer el código. Por eso, la ruta
   `%LOCALAPPDATA%\EventAura\BandejaSimulada` se puede mostrar **solo en la verificación con sesión
   iniciada**, donde la cuenta es de quien la usa, y nunca en la recuperación.

   **Decidido por JC el 26/11:** la ruta se muestra **solo** en la verificación con sesión iniciada **y solo si
   el envío es simulado** (`EnviadorSimulado`; con SMTP configurado, no). En la recuperación no se muestra
   nunca. El guion (sección 2) lo dice igual.

**Listo cuando,** con una cuenta que salió del alta sin verificar, se puede pedir el código desde el aviso,
verificar y comprar sin cerrar sesión; y hay una prueba que lo recorre.

**Estado:** cerrado: `06a9451`, verificado en ejecución el 26/11 (`docs/VERIFICACION-EJECUCION-2026-11-26-TARDE.md`). Detalles en T-45.

### T-40 · Codex · El aviso del catálogo tapa los filtros

**Qué:** visto el 26/11 dos veces, con «Verificá tu correo antes de iniciar una compra.» y con «La reserva
venció o cambió…». El aviso verde de `AvisosEnPantalla` aparece en X 680 a 1160 e Y 247 a 330 de «Mi
cuenta», encima del selector de categoría y del de fecha del catálogo
(`docs/verificaciones/pago-y-verificacion-2026-11-26/`, capturas 3 y 8).

**Listo cuando** el aviso no tapa ningún control del catálogo (por ejemplo, debajo de los filtros o en la
franja del título), con una prueba de geometría como las de CP-357.

**Estado:** cerrado: `bb93fd4`, verificado en ejecución el 26/11.

### T-41 · Codex · Pago: ayuda con la tarjeta de prueba

**Qué:** `frmPago` no dice qué datos acepta. Las reglas están en `GestorCompras.ValidarTarjeta` y
`PasarelaSimulada.Cobrar`, y en el guion (sección 3, paso 4): 13 a 19 dígitos, sin Luhn; vencimiento
`MM/AA` **con barra** y no vencido; código de 3 o 4 dígitos; aprobada salvo terminación `0000`. Al
escribir `1228` en el vencimiento, el pago responde «El vencimiento debe tener el formato MM/AA.».

**Qué hacer:**
- una línea fija bajo el título: «Tarjeta de prueba: cualquier número de 13 a 19 dígitos, por ejemplo
  4111 1111 1111 1111. Las terminadas en 0000 se rechazan. Vencimiento MM/AA futuro y código de 3 dígitos.»;
- en el vencimiento, insertar la barra al escribir el tercer dígito.

**Listo cuando** la línea se ve en «Pago seguro» sin recortes a 96 DPI y `1228` queda como `12/28`.

**Estado:** cerrado: `6bd5777` y `5d2c7de`, verificado en ejecución el 26/11.

### T-42 · Claude Code · Semilla de demostración con 25 eventos

**Qué pidió JC (26/11):** 25 eventos futuros de distintas categorías y ciudades, de 6 a 8 organizadores,
con locales variados; exactamente un evento agotado; los demás con cupos distintos, alguno con pocas
entradas; sectores con precios que bajen al alejarse del escenario.

**Hecho** en `BaseDatos/semilla-demostracion.sql`, con autorización de JC para tocar `BaseDatos/` en esta
sesión:
- 6 organizadores nuevos, 8 sedes nuevas en Rosario, Santa Fe, Paraná, Córdoba y Buenos Aires;
- 23 eventos futuros nuevos: con Duki y el Clásico, **25** de **7** organizadores y 4 categorías;
- **un solo agotado:** Clásico Rosarino; tres con pocas entradas; dos sin ventas;
- la semilla comprueba al final los 25, los 6 a 8 organizadores, el único agotado y el orden de precios,
  y se detiene si algo no da;
- Paula ya no queda anotada en la lista de espera, para que el paso 6.4 del guion funcione.

**Probado el 26/11:** sobre una base nueva, con los scripts en el orden de la batería, corrida dos veces:
37 eventos, 964 entradas, 7 organizadores, 3 en lista de espera. **La batería no la usa:** corre sobre
`BddEventAura_Pruebas` y solo `Pruebas/CapturarReforma.ps1` carga esta semilla, en
`BddEventAura_Capturas_Demostracion`.

**Corregido el 26/11 a la tarde (pedido de JC):** los 6 clientes Oro absorbían las ventas que sobraban y
quedaban con 45 a 47 compras en 12 meses. **RN-19 no lo exige:** Oro empieza en 7 compras
(`FIDELIDAD_UMBRAL_ORO`). La semilla ahora suma 44 clientes generados y reparte: 21 Bronce (1 o 2
compras), 20 Plata (3 a 6) y 20 Oro (9 a 11). Comprueba que nadie pase de 12 (error 51013). Corrida dos
veces sobre una base nueva: pasan todos sus chequeos.

**Falta:** recorrer el guion con la semilla nueva (lo hace Claude Code con el escritorio libre).

**Estado:** en revisión.

### T-43 · Codex · Solo el ojo para ver la contraseña

**Qué:** JC decidió el 26/11 quitar el checkbox «Mostrar contraseña(s)» y dejar solo el ojo. El checkbox es
`checkbxShowPass` de Windows Forms, en `frmInicio`, `frmCrearUsuario` y `frmCambiarContraseña`. El 26/11 se
lo vio **encima de la vista web del alta**, debajo de «Confirmar contraseña».

**Casos que hay que reescribir:**
- **CP-98** (`PruebasSeguridad.cs:194`): afirma que `checkbxShowPass` está en el respaldo WinForms, con
  `TabStop` y dentro de la pantalla;
- **CP-176** (`PruebasVistasVisibles.cs:167`): usa `checkbxShowPass` en la recuperación;
- los ojos de las vistas web ya los prueba `ComprobarOjos` (`PruebasInteraccionPantallas.cs:227`) y no
  cambian.

El respaldo WinForms necesita su propio ojo; si no, en el respaldo no se puede ver la contraseña.

**Alcance decidido por JC el 26/11:** el checkbox desaparece **de las vistas web**; queda solo el ojo. El
respaldo WinForms conserva su casilla, y por eso CP-98 y CP-176 la siguen afirmando ahí.

**Hecho por Codex en `3100733`** («reemplazar checks de contraseña por ojos accesibles»): acceso, alta,
recuperación y cambio sin la casilla web; los ojos los prueba `ComprobarOjos`. Claude Code revisó CP-98, CP-176,
CP-211 y CP-364 contra el código el 26/11 y corrigió sus filas.

**Falta:** verificar en ejecución que el ojo está siempre visible, funciona y es un solo control en las cuatro
pantallas, y que en el alta ya no se ve `checkbxShowPass` encima de la vista web.

**Verificado en ejecución el 26/11** (`docs/VERIFICACION-EJECUCION-2026-11-26-TARDE.md`): en el acceso, el alta, la recuperación y el
cambio de contraseña hay 1, 2, 2 y 3 ojos, ninguna casilla visible, y cada ojo deja ver y vuelve a ocultar su campo.
En el alta ya no aparece `checkbxShowPass`. `29ccb85` («ocultar checkbox sobre la vista web») completó el arreglo.

**Estado:** cerrado.

### T-44 · Codex · Pedidos directos de JC del 26/11 a la tarde

Sin ticket previo; JC se los pidió a Codex directamente. Claude Code revisó las pruebas el 26/11 y actualizó
sus filas en `docs/04-casos-prueba.md`.

| Commit | Qué | Pruebas |
|---|---|---|
| `47ae5a3` | Cambiar contraseña se abre dentro de «Mi cuenta», sin ventana aparte | CP-211 |
| `a9f9c1b` | «Mi suscripción» pasa a vista web con tarjetas de plan | CP-76, CP-77, CP-78 |
| `7f76e63` | El armador separa servicios y resumen del panel | — (CSS) |
| `e98a958` | El catálogo pone los agotados al final | CP-366, nueva |

**Falta:** verificar en ejecución, con la semilla de demostración: un solo título en «Mi suscripción», las
tarjetas y Enter; el cambio de contraseña sin ventana aparte; el armador en cinco eventos con juegos de
sectores distintos, con el total a la vista y el mapa orientativo dibujado; el catálogo con 25 eventos y el
agotado al final. **CP-366 no está en ninguna corrida completa todavía.**

**Verificado en ejecución el 26/11** (`docs/VERIFICACION-EJECUCION-2026-11-26-TARDE.md`):
- **pasan:** el cambio de contraseña dentro de «Mi cuenta», sin ventana aparte; «Mi suscripción» con un solo
  título, dos tarjetas, y Enter que abre la confirmación; el mapa del armador con 1, 2, 3 y 4 sectores, en orden
  de precio; el catálogo con 25 eventos y el agotado último;
- **no pasa:** el total del armador a la vista. Va como T-45.

**Estado:** cerrado salvo el armador, que sigue en T-45.

### T-45 · Codex · El total del armador no se ve, y detalles del 26/11

**Qué (ejecutado el 26/11, a 96 DPI, en «Mi cuenta» de 1216 × 799):** desde `7f76e63` («separar servicios y resumen
del armador»), «Tu paquete» quedó en una sola columna, debajo de Entradas y de Servicios. La vista web va de Y 175
a 759 de la ventana. En Duki, «Comedia musical en la avenida» y «Festival del río», TOTAL queda en Y 1225 y
«Continuar al pago» en Y 1326 a 1367; en «Taller de fotografía urbana», en 1059 y 1160. Se ve recién desplazando
entre 300 y 600 px. La compra se completa, pero quien arma el paquete no ve cuánto suma.

**Qué hacer:** que el total y «Continuar al pago» estén a la vista sin desplazar mientras se eligen las entradas:
el resumen a la derecha, como antes de `7f76e63`, o una franja fija abajo con el total y el botón.

**Listo cuando,** dentro de «Mi cuenta» a 96 DPI, el total y «Continuar al pago» quedan dentro de la vista en los cinco
eventos de la tabla del informe, con una prueba de geometría.

**Detalles de la misma verificación, menores:**
- **Mi suscripción:** **Contratar** queda en Y 712 a 753 con la vista terminando en 727. Se ven 15 de 41 px.
- **Verificar correo con sesión:** el título de «Mi cuenta» dice «Crear cuenta», el menú marca «Inicio», y la parte
  visible es el panel lateral; el código queda en Y 930, fuera de la vista.
- **Después del aviso de RN-43,** el catálogo que queda es el respaldo WinForms, con el título «Armar paquete».
- **Lista de espera:** después de anotarse, las tarjetas web siguen diciendo «Anotarme en la lista de espera».

**Estado:** abierto.

### T-46 · Codex · Detalles del recorrido del guion del 26/11 a la noche

**Qué (ejecutado el 26/11 sobre el ejecutable de `5890e70`, a 96 DPI; capturas en
`docs/verificaciones/guion-2026-11-26-noche/`):**
1. **«Mis entradas» se titula «Mis eventos»** y, debajo, repite un segundo título, «Historial Compras». Entre el
   aviso y las tarjetas quedan unos 100 px vacíos (`4-devolver-hecha.png`). Tendría que haber un solo título, igual
   al del menú.
2. **Los cuatro campos de Pago seguro no son campos para UI Automation.** Se exponen como cuatro `Pane` sin nombre,
   no como `Edit`. Las etiquetas («Titular…», «Número de tarjeta»…) son `Text` sueltos.
   - **Consecuencia:** un lector de pantalla no anuncia qué campo tiene el foco. Va contra la regla «Todo se puede
     hacer con el teclado» y la sección de accesibilidad de `PRINCIPIOS-DISENO.md` §9.
   - **Probable origen:** `5d2c7de` («separar campos»), que envolvió cada `TextBox` en un panel. **A confirmar
     leyendo el código.**
   - **Listo cuando:** UI Automation encuentra cuatro `Edit` con el nombre de su etiqueta.
3. **Pago seguro, alineación** (`4-sin-seguro-pago.png`): «Pago» y «Total a pagar» empiezan unos 28 px más a la
   derecha que las etiquetas de los campos. Es un detalle de acabado, no de función.

**Estado:** abierto.

---

### T-47 a T-64 · 27/11 · Verificación de `muestra-1` y auditoría de pulido

Evidencia: `docs/VERIFICACION-MUESTRA-1-2026-11-27.md`, `docs/AUDITORIA-PULIDO-2026-11-27.md`.
Capturas en `docs/verificaciones/muestra-1-2026-11-27/`. Ejecutable de `9977314`, el mismo de
`ed23ac0`. Ninguno es P0: no impiden comprar, suscribirse ni administrar.

**T-47 · P1 · Esc en el modal de la suscripción.** En «Mi suscripción», **Contratar** abre el modal.
Esc lo cierra, pero el shell también lo atiende y vuelve a «Inicio». Repetido dos veces:
`sus-5-modal-otra-vez.png` → `sus-6-esc-otra-vez.png`.
- **Esperado:** Esc cierra solo el modal y deja la suscripción.
- **Enter:** confirma bien (`sus-7-enter.png`).

**T-48 · P1 · Publicar un evento pasado.** En «Agregar evento», la fecha 07/11/2026, ya pasada, se
guarda como borrador. Con un sector, **Publicar** lo deja Publicado y avisa «El evento ya está
publicado y aparece en el catálogo» (`org-publicar.png`).
- **Medida en la base:** `Estado=Publicado`, `Fecha=2026-11-07 17:00`.
- **Regla:** ninguna lo prohíbe; RN-09 solo impide venderlo. Hay que validar la fecha al publicar
  (y avisar al crear). Si hace falta una regla nueva, la decide JC.

**T-49 · P1 · Ventanas más altas que 790.** «Auditoría» y «Revisión de eventos» abren como
ventanas de 1116 × 823 (medido con UI Automation). El borde de abajo queda fuera del área útil de
760, y el techo de `CLAUDE.md` es 790.

**T-50 · P2 · Opciones de la suscripción.** El círculo de cada opción se dibuja encima de la
segunda letra del plan (`sus-1-inicio.png`).

**T-51 · P2 · Cancelar con Enter.** El modal «Cancelar suscripción» confirma con Enter.
- **Medido:** se canceló (`sus-9-cancelar-enter.png`). Después no aparece ningún aviso de éxito.
- **Antes:** PA-12 y la versión anterior de CP-77 pedían «No» por defecto en una acción
  destructiva.

**T-52 · P2 · La X cierra todo.** Del Administrador o del Organizador, «Mis locales», «Crear
administrador», «Reportes» y las demás abren como ventanas aparte. Su X llama a
`Application.Exit`: registrado en `errores.log` a las 16:49:12, con `CloseReason=ApplicationExitCall`
en las cuatro ventanas. **Decide JC:** que la X vuelva al panel, o que pregunte.

**T-53 · P2 · El aviso del seguro y el total.** En el armador, al pulsar **Continuar al pago** sin
seguro aparece el aviso. El botón baja hasta la y 750 de una vista que termina en 759 y queda
cortado (`compra-1-tras-continuar.png`). T-45 sigue cerrado: sin el aviso, todo se ve.

**T-54 · P2 · Alta a 1100 × 720.** En el paso «Tus datos», **Volver** y **Crear cuenta** quedan
cortados por el borde de abajo y hay que desplazar (`ojo-alta-ventana.png`). CP-364 mide la
ventana, no el botón.

**T-55 · P3 · Detalles:**
- **Solicitudes:**
  - sin motivo, **Aprobar** no muestra nada;
  - el aviso tapa la vista previa;
  - el motivo queda escrito para la solicitud siguiente.
- **Agregar sector:** al guardar no hay aviso y el formulario queda abierto.
- **Verificar correo:**
  - Enter no confirma;
  - una vez, el primer clic en **Verificar correo** no abrió nada (`verif-3-verificar.png`);
    el segundo sí.
- **Títulos:** «Agregar Evento» y «Administrar Evento» van con mayúscula. La ventana «Registrar
  evento» lleva el encabezado «Agregar eventos».

**T-56 · P2 · Claude Code · La semilla no permite mostrar dos pantallas.** En
`BddEventAura_Demostracion`:
- no hay eventos «En revisión»;
- tampoco hay ningún evento de hoy, así que control de ingreso dice «No hay eventos con ingreso
  abierto».

Para la demo hacen falta un organizador nuevo con su primer evento pendiente y un evento con
ingreso abierto. Se hace en `BaseDatos/semilla-demostracion.sql`.

**T-57 a T-64 · Pulido.** Las 8 brechas más grandes de la auditoría:
- **T-57 (P1):** compra confirmada;
- **T-58:** revisión de eventos;
- **T-59 (P1):** reportes;
- **T-60:** auditoría;
- **T-61:** mis locales;
- **T-62:** eventos del local;
- **T-63:** solicitudes;
- **T-64:** verificar correo.

Qué baja cada una está en la sección 2 de la auditoría. Las animaciones aprobadas por JC van en
T-57 (éxito) y en el modal de la suscripción.

**Decisiones de JC del 27/11, a la noche:**
- **T-52:** cerrar una ventana secundaria, con la X o con Esc, vuelve a la ventana que la abrió; solo
  la ventana principal cierra la aplicación, y sin pedir confirmación.
- **T-51:** en una acción destructiva, Enter no confirma.
- **T-48:** no se puede crear ni publicar un evento con fecha pasada. La regla es **RN-09**,
  ampliada el 29/11 en `docs/02-reglas-negocio.md` (no se numera una nueva: la cuenta de reglas no cambia).
  **Para Codex:** cambiar `RN-PENDIENTE` por `RN-09` en `Repo/GestorEventos.cs` y en CP-383.
- **T-65:** los scripts de prueba matan solo sus propios procesos.

**T-66 a T-74 · Inventario de pantallas.** Salen de `docs/INVENTARIO-PANTALLAS.md`: son las
pantallas que siguen en WinForms o mezcladas y desentonan con las vistas web vecinas. Ninguna es un
ejecutable viejo ni el respaldo: se comprobó con el HEAD `c82e945` compilado a las 18:11.
- **T-66 (P1) · Ficha del evento.** Portada, mapa de sectores y botones son WinForms. Queda entre
  el catálogo y el armador, los dos web, en el recorrido de la demo. Migrarla a web, o al menos
  restilizarla con los tokens de `sistema.css` (tipografía, radios y botones).
- **T-67 (P1) · Mis entradas.**
  - las tarjetas son web y «Volver» / «Devolver» son WinForms;
  - entre el título y «Compras recientes» quedan unos 170 px vacíos;
  - dice «1 entradas»;
  - al elegir una tarjeta no aparece ningún detalle a la vista y «Devolver» sigue gris.
  Captura: `docs/verificaciones/inventario-2026-11-27/cli-mis-entradas.png`. El título repetido era
  T-46.
- **T-68 (P2) · Administrar evento.** Grilla, selector de fecha y botones WinForms.
- **T-69 (P2) · Agregar evento y Agregar sector.** Formularios WinForms. Los títulos son T-55.
- **T-70 (P2) · Crear administrador.** Formulario WinForms con «Mostrar contraseña». Las vistas web
  usan el ojo (T-43): usar `alta-cuenta.html` también para este modo, o poner el ojo.
- **T-71 (P2) · Listas de espera.** Grilla WinForms con un combo violeta sólido
  (`org-Listas-de-espera.png`).
- **T-72 (P3) · Registrar local.** Formulario WinForms corto (`org-Registrar-local.png`).
- **T-73 (P2) · Solicitar ser Organizador.** Ventana WinForms de unos 900 × 658 encima del shell,
  con un hueco de 100 px entre el teléfono y el local (`cli-solicitud-organizador.png`).
- **T-74 (P3) · `compra.html`.** Ninguna pantalla la carga. Es la única vista con `tema.css` en vez
  de `sistema.css`: borrarla con su `.css` y su `.js`, o migrarla.
- **T-75 (P2) · Control de ingreso.** La vista web ocupa la parte de arriba y «Volver» es un botón
  WinForms suelto a media altura, con unos 250 px vacíos debajo. «Ingreso válido. Bienvenido.», «La
  entrada ya ingresó…» y «La entrada corresponde a otro evento» se ven con el mismo recuadro gris:
  en la puerta conviene que el válido y el rechazo se distingan de un vistazo, con color e ícono
  (`t56-ingreso-*.png`, con la semilla de T-56).

**T-76 · P1 · Codex · La pantalla en negro y el respaldo al abrir cada vista.** Es lo que JC vio:
«la pantalla en negro 1 o 2 segundos» y las pantallas «viejas» que desentonaban.
- **Medido el 27/11** sobre `c82e945`: 12 pantallas, 3 vueltas, fotogramas cada 30 ms
  (`docs/verificaciones/carga-2026-11-27/MEDICION-CARGA.md`).
- **Al abrir, toda vista web:**
  1. muestra durante unos 2 s su respaldo WinForms, con su propio título y sus grillas;
  2. en «Mi suscripción», «Cambiar contraseña» y «Control de ingreso», encima de un rectángulo
     negro del 20 al 41 % de la ventana;
  3. llega al estado final a los 2,1 a 2,6 s.
- **Las WinForms puras** quedan listas en menos de 120 ms.

**Listo cuando,** medido con `tools/Carga/`:
- no hay fotogramas con negro de más del 2 % de la ventana;
- el respaldo no se ve mientras la vista web carga;
- el estado final llega en 1 s o menos, o, si no se llega, sin negro ni respaldo en el medio.

La causa probable está en el informe.

**T-77 · P2 · Codex · Los errores de la solicitud de Organizador no se ven.** Verificado el 27/11 sobre
`c82e945`, como Paula.
- **RN-52 funciona:** CUIT `20123456781` da «El CUIT no es válido…»; CBU `1234567890123456789012`
  y alias `ab` dan «Ingresá un CBU válido…»; sin teléfono verificado, «Verificá este teléfono…».
- **El problema:** `AvisosEnPantalla.Mostrar` manda el aviso a `NavegacionCliente.MostrarAviso` si
  existe el shell. Así el aviso aparece en «Mi cuenta», **detrás** del diálogo modal, y se va a los
  3 s. En la posición normal del diálogo solo asoma una franja rosa a la derecha
  (`docs/verificaciones/guion-2026-11-27/rn52-1-aviso-detras-del-dialogo.png`). Al usuario,
  **Enviar solicitud** le parece un botón que no hace nada.
- **Listo cuando** el error se ve dentro del diálogo o encima de él, y no se va solo antes de que
  el usuario corrija.

**T-55, puntos nuevos del 27/11 a la noche (P3):**
- **Solicitud sin documentación:** dice «Completá los datos del responsable y del local.», y no
  que falta la documentación.
- **CBU de 22 ceros:** pasa la validación, porque sus dígitos verificadores dan bien. Decide JC si
  se rechaza.
- **Preventa:**
  - la tarjeta del catálogo dice «Disponible», sin marca de preventa;
  - el aviso «Preventa para suscriptores hasta…» tapa la portada en «Administrar evento».

## Personas

### T-14 · JC · Los datos que faltan para el Word

**Qué:**
- comisión y turno;
- los dos legajos;
- la fecha de la versión 2.5 y la de la 2.6 (historial, p. 6);
- las nueve «Fecha estimada» del cronograma (pp. 15 a 17).

Ya decididos el 24/11 y aplicados en la lista: «Máximo» con tilde, el año 2026, la redacción de
las pp. 18 y 24, el hueco de numeración y las dos corridas de la batería.

**Listo cuando** los datos están en la lista y no queda ningún «⏸ ESPERA A JC».

**Estado:** abierto.

### T-15 · Claude Code, después JC · JC-R10: escanear dos tickets con el celular

**Qué:** la única prueba manual de la lista original que sigue abierta. Esta PC no tiene cámara.
1. **Claude Code**, cuando Codex no esté trabajando: generar dos tickets con el código actual y
   decodificarlos con `tools/VerificarQrTickets.py`. Medir el módulo y la zona de silencio como el
   04/11 y avisarle a JC. El ticket cambió en 6A (V-4) y desde entonces no se volvió a medir.
2. **JC:** escanear los dos con el celular.

**Listo cuando** el celular lee dos códigos `EA-…` distintos y coinciden con la base. Se anota en
`docs/PRUEBAS-PENDIENTES.md`.

**Estado:** abierto.

### T-16 · JC · JC-R12: las cuatro pantallas sin WebView2

**Qué:** la prueba manual de `docs/PRUEBAS-PENDIENTES.md` (al final) y de la auditoría, sección 4.
Hay que abrir las cuatro pantallas con la vista web forzada a fallar, al 100 % y al 150 %.

**Listo cuando** las cuatro muestran su versión de Windows Forms completa, con el aviso y sin
error, a las dos escalas.

**Estado:** abierto. T-03 se cerró el 26/11 sobre el ejecutable; esta es la prueba manual de JC.

### T-17 · Máximo · La tarde en Word

**Qué:**
1. completar los marcadores con *Reemplazar todo*;
2. pegar lo que estaba en pausa;
3. regenerar el índice;
4. corregir las páginas que se citan a mano y revisar los pies.

Es «Hacé esto último» de `docs/LISTA-PARA-MAXIMO.md`.

**Listo cuando** buscar `[[` en el Word da cero, el índice está regenerado y el PDF exportado.

**Estado:** bloqueado por T-09 y T-11 a T-14.

---

## Mantenimiento

### T-18 · Claude Code · Commitear los documentos y herramientas del 24/11

**Qué:** sin commitear en la zona de Claude Code. Ninguno cambia cifras de la batería.
- `docs/LISTA-PARA-MAXIMO.md`: marcadores, decisiones del 24/11 y dos correcciones;
- `docs/CIERRE-DOCUMENTO.md`, `docs/AUDITORIA-RESPALDO-WEBVIEW2.md` y `docs/TICKETS.md`;
- `docs/ESTADO-AGENTES.md` y `docs/PRUEBAS-PENDIENTES.md` (JC-R12);
- `tools/Cierre/`.

**Listo cuando** JC revisó `git status` y autorizó el commit, con rutas explícitas.

**Estado:** cerrado: `0ddc0c4`, publicado en `origin/JC` el 24/11.

### T-19 · Claude Code · `tools/VerificarReglasAgentes.ps1` no corre

**Qué:** PowerShell lo bloquea con `UnauthorizedAccess`, por la directiva de ejecución.
Probablemente alcanza con correrlo con `powershell -ExecutionPolicy Bypass -File …`, sin cambiar
la directiva del equipo. Confirmarlo y anotar la forma de correrlo.

**Listo cuando** el script corre y la forma de correrlo está escrita en su encabezado o en
`CLAUDE.md`.

**Estado:** abierto.
