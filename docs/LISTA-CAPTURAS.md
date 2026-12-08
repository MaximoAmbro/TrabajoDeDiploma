# Lista de capturas del documento

> **08/12: las 50 del 100 % y las N1 a N8 están rehechas desde `muestra-5`** (`4179419`), en `docs/capturas/final/`,
> con la base de capturas rearmada ese día. `registro.txt` tiene el hash de cada una. Faltan solo las 2 del 150 %, que
> toma JC (`docs/PROCEDIMIENTO-150.md`, paso 4). La barra de título dice «· Demostración» (T-174, decidido).
>
> `tools/Pantallas/Pasos.ps1` se puso al día con la interfaz web en el commit que sigue al tag: el del tag es el de
> `muestra-2`. `Tomar.ps1 -Desde N` retoma dentro de un perfil.
>
> **Para mirar al pegarlas (08/12):**
> - La 10 busca «Rosarino» para que se vea el agotado.
> - La 22 es solo el diálogo de devolución.
> - **La 42 sale vacía:** las listas de espera son de Clásico Rosarino, que es de Hernán Vidal y no del Organizador de
>   la demostración. **Decidido por JC el 08/12:** se rehace con `hernan.vidal@demo.eventaura.example`, sin tocar la
>   semilla. Queda pendiente para la pasada de `muestra-6`.
> - La 49 muestra el aviso en verde tapando el título (T-187).
> - La 46 tiene los ojos vacíos (T-84).

Claude Code, 29/11/2026. Son las 52 capturas que necesita el documento, en el orden en que se toman:
**50 al 100 % y 2 al 150 %.** Salen de las figuras P1 a P28 y 1 a 4 de `docs/LISTA-PARA-MAXIMO.md`.

**Se toman solo con el código congelado,** una vez y en una sola pasada. Una captura tomada antes
puede no coincidir con lo que se entrega.

## Antes de empezar

1. Compilá el commit congelado en `%TEMP%\eaclon` (clon limpio) y comprobá que el ejecutable sea
   más nuevo que el último commit de código.
2. Rearmá la base el mismo día: `tools\RearmarDemostracion.ps1`.
3. Pantalla a 1920 × 1080 y Windows al 100 %. Las dos últimas, al 150 %, **con JC presente**.
4. Nadie usa el escritorio: las capturas copian lo que se ve.
5. Datos inventados en toda la sesión. Ninguna captura muestra un correo real.

## Cómo se toman

```powershell
powershell -ExecutionPolicy Bypass -File tools\Pantallas\Tomar.ps1 -Destino docs\capturas\final
```

- El script abre la aplicación en una ventana de 1200 × 760, una vez por rol. Toca el menú por su cuenta
  y se detiene cuando un paso dice `pausa:`, para que hagas lo que indica. Con **Enter** guarda.
- Las dos al 150 % se piden aparte: `-Escala 150`.
- Los recortes de detalle (P6.1, P7.2…) **no son otra captura**: los hace `tools\Pantallas\Recortar.ps1`
  a partir de la captura completa. Sus coordenadas son de la interfaz vieja: hay que medirlas de nuevo.
- Al terminar escribe `registro.txt` en el destino, con el hash, la escala y la hora de cada una.
- Si una sale mal, `-Solo 14` la repite.

**Cuentas:** Paula (`plata@eventaura.com`), `organizador@eventaura.com` y el Administrador de la semilla. El
script pide las contraseñas (las de `BaseDatos/02-semilla.sql`) y no las guarda.

**Orden:** sin sesión → Cliente → Organizador → Administrador → 150 %. Las que dejan datos (compra,
devolución, suscripción, ingreso, solicitud, evento nuevo) van después de las que necesitan la base intacta.

