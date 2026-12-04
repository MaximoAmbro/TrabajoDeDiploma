# Recorrido exploratorio de usuario nuevo, 04/12/2026

Claude Code siguió `docs/GUIA-RECORRIDO-ROLES.md` como alguien que no conoce la aplicación. Se hizo sobre el
ejecutable de `7c51812` (clon limpio, el mismo de las dos baterías de 500/500), abierto con
`tools/IniciarDemostracion.ps1` contra `BddEventAura_Demostracion` en `.\SQLEXPRESS`. Se usaron clics y teclas reales
por UI Automation, con el guardián del escritorio, a 1200 × 760 y escala al 100 %. Duró unos 85 minutos (15:00 a 16:25).

**Cuentas nuevas desde cero:** `juan.recorrido@ejemplo.test`.
1. Se registró a propósito con «juan cruz » y « riggio».
2. Verificó el correo y compró una entrada.
3. Contrató la suscripción mensual.
4. Pidió ser Organizador; el Administrador de la semilla aprobó la solicitud.
5. Ya como Organizador, creó un evento.

**Cuentas de la semilla:**
- **Administrador:** `admin@`, para aprobar la solicitud.
- **Cliente Oro:** `oro@`, porque una cuenta nueva no llega a Oro sin siete compras.

Las capturas están en `docs/verificaciones/auditoria-recorrido-2026-12-04/`. **No se arregló nada.**

## Hallazgos

| # | Prioridad | Rol y pantalla | Pasos | Esperado | Obtenido | Captura | Ticket |
|---|---|---|---|---|---|---|---|
| T-162 | **P2** | Organizador · Administrar evento | Brisa Norte (3 sectores), ventana de 840 × 540: habilitar la preventa, poner la fecha y **Guardar preventa** | Una confirmación a la vista | Se guarda en SQL, pero el aviso aparece arriba, fuera del área visible | `../verificacion-7c51812/q8-tras-guardar.jpg` | T-162 |
| H-04 | **P2** | Cliente · Eventos disponibles | Buscar `zzzz` (0 resultados) | Solo el estado vacío con «Limpiar filtros» | Aparece el botón **Comprar** del catálogo viejo. Al tocarlo, un aviso **verde** dice «Elegí un evento de la lista para ver sus entradas.» (no hay lista) y empuja todo hacia abajo | `e2-busca-nada`, `e3-comprar-sin-eventos` | T-163 |
| H-10 | **P2, decide JC** | Cliente → Organizador · Inicio | Cliente con una entrada pagada y la suscripción activa. Pide ser Organizador y lo aprueban | Seguir viendo sus entradas, o un aviso antes de pedirlo | Por RN-05 (perfil único), el menú de Organizador ya no tiene «Mis entradas» ni «Mi suscripción». La entrada y la suscripción pagadas quedan inaccesibles, y el formulario de solicitud no lo advierte | `e18-org-nuevo-inicio` | T-164 |
| H-11 | **P2** | Organizador nuevo · Agregar evento | Nombre, fecha 01/01/2025 20:00, categoría Teatro, **Registrar** | «La fecha tiene que ser futura» junto al campo | No pasa nada: ni mensaje ni fila en SQL. Con una fecha futura se guarda en Borrador, pero tampoco se ve «Evento guardado como borrador…». Probable causa: `Avisos.Regla` y `Avisos.Informativo` (`frmAgregarEvento.cs:178-189`) muestran el aviso en la parte Windows Forms, tapada por la vista web | `e20-fecha-pasada`, `e21-registrado` | T-165 |
| H-01 | P3 | Cliente nuevo · Crear cuenta | Correo `ana.sin.arroba`, contraseña `abc`, confirmación distinta | Los tres campos marcados | El correo inválido sale con un guion gris y sin marco rojo, y el resumen dice «Revisá los 2 campos marcados» | `e1-alta-malos` | T-166 |
| H-06 | P3 | Cliente · Pago · Solicitud · Agregar evento | Vencimiento 01/24 y código `12`; CUIT corto sin teléfono ni documentación; sin categoría y con fecha pasada | Todos los errores juntos | Se marca uno solo por vez: el código, el CUIT o la categoría | `e6-pago-vencida`, `e11-cuit-corto` | T-166 |
| H-02 | P3 | Cliente · Eventos disponibles | Buscar `raíces`, `raices` y `RAICES` | Los tres encuentran «Raíces: ballet contemporáneo» | Solo `raíces` lo encuentra: la búsqueda distingue tildes | — (salida UIA en el registro) | T-167 |
| H-03 | P3 | Cliente · Eventos disponibles | Buscar un texto sin resultados | Que la sugerencia hable de la búsqueda | «Probá otra categoría, ciudad o rango de fechas.», y los chips desaparecen salvo «Todas» | `e2-busca-nada` | T-167 |
| H-05 | P3 | Cliente · Pago | Pagar con la tarjeta terminada en 0000 | Un mensaje coherente con el cupo | «Se liberaron las entradas. Podés reintentar antes de que venza la reserva.», y el reloj «Reserva: 06:29» sigue corriendo, aunque SQL ya liberó el cupo (`CantidadReservada` = 0). Reintentar funcionó | `e6-pago-rechazado` | T-168 |
| H-07 | P3 | Cliente · Compra confirmada y Mis entradas | Terminar una compra y abrir Mis entradas | Evento, sector y QR de cada entrada | La confirmación lista «Entrada 1», sin sector. Mis entradas muestra el código en texto (`EA-12180B…`) pero no el QR ni un acceso al PDF, y un «devuelto $ 0,00» en una compra sin devolución | `e7-confirmada`, `e8-mis-entradas` | T-169 |
| H-08 | P3 | Cliente · Solicitar ser Organizador | Responsable `juan  cruz riggio` | «Juan Cruz Riggio», como el nombre de la cuenta (T-161) | SQL guarda `juan  cruz riggio` tal cual. El campo no se completa con el nombre de la cuenta | `e13-enviada` | T-170 |
| H-09 | P3 | Administrador · Solicitudes de Organizador | Motivo y **Aprobar y crear local** | Confirmación visible, y la lista dice qué se aprobó | «Solicitud aprobada y local creado.» sale en letra chica y gris al pie, y la selección salta a otra solicitud. Sin motivo, el aviso «Escribí el motivo de la aprobación.» tampoco se destaca | `e16-aprobada` | T-171 |
| H-12 | P3 | Administrador · Auditoría | Abrir el registro después del recorrido | Acciones en castellano y cuentas en «Correo» | «Código emitido: TelefonoOrg» y «Código emitido: Verificacion» (sin tilde, nombre interno); «Qué se modificó: SolicitudOrganizador»; un teléfono en la columna «Correo». El pago rechazado no figura | `e17-auditoria` | T-172 |
| H-13 | P3 | Varias | Comparar la barra de título con el título de la pantalla | El mismo nombre | «Registrar evento» / «Agregar evento»; «Solicitar perfil de Organizador» / «Solicitá ser Organizador»; «Solicitudes de Organizador» / «Revisión de solicitudes»; «Ficha del evento» y «Armar paquete» / «Eventos disponibles» | `e20-fecha-pasada`, `e11-cuit-corto` | T-171 |
| H-14 | P3 | Cliente y Organizador · Inicio y listados | Mirar los estados vacíos | Una acción principal clara | Inicio del cliente: «Ver eventos» y «Explorar eventos» llevan al mismo lugar. Inicio del Organizador nuevo: no ofrece «Crear evento», solo «Mis locales». «Eventos del local» vacío: «Agregar evento» dos veces y dos botones deshabilitados | `e18-org-nuevo-inicio`, `e19-eventos-vacio` | T-173 |
| H-15 | P3 | Cliente · Mis entradas y Mi suscripción | Abrir la pantalla | Un solo indicador de foco | El pedido y el plan elegido tienen dos marcos a la vez (el del foco y el de selección). En la suscripción, el círculo de la opción queda pegado al texto («◉Mensual») | `e8-mis-entradas`, `e8-suscripcion` | T-173 |

