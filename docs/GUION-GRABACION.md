# Guion de grabación: video de la demostración (unos 10 minutos)

**Para JC, antes de viajar.** Es el plan B de Máximo en la defensa (`docs/GUION-PRESENTACION.md`, sección 5), y
sirve para que Máximo vea el recorrido completo antes de presentarlo. Cada paso dice con qué cuenta, qué clics y qué
decir.

**Grabalo desde el tag `muestra-9`** (el tag final; mismo código que `muestra-8`, `0ff68df`, 570 de 570 pruebas en
dos corridas seguidas), evitando lo de la sección 4. Clonalo como dice `docs/GUIA-PRUEBA-MAXIMO.md`, punto 1.

Escrito por Claude Code el 06/12/2026 y **ensayado en pantalla el mismo día** con la base recién armada por `tools/IniciarDemostracion.ps1`. Cada clic de las tablas se hizo y cada
número que se dice coincide con lo que mostró la pantalla y con SQL. Los tiempos del ensayo están en la sección 5.
El 08/12 se volvieron a ensayar, sobre `67145db`, los pasos que cambiaron con T-175 a T-181: el tope de capacidad
de Agregar sector, Publicar y la vuelta al inicio del Organizador. La B3 repitió el guion sobre `muestra-8` el 13/12,
con SQL, y el total del armador ($ 111.625) se recalculó con SQL el 14/12 (`docs/verificaciones/final/armador-sql.log`).

**Cubre lo que pidió JC:**
- compra completa;
- mapa de sectores;
- tope de entradas;
- organizador con un evento;
- control de ingreso;
- administrador y auditoría.

---

## 1. Preparación (15 minutos, no se graba)

1. **Base limpia, el mismo día:** `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1`. Tiene que
   decir «Problemas: ninguno», y la barra de título tiene que terminar en «· Demostración».
2. **Windows:**
   - escala al 100 %;
   - notificaciones apagadas (Asistente de concentración);
   - nada abierto fuera de la aplicación.
3. **Qué se graba:** **solo la ventana de EventAura**, no el escritorio. El repositorio es público y el video se
   comparte. Con la Barra de juegos de Windows (Win + G, después Win + Alt + R) se graba la ventana activa. También
   sirve OBS con «Captura de ventana».
4. **Audio:** micrófono a 20 o 30 cm. Probá 10 segundos y escuchalos antes de grabar todo.
5. **Ensayá una vez sin grabar**, con el reloj. Después cerrá la aplicación y **repetí el paso 1**, para grabar sobre
   la base limpia.
6. **Al grabar,** mové el mouse despacio y dejá un segundo quieto el puntero sobre cada cosa que nombrás.

Si te equivocás, no cortes: hacé una pausa de 3 segundos y repetí el paso. Se corta después.

## 2. El recorrido

**Cuentas:**

| Perfil | Mail | Contraseña |
|---|---|---|
| Cliente Plata (Paula) | `plata@eventaura.com` | `Cliente123` |
| Organizador | `organizador@eventaura.com` | `Cliente123` |
| Administrador (Ana) | `admin@eventaura.com` | `Admin1234` |

**Tarjeta de prueba:** `Paula Plata` · `4111 1111 1111 1111` · `12/29` · `123`.

### Apertura (0:00 a 0:30)

| Clics | Qué decís |
|---|---|
| La **Bienvenida**, sin tocar nada | «EventAura vende entradas para espectáculos de Rosario, y arma en la misma compra el hospedaje, el traslado, el merchandising y la experiencia VIP. Tiene tres perfiles: cliente, organizador y administrador. Todo lo que se ve es la aplicación real, con datos de demostración.» |

### Cliente: compra completa y mapa de sectores (0:30 a 4:30)

