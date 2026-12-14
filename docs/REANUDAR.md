# Reanudar: dónde quedó el trabajo

> **Versión para presentar: tag `muestra-9`** (el tag final, lo crea la B3; mismo código que `muestra-8`, `0ff68df`,
> 570/570 ×2 del autor y de la B3; solo cambian documentos). **Si algo falla en vivo:** plan B con las capturas de
> `docs/capturas/final/` (`docs/GUION-PRESENTACION.md`, sección 5). Si el tag `muestra-9` no estuviera, `muestra-8`
> tiene el mismo código.

**Se actualiza al cerrar cada sesión.** Es lo primero que lee la sesión siguiente (`CLAUDE.md` lo indica).

## 14/12 mañana — `JC-ajustes` (desde `muestra-9`), esperando la B3

- **Se sigue presentando `muestra-9`** hasta que la B3 verifique `JC-ajustes` y cree un tag nuevo. Estado completo y
  pendientes: `docs/ESTADO-FINAL-LUNES.md`; para la B3: `docs/verificaciones/b3/LISTO-PARA-B3-AJUSTES.txt`.
- Hecho con rojo → verde: T-239 (P2 de JC, Mis entradas cambia de pedido con clic en la tarjeta y con teclado, CP-521),
  T-229 (Tab de Mail a Contraseña, CP-522, con una corrección por 2 a 3 px de corrimiento que mostraron las capturas),
  T-240 (radio y relieve de los botones web, solo CSS, 50 capturas antes y después). T-210 no se tocó (movería controles).
- Baterías en clon limpio de GitHub (`C:\EA\bat-aj`, `d97b1bf`): **572/572 y 572/572**. Rojos rompiendo cada arreglo en
  ese clon: `docs/verificaciones/ajustes/romper-*.log`.

## 14/12 madrugada — `JC-final`, documentos para `muestra-9` (sin cambios de código)

- T-231 a T-234: guion, guion de grabación, guía, README y este archivo dicen `muestra-9` y 570 pruebas; plan B con
  `docs/capturas/final/`; sin la advertencia de «Hasta» (T-223 la resolvió); una sola instrucción sobre «Abrir carpeta»
  (no tocarlo); «Auditoría y Resguardo» como parte opcional al final; armador de guion y guía = Brisa Norte, 2 Campo +
  Hospedaje + Traslado = $ 111.625, recalculado con SQL (`docs/verificaciones/final/armador-sql.log`). Rutas locales
  reemplazadas por `<repo>` en archivos de texto versionados.
- Nuevo `docs/LO-DESTACADO-EVENTAURA.md` (qué destacar y preguntas del profesor, con clase y caso de prueba).
- Pendiente: la B3 crea `muestra-9`. Sigue abierto T-229 (P3).

## 13/12 noche — `JC-final` → `muestra-8`

- `JC-final` salió de `muestra-7`: T-223 (marcos sueltos en Reportes al mínimo), T-224 (ojos de Crear administrador),
  T-225 («$» sin corte en Auditoría), T-226 (rótulos de contraseña), T-227 (capturas rehechas, `revision.png` correcta).
  Casos nuevos CP-517 a CP-520; 570 ejecuciones de 366 métodos (67 con `DataRow`), contadas por reflexión sobre `Pruebas.dll`; todas en el catálogo (T-235: la cifra «551» era incorrecta).
- B3 verificó y creó `muestra-8` sobre `f0800eb` (sin cambios de código desde `0ff68df`). Abiertos: T-229 (P3, Tab en
  Iniciar sesión). Ver `docs/verificaciones/b3/LISTO-PARA-B3-FINAL.txt` y `docs/verificaciones/b3/B3-MEJORAS.md`.

## 13/12 tarde — `JC-mejoras` para `muestra-7` (autor, después de la B3 sobre `8eb91f7`)

- Hecho con rojo → verde: T-220 nombres legibles en Auditoría (CP-512), T-216 CP-148 cierra sus ventanas si falla
  (falla forzada), guarda de `tools\Resguardo.ps1` (CP-513), T-221 revisión de Auditoría en tres tamaños (CP-514, CP-515),
  T-222 tramo opcional «Auditoría y Resguardo» en el guion y la guía (CP-516).
- Superado: las baterías corrieron a las 13:59 y 14:08 (565/565 ×2) y la B3 creó `muestra-7` sobre `c7b5a89`.

## 13/12 08:40 — B3 sobre `JC-mejoras`: sin `muestra-7` en ese momento (superado: hoy se presenta `muestra-9`)

