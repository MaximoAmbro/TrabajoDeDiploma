# Congelamiento del código: 01/12/2026

Lista para mirar el **30/11**. Cada renglón se contesta con **sí** o **no**, sin interpretar. Se congela
el 01/12 solo si los quince dicen sí. Con un solo no, no se congela, y JC decide qué hacer.

Escrita por Claude Code el 26/11 a pedido de JC. Los tickets están en `docs/TICKETS.md`.

## Estado al 30/11, 02:00

Claude Code, sobre `b01c347` (último código, `f066baa`). **No se congela:** 7 sí, 5 no y 3 sin comprobar. (Son
quince renglones: 12 numerados y tres con letra.)

**Lo que más pesa no está en la lista:** T-78 (P0), «Eventos del local» sin respuesta, y T-79, T-80, T-81 y T-82 (P1). Con
esos abiertos no se congela, aunque los quince renglones dijeran sí. **Codex** cortó por límite de uso con cambios sin
commitear en 14 archivos de su zona y vuelve a las 04:31: el renglón del `git status` limpio tampoco se cumple.

**Decisiones de JC que faltan:** T-05, T-29, T-37 y la declaración de T-02 (144 DPI).

## Las quince condiciones

**A. Fallas que hoy están abiertas.** Las comprueba Claude Code **ejecutando la aplicación**, no
leyendo el código ni el reporte de Codex. Se usa el método de `docs/VERIFICACION-EJECUTABLE-2026-11-26.md`.

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 1 | T-26 | Como Paula, desde «Mi cuenta» sin agrandar la ventana: Eventos disponibles → Ver entradas (Duki) → Armar paquete → Continuar al pago → Pagar. Termina con la compra **Confirmada** en la base. **Sí**, con «Taller de fotografía urbana» en lugar de Duki: EA-000327, Confirmada en la base, con su PDF (30/11, `b01c347`). En Duki se llegó hasta el armador |
| 2 | T-26 | En esa ventana de 1200 × 760 se ven **enteros**: las tarjetas del catálogo con «Volver» y «Ver como tabla», «Armar paquete» en la ficha, y el total y «Continuar al pago» en el armador. **No.** El total y «Continuar al pago», sí, en 5 eventos. «Armar paquete» no con 2 o más sectores (T-81) y «Ver entradas» queda cortado en el catálogo (T-86) |
| 3 | T-22 | En una copia sin `itext*.dll`, «Exportar PDF» de Reportes **no** dice «Ocurrió un error inesperado», y `errores.log` no crece. **Sin comprobar** en la aplicación. CP-360 pasa en `b01c347`, pero esta condición se ejecuta |
| 4 | T-36 | `frmReportes`, abierto, tiene `ClientSize.Height` de **790 o menos**. **Sí:** la ventana mide 759 px de alto en pantalla; el diseño, 720 (30/11) |
| 5 | T-28 | En el historial web, con una compra de dos entradas, los dos renglones y «Devolver» se ven **juntos, sin desplazar**. **Sin comprobar** con dos entradas. Además hay dos «Devolver» (T-85) |
| 6 | T-27 | En los pasos del alta, el texto sobre la foto tiene contraste de **4,5:1 o más**, medido con Playwright sin ventana. **Sin comprobar**: no se volvió a medir el contraste |
| 6a | T-39 | Con una cuenta que salió del alta sin verificar: desde el aviso de RN-43 se pide el código, se verifica y se compra **sin cerrar sesión**. **Sí**, 26/11 (`06a9451`). No se repitió el 30/11 |
| 6b | T-38 | O el cierre inesperado tiene causa con archivo y línea y está corregido, o JC repitió dos veces el recorrido del pago con el registro de cierre de T-38 y la aplicación no se cerró. **Sí**, por decisión de JC del 27/11 («no reproducible fuera del depurador»). T-52 es una explicación probable, no probada (T-38) |
| 6c | T-43 y T-44 | Verificados ejecutando la aplicación: el ojo en las cuatro pantallas de contraseña (sin la casilla web), el cambio de contraseña dentro de «Mi cuenta», «Mi suscripción» web, el armador y el catálogo con los agotados al final. **Sí**, 26/11. Quedan los ojos sin ícono de Crear administrador (T-84) |

**B. Pruebas automáticas.**

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 7 | T-31 | CP-359 **pasa**. **Sí**: pasa sola y en la batería del HEAD (30/11) |
| 8 | T-06 | Hay un registro de batería completa en `TestResults/` que cumple tres cosas: **cero fallas**, el hash anotado es igual a `git rev-parse HEAD`, y se corrió después del último commit que toca `Visual/`, `Repo/`, `Datos/` o `Pruebas/`. **No:** 397 de 398 sobre `b01c347`; falla CP-357 (T-82) |
| 9 | — | Cada prueba nueva desde el 24/11 tiene su fila en `docs/04-casos-prueba.md`, y ningún `CP-xx` se repite en los `[TestMethod]`. **Sí** sobre `b01c347`: CP-381 a CP-402 registradas, sin números repetidos. Codex tiene CP-403 sin commitear |

**C. Decisiones de JC, anotadas en `docs/TICKETS.md`.** Cuando la decisión es hacer algo, ese algo cuenta
recién cuando está hecho y comprobado como en A.

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 10 | T-05 | Codex entregó la lista de puntos, JC decidió cuáles entran, y los que entran están hechos. **No:** T-05 sigue abierto |
| 11 | T-37 y T-29 | Está anotado: si el alta y la recuperación avisan sin la vista web, y si los cuatro hallazgos de T-29 entran. Si entran, están hechos. **No:** T-37 y T-29 sin respuesta anotada |
| 12 | T-02 | O bien `CapturarReforma.ps1` tiene el parámetro del respaldo y se corrió a 144 DPI, o bien JC anotó que los dos quedan declarados como no hechos. **No:** T-02 sin parámetro y 144 DPI sin correr; falta que JC lo declare |

**Y además**, que no es una condición más: `git status` muestra limpias `Visual/`, `Repo/`, `Datos/` y
`Pruebas/`, salvo los dos `App.config` protegidos. Si no, el hash del renglón 8 no es el código que se entrega.

## Lo que no hace falta para congelar

- **T-32 (P4, una sola tabla).** Entra solo si los quince renglones están en sí antes del 29/11. Si entra,
  los renglones 8 y 9 se vuelven a mirar después.
- **Se hacen con el código ya congelado:** T-04 (la carpeta de la defensa) y T-08 a T-13 (batería final,
  marcadores, capturas, páginas, diagramas y arquitectura).
- **Las pruebas manuales de JC:** T-15 (escanear los tickets) y T-16 (las pantallas sin WebView2).

## Cuidado con los tiempos

- **Los renglones 1 a 6c necesitan el escritorio.** Claude Code no puede ejecutarlos mientras Codex trabaja
  con ventanas, así que el 30/11 tiene que haber un rato en que Codex esté parado. Lo mismo vale para la
  batería del renglón 8, que abre formularios reales.
- **Si el congelamiento se corre, el tiempo sale del documento.** La entrega del 10/12 no se mueve, así que
  cada día de atraso es un día menos para T-08 a T-13 y para la tarde de Máximo en Word (T-17).
