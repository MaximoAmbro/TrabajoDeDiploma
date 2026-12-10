# T-182 reabierto: evidencia (10/12/2026)

| Archivo | Qué muestra |
|---|---|
| `cp475-rojo.log` | Sin el arreglo, CP-475 falla: la vista ya usada que reaparece sola renueva la sesión (16:26:50 en vez de 16:16:50) |
| `cp474-475-verde.log` | Con el arreglo `323c1dd`: CP-474, CP-475 y CP-413 pasan (4/4) |
| `app-real-corto.log` | Aplicación real (demostración, `RESERVA_MINUTOS=1`, `SESION_INACTIVIDAD_MIN=3`), monitor pasivo sin enviar entrada |

**Aplicación real.** `plata@eventaura.com` → Eventos disponibles → primer evento → Platea → Armar paquete → Seguir sin
seguro → Pago. Última entrada real a las 16:30:39 (el monitor muestra `idleSO=43s` a las 16:31:22). La reserva vence y
la Ficha vuelve sola a las 16:31:42. La sesión se cierra a las **16:33:42** (`idleSO=183s`): 3 minutos después de la
última actividad real, y no a las 16:34:42 (3 minutos después del regreso de la Ficha), que era lo que pasaba antes.
Después se restauraron `RESERVA_MINUTOS=10` y `SESION_INACTIVIDAD_MIN=15`.

**Causa y arreglo.** Windows envía un movimiento de mouse a la ventana que aparece bajo el puntero quieto y Chromium lo
entrega como confiable. Ahora el aviso de actividad de cualquier vista web cuenta solo si `GetLastInputInfo` registró
mouse o teclado reales en los últimos 1,5 s; ese movimiento sintético no lo cambia.
