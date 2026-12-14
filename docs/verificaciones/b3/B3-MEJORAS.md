# B3 sobre `JC-ajustes` (b9866c7, código `d97b1bf`): se crea `muestra-10`, 14/12/2026

**Veredicto: se presenta con `muestra-10`; respaldo: `muestra-9`.**

- **Qué cambió contra `muestra-9`:** `Visual/Web/gestion.js` (T-239: el clic que elige un pedido va en toda la tarjeta),
  `Visual/Web/acceso.html` y `sistema.css` (T-229: «¿La olvidaste?» después del campo en el HTML, mismo lugar en pantalla,
  renglón de 24 px; T-240: radio 4/6 px y sombra suave en botones, sin cambiar medidas), `Pruebas/` (CP-521, CP-522) y documentos.
- **Baterías en clon limpio, PC libre:** 572/572 y 572/572 (`lunes/aj-bateria1.log`, `aj-bateria2.log`). 368 métodos, 572 ejecuciones por reflexión.
- **Rojos, uno por arreglo roto:** T-239 -> CP-521; T-229 orden -> CP-522; T-229 alto -> CP-522; las demás pasan (`lunes/aj-rojo.log`).
  T-240 no tiene prueba propia: se revisó con las capturas.
- **Capturas:** 50 normales y 50 al mínimo (las mismas 13 achicadas) comparadas píxel a píxel con las de `muestra-9`
  (`lunes/capturas-*.txt`). Sin cortes, solapamientos ni controles corridos: cambian bordes y sombras, fechas relativas y
  carteles de confirmación capturados en otro momento (ya estaban en `muestra-9`). El borde de foco inicial de Bienvenida no
  aparece en ninguna de las dos versiones hoy (se comprobó en `muestra-9`): no es del cambio.
- **En pantalla con SQL:** cuenta nueva por la interfaz (correo simulado, reenvío), Tab de Mail a Contraseña, 3 pedidos y
  Mis entradas cambiando de pedido con clic en la tarjeta y con teclado; guion completo otra vez (`lunes/mis-entradas-y-guion.txt`).
- **Hallazgos:**
  - **P2, privacidad:** `f40b64e` y `15e91fc` de `JC-ajustes` publicaron en un log una ruta con el usuario de Windows; `126704c`
    la quitó del árbol, pero sigue en el historial de esa rama. Por eso `muestra-10` **no** va sobre `JC-ajustes`: va sobre un
    commit de la B3 con **el mismo árbol, byte a byte**, que `b9866c7`, cuyo padre es `muestra-9` (rama `B3-muestra-10`).
    Sugerencia para JC: borrar la rama `JC-ajustes` de GitHub cuando ya no haga falta.
  - **P3, ya estaba:** en Mis entradas, al elegir un pedido el foco vuelve al principio de la vista.
  - **P3:** rutas de su clon de prueba (sin usuario) en los logs del autor (`docs/verificaciones/ajustes/`), sin usuario.
  - **Nota:** la B3 cerró por PID una copia de demostración (`%LOCALAPPDATA%\EventAura\Demostracion`) que no estaba segura de haber abierto.

# B3 sobre `JC-final` (a2aac5b, código `0ff68df`): se crea `muestra-9`, 14/12/2026

**Veredicto: se presenta con `muestra-9`; respaldo: `muestra-8`.** Solo documentos respecto de `muestra-8`.

- Diff `muestra-8`..candidato: 0 archivos `.cs`, `.sql`, `.config`, `.html`, `.js`, `.css`, `.csproj`. Un solo `.ps1`, la
  evidencia histórica `docs/verificaciones/ejecutable-2026-11-26/Preparar.ps1` (ruta local → `<repo>`, T-238); `tools/` sin cambios
  de comportamiento (`GenerarMatrizTrazabilidad.py` cambia solo el texto de la matriz).
- Batería completa en clon limpio de `02ec247` (mismo código): **570/570** (9,3 min), `final2/m9-bateria-02ec247.log`.
- `docs/LO-DESTACADO-EVENTAURA.md` revisado afirmación por afirmación contra código y pruebas: archivos, parámetros
  (5 intentos, 15 min, 10 min, tope 6, cargo 15 %), PBKDF2 310.000/sal 16, QR `EA-`+32 hex con índice único, patrones
  (Singleton, Strategy, Decorator `EnviadorConRegistro`), sin SQL fuera de `Datos/`, y cada CP citado existe y prueba lo
  dicho. Rechazado y corregido por el autor: T-235 «551 métodos» (son 366 métodos, 570 ejecuciones, por reflexión), T-236
  «cada resultado contra SQL / todas con SendInput», T-237 (rojo→verde desde el 09/12, CP-367 y CP-497 bien citados).