- 560/560 ×2 y los 7 rojos de las mejoras correctos; en pantalla, todo bien salvo **T-220** (P2): «Recuperacion» sin tilde y «EnvioCorreoException» en Auditoría.
- Detalle: `docs/verificaciones/b3/B3-MEJORAS.md`. Al cerrar T-220, avisar con un LISTO nuevo para que la B3 repita.

## 13/12 08:05 — **`JC-mejoras` publicada para la B3**: 560/560 ×2 en `C:\EA\vb10`; T-209, T-215, T-217, T-218, T-219 hechos. Ver `docs/verificaciones/b3/LISTO-PARA-B3-MEJORAS.txt`. Sin hacer: B4/T-210 y lo pedido en T-216.

## 13/12 mañana — rama `JC-mejoras` (desde `86fd3f7`, candidato `8a1e0e1`). `JC-pulido` congelada. Nada de esto está verificado por la B3.

- Apagón del 12/12: HEAD, el índice y la referencia de `JC-mejoras` quedaron con bytes nulos; se rehicieron (nada se perdió: la rama no tenía commits). Los `App.config` volvieron a skip-worktree.
- **Hecho por el autor, con prueba roja→verde:** T-209 Decorator (CP-498), T-218 auditoría en datos y negocio (CP-499 a CP-502, CP-509), T-219 resguardo y restauración (CP-503 a CP-507), diagramas 8e, 6b y ER 4.
- T-218 pantalla de Auditoría: CP-508 probado en pantalla (rojo sin el filtro, verde con él).
- Mientras la B3 usaba el escritorio, las pruebas no gráficas del autor corrieron contra una base propia, `BddEventAura_Mejoras_Pruebas`, para no pisar `BddEventAura_Pruebas`. **Una vez, a las ~06:10, se corrieron por error clases con pruebas de pantalla (CP-175 y vecinas de `PruebasSeguridadCuenta` / `PruebasGrupoAPropietario`, menos de un minuto)**: si la batería de la B3 de esa hora falló por primer plano, puede ser por esto.
- Falta: B4 (pulido visual, T-210) y las dos baterías de `JC-mejoras`, que esperan a `docs/verificaciones/b3/B3-TERMINO.txt`.

## 13/12 mañana — **`muestra-6` creado** sobre `8a1e0e1` por la Sesión B3 (superado: hoy se presenta `muestra-9`)

- Baterías en clon limpio `C:\EA\vb9`: **546/546 y 546/546** seguidas. Guion completo en pantalla con SQL. Detalle: `docs/verificaciones/b3/LEEME.md`.
- Publicados `muestra-6` y `JC-pulido`; `JC` = `8a1e0e1` (fast-forward); `main` sin tocar.
- Abiertos solo P3: T-215, T-216, T-217. La pantalla queda libre para el autor (`docs/verificaciones/b3/B3-TERMINO.txt`).
- Lo que sigue: mejoras en `JC-mejoras`; la B3 las verifica cuando exista `docs/verificaciones/b3/LISTO-PARA-B3-MEJORAS.txt`.

## 12/12 mediodía — T-213 y T-214 cerrados por el autor. `JC-pulido` CONGELADA en `8a1e0e1` (código). **Ahora corresponde la B3.**

- Baterías del autor sobre `8a1e0e1` en `C:\EA\vb6`: **546/546 y 546/546** seguidas. Detalle y lista de cambios: `docs/verificaciones/b3/LISTO-PARA-B3.txt`.
- T-214: 52 eventos en todos los textos; cifras fijadas por CP-497; ensayo de la parte de Paula en pantalla con SQL.
- T-213: CP-148 paga con entrada real; no depende del frente.
- Lo que sigue (fase B) va en la rama `JC-mejoras`, creada desde el candidato. No se usa la pantalla hasta que exista `docs/verificaciones/b3/B3-TERMINO.txt`.

## 11/12 tarde — candidato único `JC-pulido`. **Ahora corresponde la B3, sesión nueva e independiente.**

Decisión de JC: un solo candidato, la rama `JC-pulido` (contiene a `JC`). `JC` no se toca. Todo lo de abajo está **probado por el autor**, no verificado.

