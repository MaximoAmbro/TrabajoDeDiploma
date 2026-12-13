# Sesión B3 (verificación independiente): `muestra-6` sobre `8a1e0e1`, 13/12/2026

**Veredicto: `muestra-6` creado sobre `8a1e0e1`.** Publicados el tag y `JC-pulido`; `JC` avanzó por fast-forward a
`8a1e0e1`; `main` sin tocar. Antecedente: el 12/12 la B3 no etiquetó `c8c86d0` (T-213 y T-214).

| Paso | Resultado |
|---|---|
| Diff `c8c86d0..8a1e0e1` | T-213: CP-148 paga con teclas y clic reales y suma SQL (Confirmada, un pago); no se quitó ninguna aserción. Con el pago roto a propósito (todo pago rechazado) CP-148 falla (`vr9-cp148-rojo.log`). T-214: la semilla no cambia; textos con 52 y CP-497 fija las cifras del guion |
| Cifras del guion, recalculadas con SQL | 52 publicados futuros, 8 categorías, «jazz» 1, «Brisa» 1, Paula Plata 5 %, tope 6, Paula sin entradas de Brisa; 2 × 25.000 × 0,95 = 47.500 + 15 % (7.125) + Hotel 45.000 + Traslado 12.000 = **$ 111.625** |
| Baterías (clon limpio `C:\EA\vb9`) | B1 544/546 (CP-484 y CP-458: un aviso de OneDrive tomó el frente 205 veces; pospuesto). B2 535/546 (T-216: CP-148 colgado con su propio Pago al frente, arrastró 10 casos). **B3 546/546 y B4 546/546, seguidas.** Disco C estable (81,9 → 80,4 GB) |
| Guion completo en pantalla, entrada real + SQL | Paula: Plata 5 %, «52 eventos», filtro, «Brisa» → 1, «jazz» → 1, Campo ×2 + Hospedaje + Traslado = $ 111.625 (pedido 661 en SQL), Compra confirmada al frente, «ya tenés 2», «Llegaste al máximo de 4». Organizador: Brisa 2 vendidas, ingreso válido, «ya ingresó», «otro evento» (SQL: FechaIngreso). Administrador: panel, T-206 (aprobar sin control nativo ni «E»; SQL Publicado), T-207 (auditoría en castellano), RPT-01 y PDF |
| Fuera del guion | Devolución (SQL: reembolso $ 11.000; ver T-215). Oro 7,5 % y tope 6 ($ 159.562,50 cuadra). Cuenta nueva con SMTP falso: alta, reenvío (2.º código), verificada, Inicio Bronce, Mis entradas vacío, suscripción mensual (SQL), recuperación de punta a punta y entrada con la clave nueva; con el servidor caído, aviso claro y sin código nuevo. T-182 con reserva 1 min y sesión 2 min: vuelve sola a la ficha a T0+59 s y cierra a T0+2:00 (`t182-ventanas.txt`). Solicitud de organizador aprobada (SQL: Organizador y local nuevo) |
| `ComprobarDemostracion` | «Problemas: ninguno» en cada rearmado |

**Hallazgos (todos P3, ninguno en la ruta del guion):** T-215 (caracteres sueltos tras una devolución), T-216 (CP-148
intermitente en batería), T-217 (tarjeta de servicio bajo el panel «Tu paquete»).

**No verificado en esta sesión:** el barrido de tildes de todas las ventanas a tamaño mínimo (lo cubren en parte
CP-357 y `PruebasTextosLegibles`) y la solicitud de organizador escrita desde cero (pide el SMS simulado).

**Capturas desde el tag** (`docs/capturas/final/`): las 48 automáticas de `tools/Pantallas/Tomar.ps1 -Auto` más la 49 y la 50 tomadas a mano (la herramienta no encuentra por UI Automation el botón web «Rechazar y devolver»); la 42 con la cuenta de Hernán Vidal (Clásico Rosarino, 4 inscriptos). Las 51 y 52 son al 150 %: las corre JC con `docs/PROCEDIMIENTO-150.md`.