| Min. | Clics | Qué decís |
|---|---|---|
| 0:30 | **Iniciar sesión**, `plata@eventaura.com`, `Cliente123`, Enter | «Paula es una clienta Plata.» |
| 0:50 | **Inicio:** señalá el nivel | «El nivel sale de sus compras confirmadas de los últimos 12 meses. Plata da 5 % de descuento sobre las entradas.» |
| 1:10 | **Eventos disponibles.** Tocá un chip de categoría y volvé a **Todas**. Abrí **Más filtros y orden** y cerralo | «El catálogo muestra solo eventos publicados y futuros, cada uno con su foto y cuántas entradas quedan. Se filtra por categoría, ciudad, fechas y precio.» |
| 1:40 | Escribí `Brisa`, **Buscar**, **Ver entradas** en «Brisa Norte en Rosario» | — |
| 1:50 | **Ficha:** bajá hasta el mapa (VIP, Platea y Campo, con el escenario arriba) y tocá **Campo** | «Este es el mapa de sectores. Es orientativo: cada zona es un sector, con su precio y cuántas entradas le quedan. Se compra por sector, no por butaca.» |
| 2:20 | **Armar paquete.** Campo ya viene con **1**, el sector que elegiste en el mapa: tocá **+** una vez para tener **2**. Bajá a **Servicios y seguro** y activá **Hospedaje** (Hotel Ríos, $ 45.000) y **Traslado** ($ 12.000). El total queda en **$ 111.625** | «El total se arma a la vista. El descuento de Plata se aplica solo a las entradas; los servicios no tienen descuento y no generan cargo. El cargo por servicio es el 15 % de las entradas ya descontadas.» |
| 3:00 | **Continuar al pago**, **Seguir sin seguro**. Completá la tarjeta, **Pagar** | «Al pasar al pago, las entradas quedan reservadas 10 minutos: nadie más puede comprarlas.» Señalá el reloj «Reserva: 09:5…». «El pago es simulado, y no se guarda la tarjeta, solo los últimos 4 dígitos y un token.» |
| 3:40 | **Compra confirmada:** señalá el pedido `EA-…`, el desglose ($ 50.000 − $ 2.500 de descuento, $ 57.000 de servicios, $ 7.125 de cargo) y «Tarjeta terminada en 1111». **No toques «Abrir carpeta»:** abre el Explorador, que no sale en una grabación de la ventana | «Cada entrada es un PDF con un QR único, guardado en Documentos. Ese código es el que se valida en la puerta.» |
| 4:10 | **Volver a eventos** | — |

### Cliente: tope de entradas (4:30 a 5:30)

| Min. | Clics | Qué decís |
|---|---|---|
| 4:30 | De nuevo `Brisa`, **Ver entradas**, **Campo**, **Armar paquete** | «Paula ya tiene 2 entradas para este evento.» Señalá arriba: «Podés comprar hasta 6 entradas por evento; ya tenés 2.» |
| 4:45 | Tocá **+** en Campo hasta que se detenga: llega a **4** y el **+** se apaga. Leé en voz alta «Podés sumar hasta 4 en este evento» y «Llegaste al máximo de 4» | «Un cliente no puede tener más de 6 entradas por evento, sumando las que ya compró y las que tiene reservadas. El sistema lo controla también si abre dos ventanas a la vez: esa prueba está automatizada.» |
| 5:15 | **Cerrar sesión** | — |

> **Confirmado en el ensayo del 06/12:** en la semilla, Paula no tiene entradas de Brisa Norte. Después de la compra de
> 2, el armador dice «ya tenés 2» y frena en 4. Si repetís la compra en el ensayo, rearmá la base antes de grabar.

### Organizador: evento nuevo y control de ingreso (5:30 a 8:00)

| Min. | Clics | Qué decís |
|---|---|---|
| 5:30 | **Iniciar sesión** con `organizador@eventaura.com` | «El organizador publica los eventos de sus locales y controla el ingreso.» |
| 5:45 | **Mis locales**, **Galpón 17**, **Ver eventos**, **Agregar evento**. Nombre `Noche de prueba`, una fecha **dentro de un mes**, 21:00, categoría **Concierto**. **Registrar** | Arriba de la lista aparece «Evento guardado como borrador. Agregale un sector para publicarlo.»: «El evento nace como borrador. Una fecha pasada se rechaza: no se crean eventos en el pasado.» |
| 6:30 | Tocá la tarjeta **Noche de prueba**, **Administrar evento**, **Agregar sector**: `Campo`, capacidad `100`, precio `15000`, botón **Agregar sector**. Sale «Sector agregado correctamente.» **Volver** y **Publicar**: «El evento ya está publicado y aparece en el catálogo.» | «Cada evento tiene sectores, con su capacidad y su precio. La suma de los sectores no puede superar la capacidad del local. Este organizador ya tiene eventos aprobados, así que publica directo.» Al volver al inicio, Galpón 17 ya cuenta el evento nuevo y «Próximos eventos» lo muestra. |
| 7:00 | Cerrá con **Volver** hasta el inicio del Organizador. **Control de ingreso**: **Peña de los viernes**, `EA-HOY-1-02`, Enter | «Ingreso válido. Bienvenido.» |
| 7:30 | El mismo código otra vez | «La entrada ya ingresó el…»: «Un QR sirve una sola vez. Lo probamos con diez puertas que escanean el mismo código a la vez: entra una sola.» |
| 7:45 | Elegí **Cumbia en el andén** y escribí `EA-HOY-1-04` | «La entrada corresponde a otro evento.»: «Una entrada de otro evento no pasa.» |
| 7:55 | **Volver al panel**, **Cerrar sesión** | — |