## Lo que anduvo bien

- **Alta de cuenta:**
  - los cinco campos vacíos se marcan con su mensaje;
  - un correo ya usado no lo revela, porque pide el código igual;
  - el código de la bandeja simulada confirma la cuenta;
  - el nombre queda «Juan Cruz Riggio».
- **Compra completa:**
  - la tarjeta 0000 se rechaza y no crea una compra confirmada; después, la de prueba confirma;
  - los importes coinciden con SQL: $ 11.000 + 15 % = $ 12.650.
- **Suscripción:** Esc cierra solo el cuadro, y al confirmar queda «Plan Mensual activo · Vence el 04/01/2027».
- **Solicitud de Organizador:**
  - un CUIT inválido se rechaza con su mensaje;
  - el teléfono se verifica con el SMS simulado;
  - el adjunto queda validado;
  - la solicitud se envía.
- **Administrador:**
  - aprobar sin motivo se rechaza;
  - con motivo, la cuenta pasa a Organizador con su local;
  - la auditoría registra cada acción del recorrido.
- **Cliente Oro:** «Oro · 7,5 % de descuento». El armador aplica el 7,5 % solo a las entradas: $ 19.679 y «Ahorrás $ 1.387,50».
- **Textos:** no apareció ningún «?» ni tilde rota en las pantallas recorridas.

## No recorrido, por tiempo

No se da por correcto:
- **Cliente:**
  - la sesión que vence a los 15 minutos;
  - Tab y Esc en todas las pantallas;
  - el ordenamiento y los filtros combinados (verificados el 03/12);
  - la lista de espera, la devolución, el PDF y el QR leído;
  - cambiar la contraseña.
- **Organizador nuevo:**
  - portada, sectores y publicación del evento creado;
  - revisión del Administrador;
  - control de ingreso con su propio evento;
  - reportes y listas de espera.
- **Administrador:** reportes globales y PDF, eventos en revisión, crear administrador y rechazo con motivo.
- **Cliente Oro:** historial largo, tope de 6 (verificado el 03/12), preventa y devolución con seguro.
- **Todos:** redimensionado. «Mi cuenta» no se agranda (T-133, ya abierto).

## Para la próxima tanda de Codex, en orden

1. **T-162 (P2):** el aviso de la preventa a la vista, y CP-437 con tres sectores. **Frena `muestra-4`.**
2. **T-165 (P2):** errores y confirmaciones visibles en Agregar evento: la fecha pasada y «guardado como borrador».
   Revisar las demás pantallas web que todavía llaman a `Avisos.*` sobre el formulario.
3. **T-163 (P2):** que no aparezca «Comprar» ni el aviso verde con el catálogo vacío.
4. **T-164 (P2, decide JC):** antes de pedir el perfil de Organizador, avisar qué pasa con las entradas y la
   suscripción, o dejarle acceso de lectura a «Mis entradas».
5. **P3:**
   - T-166, validación completa de una vez;
   - T-167, búsqueda sin tildes;
   - T-168, mensaje del pago rechazado;
   - T-169, QR en Mis entradas;
   - T-170, normalizar al responsable;
   - T-171, confirmaciones y títulos;
   - T-172, textos de auditoría;
   - T-173, estados vacíos y foco doble.