- **Commit candidato de código: `c8c86d0`** (la punta publicada agrega solo documentos encima).
- **Baterías en clon limpio `C:\EA\vb6` sobre `c8c86d0`: 545/545 y 545/545 seguidas** (14:36–14:44 y 14:44–14:52). Logs en `docs/verificaciones/t212/`.
  - Las corridas anteriores sobre `1091f65` no cuentan: cuatro con CP-148 «Primer plano ajeno» (la consola de la terminal de documentación retenía el frente estando oculta; se resolvió con una ventana neutra propia al frente) y después el disco C se llenó (ver T-212). CP-460 no falló en ninguna.
- **Cerrados por el autor, cada uno con prueba que falla sin el arreglo:**
  - T-205 (`15dc7d1`): el reintento de un alta sin verificar retoma el alta (código nuevo, contraseña del reintento); con cuenta verificada sigue «Ya existe una cuenta con ese correo.» sin gastar código. CP-491 (rojo→verde), CP-492 (guarda). Riesgo aceptado: alguien puede reescribir un alta ajena **sin verificar**, pero no la puede usar sin el código del correo.
  - T-206 (`3749dd5`): el respaldo nativo asomaba tras «Aprobar y publicar». CP-493.
  - T-204 (`9b724a2`): CP-475 mueve el puntero con ventana propia al frente; sigue fallando sin el arreglo de T-182.
  - T-207 (`e133b79`): rechazos de Auditoría en castellano. CP-494.
  - T-211 (`dcdeca6`): foco inicial de Compra confirmada en «Volver a eventos». CP-495.
  - T-208 (`1091f65`): enmascarado el `.trx`.
  - T-212 (`c8c86d0`, nuevo P2 de arnés): la batería borra los perfiles WebView2 huérfanos que llenaron el disco. CP-496.
- **Limitaciones:** T-210 (resumen del armador cortado a 1200×790), T-191, T-192, T-194, resto de T-196, T-197.
- **T-209 (Decorator `EnviadorConRegistro`) no se hizo**: sin margen para hacerlo con dos baterías; mejor no tenerlo que a medias.
- **Sin verificar por nadie; la B3 debe cubrirlo:** devolución por pantalla, Cliente Oro, barrido de tildes en ventana mínima, recorrido de los cuatro perfiles con cuenta nueva, recorrido del guion con el catálogo nuevo (52 eventos), más el rojo de CP-491/493/494/495/496 y T-205/T-206 en pantalla.
- **Para la B3:** si la consola de documentación queda oculta con el frente, abrir una ventana propia neutra antes de la batería; mirar el espacio libre en C antes de empezar.

## Sesión B, parte 2 (11/12, 10:43–12:05) sobre `55b4c1d`. **No se etiqueta `muestra-6`.** Ahora corresponde la terminal de código (T-204 y T-205), y después una B3.

**Por qué no se etiqueta:** las baterías no dan 100 % en esta PC (T-204), y quedan abiertos dos P2 del producto (T-205 y T-206).
**Independencia:** esta sesión corrió en la misma conversación que implementó T-202 y T-203 y JC-pulido. Por eso todo se
comprobó ejecutando y no se tomó ningún reporte por bueno, pero la B3 tiene que ser una sesión nueva. Evidencia en
`docs/verificaciones/sesion-b2-2026-12-11/`.

