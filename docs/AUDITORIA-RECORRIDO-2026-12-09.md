# Sesión B del 09/12/2026: verificación independiente del candidato a `muestra-6`

Verificador independiente: Claude Code, en una sesión de PowerShell (no en la app de escritorio). No escribió el código
verificado. **No se arregló nada.** Candidato: `96213c1` (código) y `a67463e` (publicado, con documentos encima).
Evidencia en `docs/verificaciones/sesion-b-2026-12-09/`.

**Veredicto: no se etiqueta `muestra-6`.** T-182 figura cerrado en el candidato, pero no cierra en la aplicación real:
una vista que vuelve sola debajo del puntero quieto **sigue renovando la sesión**. No hay P1 ni P2 abiertos. El resto
del candidato verifica bien.

## 1. Candidato, clon y base

- Clon limpio `C:\EA\vb` en `a67463e`. `git diff --stat 96213c1 a67463e` solo toca `docs/` (logs y documentos).
- Compila sin errores. Base de demostración con `tools\IniciarDemostracion.ps1 -SinAbrir` (`.\SQLEXPRESS`,
  `BddEventAura_Demostracion`): «Problemas: ninguno». Nunca se usó la instancia de Máximo.

## 2. Baterías

| Corrida | Commit | Inicio y fin | Resultado | Log |
|---|---|---|---|---|
| B1 | `a67463e` (código `96213c1`) | 09/12 13:34:33 a 13:42:33 | **522/522** | `bat-96213c1-B1.log` |
| B2 | `a67463e` (código `96213c1`) | 09/12 13:42:33 a 13:50:35 | **522/522** | `bat-96213c1-B2.log` |

Dos corridas seguidas, con la PC libre y sin cortes por foco.

## 3. Auditoría del arnés (CP-357, CP-408, CP-420 y el resto)

**Veredicto: el cambio es legítimo, con una salvedad de P3 (T-194).**

- **Diff desde `muestra-5`:** en `Pruebas/` no se quitó ninguna línea salvo un `using System;`. No se debilitó ninguna
  aserción, paso ni espera. `TraerAlFrente` cambia **cómo se pide** el frente, uniendo la entrada con el hilo del
  frente y, si no alcanza, minimizando y restaurando. `ExigirVentanaEventAura` sigue afirmando que el frente sea de
  EventAura **antes** de cualquier `SendInput` o `SendKeys`.
- **Prueba de que no pasa en falso:** una ventana ajena se queda con el frente cada 10 ms
  (`scripts/ladron.ps1`) y registra toda tecla o clic que recibe. Con ella activa:
  - CP-471, CP-420 (3 filas) y CP-357 (5 de 26 ventanas) **fallan** con «Primer plano ajeno a EventAura. No se envió
    ninguna entrada.» (`arnes-ladron-pruebas.log`);
  - CP-474 pasa, y es correcto: solo mueve el puntero con `SetCursorPos` y espera el frente antes.
- **Salvedad (T-194):** la ventana ajena recibió **2 Escape** durante CP-357 (`arnes-ladron-entrada-recibida.log`).
  Es una carrera entre la comprobación del frente y el envío: si otra aplicación toma el frente en ese instante, la
  tecla le llega a ella. CP-357 falló igual, así que no hay falso verde, pero sí entrada que se escapa a otra ventana.
  Ya ocurría antes de `muestra-5`, porque la comprobación es la misma; el arnés nuevo solo disputa el frente con más
  insistencia.
- **Rojo antes del arreglo**, en un clon descartable (`C:\EA\vr`) con los arreglos revertidos:

| Prueba | Sin el arreglo | Log |
|---|---|---|
| CP-471 (T-187) | Falla: «El error del motivo debe aparecer junto al campo.» | `rojo-cp471-474-sin-arreglos.log` |
| CP-472 (T-185) | Falla en 4 de 6 filas («Los 1 inscriptos…», «1 de los 1 eventos no están…») | ídem |
| CP-473 (T-186) | Falla: «necesita 213 px y tiene 148» | ídem |
| CP-473 (T-184, solo `cb03a81` revertido) | Falla: «Se esperaba <Reporte>, pero es <Hasta>» | `rojo-cp473-sin-t184.log` |
| CP-474 (T-182) | Falla: la vista nueva renueva la sesión | `rojo-cp471-474-sin-arreglos.log` |

Los ajustes de prueba posteriores al rojo (`827090f`, `add5aa0`, `381350e`, `e896dd3`, `715dbcd`, `4e03739`) reordenan
pasos, miden con el método propio de la casilla o agregan aserciones. Ninguno afloja la exigencia.

## 4. Tickets del bloque, en pantalla y contra SQL

