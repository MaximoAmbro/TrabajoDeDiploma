# Guion de la presentación

**Para Máximo, que presenta solo** (JC viaja). Sirve aunque no hayas escrito cada parte: dice qué mostrar, en qué
orden, qué decir, qué no tocar y qué hacer si algo falla. Las respuestas a las preguntas del jurado están en
`docs/PREGUNTAS-DE-DEFENSA.md`; leelas antes.

**Versión para presentar: tag `muestra-10`** (código `d97b1bf`: 572 de 572 pruebas en dos corridas seguidas y
verificación independiente B3, 14/12; respaldo: `muestra-9`). Clonala como dice `docs/GUIA-PRUEBA-MAXIMO.md`,
punto 1. Los pasos de la sección 3 se ensayaron en pantalla el 06/12 y el 08/12, y la B3 los repitió sobre `muestra-8`
el 13/12 contrastando cada cifra con SQL. El total del armador ($ 111.625) se recalculó con SQL sobre la base de
demostración el 14/12 (`docs/verificaciones/final/armador-sql.log`).

> **No sabemos cuánto dura la exposición.** El guion está armado para **20 minutos más preguntas**. Si te dan 15,
> sacá lo marcado «recortable». Si te dan 30, sumá lo de «Si sobra tiempo».

---

## 1. Antes de empezar: la mañana de la defensa

**Presentá desde tu notebook**, con el repositorio clonado del tag (`docs/GUIA-PRUEBA-MAXIMO.md`, punto 1). Una PC
del aula sin Visual Studio ni SQL Server no puede compilar ni armar la base.

| # | Qué hacés | Qué tiene que pasar |
|---|---|---|
| 1 | Cerrá todo lo que no sea EventAura. Desactivá las notificaciones de Windows (Asistente de concentración) | Nada aparece encima de la demostración |
| 2 | En la carpeta del clon: `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -Servidor '<tu instancia>'` | Imprime «Problemas: ninguno», 52 eventos en el catálogo y la tabla de cuentas, y abre la aplicación |
| 3 | Mirá la barra de título | Termina en **«· Demostración»**. Si dice «· Trabajo», cerrala y repetí el paso 2 |
| 4 | Hacé el recorrido de la sección 3 **una vez completo**, de punta a punta | Todo responde. Anotá cualquier sorpresa |
| 5 | Cerrá la aplicación y **repetí el paso 2** | La base vuelve a estar limpia, sin la compra del ensayo |
| 6 | Dejá abierta la carpeta `%LOCALAPPDATA%\EventAura\BandejaSimulada` en el Explorador, minimizada | Ahí están los códigos de verificación si alguien pide crear una cuenta en vivo |
| 7 | Tené a mano, abiertos y minimizados, el plan B: el video y la carpeta de capturas (sección 5) | Podés pasar a ellos en 5 segundos |

### Checklist de la PC de la presentación (correo real)

1. **Internet:** la PC abre `https://mail.google.com`. Si no hay internet, el plan B es el correo simulado (punto 6).
2. **Lanzador:** `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -Servidor '<tu instancia>' -CorreoReal -Remitente '<cuenta de Gmail de EventAura>'`.
3. **Contraseña de aplicación:** la escribís cuando la orden la pide; no se ve ni se guarda.
4. **Modo real:** la orden dice «Gmail aceptó la cuenta» y «Modo de correo: REAL».
5. **Prueba propia antes de empezar:** creá una cuenta con tu correo y confirmá que el código llega (mirá también
   correo no deseado). Después cerrá y repetí la orden para dejar la base limpia.
6. **Plan B:** si el correo no llega o no hay internet, cerrá y abrí con `-Simulado`; el código queda en
   `%LOCALAPPDATA%\EventAura\BandejaSimulada` (punto 6 de la tabla de arriba).

**Tiene que ser el mismo día.** El control de ingreso usa dos eventos que empiezan media hora y hora y media antes
de armar la base, y el ingreso cierra 12 horas después del inicio. Si armás la base a las 8, sirve hasta la noche.

**Cuentas** (también las imprime la orden):