| Paso | Resultado |
|---|---|
| Diff `muestra-5`..`55b4c1d` | Coincide con TICKETS. Después de `4b8c092` (ya auditado en la parte 1) solo cambian CP-357 (T-202) y CP-408 (T-203). Las dos mantienen la exigencia: CP-357 espera a que el foco se mueva y después aplica la misma comprobación, y CP-408 solo evita un tick anidado. Las aserciones quitadas desde `muestra-5` son las de CP-203, legítimas por T-201. Entre `55b4c1d` y `6cf94f7` solo hay documentos |
| Sabotaje del orden de Tab (`catalogo.js`: el 6.º Tab vuelve a un elemento visitado) | CP-357 **falla** con «Tab repitió un elemento del documento» (`sabotaje-357.log`) |
| Secretos | No hay contraseñas ni correos reales. Queda el usuario de la PC en un `.trx` (T-208, P3) |
| 4 baterías en `C:\EA\vb5` (10:46–11:17) | **536/537 en las cuatro**: falla CP-475 siempre en la línea 3906 (T-204, entorno y arnés). B2 también tuvo CP-460 «Debe volver al listado»; aislada pasa 5/5. Ninguna corrida tuvo «Primer plano ajeno» |
| Rojo sin cada arreglo (`C:\EA\vrA`, `vrB` y `vrC`, arreglos revertidos) | Fallan CP-476, 477, 478, 480, 481, 482, 483, 484, 485 (3 filas), 486 y 488. CP-487 pasa también sin el arreglo, como se espera: la restricción única de la base ya existía. El rojo de CP-475 no sirve en esta PC (T-204) |
| T-182 en la aplicación real (reserva 1 min, sesión 3 min) | Sin entrada: el Pago vuelve a la Ficha a las 11:25:42 y la sesión cierra a las **11:27:42**, 3 min después de la última entrada real, no después de la Ficha. Mouse real a las 11:40:02: cierra a las 11:43:06. Tecla real a las 11:45:32: cierra a las 11:48:34 |
| Correo con SMTP falso local y aplicación real por teclado | Alta, reenvío y confirmación: el correo sale por SMTP en texto y HTML, con remitente «EventAura» y código; SQL queda con `CorreoVerificado=1`. Recuperación de punta a punta con la cuenta recién creada: el código llega, la contraseña cambia en SQL y se puede entrar. Alta duplicada con `  VALERIA.B2@EVENTAURA.EXAMPLE `: «Ya existe una cuenta con ese correo.», una sola cuenta y sin código nuevo; igual al reabrir con `-SinRearmar`. Con el servidor caído: mensaje claro y aplicación viva; en la recuperación no se gasta ningún código, y en el alta aparece **T-205**. La contraseña no queda en `errores.log` |
| Guion de la presentación, de punta a punta | Funciona: total **$ 111.625**; compra 565 confirmada en SQL; tope en 4; organizador con «Ingreso válido», «ya ingresó» y «otro evento»; aprobar Cantautoras queda `Publicado` en SQL; auditoría; RPT-01 a PDF. Automatizado tardó unos 4 min de pantalla (sin narración: no mide el tiempo de Máximo). Hallazgos: **T-206** y **T-207** |
| Otros a la vista (P3, sin ticket) | Compra confirmada: el foco inicial queda en «Abrir carpeta», y Enter abre el Explorador encima, justo lo que el guion pide no tocar. Resumen del armador a 1200×790: el renglón de Servicios queda cortado al pie de la lista. Alta en `55b4c1d`: dice «Si la cuenta existe, te enviamos un código» en un alta nueva; lo arregla JC-pulido, CP-489. «No se renueva automáticamente» aparece tres veces en Mi suscripción. La devolución por pantalla no se pudo recorrer: la automatización no marca la casilla; la cubre la batería |
| Cuatro perfiles con cuenta nueva | Solo en parte: Cliente nuevo (alta, verificación, recuperación, acceso), Plata (guion, suscripción), Organizador y Administrador (guion). Falta Cliente Oro y el barrido completo de tildes en ventana mínima |

**Etapa 2 (JC-pulido, `muestra-7`): no se hizo**, porque la etapa 1 no quedó etiquetada.

**Qué le toca a la terminal de código:** T-204 (arnés de CP-475) y T-205 (alta con el envío fallido), cada uno con rojo y
verde; T-206 si entra (y comprobar si viene de `muestra-5`); T-207 y T-208 son P3. Después, una **Sesión B3 nueva**: dos
baterías seguidas al 100 %, el rojo de las pruebas nuevas, T-205 y T-206 en pantalla, Cliente Oro, el barrido de tildes y
el tag. Atención: la consola «Auditoría del documento EventAura» quedó en modo «Seleccionar», que congela su salida, y
retiene el primer plano. Hay que cerrarla o minimizarla antes de cada batería.

## 11/12 mañana — rama `JC-pulido` (fase 2). `JC` sigue congelada en `55b4c1d` (código) / `6cf94f7`.

`JC-pulido` sale de `6cf94f7` y **no se fusiona con `JC`**. Punta: ver `git log origin/JC-pulido`.
**Batería en clon limpio sobre `d5a68ae`: 539/539** (`docs/verificaciones/pulido-2026-12-11/`).

- **Bloque B (`4894562`):** la demostración pasa de 34 a **52 eventos futuros** (58 de cartelera).
  - Cobertura: las 8 categorías (6 a 8 por categoría), 6 ciudades y 17 locales.
  - Estados: 4 agotados, 5 con pocas entradas y 3 en preventa sin ventas (RN-39).
  - Portadas: se reutilizan las ya acreditadas, sin repetir foto entre eventos cercanos.
  - Comprobación: «Problemas: ninguno»; «jazz» y «Brisa» siguen devolviendo un evento.
  - La guía, el README, los créditos y `GUION-DEMOSTRACION` quedaron al día.