| # | Archivo | Rol | Pantalla | Estado | Escala | Figura del documento |
|---|---|---|---|---|---|---|
| 01 | `bienvenida.png` | Sin sesión | Bienvenida | Recién abierta | 100 % | P1 |
| 02 | `acceso.png` | Sin sesión | Acceso | Campos vacíos | 100 % | P5, p. 47 |
| 03 | `alta-datos.png` | Sin sesión | Crear cuenta | Contraseña escrita, con la fortaleza a la vista | 100 % | P2, p. 48 |
| 04 | `alta-codigo.png` | Sin sesión | Crear cuenta | Paso del código | 100 % | P2 |
| 05 | `recuperar-correo.png` | Sin sesión | Recuperar contraseña | Pedido del código | 100 % | P4 |
| 06 | `recuperar-nueva.png` | Sin sesión | Recuperar contraseña | Código y contraseña nueva | 100 % | P4 |
| 07 | `cliente-inicio.png` | Cliente | Inicio | Paula, nivel Plata | 100 % | P5 |
| 08 | `catalogo.png` | Cliente | Eventos disponibles | Sin filtros | 100 % | P6, P6.1, Figura 1 |
| 09 | `catalogo-filtrado.png` | Cliente | Eventos disponibles | Filtrado por categoría | 100 % | P6 |
| 10 | `catalogo-agotado.png` | Cliente | Eventos disponibles | Al final, con el agotado a la vista | 100 % | P6 |
| 11 | `ficha.png` | Cliente | Ficha del evento | Duki en Rosario, sin sector elegido | 100 % | P7, P7.1 |
| 12 | `ficha-sector.png` | Cliente | Ficha del evento | Sector elegido en el mapa | 100 % | P7.2 |
| 13 | `armador.png` | Cliente | Armado del paquete | Sin entradas | 100 % | P8, P8.1 |
| 14 | `armador-paquete.png` | Cliente | Armado del paquete | 2 entradas Campo y hospedaje, como el ejemplo de la p. 54 | 100 % | Figura 2 |
| 15 | `armador-resumen.png` | Cliente | Armado del paquete | Resumen con el descuento Plata | 100 % | P8.2, Figura 3 |
| 16 | `armador-seguro.png` | Cliente | Armado del paquete | Aviso de que no lleva seguro | 100 % | P8 |
| 17 | `pago.png` | Cliente | Pago | Vacío, con la cuenta regresiva de la reserva | 100 % | P9, Figura 4a |
| 18 | `pago-cargado.png` | Cliente | Pago | Tarjeta de prueba cargada | 100 % | Figura 4a |
| 19 | `confirmada.png` | Cliente | Compra confirmada | Recibo y entradas | 100 % | P10, Figura 4b |
| 20 | `ticket-pdf.png` | Cliente | Ticket PDF | Primera página, con el QR | 100 % | Figura 4b |
| 21 | `mis-entradas.png` | Cliente | Mis entradas | Con la compra nueva arriba | 100 % | P11, P11.1, P11.2 |
| 22 | `devolver.png` | Cliente | Mis entradas | Diálogo de devolución | 100 % | P11 |
| 23 | `devuelta.png` | Cliente | Mis entradas | Entrada reembolsada | 100 % | P11 |
| 24 | `suscripcion.png` | Cliente | Mi suscripción | Sin suscripción | 100 % | P12, P12.1 |
| 25 | `suscripcion-confirmar.png` | Cliente | Mi suscripción | Diálogo de contratación | 100 % | P12 |
| 26 | `suscripcion-activa.png` | Cliente | Mi suscripción | Contratada | 100 % | P12 |
| 27 | `lista-espera-cliente.png` | Cliente | Armado del paquete | Evento agotado, anotado en la lista | 100 % | P8 |
| 28 | `solicitud.png` | Cliente | Solicitar ser Organizador | Datos del responsable | 100 % | P13, P13.1, P13.2 |
| 29 | `solicitud-local.png` | Cliente | Solicitar ser Organizador | Local y envío | 100 % | P13.3 a P13.5 |
| 30 | `cambiar-clave.png` | Cliente | Cambiar contraseña | Contraseña nueva escrita, con la fortaleza | 100 % | P3 |
| 31 | `sin-verificar.png` | Cliente | Armado del paquete | Cuenta sin verificar: aviso de RN-43 y Verificar correo | 100 % | P14 |
| 32 | `organizador-inicio.png` | Organizador | Inicio | Con eventos e ingresos del día | 100 % | P14, P14.1, P14.2 |
| 33 | `mis-locales.png` | Organizador | Mis locales | Primer local elegido | 100 % | P15, P15.1, P15.2 |
| 34 | `registrar-local.png` | Organizador | Registrar local | Vacío | 100 % | P16 |
| 35 | `eventos-local.png` | Organizador | Eventos del local | Con Publicado y Borrador | 100 % | P17, P17.1 |
| 36 | `agregar-evento.png` | Organizador | Agregar evento | Datos cargados | 100 % | P18 |
| 37 | `administrar-evento.png` | Organizador | Administrar evento | Preventa y sectores | 100 % | P19, P19.1, P19.2 |
| 38 | `agregar-sector.png` | Organizador | Agregar sector | Datos cargados | 100 % | P20 |
| 39 | `ingreso-valido.png` | Organizador | Control de ingreso | EA-HOY-1-02: ingreso válido | 100 % | P21 |
| 40 | `ingreso-repetido.png` | Organizador | Control de ingreso | EA-HOY-1-02 otra vez: ya ingresó | 100 % | P21 |
| 41 | `ingreso-otro.png` | Organizador | Control de ingreso | EA-HOY-2-02: es de otro evento | 100 % | P21.1 |
| 42 | `listas-espera.png` | Organizador | Listas de espera | Clásico Rosarino | 100 % | P22, P22.1 |
| 43 | `reportes.png` | Organizador | Reportes | RPT-01 generado | 100 % | P24.1 a P24.5 |
| 44 | `admin-inicio.png` | Administrador | Panel de plataforma | Indicadores | 100 % | P23, P23.1 a P23.4 |
| 45 | `reportes-globales.png` | Administrador | Reportes globales | RPT-01 generado | 100 % | P24 |
| 46 | `crear-administrador.png` | Administrador | Crear administrador | Vacío | 100 % | P25 |
| 47 | `solicitudes.png` | Administrador | Solicitudes | Una pendiente con el documento | 100 % | P26, P26.1 a P26.3 |
| 48 | `revision.png` | Administrador | Eventos en revisión | Ciclo de cantautoras del río | 100 % | P27, P27.1 |
| 49 | `revision-motivo.png` | Administrador | Eventos en revisión | Rechazo sin motivo: aviso | 100 % | P27 |
| 50 | `auditoria.png` | Administrador | Registro de auditoría | Filtrada por acción | 100 % | P28, P28.1, P28.2 |
| 51 | `armador-150.png` | Cliente | Armado del paquete | Paquete máximo | 150 % | p. 37 |
| 52 | `resumen-150.png` | Cliente | Armado del paquete | Final del resumen y Continuar | 150 % | p. 37 |