| Perfil | Mail | Contraseña |
|---|---|---|
| Cliente Plata (Paula) | `plata@eventaura.com` | `Cliente123` |
| Cliente Oro | `oro@eventaura.com` | `Cliente123` |
| Organizador | `organizador@eventaura.com` | `Cliente123` |
| Administrador (Ana) | `admin@eventaura.com` | `Admin1234` |

**Tarjeta de prueba:** `Paula Plata` · `4111 1111 1111 1111` · `12/29` · `123`. La misma terminada en `0000` se rechaza.

## 2. Estructura y tiempos

| Parte | Min. | Qué | Material |
|---|---|---|---|
| 1. El problema y la propuesta | 2 | Comprar una entrada y, aparte, el hotel, el traslado y el VIP. EventAura lo arma en una sola operación | Pantalla de bienvenida de la aplicación |
| 2. Cómo está construido | 3 | Cuatro capas; Windows Forms con vistas web; SQL Server; las reglas en una tabla de parámetros | Diagrama de capas del documento |
| 3. Demostración en vivo | 10 | Cliente, Organizador, Administrador (sección 3) | La aplicación |
| 4. Cómo se aseguró la calidad | 3 | 572 pruebas, dos corridas seguidas; trazabilidad; mutación; concurrencia | `docs/MATRIZ-TRAZABILIDAD.md`, resumen |
| 5. Límites y trabajo futuro | 2 | Lo que no está y por qué; butacas numeradas | `docs/TICKETS.md` |
| Preguntas | — | | `docs/PREGUNTAS-DE-DEFENSA.md` |

### Qué decir en las partes 1, 2, 4 y 5

**1. El problema.** «Quien va a un espectáculo en Rosario compra la entrada en un lado, el hotel en otro y el traslado
en otro. EventAura vende entradas y arma el paquete completo en una sola compra, con el total a la vista antes de pagar.
Tiene tres perfiles: el cliente que compra, el organizador que publica sus eventos y controla el ingreso, y el
administrador de la plataforma.»

**2. Cómo está construido.**
- «Son cuatro capas. La interfaz nunca toca la base: le pide todo a la capa de negocio, que es la única que conoce
  las reglas, y la de datos es la única que escribe SQL, siempre con parámetros.»
- «Varias pantallas son páginas web locales dentro de la aplicación, con WebView2, el motor de Edge. Lo elegimos para
  poder hacer el armador del paquete sin dibujar cada control a mano. Si la PC no tiene WebView2, cada pantalla usa
  su versión en Windows Forms.»
- «Los números de las reglas, como el 15 % de cargo, los 10 minutos de reserva o el tope de 6 entradas, están en una
  tabla de la base, no en el código.»

**4. Calidad.**
- «Hay 572 pruebas automáticas contra SQL Server. Muchas abren las pantallas reales. Las corrimos dos veces seguidas
  desde una copia limpia, y pasaron todas.»
- «Cada regla de negocio está ligada a sus casos en una matriz. De 53 reglas, 51 tienen pruebas; las dos que no las
  tienen son de formato y de cálculo derivado, y lo decimos.»
- «Para saber si las pruebas detectan errores, rompimos a propósito 77 defensas de seguridad: detectaron 73.»
- «Lo que pasa cuando dos personas hacen lo mismo a la vez está probado: dos compradores por la última entrada, diez
  puertas escaneando el mismo QR, dos ventanas del mismo cliente pasando el tope.»

**5. Límites.**
- «El pago, los correos y los SMS son simulados.»
- «Hoy se compra por sector, no por butaca: las butacas numeradas están diseñadas y estimadas, pero no construidas.»
- «Los anexos de permisos y de idiomas no están hechos.»
- «Los defectos conocidos están listados con su prioridad.» Mostrá `docs/TICKETS.md` si preguntan.

## 3. La demostración en vivo (10 minutos)

Cada fila dice con qué cuenta, qué tocás y qué decís. **Antes de tocar, esperá a que la pantalla termine de
cambiar**: las vistas web tardan menos de un segundo, pero si tocás durante la transición el clic se pierde.

### Cliente (5 minutos): `plata@eventaura.com`