- **Bloque A:**
  - El alta dice «Te enviamos un código…» en vez de «Si la cuenta existe» (CP-489, `b6caca3`).
  - «Mis entradas» sin compras muestra un solo estado vacío, con «Ver eventos» y «Volver» (CP-490, `d5a68ae`).
  - Las dos pruebas fallan sin su arreglo y pasan con él. Capturas «antes» en `docs/verificaciones/pulido-2026-12-11/`.
- **Sin hacer en la fase 2:**
  - Recorrido de compra completo con la cuenta nueva (catálogo → ficha → armado → pago → Mis entradas lleno).
  - Bloque C (cuatro perfiles con entrada real).
  - Capturas «después».
- **Para la Sesión B:** verificar `JC` (`55b4c1d`) para `muestra-6`. `JC-pulido` es opcional y se verifica aparte,
  si JC decide usarla.

## 11/12 madrugada — T-202 y T-203 cerrados. **Ahora corresponde la Sesión B, parte 2.**

**Commit candidato: `55b4c1d`** (rama `JC`, publicada; **la rama `JC` queda congelada como candidato**; sin tag, `main`
intacto). Entre `55b4c1d` y la punta de `JC` solo hay documentos.

- **T-202 (P2): defecto del arnés, no del producto.** CP-357 leía el foco del documento antes de que WebView2 procesara
  el Tab. La traza lo muestra: el mismo índice leído enseguida y el siguiente 400 ms después, con el DOM estable y el
  frente propio. Ya pasaba en `muestra-5` (1/30 aislada).
  - Arreglo (`8648c72`): después de cada Tab, el arnés espera hasta 3 s a que el foco cambie y aplica la misma
    comprobación.
  - Con el orden de Tab roto a propósito, CP-357 sigue fallando (sabotaje A y B).
  - CP-357 aislada 50/50 y CP-420 30/30.
- **T-203 (P2): reentrada del temporizador en CP-408** al pedir el primer plano. Arreglo en `55b4c1d`.
- **Punto 4:** el usuario y el equipo de la PC quedan enmascarados en `bateria-final.trx` (`ef53ca0`).
- **Baterías:** sobre `55b4c1d`, **537/537 y 537/537 seguidas** en el clon limpio `C:\EA\vb4`. Evidencia en
  `docs/verificaciones/t202/`.
- **Sesión B, parte 2:**
  1. Batería 2 limpia.
  2. Pruebas nuevas en rojo sin su arreglo (CP-484 a CP-488, T-182, T-202 con sabotaje).
  3. T-182 en la aplicación real.
  4. Correo y cuentas con SMTP falso.
  5. Pulido y recorrido del guion.
  6. Después, el tag `muestra-6`.
- La fase 2 (pulido) va en la rama **`JC-pulido`** y no se fusiona con `JC`.

## Sesión B, parte 1 (10/12, 23:23–23:36). **No se etiqueta.**

- **Diff de `muestra-5` (`cf357e5`) a `4b8c092`:** coincide con TICKETS (T-182, T-184 a T-187, T-193, T-195, T-196
  parcial, T-197 revertido sin rastro en `catalogo.js`, T-198, T-199, T-200, T-201, arnés). No hay cambios en `Datos/`,
  `BaseDatos/` ni `Entidade/`. El arnés (`InterfazGrupoA.cs`) no cambió desde `96213c1`, que ya se había auditado.
  - **Aserciones quitadas, todas legítimas.** En CP-203, igualar tiempos y respuestas entre un alta nueva y una existente:
    T-201 lo reemplaza. Que el código no se vea en pantalla lo sigue exigiendo `PruebasSeguridadCuenta.cs:98`. La fila
    de cuenta existente de CP-426 cambia por T-201 y conserva la entrada real, la cuenta de intentos y la sesión. CP-474
    pasa de `SetCursorPos` a SendInput, que exige más. CP-114/116/118, CP-357, CP-408, CP-420, CP-428, CP-463 y
    CP-471 a CP-488 no perdieron aserciones.
- **Secretos:** no hay contraseñas, ni la cuenta personal, ni direcciones de Gmail, Hotmail, Outlook, Yahoo o Live en
  `7020a13`. Hallazgo P3 que ya venía de antes: `Pruebas/EVIDENCIA-CIERRE-DEFINITIVO-2026-11-16/bateria-final.trx`
  tiene una ruta con el nombre de usuario de la PC (desde el 16/11).