## Por qué 52

El plan decía «unas 52». El anexo «Pantallas del sistema» tiene 28 pantallas, con sus recortes, y
el instructivo suma cuatro figuras. Acá se agrega un estado por regla que el lector tiene que ver
(el aviso del seguro, el ingreso repetido, el rechazo sin motivo). La correspondencia con cada figura se
revisa al pegarlas: los números P de la lista de Máximo pueden correrse.

**Definitivas, sobre `muestra-2` (`7cc5c99`), 01/12, 02:39 a 02:47:** las **50 del 100 %**, en una sola corrida, en `docs/capturas/final/`. Claude Code las miró una por
una: ninguna muestra otra ventana, la barra de tareas ni un aviso ajeno. Si cambia el código, se vuelven a tomar con los comandos de abajo. Las 2 del 150 % las hace JC: `docs/PROCEDIMIENTO-150.md`.

```powershell
$env:EA_CLON = 'C:\ruta\al\clon\limpio\compilado'
powershell -ExecutionPolicy Bypass -File tools\RearmarDemostracion.ps1 -Base BddEventAura_Capturas_Demostracion
powershell -ExecutionPolicy Bypass -File tools\Pantallas\Tomar.ps1 -Auto -Base BddEventAura_Capturas_Demostracion
```

- **`-Auto` hace solo los pasos «pausa:»** (`Pasos.ps1`), unos 10 minutos. No toques nada mientras corre: se niega a guardar si
  adelante hay otra ventana. Sin `-Auto` se detiene como antes (ese modo no se corrió). `-Rol Cliente` hace un solo perfil.
- La base se rearma **una vez, antes de empezar**, y nunca entre perfiles: la captura 31 usa la cuenta que crea la 4.
- El ticket (20) lo dibuja `Ticket.py` desde el PDF, sin abrir un lector. Necesita pymupdf.
- Una primera pasada completa, a las 02:23, se descartó: la comprobación de la superficie tardaba y el aviso de la 49 se borraba antes de la captura. Se aceleró la guarda.

**Para mirar al pegarlas:**
- 14 a 16 muestran la página abajo, para que se vea el hospedaje; la 15 no volvió al principio. La 17 agrega el seguro, para poder devolver en la 22.
- 27: se llega desde la ficha, por «Ver lista de espera».
- 35: la semilla no tiene eventos en Borrador; se ven solo publicados.
- 36: la fecha es la que propone la pantalla.
- 29: sin CBU. 30: solo la contraseña nueva, sin repetirla. 46: ojos vacíos (T-84). Títulos cortados en varias (T-83). 32 y 44: el nombre aparece dos veces en el encabezado (T-89).
- 12: barra horizontal en la ficha; 23 y 49: restos de dibujo (T-116, fuera del congelamiento).