> **Si querés mostrar la fecha pasada** (T-165 cerrado): en Agregar evento poné una fecha de 2025 y **Registrar**: bajo
> el campo sale «La fecha del evento debe ser futura.» y no se guarda. Suma unos 20 segundos.
>
> **Si querés mostrar el tope de capacidad** (T-175 cerrado): en Agregar sector poné primero capacidad `5000` y
> **Agregar sector**: bajo el campo sale «La capacidad del local es 3000; ya asignaste 0; quedan 3000.» y no se guarda.
> Corregí a `100` y seguí. Decí: «el sistema me dice cuánto queda». Suma unos 15 segundos.

### Administrador y auditoría (8:00 a 10:00)

| Min. | Clics | Qué decís |
|---|---|---|
| 8:00 | **Iniciar sesión** con `admin@eventaura.com` / `Admin1234`. **Panel de plataforma** | «Ana administra la plataforma: revisa, aprueba y audita, pero no vende ni es dueña de locales.» |
| 8:20 | **Eventos en revisión:** **Ciclo de cantautoras del río**, **Aprobar y publicar** | «El primer evento de un organizador nuevo no se publica solo: lo revisa el administrador. Desde la primera aprobación, publica directo.» |
| 8:50 | **Registro de auditoría.** Mostrá la aprobación recién hecha, la compra de Paula y los dos ingresos | «Todo lo sensible queda registrado con quién, qué, cuándo y el resultado: inicios de sesión, compras, ingresos y gestión de eventos. Solo el administrador lo ve.» |
| 9:30 | **Reportes globales**, RPT-01, **Generar** | «Cinco reportes, exportables a PDF. El organizador ve solo los de sus locales.» |
| 9:50 | **Cerrar sesión** | «Eso es EventAura.» |

**Parte opcional, al final (1 a 2 minutos, si el video tiene lugar):** «Auditoría y Resguardo», con los mismos pasos y
frases de `docs/GUION-PRESENTACION.md` (sección 3, «Parte opcional, al final»). Se graba después de «Eso es
EventAura» como un tramo aparte; si no entra, se omite sin perder nada del recorrido principal.

## 3. Después de grabar

- Mirá el video completo una vez, con sonido.
- **Revisá que no se vea nada personal:** escritorio, otras ventanas, notificaciones, tu correo.
- **Dónde va:**
  - en la notebook de Máximo, descargado;
  - una copia en el Drive compartido.

  **No va al repositorio**, por el tamaño.
- Anotá en `docs/ESTADO-AGENTES.md`, o avisale a Claude Code, con qué tag se grabó.

## 4. Qué no mostrar

Desde `60e8b35` ya se pueden mostrar el catálogo sin resultados (T-163), la preventa (T-162), la fecha pasada en
Agregar evento (T-165), el aviso antes de pedir el perfil de Organizador (T-164) y el QR en **Mis entradas** (T-169).
Desde `67145db`, además: el tope de capacidad en Agregar sector (T-175), el sector de cada entrada en Compra
confirmada (T-177), el inicio del Organizador al día (T-178), la preventa sin fecha con su mensaje (T-180), el aviso
de lugares disponibles, que queda en Inicio hasta cerrarlo (T-176), y RPT-05 con todo el historial (T-181).
Quedan afuera:

- **Agrandar «Mi cuenta»**: no cambia de tamaño (T-133).

## 5. Tiempos del ensayo (06/12, sobre `60e8b35`)

El ensayo se hizo con clics automáticos, que no hablan ni dudan: la columna «Clics» es lo medido, con las esperas de
cada pantalla. «Con la voz» le suma, una después de otra, la locución de la tabla leída a 140 palabras por minuto y
2 segundos por pantalla para que se vea el cambio. Es una estimación: **cronometrá tu ensayo** y corregí esta tabla.

| Tramo | Clics (medido) | Voz (palabras) | Con la voz (estimado) | Guion |
|---|---|---|---|---|
| Apertura | — | 43 | 0:20 | 0:30 |
| Cliente: compra completa y mapa | 1:18 | 184 | 2:55 | 4:00 |
| Cliente: tope de entradas | 0:40 | 70 | 1:15 | 1:00 |
| Organizador: evento, sector, publicar e ingreso | 1:49 | 139 | 3:05 | 2:30 |
| Administrador: aprobar, auditoría y reporte | 0:46 | 87 | 1:35 | 2:00 |
| **Total** | **4:33** | **523** | **9:10** | **10:00** |

El Organizador se pasa de su franja y la compra le sobra: corré las marcas de minuto, no recortes. Si el total se
pasa de 10 minutos, saltá **Publicar** (el evento queda en borrador) y la frase de los sectores.