| Min. | Qué hacés | Qué decís |
|---|---|---|
| 0:00 | **Iniciar sesión**, escribí la cuenta de Paula, Enter | «Paula es una clienta Plata.» |
| 0:30 | **Inicio:** señalá el nivel y el descuento | «El nivel sale de sus compras de los últimos 12 meses: Plata tiene 5 % sobre las entradas.» |
| 1:00 | **Eventos disponibles.** Mostrá un filtro de categoría; después escribí `Brisa`, **Buscar**, **Ver entradas** en «Brisa Norte en Rosario» | «Solo aparecen los eventos publicados y futuros: 52, en ocho categorías.» |
| 1:45 | **Ficha:** tocá la zona **Campo** del mapa; **Armar paquete** | «El mapa es orientativo: muestra cada sector y cuántas entradas quedan.» |
| 2:15 | Campo ya viene con **1**: tocá **+** para tener **2**. Bajá a **Servicios y seguro** y activá **Hospedaje** y **Traslado**. El total queda en **$ 111.625** (2 × $ 25.000 − 5 % = $ 47.500; + $ 45.000 + $ 12.000; + 15 % de cargo sobre $ 47.500 = $ 7.125) | «El total cambia a la vista. El descuento es solo sobre las entradas; el cargo por servicio, 15 % de las entradas.» |
| 3:00 | **Continuar al pago**, **Seguir sin seguro**. Tarjeta de prueba, **Pagar** | «Las entradas quedan reservadas 10 minutos. No guardamos la tarjeta: solo los últimos 4 dígitos y un token.» |
| 3:45 | **Compra confirmada:** el pedido `EA-…` y «Tarjeta terminada en 1111». **No toques «Abrir carpeta»**: abre el Explorador encima | «Cada entrada tiene su QR en un PDF, y también se ve en **Mis entradas**, con **Ver QR**.» |
| 4:15 | **Volver a eventos**, de nuevo **Brisa Norte**, **Campo**, **Armar paquete** y tocá **+** hasta que se apague: frena en **4** | Señalá «Podés comprar hasta 6 entradas por evento; ya tenés 2» y «Llegaste al máximo de 4»: «Un cliente no puede tener más de 6 entradas por evento, contando las que ya compró.» |

### Organizador (2 minutos): **Cerrar sesión** y `organizador@eventaura.com`

| Min. | Qué hacés | Qué decís |
|---|---|---|
| 5:00 | **Control de ingreso:** elegí **Peña de los viernes**, escribí `EA-HOY-1-02`, Enter. Repetí el mismo código | «Ingreso válido. Bienvenido.» y después «La entrada ya ingresó el…»: «Un QR sirve una vez. Lo probamos con diez puertas a la vez: entra una sola.» |
| 6:00 | Elegí **Cumbia en el andén** y escribí `EA-HOY-1-04`, que es de la Peña | «La entrada corresponde a otro evento.»: «Cada entrada vale solo para su evento, y cada organizador controla solo los de sus locales.» |

### Administrador (3 minutos): **Cerrar sesión** y `admin@eventaura.com`

| Min. | Qué hacés | Qué decís |
|---|---|---|
| 7:00 | **Panel de plataforma**: el gráfico «Ventas por evento» | «Ana opera la plataforma: no vende y no es dueña de ningún local. Ve las ventas de todos los organizadores.» |
| 7:30 | **Eventos en revisión:** **Ciclo de cantautoras del río**, **Aprobar y publicar** | «El primer evento de un organizador nuevo pasa por revisión; después publica directo.» |
| 8:30 | **Registro de auditoría:** buscá la aprobación recién hecha | «Quedan registrados el inicio de sesión, las compras, el ingreso y la gestión de eventos, con quién, cuándo y el resultado.» |
| 9:15 | **Reportes globales**, RPT-01, **Generar**, **Exportar PDF**. Sale «El reporte se guardó en tu carpeta de documentos.» | «Hay cinco reportes. El organizador ve solo los de sus locales.» |
| 10:00 | Fin | — |

**Recortable si te dan 15 minutos:** el tope (4:15) y el reporte (9:15).

**Si sobra tiempo** (todo ensayado el 06/12):
- la lista de espera de **Clásico Rosarino**, que está agotado (**Ver entradas**, **Ver lista de espera**, **Anotarme
  en la lista de espera**): «Te anotaste…» y, al volver, «Ya estás en la lista de espera»;
