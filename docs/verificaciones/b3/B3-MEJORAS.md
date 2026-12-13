# B3 sobre `JC-mejoras` (8eb91f7, código 043874e), 13/12/2026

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
