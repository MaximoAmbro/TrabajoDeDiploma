# Guion de grabación: video de la demostración (unos 10 minutos)

**Para JC, antes de viajar.** Es el plan B de Máximo en la defensa (`docs/GUION-PRESENTACION.md`, sección 5), y
sirve para que Máximo vea el recorrido completo antes de presentarlo. Cada paso dice con qué cuenta, qué clics y qué
decir.

Escrito por Claude Code el 06/12/2026. **Grabalo desde `muestra-5` si ya existe**; si no, desde `muestra-4`, evitando
lo de la sección 4.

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
| 1:50 | **Ficha:** pasá el puntero por el mapa y tocá **Campo** | «Este es el mapa de sectores. Es orientativo: cada zona es un sector, con su precio y cuántas entradas le quedan. Se compra por sector, no por butaca.» |
| 2:20 | **Armar paquete.** En **Campo**, cantidad `2`. **Ver servicios**: Hospedaje y Traslado | «El total se arma a la vista. El descuento de Plata se aplica solo a las entradas; los servicios no tienen descuento y no generan cargo. El cargo por servicio es el 15 % de las entradas ya descontadas.» |
| 3:00 | **Continuar al pago**, **Seguir sin seguro**. Completá la tarjeta, **Pagar** | «Al pasar al pago, las entradas quedan reservadas 10 minutos: nadie más puede comprarlas. El pago es simulado, y no se guarda la tarjeta, solo los últimos 4 dígitos y un token.» |
| 3:40 | **Compra confirmada:** señalá el pedido `EA-…` y «•••• 1111». **Abrir carpeta**, mostrá un PDF con el QR y cerralo | «Cada entrada es un PDF con un QR único. Ese código es el que se valida en la puerta.» |
| 4:10 | **Volver a eventos** | — |

### Cliente: tope de entradas (4:30 a 5:30)

| Min. | Clics | Qué decís |
|---|---|---|
| 4:30 | De nuevo `Brisa`, **Ver entradas**, **Campo**, **Armar paquete** | «Paula ya tiene 2 entradas para este evento.» |
| 4:45 | Subí la cantidad con **+** hasta que se detenga. Leé el mensaje en voz alta | «Un cliente no puede tener más de 6 entradas por evento, sumando las que ya compró y las que tiene reservadas. El sistema lo controla también si abre dos ventanas a la vez: esa prueba está automatizada.» |
| 5:15 | **Cerrar sesión** | — |

> **En el ensayo, anotá qué dice el selector** («te quedan N») y si Paula ya tenía entradas para Brisa Norte en la
> semilla. Si el número no es 4, decí el que aparece.

### Organizador: evento nuevo y control de ingreso (5:30 a 8:00)

| Min. | Clics | Qué decís |
|---|---|---|
| 5:30 | **Iniciar sesión** con `organizador@eventaura.com` | «El organizador publica los eventos de sus locales y controla el ingreso.» |
| 5:45 | **Mis locales**, **Galpón 17**, **Ver eventos**, **Agregar evento**. Nombre `Noche de prueba`, una fecha **dentro de un mes**, 21:00, categoría **Concierto**. **Registrar** | «El evento nace como borrador. Una fecha pasada se rechaza: no se crean eventos en el pasado.» |
| 6:30 | En la lista, el evento nuevo: **Administrar evento**, **Agregar sector**: `Campo`, capacidad `100`, precio `15000`. Guardar | «Cada evento tiene sectores. La suma de los sectores no puede superar la capacidad del local: si me paso, el sistema me dice cuánto queda disponible.» |
| 7:00 | Cerrá con **Volver** hasta el inicio del Organizador. **Control de ingreso**: **Peña de los viernes**, `EA-HOY-1-02`, Enter | «Ingreso válido.» |
| 7:30 | El mismo código otra vez | «La entrada ya ingresó: un QR sirve una sola vez. Lo probamos con diez puertas que escanean el mismo código a la vez: entra una sola.» |
| 7:45 | Elegí **Cumbia en el andén** y escribí `EA-HOY-1-04` | «Una entrada de otro evento no pasa.» |
| 7:55 | **Cerrar sesión** | — |

> **Con `muestra-4`:** en Agregar evento **no muestres la fecha pasada** (no da ningún mensaje, T-165). Después de
> **Registrar**, el aviso «guardado como borrador» puede no verse: mostrá el evento nuevo en la lista. Con
> `muestra-5`, si T-165 quedó cerrado, sí podés mostrar la fecha pasada y el mensaje.

### Administrador y auditoría (8:00 a 10:00)

| Min. | Clics | Qué decís |
|---|---|---|
| 8:00 | **Iniciar sesión** con `admin@eventaura.com` / `Admin1234`. **Panel de plataforma** | «Ana administra la plataforma: revisa, aprueba y audita, pero no vende ni es dueña de locales.» |
| 8:20 | **Eventos en revisión:** **Ciclo de cantautoras del río**, **Aprobar y publicar** | «El primer evento de un organizador nuevo no se publica solo: lo revisa el administrador. Desde la primera aprobación, publica directo.» |
| 8:50 | **Registro de auditoría.** Mostrá la aprobación recién hecha, la compra de Paula y los dos ingresos | «Todo lo sensible queda registrado con quién, qué, cuándo y el resultado: inicios de sesión, compras, ingresos y gestión de eventos. Solo el administrador lo ve.» |
| 9:30 | **Reportes globales**, RPT-01, **Generar** | «Cinco reportes, exportables a PDF. El organizador ve solo los de sus locales.» |
| 9:50 | **Cerrar sesión** | «Eso es EventAura.» |

## 3. Después de grabar

- Mirá el video completo una vez, con sonido.
- **Revisá que no se vea nada personal:** escritorio, otras ventanas, notificaciones, tu correo.
- **Dónde va:**
  - en la notebook de Máximo, descargado;
  - una copia en el Drive compartido.

  **No va al repositorio**, por el tamaño.
- Anotá en `docs/ESTADO-AGENTES.md`, o avisale a Claude Code, con qué tag se grabó.

## 4. Qué no mostrar con `muestra-4`

- El catálogo sin resultados (T-163).
- La preventa en un evento de 3 sectores (T-162).
- Agregar evento con fecha pasada (T-165).
- Pedir el perfil de Organizador con una cuenta que ya compró (T-164).
- **Mis entradas**, buscando el QR: muestra el código en texto (T-169).

La lista completa está en `docs/NOTAS-MUESTRA-4.md`.