- el pago rechazado con la tarjeta terminada en `0000`: «Pago rechazado… Cupo liberado. Podés reintentar si queda
  cupo.», y con la `1111` el pago se aprueba;
- **Mis entradas**, **Ver QR**: el QR de cada entrada;
- el aviso antes de pedir el perfil de Organizador (**Solicitar ser Organizador**): sin marcar «Entiendo y quiero
  continuar», no deja enviar;
- `oro@eventaura.com`: «Oro · 7,5 %», con el ahorro a la vista en el armador.

**RPT-05 (demanda insatisfecha):** arranca con todo el historial (T-181): elegilo y **Generar**, sin tocar las fechas.
Aparece Clásico Rosarino, agotado, con sus inscriptos en lista de espera.

**Lista de espera con aviso** (T-176): con el Organizador de Clásico Rosarino (`hernan.vidal@demo.eventaura.example`)
agregá un sector; al entrar un cliente anotado, Inicio muestra «Hay lugares disponibles en Clásico Rosarino…» hasta
que toca **Cerrar aviso**. Hacelo **después** de mostrar RPT-05: con cupo nuevo, Clásico deja de figurar como agotado.

### Parte opcional, al final: «Auditoría y Resguardo» (1 a 2 minutos)

**Opcional.** Va al final, después de 9:15 y de lo anterior, solo si sobra tiempo; si no, se salta sin perder nada.
Está incluida en `muestra-10`. **Antes de la defensa, una sola vez**, en una terminal en la carpeta del repositorio:
`powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Preparar` (crea `C:\EventAura-Resguardos`).
Si tu SQL Server no es `.\SQLEXPRESS`, agregá `-Servidor '<instancia>'` a cada orden.

| Min. | Qué hacés | Qué decís | Contraste con SQL (CP-516 y CP-514) |
|---|---|---|---|
| +0:00 | **Registro de auditoría**: en **Acción** elegí «Gestión de eventos: aprobar primer evento», **Buscar** | Una fila: **Ana Administradora**, con su correo debajo; «Evento: Ciclo de cantautoras del río»; «Estado: En revisión → Estado: Publicado». «Cada cambio guarda quién, cuándo, qué se modificó y cómo estaba antes y después.» | `SELECT ValorAnterior, ValorNuevo FROM Auditoria WHERE Accion = 'Gestión de eventos: aprobar primer evento'`: **1** fila, «Estado: En revisión» y «Estado: Publicado». La semilla arranca con **0** movimientos: todo lo que se ve lo hizo la demostración |
| +0:30 | **Acción: Todas**; en **Usuario** escribí `plata` y Enter | Aparece **Paula Plata** por su nombre: su inicio de sesión, su compra y su cierre de sesión. «Se puede buscar por persona, por correo o por nombre.» | `SELECT COUNT(*) FROM Auditoria WHERE UsuarioMail LIKE '%plata%'` da las mismas filas que la tabla |
| +1:00 | En la terminal: `powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Respaldar -Base BddEventAura_Demostracion -Demostracion` | Sale «Resguardo: … (**20 tablas**, … filas). Verificado con CHECKSUM.» «El resguardo se comprueba al hacerlo y guarda cuántas filas tiene cada tabla.» Sin `-Demostracion`, el script se niega: si no se le pide otra cosa, solo trabaja con bases de prueba | `SELECT COUNT(*) FROM sys.tables` en la base de demostración: **20**. Con la base recién rearmada, el ensayo del 13/12 dio **20 tablas y 4536 filas** |
| +1:30 | `... -Accion Verificar -Base BddEventAura_Demostracion -Demostracion -Archivo <el .bak que imprimió el paso anterior>` | «Verificación: correcta (20 tablas, … filas iguales al resguardo).» «Lo restaura en una copia aparte, compara tabla por tabla y borra la copia: la base de la demostración no se toca.» | La copia `BddEventAura_Demostracion_Verificacion` no queda: `SELECT COUNT(*) FROM sys.databases WHERE name = 'BddEventAura_Demostracion_Verificacion'` da **0** |

Política e instructivo completos: `docs/RESGUARDO-Y-RESTAURACION.md`. **No** corras `-Accion Restaurar` en vivo:
reemplaza la base y desconecta a la aplicación.

