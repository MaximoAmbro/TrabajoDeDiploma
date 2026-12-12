# Sesión B3 (verificación independiente) sobre `c8c86d0`, 12/12/2026, 03:50 a 04:45

**Veredicto: no se etiqueta `muestra-6`.** Falta el requisito de dos baterías al 100 %. Ver T-213 y T-214 en `docs/TICKETS.md`.

| Paso | Resultado |
|---|---|
| Diff `muestra-5..c8c86d0` | Coincide con TICKETS y CAMBIOS. T-202, T-203 y T-204 son cambios de arnés que no aflojan la exigencia. CP-203 y la fila de CP-426 cambiaron por la decisión de JC (T-201). No se borraron otras aserciones. No hay secretos, correos reales ni nombres de equipo nuevos en lo versionado (el `DESKTOP-…` de los App.config ya estaba en `muestra-5`) |
| Baterías (`bateria1-4.log`) | 544/545 cuatro veces: falla solo CP-148, «Primer plano ajeno» (T-213). Disco C: 60,4 GB → 59,5 GB y estable después (T-212 funciona) |
| Rojos (`rojo1.log`, `rojo2.log`, `cp357-rojo2.log`) | Fallan sin su arreglo: CP-475 a CP-478, CP-480 a CP-483, CP-485, CP-488, CP-491 a CP-496, y CP-357 con el orden de Tab roto (el primer intento no corrió porque la CSP bloquea scripts en línea; con un .js externo, falla con «Tab repitió un elemento del documento»). Pasan sin su arreglo: CP-484 (es un caso positivo; también pasaba antes de T-200), CP-487 (restricción única previa) y CP-486 (con T-205 presente la unicidad la garantiza la misma restricción; sin T-201 y sin T-205 también pasa) |
| Pantalla, entrada real y SQL | Compra de Paula (Brisa Norte, VIP, Plata 5 %): pedido 661, $ 65.550, igual en SQL; «Compra confirmada» al frente; Enter con el foco en «Volver a eventos» no abre el Explorador (T-211). T-205 con SMTP falso: caído → aviso claro, app viva, cuenta sin código; reintento → una sola cuenta, código por correo, verificada; alta repetida con la cuenta verificada → «Ya existe una cuenta con ese correo.», sin correo ni código nuevo |
| `ComprobarDemostracion` (vía lanzador) | «Problemas: ninguno»; 52 eventos futuros, 6 ciudades, 60 portadas. Las 42 fotos tienen crédito en `CREDITOS-IMAGENES.md` |

**Sin verificar en esta sesión** (quedan para la próxima B): T-206, T-207, T-182 con temporizadores cortos,
recuperación de contraseña de punta a punta y reenvío con SMTP, devolución por pantalla, Cliente Oro, barrido de tildes,
los cuatro perfiles con cuenta nueva y el guion completo.
