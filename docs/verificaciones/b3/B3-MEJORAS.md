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