- **Batería 1** (`C:\EA\vb3`, `4b8c092`, frente: escritorio, 23:25–23:33): **536/537**. CP-357 falló con «Tab repitió
  un elemento» en `frmEventosCliente`, no por foco, así que cuenta. Sola pasa. Ticket **T-202 (P2)**.
- **Falta para etiquetar `muestra-6`:**
  1. Resolver T-202 o demostrar que es foco.
  2. Batería 2 limpia seguida de la 1, las dos al 100 %.
  3. Pruebas nuevas en rojo sin su arreglo (CP-484 a CP-488 y T-182).
  4. T-182 en la aplicación real.
  5. Correo y cuentas con SMTP falso.
  6. Pulido en pantalla.
  7. Recorrido del guion de la demostración.

## 10/12 noche — T-200 y T-201 (errores que JC encontró con el correo real). **Ahora corresponde la Sesión B.**

**Commit candidato: `4b8c092`** (rama `JC`, publicada; sin tag, `main` intacto).

- **T-200 (P1):** con correo real, «Recuperar contraseña» no mandaba nada. Para una cuenta existente el código ya salía
  por SMTP; CP-484 lo prueba de punta a punta por la pantalla (pedir, recibir, usar, contraseña cambiada en SQL). El
  caso de JC era un correo **sin cuenta en esa base**, porque el lanzador rearma la base y borra las altas anteriores.
  Ahora esa dirección recibe un aviso real sin código (CP-488: falla sin el arreglo y pasa con él), `4f93136`. Todos
  los flujos con código pasan por `IEnviadorCodigos`; el SMS sigue simulado (inventario en
  `docs/verificaciones/correo-real-2/LEEME.md`).
- **T-201 (P1):** el alta repetida se «aceptaba» porque reenviaba la verificación en silencio. La base nunca admitió
  el duplicado (`UQ_Usuario_Mail`, CP-487). Ahora el alta avisa «Ya existe una cuenta con ese correo.»: CP-485 cubre
  mayúsculas y espacios y CP-486 altas simultáneas, las dos fallan sin el arreglo y pasan con él. Lo comprobé en la
  aplicación. Commits `a0f26a2` y `4b8c092`. CP-203 y la fila de cuenta existente de CP-426 cambian por decisión de JC
  (antes, anti-enumeración).
- **Baterías en `C:\EA\vc`:**
  - `9a32979`: 536/537. La fila de CP-426 todavía exigía la regla vieja; se corrigió en `4b8c092`.
  - `4b8c092`: 535/537. CP-357 y CP-420 fallaron con otra terminal en el frente; aisladas pasan 4/4.
  - `4b8c092`: **537/537**.
  - Logs en `docs/verificaciones/correo-real-2/`.
- **Sin hacer:**
  - el barrido de la ruta del guion en modo real: solo crucé el alta duplicada en la aplicación;
  - la prueba manual de JC con dos direcciones reales;
  - la segunda batería al 100 %, que queda para la Sesión B;
  - `muestra-6`, que crea la Sesión B.

## Al 10/12/2026: cerró la Sesión A (implementación). **Ahora corresponde la Sesión B**

- **Commit candidato:** el último de la rama `JC` que trae este archivo. El último commit de código es `9379dde`; después
  solo hay documentos. **No hay tag:** `muestra-6` lo crea la Sesión B. `main` sin tocar.
- **Baterías (clon limpio `C:\EA\vc`, logs en `docs/verificaciones/cierre-2026-12-10/`): NO hay dos corridas al 100 %.**
  Sobre el código final `2caf11b`: **528/530** (17:42 a 17:51) y **528/530** (17:51 a 18:00). Las dos únicas fallas son
  CP-148 y CP-408 por «Primer plano ajeno a EventAura. No se envió ninguna entrada»: durante todas las corridas del
  10/12 la terminal de documentación («Auditoría del documento EventAura») retuvo el primer plano. Según la regla, no
  cuentan. **Hay que repetir las dos corridas con esa terminal cerrada o minimizada.** Corridas anteriores del día
  (`64305df`, `10109ea`, `9379dde`) encontraron los dos tropiezos de abajo.
- **Código congelado el viernes 11/12 a la noche; presentación el martes 15/12, 8:00, la expone Máximo.**

### Qué se cerró, con qué prueba (cada una falla sin su arreglo)