- Guía, guion, grabación y README dicen `muestra-9` y 570, sin contradicciones. Escaneo de `JC-final`: sin claves, tokens,
  correos reales ni usuarios de Windows (T-234, T-238 cerrados).
- Instalación limpia de `muestra-8` siguiendo la guía (simulado): compila, TOTAL 60, 52 futuros, 8 EA-HOY, «Problemas:
  ninguno». No se repitieron el guion ni el alta/recuperación/reenvío simulados en esta tanda.

# B3 sobre `JC-final` (9515199, código `0ff68df`): se crea `muestra-8`, 13/12/2026

**Veredicto: se crea `muestra-8`. Para presentar el 15/12 se usa `muestra-8`;** `muestra-7` y `muestra-6` quedan de respaldo.
La etiqueta va sobre el commit de documentación de B3 que sigue a `9515199`: el código es idéntico al verificado y la guía
que trae ya dice `muestra-8` (T-228).

| Paso | Resultado |
|---|---|
| Instalación limpia desde `muestra-7`, solo con la guía y el README | Se reproduce: compila, abre la demostración, guion y tramo opcional con las cifras escritas. Hallazgos T-228 (P2, guía con la etiqueta anterior), T-229 y T-230 (P3): `INSTALACION-LIMPIA-MUESTRA-7.md` |
| Diff contra `muestra-7` | Código: `GestorAuditoria` (espacio que no corta en «$»), `Tema` (borra el marco viejo al mover un campo), `frmCrearUsuario` (ojo dibujado), dos rótulos en `.Designer.cs`, `Pasos.ps1`. Sin cambios de reglas ni de esquema |
| Baterías en clon limpio, PC libre | **570/570** (9,1 min) y **570/570** (9,1 min): `final/vf-bateria1.log`, `final/vf-bateria2.log` |
| Rojos, una mutación por corrida | Sin el ojo dibujado: CP-517 falla («0 píxeles de ícono»). Sin borrar el marco: CP-519 falla en Reportes y Reportes globales (178 píxeles). Sin el espacio que no corta: CP-518 falla («$ 11.000,00»). «Nueva Contraseña»: CP-520 falla. En cada corrida las otras tres pasan: `final/vf-rojo.log` |
| En pantalla | Ojos visibles en Crear administrador; Reportes y Reportes globales al mínimo sin cajas sueltas y «Hasta» entero; Auditoría a 1200×790 con «reembolso $ 23.750,00» en un renglón |
| Barrido, cuatro perfiles | 50 pantallas a tamaño normal (iguales a las del autor salvo fechas y horas) y 50 al mínimo (13 redimensionables llevadas al mínimo): sin tildes faltantes ni cortes nuevos. Sigue la observación de Administrar evento al mínimo (preventa a medio ver, se alcanza desplazando) |
| Guion completo, otra vez, con SQL | Compra $ 111.625 Confirmada; tope en 4; ingreso válido, repetido y de otro evento; aprobación «Estado: En revisión → Estado: Publicado»; filtro `plata` 4 = 4; RPT-01 a PDF. Resguardo `-Demostracion`: 20 tablas y 4553 filas = SQL; verificación correcta; sin copia `_Verificacion` |
| `-CorreoReal` | Con una contraseña falsa: «Gmail rechazó la cuenta o la contraseña de aplicación…»; no se envía correo |

Capturas nuevas en `docs/capturas/final/`: `reportes-minimo.png`, `reportes-globales-minimo.png`,
`auditoria-devolucion-sin-corte.png`; `auditoria.png` rehecha. Las demás tomadas desde el código verificado son iguales a
las del autor salvo fechas y horas.

## Antecedente: muestra-7

# B3 sobre `JC-mejoras`, segunda entrega (`c7b5a89`, código `10896fe`), 13/12/2026

**Veredicto: `muestra-7` creado sobre `c7b5a89`. Para presentar se usa `muestra-7`; `muestra-6` queda de respaldo.**
Publicado solo el tag; `main`, `JC` y `JC-pulido` sin tocar.