| Ticket | Resultado | Evidencia |
|---|---|---|
| T-187 | **Cierra.** «Rechazar y devolver» sin motivo: «Escribí el motivo del rechazo.» en rojo, debajo del campo, con el borde marcado y el título a la vista. SQL: el evento sigue `EnRevision` y la auditoría no registra rechazo | `t187-antes.png`, `t187-despues.png` |
| T-185 | **Cierra.** RPT-05 con N: «Los 3 inscriptos…» (Clásico Rosarino, 3 inscriptos y capacidad 6 en SQL: 50,0 %). Con 0: «Ningún evento del período tiene inscriptos en lista de espera.». El caso 1 se vio solo en CP-472 (no hay un evento con un único inscripto en la semilla) | `t185-n.png`, `t185-0.png` |
| T-186 | **Cierra** al mínimo: la casilla dice «Solo eventos agotados (RN-10)» entera, y maximizado abierto así se ve bien. Ver T-191 (min → max) | `t186-min-restaurada.png`, `limpio-max.png` |
| T-184 | **Cierra** para los combos: UI Automation anuncia «Reporte» y «Categoría»/«Evento». Los selectores de fecha se anuncian por su valor (T-192) | — |
| T-182 | **No cierra** (abajo) | `t182-monitor-*.log` |

### T-182 en la aplicación real

**Pasos:** `plata@eventaura.com` → Brisa Norte → VIP → Armar paquete → Continuar al pago → Seguir sin seguro. Con el
Pago abierto, el puntero se deja quieto sobre la vista y no se toca nada. Un monitor pasivo, sin enviar entrada,
anota cada 5 s el tiempo sin entrada del sistema (`GetLastInputInfo`) y las ventanas.

| Hora | Qué pasó |
|---|---|
| 13:58:54 | Última entrada real (el clic que abre el Pago) |
| 14:08:58 | Vence la reserva; la vista vuelve sola a «Ficha del evento», debajo del puntero quieto |
| 14:13:54 | **Debería** cerrarse la sesión (15 min). No pasa nada |
| 14:23:56 | La sesión se cierra y vuelve a «Iniciar sesión»: **15 min después del regreso automático** |

El sistema no recibió entrada en todo el lapso (`idleSO` crece sin cortes hasta 1500 s). **Reproducción corta**, con
`RESERVA_MINUTOS=1` y `SESION_INACTIVIDAD_MIN=3` en la base de demostración (rearmada después): último clic 14:28:58,
la Ficha vuelve sola a las 14:30:02 y la sesión cierra a las 14:33:02, **3 min después de la Ficha** y no a las
14:31:58 (`t182-monitor-corto.log`).

**Causa probable**, para quien lo arregle: el arreglo `3321ee1` ignora el primer `pointermove` **de cada documento**.
CP-474 abre una vista **nueva**, pero la Ficha que vuelve es el **mismo documento** que ya había recibido los clics
del usuario y guarda otra posición. El movimiento sintético que Windows entrega al reaparecer la vista llega con una
posición distinta y cuenta como desplazamiento. CP-474 no cubre este camino: hace falta una prueba que reutilice la
vista ya usada.

Lo demás de la sesión vencida está bien: al vencer, vuelve al acceso **sin cerrar la aplicación**, con el proceso vivo.

## 5. Recorrido exploratorio (cuentas nuevas)

Cuenta nueva creada desde cero (`lucia.verif@ejemplo.example`, datos inventados), los cuatro perfiles y SQL en cada
paso que guarda algo. Duró unos 45 minutos, menos que los 60 a 90 de la guía. Faltaron la suscripción, la devolución,
el cambio de contraseña y el barrido de acentos en las 26 ventanas.

| Paso | Resultado |
|---|---|
| Crear cuenta con errores | Contraseña corta y distintas, marcadas; el correo inválido no se marca y el resumen cuenta 2 de 3 (**T-166**, ya conocido) |
| Nombre desprolijo | `lucía` / `verificadora   pérez` quedan «Lucía» / «Verificadora Pérez» en SQL; contraseña PBKDF2 |
| Código de correo | El errado dice «El código no es válido o venció. Solicitá uno nuevo.», pero el mismo código sigue sirviendo y no dice cuántos intentos quedan (**T-196**) |
| Catálogo | `raices` encuentra «Raíces» (1 evento). Con `zzzz`, 0 eventos y salida «Limpiar filtros», pero queda el chip «Danza» de la búsqueda anterior (**T-197**) |
| Compra | Rechazada con `…0000`: «Cupo liberado» y reloj de reintento. Aprobada: compra 565 `Confirmada`, Bronce, base $ 85.000 + cargo $ 12.750 = $ 97.750, igual que la pantalla |
| Mis entradas | QR por entrada y «Devolver» deshabilitado hasta elegir; dice «seguro No» (**T-196**) |
| Solicitar ser Organizador | Error de CUIT en gris, no en rojo (**T-196**). Teléfono verificado con el SMS simulado; PNG adjunto; sin «Entiendo y quiero continuar» no envía. SQL: solicitud 5 `Pendiente` |
| Administrador aprueba | «Solicitud aprobada y local creado.» chico al pie (**T-171**, conocido). SQL: usuario `Organizador`, solicitud `Aprobada` con motivo |
| Organizador nuevo | Inicio con Sala Verificación y 0 eventos. Evento nuevo → borrador; sector de 600 en un local de 500: «La capacidad del local es 500; ya asignaste 0; quedan 500.»; con 400 se agrega. Publicar → «El primer evento se envió a revisión…» y SQL `EnRevision`; la tarjeta dice «Concierto · EnRevision» (**T-196**) |
| Cliente Oro | «Oro · 7,5 %», «ya tenés 1» y tope 5. El contador «0 de 5» se parte en tres renglones (**T-198**) |
| Ventana | Reportes globales al mínimo y maximizada (T-186, T-191). Armador y Pago no se pueden maximizar |
| Sesión | Vence y vuelve al acceso sin cerrar la aplicación; con el defecto de T-182 |