## 4. Qué no tocar

Son defectos conocidos o trampas de la demostración. No los muestres sin querer; si el jurado los encuentra, decí que
están anotados con su prioridad (`docs/TICKETS.md`).

| No hagas esto | Por qué |
|---|---|
| Maximizar o agrandar «Mi cuenta» | No cambia de tamaño (T-133) |
| Abrir `Visual\bin\Debug\Visual.exe` con doble clic o desde Visual Studio | Esa copia apunta a la base de trabajo, no a la de demostración |
| Equivocarte 5 veces con una contraseña | La cuenta se bloquea 15 minutos: seguí con otra cuenta |
| Dejar la aplicación 15 minutos sin tocar | La sesión se cierra (ver la sección 5) |
| Usar el teclado durante la transición entre pantallas | El clic o la tecla se pierden |

Desde `60e8b35` **sí se pueden mostrar**: el catálogo sin resultados, la preventa, la fecha pasada en Agregar evento,
el aviso antes de pedir el perfil de Organizador y el QR en Mis entradas. Desde `67145db`, además: el tope de
capacidad con «quedan N» en Agregar sector, el sector de cada entrada en Compra confirmada, la preventa sin fecha con
su mensaje y el aviso de lugares disponibles.

## 5. Si algo falla en vivo: plan B

**Regla:** no depures delante del jurado. Si algo no responde en 10 segundos, pasá al plan B y seguí hablando.

| Qué pasa | Qué hacés |
|---|---|
| La aplicación no abre o dice que no llega a la base | Plan B, el video (sección 6). Explicá lo que muestra el video con el mismo guion |
| Se cerró sola | Volvé a correr `tools\IniciarDemostracion.ps1 -SinRearmar` (abre la misma base sin borrar lo hecho) y seguí desde la cuenta en la que estabas |
| Una pantalla queda en blanco o con un rectángulo negro | Esperá 3 segundos. Si sigue, cerrala con **Volver** y abrila de nuevo |
| Al crear una cuenta, «No pudimos enviar el correo…» | Sin internet o Gmail caído. Decí que el código no se gastó y que se puede reintentar; para seguir, cerrá y abrí con `-Simulado` (el código queda en `BandejaSimulada`) |
| El control de ingreso dice que el evento ya cerró | Armaste la base otro día. Mostrá la captura o el tramo del video |
| Cualquier otra cosa | Las capturas de pantalla, en el orden de la demostración |

**Capturas para el plan B: `docs/capturas/final/`**, tomadas de la aplicación real con el código de `muestra-9` (en `muestra-10` solo cambian el relieve de los botones y el renglón de Mis entradas: el plan B sirve igual)
(13/12; detalle en `docs/capturas/final/registro.txt`). En el orden de la demostración:
- Cliente: `bienvenida`, `acceso`, `cliente-inicio`, `catalogo`, `catalogo-filtrado`, `ficha-sector`, `armador`,
  `armador-paquete`, `armador-resumen`, `pago`, `confirmada`, `ticket-pdf`, `n7-tope`, `mis-entradas`;
- Organizador: `organizador-inicio`, `ingreso-valido`, `ingreso-repetido`, `ingreso-otro`;
- Administrador: `admin-inicio`, `revision`, `auditoria`, `reportes-globales`;
- si sobra tiempo: `catalogo-agotado`, `lista-espera-cliente`, `suscripcion-activa`, `solicitud`, `alta-datos`,
  `alta-codigo`.

**El error queda anotado** en `%LOCALAPPDATA%\EventAura\errores.log`. Después de la defensa, mandáselo a JC.

## 6. El video

JC graba un video de unos 10 minutos antes de viajar, con `docs/GUION-GRABACION.md`. Cubre lo mismo que la
demostración en vivo y un poco más: el mapa de sectores, el tope de entradas, un organizador creando un evento, el
control de ingreso y la auditoría.

- Tenelo **descargado en la notebook**, no en un enlace: el aula puede no tener internet.
- Probá que se reproduce con sonido en el proyector antes de que llegue el jurado.
- Si lo usás, decilo: «Esto es una grabación de la aplicación real, de esta misma versión.»