| Ticket | Commit | Prueba | Evidencia |
|---|---|---|---|
| T-182 (P2) | `323c1dd` | CP-475 (nuevo: la vista ya usada reaparece sola); CP-474 mueve el mouse con SendInput | `docs/verificaciones/t182-reabierto/` (incluye la aplicación real con temporizadores cortos: cierra 3 min después de la última entrada real) |
| T-199 (P2) correo real | `647da99` + `10109ea`, `e16c68e`, `3c1b115` | CP-476 a CP-478 | `docs/verificaciones/correo-real/` |
| T-198 | `aa18116` | CP-480 | ídem |
| T-193 | `ce44d61` | CP-481 | ídem |
| T-196 (en parte) | `4815c95` | CP-482 | ídem |
| T-195 | `744b237` | CP-483 | ídem |

**Dos tropiezos que encontró la batería del clon limpio, ya corregidos:** `647da99` se commiteó con el `EnviadorSmtp`
viejo (la restauración después de la prueba en rojo no se aplicó; `10109ea` lo repone), y T-197 se **revirtió**: la primera versión rompía
CP-463 (T-167) y la segunda hacía fallar CP-357 (Tab repetido en el catálogo vacío reciclado). Queda como limitación.

### Lo que quedó sin hacer

- **Evidencia manual del correo real:** la corre JC con su contraseña de aplicación
  (`docs/verificaciones/correo-real/LEEME.md`).
- **Limitaciones** (en TICKETS y en `docs/CAMBIOS-PARA-DOCUMENTACION.md`): T-197, T-191, T-192, T-194; de T-196, el aviso del
  código de correo errado, el color del error de CUIT y el aviso al agregar un sector. El SMS sigue simulado.
- Capturas antes/después en la aplicación: las «antes» son las de la Sesión B
  (`docs/verificaciones/sesion-b-2026-12-09/capturas/`); las «después» no se tomaron (la evidencia es la prueba en rojo
  y verde).
- README, `GUIA-PRUEBA-MAXIMO.md` (número de pruebas y tag) y las capturas 42, 43, 45 y 49: las hace la Sesión B
  desde `muestra-6`. La guía y el guion ya tienen el correo real y el checklist de la PC de la presentación.

### Para la Sesión B

1. Clonar el candidato en `C:\EA\...`, correr la batería **dos veces con la PC libre: sin otra terminal ni app al
   frente**. El 10/12 la terminal de documentación retuvo el primer plano y CP-148, CP-408 y CP-420 fallaron «sin
   enviar entrada», como corresponde.
2. Reproducir T-182 en la aplicación con temporizadores cortos y probar el lanzador en `-Simulado` y `-CorreoReal`.
3. Si todo cierra: etiquetar `muestra-6`, actualizar README y la guía, y tomar las capturas.

## Al 09/12/2026, 15:10: cerró la Sesión B (verificación independiente) **sin etiquetar `muestra-6`**

**Por qué no hay tag:** T-182 figura cerrado en el candidato, pero en la aplicación real la vista que vuelve sola tras
vencer la reserva **sigue renovando la sesión** (cierra 15 min después del regreso y no de la última actividad).
Reabierto. Todo lo demás verifica. Detalle y evidencia: `docs/AUDITORIA-RECORRIDO-2026-12-09.md` y
`docs/verificaciones/sesion-b-2026-12-09/`.

| Qué | Resultado |
|---|---|
| Candidato | `a67463e` (código `96213c1`); entre los dos, solo documentos |
| Baterías | **522/522** (13:34 a 13:42) y **522/522** (13:42 a 13:50), clon limpio `C:\EA\vb` |
| Arnés | Legítimo: con otra ventana reteniendo el frente, CP-357, CP-420 y CP-471 fallan sin enviar entrada. Nada se aflojó desde `muestra-5`. Salvedad: la carrera de T-194 (P3) |
| Rojo | CP-471 a CP-474 fallan sin sus arreglos (clon descartable `C:\EA\vr`) |
| En pantalla | T-184 a T-187 cierran. **T-182 no.** Nuevos T-191 a T-198, todos P3; T-191 ya estaba en `muestra-5` |
| Guiones | Pasos y números válidos (ensayo por script). Textos viejos: «513 pruebas», `muestra-5`, la advertencia de T-186 |

**Lo que sigue (Sesión A nueva, implementación):**
1. T-182: prueba en rojo que **reutilice** la vista (Pago → vence la reserva → vuelve la Ficha ya usada, con el puntero
   quieto en otra posición). Después, el arreglo y el commit `fix(...): T-182 …`. JC decide si sube a P2.