| Paso | Resultado |
|---|---|
| Diff `8eb91f7..c7b5a89` | El único commit posterior a la primera verificación y anterior a LISTO-2 era el informe de la B3 (`9ef633c`). Después: T-220 (nombres legibles, también al mostrar registros viejos), T-216 (CP-148 falla a los 45 s y cierra sus ventanas; la aserción de la compra completa no cambia), guarda de `Resguardo.ps1`, T-221 (Auditoría en tres tamaños) y T-222 (tramo opcional del guion) |
| Baterías, clon limpio `C:\EA\vm8` | **565/565 y 565/565** seguidas (8,9 y 9,0 min) |
| Rojos | Propósito sin traducir → CP-498 y CP-512 fallan; guarda anulada → CP-513 falla (intenta abrir la base); sin `nowrap` en la fecha → CP-514 falla. T-216: con `EVENTAURA_FORZAR_FALLA_CP148=1`, CP-148 falla a los 46 s y las 11 pruebas siguientes pasan, sin ventanas abiertas |
| T-220 en pantalla + SQL | SMTP falso: «Enviado: Recuperación de contraseña (correo real)»; servidor caído: «No se pudo enviar: … (correo real · servidor de correo sin respuesta)». Registros con el formato viejo insertados a propósito se ven como «Código por SMS», «Verificación de correo», «Falló: error inesperado». Ningún nombre de clase ni propósito interno |
| T-218 / T-209 otra vez | Devolución: «4 entradas confirmadas → 1 entrada devuelta · reembolso $ 11.000,00» (SQL igual, MontoReembolsado 11.000); cierre de sesión registrado; filtro «plata»: 7 filas = 7 en SQL; Auditoría al mínimo, entera |
| T-219 / guarda | Sin modificador, `-Base BddEventAura` y `-Base BddEventAura_Demostracion` se rechazan (también Restaurar) con salida ≠ 0. Pruebas: respaldo, cambio, restauración `-Reemplazar` y el valor original vuelve (SQL) |
| Tramo opcional del guion | Aprobar primer evento: SQL «Estado: En revisión → Estado: Publicado», Ciclo de cantautoras del río; 20 tablas (SQL); Respaldar `-Demostracion` 4550 filas = suma de filas en SQL; Verificar correcta y sin copia `_Verificacion` |
| Barrido a tamaño mínimo (4 perfiles) | 48 pantallas con `tools/Pantallas/Tomar.ps1` (10 redimensionables al mínimo; 38 de tamaño fijo, en su único tamaño), más Solicitudes, Eventos en revisión y Auditoría a mano. Sin tildes faltantes. Hallazgos P3: T-223, T-224, T-225 |

**Observación sin ticket:** una vez, el primer arranque tras rearmar la demostración mostró la ventana de bienvenida en
blanco; cerrar y abrir la resolvió. No se reprodujo en tres arranques más.

---

## Antecedente: B3 sobre `JC-mejoras` (8eb91f7, código 043874e), 13/12/2026

**Veredicto: NO se crea `muestra-7`. La demostración sigue con `muestra-6`.** Motivo: T-220 (P2, texto visible): la
pantalla de Auditoría muestra «Recuperacion» sin tilde y «EnvioCorreoException» en los registros nuevos de T-209.

| Paso | Resultado |
|---|---|
| Diff por ticket | T-209 Decorator `EnviadorConRegistro` envuelve todo `SeleccionEnviadorCodigos.Para`; nunca registra código ni contraseña; si la auditoría falla, el envío sigue. T-218 cierre de sesión, antes → después y filtro por usuario. T-219 BACKUP/RESTORE con parámetros, CHECKSUM y conteo de filas. T-215 y T-217 corrigen lo pedido |
| Baterías, clon limpio `C:\EA\vm7` | **560/560 y 560/560** seguidas (8,5 y 8,9 min) |
| Rojos, una mutación por mejora | CP-498 (Decorator sin registro), CP-499 (cierre sin registro), CP-500 (suspender sin antes/después), CP-501 (filtro anulado), CP-507 (script que no compara filas), CP-510 (respaldo nativo visible), CP-511 (servicios en `1fr 1fr`): **los 7 fallan** con su aserción; sin la mutación, pasan |
| Pantalla + SQL | SMTP falso: el envío de recuperación queda «Enviado…», con el servidor caído «Falló…» y la pantalla avisa en castellano; SQL: 0 filas con el código o la contraseña. Devolución de 1 entrada (compra 416): SQL «4 entradas confirmadas → 1 entrada devuelta · reembolso $ 11.000,00» y MontoReembolsado 11.000; **T-215 ✓** (sin caracteres sueltos). **T-217 ✓** (servicios en una columna a 1200×790). Cierre de sesión registrado. Filtro «PLATA»: 7 filas en pantalla = 7 en SQL |
| Resguardo (`BddEventAura_Pruebas`) | Preparar, Respaldar (20 tablas, 77 filas, CHECKSUM), cambio de un nombre de evento, Verificar correcta, Restaurar sin `-Reemplazar` rechazado, con `-Reemplazar` correcta y el nombre original vuelve (SQL). La tabla Auditoría rechaza borrados |

**Mejoras que pasaron** (entran en la próxima muestra cuando se cierre T-220): T-218, T-219, T-215, T-217; T-209 pasa en
función y seguridad, falla solo en el texto visible.

**Observaciones (P3):** LISTO dice que `tools\Resguardo.ps1` es «solo contra una base *_Pruebas», pero el script no lo
limita (acepta cualquier nombre válido). Es correcto para operar; corregir el texto o agregar la guarda.
T-216 sigue abierto (que CP-148 cierre sus ventanas si falla).