## 6. Guiones

Ensayo con entrada real, guiado por script (UI Automation y clic real) sobre la base recién armada. Sirve para
comprobar que cada paso y cada número del guion siguen valiendo; **no mide el tiempo de una persona hablando**.

| Paso del guion | Resultado |
|---|---|
| Compra de Paula: 2 × Campo + Hospedaje + Traslado | **$ 111.625**; pedido con −$ 2.500, $ 57.000, $ 7.125 y «Tarjeta terminada en 1111»; «Entrada 1 · Campo», «Entrada 2 · Campo» |
| Tope | El «+» frena en 4 |
| Control de ingreso | «Ingreso válido. Bienvenido.», «La entrada ya ingresó el…», «La entrada corresponde a otro evento.» |
| Revisión | «Ciclo de cantautoras del río» → `Publicado` en SQL |
| RPT-01 | Generar y Exportar PDF: «El reporte se guardó en tu carpeta de documentos…» |

Tiempo de máquina: unos 53 s desde abrir la aplicación hasta el armador con el total. Los pasos siguen siendo válidos.
**Textos viejos** para cuando se etiquete: los dos guiones dicen «513 pruebas» (hoy 522) y piden usar `muestra-5`.
`GUION-PRESENTACION.md`, sección 4, dice «no achicar Reportes globales al mínimo (T-186)»: ahora el riesgo es
maximizarla **después** de achicarla (T-191). La búsqueda de la aprobación en Auditoría no se ensayó.

## 7. Hallazgos por prioridad

**P1 y P2:** ninguno nuevo.

**P3:**

| Ticket | Qué |
|---|---|
| **T-182 (reabierto)** | La vista que vuelve sola tras vencer la reserva renueva la sesión: cierra 15 min después del regreso y no de la última actividad. Contradice RN-46; según la definición de la guía («contradice una regla») podría ser P2: **decide JC** |
| T-191 | Reportes globales: después de achicar al mínimo, maximizar deja los selectores de Reporte y Categoría dibujados en tramos, y siguen así aunque se navegue y se vuelva. Abierta ya maximizada se ve bien. **Ya estaba en `muestra-5`** (`m5-min-max.png`). Una vez, al achicar, quedaron recuadros sueltos que desaparecieron al repintar (`t186-minimo.png`) |
| T-192 | Accesibilidad: los selectores de fecha de Reportes se exponen a UI Automation con su valor («9/12/2026») y no con «Desde» o «Hasta». CP-473 lo comprueba con `AccessibilityObject` dentro del proceso |
| T-193 | RPT-05, lectura: el «$» queda solo al final de un renglón y el importe pasa al siguiente («($» / «24.498)») |
| T-194 | Arnés: entre la comprobación del frente y el envío puede colarse otra aplicación; la tecla le llega a ella (2 Escape con la ventana ladrona). No da falsos verdes |
| T-195 | `errores.log`: «[carga] pantalla=pago etapa=dom» se registra una vez por segundo mientras el Pago está abierto (663 líneas en una reserva) |
| T-196 | Textos: «seguro No» (Mis entradas), «Concierto · EnRevision» (Administrar evento), código de correo errado que pide «Solicitá uno nuevo» cuando el mismo sigue sirviendo y no dice los intentos que quedan, error de CUIT en gris, «Ya podés asignarle entradas» al agregar un sector |
| T-197 | Catálogo: con 0 resultados queda el chip de categoría de la búsqueda anterior |
| T-198 | Armador (Oro): el contador «0 de 5» se parte en tres renglones junto al texto de los topes |

## 8. Qué no se hizo

- **No se creó `muestra-6`**, no se publicó la rama ni se tocó `main`. README, `GUIA-PRUEBA-MAXIMO.md`,
  `CONGELAMIENTO` y la matriz quedan como estaban: se actualizan junto con el tag.
- No se retomaron las capturas 42, 43, 45 y 49: se toman desde el tag.
- El recorrido fue más corto que el de la guía (sección 5) y el guion se ensayó por script, sin medir el tiempo humano.
- El 150 % no se corrió (`docs/PROCEDIMIENTO-150.md`, lo hace JC).