2. Si JC quiere, T-191 a T-198 (P3).
3. Batería ×2 y pase a una Sesión B nueva, que etiqueta `muestra-6` y recién entonces actualiza README,
   `GUIA-PRUEBA-MAXIMO.md`, `CONGELAMIENTO`, la matriz y los dos guiones (522 o más pruebas; T-186 → T-191), y toma
   las capturas 42 (cuenta de Hernán Vidal), 43, 45 y 49 desde el tag.

## Al 09/12/2026, 12:45: cerró la Sesión A (implementación)

**Ahora corresponde la Sesión B: verificación independiente, en una sesión nueva.** La Sesión B no confía en este
resumen: clona el candidato, corre las pruebas, reproduce en pantalla con `tools\IniciarDemostracion.ps1` y, si todo
cierra, etiqueta `muestra-6` y publica el tag. `main` sigue sin tocar (solo con el OK de JC).

- **Commit candidato:** el último de la rama `JC` que trae este archivo. El código y las pruebas son los de `96213c1`;
  después solo hay documentos.
- **Baterías:** 522/522 y 522/522 seguidas sobre `96213c1`, en clon limpio (09/12, 12:26 a 12:43). Logs en
  `docs/verificaciones/sesion-a-2026-12-09/bat-96213c1-*.log`.
- **Último tag:** `muestra-5` = `4179419`. No hay P1 ni P2 abiertos.

### Qué se cerró, con qué prueba

| Ticket | Arreglo | Prueba (rojo antes del arreglo) | Evidencia |
|---|---|---|---|
| T-190 | — (solo evidencia) | CP-428 sin `ResizeRedraw`: falla 3/3; con el arreglo, pasa 3/3 | `docs/verificaciones/t190/` |
| T-189 | `95fc31a` | `VerificarEscala.ps1` a 100 %: termina en 0 con el paquete máximo y captura solo la ventana | `docs/verificaciones/t189/` |
| T-187 | `8190755` | CP-471: el error del motivo junto al campo, en rojo, sin aviso flotante | `t187-rojo.log`, `t187-verde.log` |
| T-185 | `c5918b8` | CP-472: lectura de RPT-05 con 0, 1 y N (rojo 4 de 6) | `t185-*.log` |
| T-186 | `8028cbf` | CP-473: la casilla de RN-10 entra entera al mínimo (213 px contra 148) | `t186-rojo.log` |
| T-184 | `cb03a81` | CP-473: cada selector se anuncia con su rótulo («Hasta» antes) | `t184-rojo.log`, `t184-186-verde.log` |
| T-182 | `3321ee1` | CP-474: una vista que aparece sola bajo el puntero quieto ya no renueva la sesión | `t182-*.log` |

Los logs están en `docs/verificaciones/sesion-a-2026-12-09/`.

**Arnés de pruebas (no cambia lo que se exige):** la sesión corre dentro de la app de escritorio de Claude, que retiene
el primer plano, y Windows no se lo daba a las ventanas de las pruebas. `InterfazGrupoA.TraerAlFrente` lo pide: une un
instante la entrada con el hilo que tiene el frente y, si no alcanza, minimiza y restaura. Lo usan `Mostrar`,
`ActivarVentana` y `ExigirVentanaEventAura`. Esta última solo lo pide si el frente no es de ninguna ventana de
EventAura. Commits `58c00a8`, `12af922`, `6e4ef0e`, `11cf288` y `96213c1`.

**Qué tiene que mirar la Sesión B:** que esos cambios del arnés no oculten fallas reales. Por ejemplo, correr
CP-357, CP-408 y CP-420 y revisar que sigan exigiendo el frente antes de enviar entrada.

### Qué quedó sin hacer

- **T-166** (todos los errores a la vez en Pago, Solicitar ser Organizador y Agregar evento), **T-170 a T-173** y
  **T-188** (`CapturarReforma.ps1 -Respaldo`). Quedaron anotados como limitaciones conocidas en
  `docs/borradores-documento/03-mejoras-futuras.md`, salvo T-188, que es de herramientas.
- Capturas que cambian con `muestra-6`: Reportes (43), Reportes globales (45) y la 49 (Revisión con el motivo vacío),
  más la 42 con la cuenta de Hernán Vidal. Se toman desde el tag.
- El 150 % lo corre JC con `docs/PROCEDIMIENTO-150.md`.

### Comandos para retomar

```powershell
cd <repo>; git status; git log --oneline -15
# Clon limpio:            git clone <repo> C:\EA\<nombre>
# Compilar en el clon:    powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Compilar
# Batería en el clon:     powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
# Demostración:           powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```
