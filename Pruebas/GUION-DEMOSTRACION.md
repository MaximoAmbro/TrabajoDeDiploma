# Guion de demostración de EventAura

Guion para recorrer el sistema sin ayuda. Es el documento del operador: dice qué preparar, qué tocar y qué tiene que aparecer en pantalla. Los códigos, números de pedido y fechas concretas se generan durante el recorrido. El pago y las bandejas de correo y teléfono son simulados: no uses una tarjeta real ni esperes un correo externo.

**Estado de la verificación.** Desde el 24/11/2026 lo mantiene Claude Code; Codex ya no lo modifica.
- **Secciones 1 y 2:** reescritas y recorridas el 24/11/2026 sobre el ejecutable compilado con `5b6fd5a`, contra una base nueva armada con este procedimiento.
- **26/11 a la noche, con la semilla nueva:**
  - recorridos otra vez: la recuperación con el código (sección 2), la compra sin seguro y con seguro y la
    devolución (sección 4), y la contratación con Enter (sección 6.1);
  - **sin recorrer en esta pasada:** las secciones 5, 7 y 8, la preventa y 144 DPI.
- **27/11, sobre el ejecutable de `9977314` (el mismo de `ed23ac0`, tag `muestra-1`):**
  - recorrida la sección 7, Administrador y Organizador, con fallas P1 a P3 (T-47 a T-56). El detalle
    está en `docs/VERIFICACION-MUESTRA-1-2026-11-27.md`;
  - recorridos otra vez la compra con el Pago web nuevo, la lista de espera, la verificación del
    correo con sesión y la suscripción;
  - **sin recorrer:** las secciones 5 y 8 y la preventa (sección 6.2/6.3), por tiempo;
  - **144 DPI: pendiente, con JC presente.** No se cambia la escala de Windows sin JC.
- **27/11 a la noche, sobre el ejecutable de `c82e945` (mismo código que `muestra-1`), con la semilla
  de T-56** (`f7159f1`). Capturas en `docs/verificaciones/guion-2026-11-27/`:
  - **sección 5:** control de ingreso con los eventos de la semilla. «Ingreso válido», «ya ingresó» y
    «corresponde a otro evento». Sin preparar nada a mano;
  - **sección 8:** las filas de la solicitud de Organizador (RN-52). Los mensajes ya son los de la
    regla, pero aparecen **detrás del diálogo** (T-77);
  - **preventa (6.3):** el Organizador la fija y Paula sin suscripción recibe el rechazo de la regla;
    con suscripción, arma el paquete;
  - **el recorrido de 10 minutos** («0. Para mostrarle la aplicación a Máximo»), escrito con estos
    pasos. Como recorrido completo de punta a punta no lo hice: lo hace JC;
  - **144 DPI: sigue pendiente, con JC presente.**

> **Para ver la demostración, ejecutá `tools\IniciarDemostracion.ps1`** (sección 1, «Una sola orden»). Arma
> `BddEventAura_Demostracion` con las fechas de hoy, compila si hace falta, abre una copia del ejecutable
> apuntada a esa base e imprime las cuentas. **Las cuentas que creaste en otra base no existen en la
> demostración; usá las cuentas de la tabla.**
>
> **La demo se corre desde el ejecutable compilado que abre esa orden, nunca desde Visual
> Studio**, ni con F5 ni con «Iniciar sin depurar». T-38 se cerró como «no reproducible fuera del
> depurador»: una vez, la aplicación lanzada desde Visual Studio se cerró sola sin dejar rastro.
- **Secciones 3 a 8:** reescritas y recorridas el 24/11/2026 sobre el ejecutable compilado a las 16:29 (`942b451`), contra la misma base. Cada sección termina con lo verificado y lo que quedó sin verificar. La tabla de la sección 8 dice, fila por fila, qué rechazos se vieron en pantalla.
- Durante el recorrido (sección 2 a las 16:00; secciones 3 a 8 entre las 16:33 y las 16:59) no se bloqueó ninguna cuenta, no se cerró ninguna sesión por inactividad y `errores.log` no registró ningún error.

## 0. Para mostrarle la aplicación a Máximo en 10 minutos (`muestra-1`)

Para JC. Cada paso dice con qué cuenta entrar, qué tocar y qué decir. Los pasos están recorridos
por separado el 26 y el 27/11 (secciones 3, 5, 6 y 7); el recorrido completo, con reloj, no.

**Antes, el mismo día:**
1. Ejecutá `tools\IniciarDemostracion.ps1` (sección 1, «Una sola orden»): rearma la base y abre la
   aplicación. Tiene que ser **el mismo día**: los dos eventos con el ingreso abierto empiezan media hora
   y hora y media antes de armarla, y el ingreso cierra 12 horas después del inicio.
2. No abras `Visual\bin\Debug\Visual.exe` con doble clic ni desde Visual Studio (T-38): esa copia apunta a
   tu base de trabajo y no a la de demostración. Con tu cuenta verías 2 eventos y no 34.

**Tres cosas de `muestra-1` que conviene saber antes de empezar:**
- **Cada vista web tarda unos 2 segundos.** Mientras tanto se ve una versión vieja de la pantalla y, en
  algunas, un rectángulo negro (T-76). Esperá a que cambie antes de tocar nada.
- **Las ventanas aparte del Organizador y del Administrador se cierran con «Volver» o «Cerrar», no
  con la X:** la X cierra toda la aplicación (T-52). Esc en «Crear administrador» también.
- **En la suscripción, confirmá con el botón, no con Esc:** Esc cierra el cuadro y además saca la
  pantalla a «Inicio» (T-47).

| Min. | Cuenta | Qué hacés | Qué decís |
|---|---|---|---|
| 0:00 | — | **Bienvenida**, **Iniciar sesión** | «Una sola aplicación para tres perfiles. Lo de la izquierda es lo que la diferencia: entrada más todo lo que va alrededor, en una compra.» |
| 0:30 | `plata@eventaura.com` / `Cliente123` (Paula, Plata) | **Inicio:** las tarjetas de fidelidad, próximas entradas y lista de espera | «Paula es Plata: tiene 5 % de descuento por sus compras del último año. El nivel se recalcula solo.» |
| 1:00 | Paula | **Eventos disponibles**, buscá `jazz`, **Ver entradas** («Noches de jazz en el puerto») | «El catálogo muestra solo eventos publicados y futuros: 34, en ocho categorías y seis ciudades. Este tiene pocas entradas: el mapa lo marca.» |
| 1:45 | Paula | Elegí el sector, **Armar paquete**, sumá una entrada y un servicio si el evento lo ofrece | «El total se arma a la vista. El descuento es solo sobre las entradas; el cargo por servicio es el 15 % del subtotal con descuento.» |
| 3:00 | Paula | **Continuar al pago**, **Seguir sin seguro** (si el botón queda abajo, desplazá: T-53). En **Pago seguro**: `Paula Plata`, `4111 1111 1111 1111`, `12/29`, `123`, **Pagar** | «El pago es simulado: se guarda un token, nunca el número.» |
| 4:00 | Paula | **Compra confirmada** con el pedido `EA-…`; **Aceptar**. Después **Mis entradas** | «Cada entrada tiene su QR en un PDF, en Documentos. El código es el que se valida en la puerta.» |
| 5:00 | Paula | **Mi suscripción**, **Mensual**, **Contratar** y confirmá con el botón | «La suscripción da seguro sin cargo, preventa y prioridad en la lista de espera. No es otro descuento.» |
| 5:45 | **Cerrar sesión** y `organizador@eventaura.com` / `Cliente123` | **Inicio** del Organizador, **Control de ingreso**: elegí **Peña de los viernes**, escribí `EA-HOY-1-02` y **Registrar ingreso**; repetí el mismo código; cerrá con **Volver** | «Ingreso válido.» y después «La entrada ya ingresó el…»: «un QR sirve una sola vez, y solo en los eventos de sus propios locales.» |
| 7:00 | **Cerrar sesión** y `admin@eventaura.com` / `Admin1234` (Ana) | **Panel de plataforma**; **Eventos en revisión**: **Ciclo de cantautoras del río**, **Aprobar y publicar**; **Cerrar** | «El primer evento de un organizador nuevo pasa por revisión. Desde ahí, publica directo.» |
| 8:30 | Ana | **Registro de auditoría:** la aprobación recién hecha, con hora y correo; **Cerrar** | «Todo lo sensible queda registrado.» |
| 9:15 | Ana | **Reportes globales**, RPT-01, **Generar** y **Exportar PDF**; **Volver** | «Los cinco reportes se exportan a PDF; queda en Documentos.» |
| 10:00 | — | Fin | — |

**Si sobra tiempo:**
- la lista de espera de **Clásico Rosarino**, uno de los tres agotados (sección 6.4);
- la preventa (sección 6.3);
- el rechazo de un evento en revisión con su motivo: queda el segundo, «Feria de diseño
  independiente».

## 1. Preparar y abrir

### Una sola orden

**Para ver la demostración, ejecutá `tools\IniciarDemostracion.ps1`.** En PowerShell, en la raíz del repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```

En otra PC, agregá `-Servidor '<instancia>'`. Sin `-Servidor`, prueba `.\SQLEXPRESS`, la instancia del
`Visual.exe.config` compilado y `(localdb)\MSSQLLocalDB`, en ese orden. La orden:

1. comprueba que SQL Server responde;
2. rearma `BddEventAura_Demostracion` con las fechas de hoy y corre la comprobación por SQL («Armar la base
   de demostración», abajo). Si la comprobación encuentra un problema, se detiene sin abrir nada;
3. compila si el ejecutable no existe o es más viejo que el código. Con `-Compilar`, compila siempre;
4. copia `Visual\bin\Debug` a `%LOCALAPPDATA%\EventAura\Demostracion` y apunta **solo esa copia** a la base de
   demostración. La aplicación lee la conexión de `Visual.exe.config` y no de una variable de entorno, así que
   la copia es lo que deja intactos `Visual\bin\Debug`, los `App.config` y tu base de trabajo;
5. abre la copia e imprime las cuentas, qué mirar con cada una y los códigos del control de ingreso de hoy.

- **Con `-SinRearmar`**, abre la misma base sin borrar lo que se hizo en ella. Avisa si tiene más de diez horas.
- **Si la demostración ya está abierta**, la orden se detiene y lo dice: cerrala y repetí.
- **Probado el 03/12 sin abrir la aplicación** (`-SinAbrir`), sobre un clon limpio:
  - la base quedó rearmada con «Problemas: ninguno»;
  - compiló, y la copia quedó apuntada a `.\SQLEXPRESS` y `BddEventAura_Demostracion`;
  - imprimió la tabla de cuentas;
  - con una instancia inexistente se detiene con «No se pudo conectar con SQL Server…»;
  - con una base que no termina en `_Demostracion` se detiene sin tocar nada.

  **La apertura en pantalla se verifica en la Fase 2 de `muestra-4`.**

> **Las cuentas que creaste en otra base no existen en la demostración; usá las cuentas de la tabla.** La
> ventana todavía no dice a qué base está conectada (T-161). La señal más rápida es el catálogo: en la
> demostración tiene 52 eventos.

Lo que sigue explica qué hace la orden por dentro. Hace falta solo si la orden falla o para armar la base a mano.

### Compilar

En PowerShell, desde `D:\proyectos\TrabajoDeDiploma`:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\Proyecto.ps1 -Accion Compilar
if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación; no sigas con la demo.' }
```

El programa queda en `Visual\bin\Debug`. Para llevarlo a otra PC, copiá esa carpeta **entera**, con `Web\`, `runtimes\` y todas las DLL. Si falta un archivo, la aplicación falla o pierde las vistas web: ver `docs/AUDITORIA-RIESGOS-DEFENSA.md`, sección 4.

### Armar la base de demostración

> `tools\IniciarDemostracion.ps1` llama a `tools\RearmarDemostracion.ps1`, que también se puede correr solo.
> Tarda unos segundos, borra la base y la vuelve a crear, pero no compila ni abre la aplicación:
>
> ```powershell
> powershell -ExecutionPolicy Bypass -File tools\RearmarDemostracion.ps1
> ```
>
> En otra instancia de SQL Server, agregá `-Servidor '<instancia>'` (por ejemplo `-Servidor '.\SQLEXPRESS'`).
> Solo borra y crea una base cuyo nombre termine en `_Demostracion` (por defecto, `BddEventAura_Demostracion`):
> **no toca `BddEventAura` ni `BddEventAura_Pruebas`**, la base de la batería. Corre el esquema, la semilla
> base y la de demostración, carga las portadas de `BaseDatos/portadas/` y al final corre
> `tools/ComprobarDemostracion.sql`: muestra los eventos por categoría y estado, los totales y una lista de
> datos rotos (acentos perdidos, nulos, fechas absurdas, cupos o capacidades imposibles, sectores fuera de
> orden y portadas de más de 512 KB), que **tiene que decir «Problemas: ninguno»**. Si encuentra uno, termina
> con código 1. Si la semilla no da alguna cuenta, se detiene con un error. **No la armes más de diez horas
> antes**: el ingreso de un evento cierra 12 horas después de empezar. Verificado el 03/12.
> Lo que sigue es lo mismo a mano, sin las portadas.

Hace falta SQL Server 2017 o posterior. Todo esto se verificó el 24/11/2026 sobre SQL Server 2022 Express.

1. **Creá una base nueva y vacía cuyo nombre termine en `_Demostracion`**, por ejemplo `BddEventAura_Demostracion`. El sufijo es obligatorio: `semilla-demostracion.sql` se detiene con el error 51000 («Esta semilla se ejecuta solo en una base _Demostracion.») si la base se llama de otra forma. Es una protección para no cargar datos inventados en una base de trabajo.
2. **En esa base, en SQL Server Management Studio, ejecutá en este orden:**
   1. `BaseDatos/01-esquema.sql`
   2. `BaseDatos/02-semilla.sql`
   3. `BaseDatos/semilla-demostracion.sql`

   Antes de cada uno, confirmá que el selector de base de SSMS apunta a la base de demostración y no a `master`: `01-esquema.sql` no elige base y crea las tablas donde esté parado.
3. **No hace falta ningún script del 04 al 16.** `01-esquema.sql` ya trae el esquema completo, con todo lo que esos scripts agregan. Esos scripts son para actualizar una base vieja. Si los corrés igual sobre la base nueva, terminan sin error y no cambian nada que importe.
4. **`03-datos-reporte.sql` no hace falta.** Es una carga grande para mediciones: suma unos 1.200 usuarios y 4.500 entradas, y llena los indicadores del Administrador con cifras que no son las de la demostración. Si se corre, la semilla de demostración carga igual encima.

**Lo que deja la base:**
- la semilla base: 5 cuentas, el local «Sala Demostrativa EventAura» (pasa a ser el Galpón 17) y tres eventos. La semilla de demostración renombra «Duki en Rosario» como **«Brisa Norte en Rosario»** (artistas y obras de la demostración son ficticios), lleva «Clásico Rosarino» (agotado) al Estadio Cubierto del Parque y deja «Noche de Teatro Independiente» (pasado);
- la demostración (ampliada el 03/12): 8 organizadores más, 16 sedes más en Rosario, Buenos Aires, Córdoba, Santa Fe, Mendoza y Paraná, 35 eventos más con una descripción breve cada uno, unas 1.700 entradas vendidas (unas 550 compras), unos 110 clientes `@demo.eventaura.example` (alrededor de un tercio por nivel; `oro@` con 11 compras en el año), 3 personas en la lista de espera de Clásico Rosarino y solicitudes de Organizador en varios estados;
- **58 eventos de cartelera en ocho categorías** (Concierto, Teatro, Stand-up, Deportivo, Festival, Infantil, Danza y Gastronomía; 18 más desde el 11/12): **52 futuros en el catálogo**, 3 en preventa,, de 9 organizadores, con precios de $8.000 a $120.000. **Agotados:** «Clásico Rosarino», «Risas bajo cero» y «El circo de las burbujas». **Con pocas entradas:** «Noches de jazz en el puerto», «Contame otra», «Raíces: ballet contemporáneo» y «Noche de vinos de altura». **Suspendidos:** «Bajo la misma luna» y «Encuentro de vóley mixto». **Ya pasaron:** «Milonga de los andenes» y «Noche de Teatro Independiente». Más los dos con el ingreso abierto y los dos «En revisión». En cada evento, el precio de los sectores baja a medida que se alejan del escenario (Platea preferencial, Platea, Cabecera, Popular);
- **las categorías Stand-up, Festival, Infantil, Danza y Gastronomía se ven en el catálogo, pero el filtro por categoría y el alta de eventos las ofrecen recién cuando Codex cierre T-149.**

**Las fechas son relativas al día en que se corre cada semilla.** Brisa Norte queda 60 días adelante, Clásico Rosarino 30, y los eventos de la demostración entre 20 días atrás y cuatro meses adelante. El más próximo, «El circo de las burbujas», queda 6 días adelante. Corré las semillas en la semana de la presentación, no un mes antes.

**Verificado el 03/12/2026 (semilla ampliada), solo por SQL:** `RearmarDemostracion.ps1` sobre una base nueva da 40 eventos de cartelera, 34 futuros, 8 categorías, 6 ciudades, 9 organizadores, 3 agotados, 4 con pocas entradas y «Problemas: ninguno». La semilla misma comprueba al final cada una de esas cuentas y se detiene con un error si alguna no da. **El guion con la semilla ampliada se recorre en pantalla en la Fase 2 de `muestra-4`.**

**Verificado el 26/11/2026 (semilla anterior):** sobre una base nueva, `semilla-demostracion.sql` corrida dos veces deja lo mismo que una sola: 37 eventos, 25 de ellos futuros y publicados, 964 entradas, 7 organizadores y 3 personas en lista de espera. La semilla misma comprueba al final los 25 eventos futuros, los 6 a 8 organizadores, el único agotado, el orden de precios de los sectores y que ningún cliente pase de 12 compras en el año, y se detiene con un error si algo no da. **No se volvió a recorrer el guion con la semilla nueva.**

**Verificado el 24/11/2026, con la semilla anterior:**
- con `01` y `02`, el inicio no muestra el aviso de base desactualizada, y entran Ana y Paula;
- `semilla-demostracion.sql` corrida dos veces dejaba lo mismo que una sola: 23 eventos y 343 entradas;
- sobre una base con `03` también carga;
- sobre una base que no termina en `_Demostracion` se detiene con el error 51000 sin modificar nada.

### Una base que ya existe

No vuelvas a ejecutar `01` ni `02` sobre una base con datos. Si al abrir aparece que la base está desactualizada, el aviso nombra el primer script que falta: ejecutalo en esa misma base, volvé a abrir y repetí hasta que el aviso no aparezca.

No apuntes la demostración a `BddEventAura_Pruebas`: la batería de pruebas la borra y la recrea en cada corrida.

### Apuntar la aplicación a la base

La cadena de conexión está en `Visual.exe.config`, junto al ejecutable. En la copia que vas a usar, abrilo con el Bloc de notas y, en `connectionString`, poné:
- en `Data Source`, la instancia: `.\SQLEXPRESS`, `.` o `(localdb)\MSSQLLocalDB`;
- en `Initial Catalog`, la base del paso 1.

No edites `Visual/App.config` ni `Pruebas/App.config` del repositorio: guardan la configuración de cada máquina y no se publican.

**Ir a la base de demostración y volver:** no hace falta editar nada. `tools\IniciarDemostracion.ps1` abre su propia copia, apuntada a la demostración, y `Visual\bin\Debug\Visual.exe` sigue apuntando a tu base de trabajo.

### Abrir

Abrí `Visual.exe` con doble clic, **no desde Visual Studio** (T-38). Hay tres resultados posibles:
- **Aparece el acceso con «Mail» y «Contraseña»:** la base está bien.
- **Aparece «EventAura no pudo comprobar la base de datos.»,** con la instancia y la base que intentó y sin los campos de acceso: SQL Server no está en marcha, la cadena apunta a algo que no existe o falta `Visual.exe.config`. Corregilo y volvé a abrir. Verificado el 24/11/2026 con la instancia inexistente (el aviso aparece en unos 3 s) y sin `Visual.exe.config`.
- **Aparece que la base está desactualizada:** ver «Una base que ya existe».

### Cuentas de la semilla

| Perfil | Usuario | Contraseña | Alcance para la demostración |
|---|---|---|---|
| Administrador de plataforma | `admin@eventaura.com` | `Admin1234` | Solicitudes, eventos en revisión, reportes globales, auditoría y alta de administradores. No es dueño de los locales de la semilla. |
| Organizador de la semilla | `organizador@eventaura.com` | `Cliente123` | Locales, eventos, control de ingreso y reportes de sus propios eventos. |
| Cliente Plata | `plata@eventaura.com` | `Cliente123` | Compra y suscripción. |
| Cliente Oro | `oro@eventaura.com` | `Cliente123` | Segunda cuenta para privacidad entre clientes. |
| Cliente Bronce | `bronce@eventaura.com` | `Cliente123` | Cuenta con una solicitud de Organizador ficticia pendiente ya sembrada. |
| Clientes de la demostración | `…@demo.eventaura.example` | `Cliente123` | 58 clientes con historial de compras: 21 Bronce, 20 Plata y 20 Oro. |
| Organizadores de la demostración | `laura.mendez@`, `diego.sosa@`, `carla.peralta@`, `ramiro.quiroga@`, `ines.correa@` y `gabriel.ortiz@demo.eventaura.example` | `Cliente123` | Uno por productora, con sus sedes y eventos. Ya tienen el primer evento aprobado. |

Ingresos verificados el 24/11/2026: Ana y Paula. El resto de las contraseñas sale de las semillas: los clientes de la demostración copian la de `bronce@`.

Los dos accesos de gestión son distintos a propósito. El Administrador gobierna la plataforma; el Organizador administra únicamente sus locales. Los clientes compran, se suscriben y pueden presentar solicitudes, pero una solicitud pendiente no cambia su perfil ni concede permisos. Las cuentas y contraseñas son de la semilla local, no de producción.

**Cuidado en vivo:**
- cinco contraseñas incorrectas seguidas bloquean la cuenta 15 minutos (RN-04);
- quince minutos sin usar la aplicación cierran la sesión, con aviso 60 segundos antes (RN-46).

## 2. Crear una cuenta, verificarla y recuperar el acceso

### La bandeja simulada: dónde están los códigos

Los códigos de verificación y de recuperación se escriben en archivos de correo, en:

```
%LOCALAPPDATA%\EventAura\BandejaSimulada
```

Abrí esa carpeta en el Explorador de archivos (pegá la ruta en la barra de direcciones) **antes** de empezar esta sección.

**Dónde muestra la ruta la pantalla (decidido por JC el 26/11).** El código prueba que quien lo usa tiene acceso al correo de la cuenta. Si EventAura mostrara dónde leerlo en la **recuperación**, cualquiera frente a la aplicación podría pedir la recuperación de una cuenta ajena e ir a buscar el código: es el agujero que se cerró. Por eso:
- **en la recuperación, la ruta no se muestra nunca;**
- **en la verificación del correo con la sesión iniciada, sí se muestra, y solo si el envío es simulado.** Ahí la cuenta es de quien está usando la aplicación. Con SMTP configurado, el código llega a un correo real y la ruta no aparece.

Está hecho desde `06a9451` (T-39) y se verificó en ejecución el 26/11. Con la sesión iniciada, **Verificar correo** dice «Abrí la carpeta BandejaSimulada (C:\Users\…\AppData\Local\EventAura\BandejaSimulada) y buscá el archivo más reciente». La recuperación no muestra la ruta.

**Qué archivo abrir.** Cada archivo `.eml` tiene por nombre un código largo (un hash) y no la dirección de correo, para que la carpeta no muestre las cuentas. **Tomá el archivo más reciente:** ordená por «Fecha de modificación». Al abrirlo con el Bloc de notas, verificá que la línea `To:` sea la dirección que estás usando. Copiá el número de la línea `Código:`. La línea `Vence:` dice hasta cuándo sirve: 10 minutos.

### El recorrido

1. **Crear la cuenta.** En el acceso, pulsá **Crear cuenta**. Completá Nombre, Apellido, Mail, Contraseña y Confirmar Contraseña con datos propios de demostración. Usá una dirección nueva y una contraseña que supere el medidor, por ejemplo `Rosario#Demo2026`, y pulsá **Registrarse**. **Vas a ver** «Verificá tu correo», el texto «Si la cuenta existe, enviamos un código. Para continuar, abrí fuera de EventAura el correo simulado de esa dirección.» y el campo **Código de verificación**. **Importa** porque el alta solo puede confirmarse con el código recibido por el canal externo simulado.
2. **Verificar el correo.** Abrí el `.eml` más reciente de la bandeja y copiá el código en **Código de verificación**. Pulsá **Confirmar correo**. **Vas a ver** «Correo verificado. Ya podés iniciar sesión y comprar.» y el botón **Volver al acceso**. Si el código está vacío o es incorrecto, aparece «El código no es válido o venció. Solicitá uno nuevo.».
3. **Entrar.** Pulsá **Volver al acceso** e iniciá sesión con la cuenta nueva. La contraseña se ve con asteriscos. **Vas a ver** «Mi cuenta» con el nivel Bronce («Bronce · 0,0 % de descuento», «3 compras para Plata»), «Sin entradas próximas», «Sin inscripciones» y, debajo, «Eventos disponibles».
4. **Pedir la recuperación.** Cerrá sesión y, en el acceso, pulsá **Recuperar contraseña**. Escribí el correo de la cuenta y pulsá **Enviar código**. **Vas a ver** el mismo texto que en el alta: «Si la cuenta existe, enviamos un código. Para continuar, abrí fuera de EventAura el correo simulado de esa dirección.». Con un correo inexistente la respuesta es idéntica y tarda lo mismo, así que la pantalla no revela qué cuentas existen.
5. **Restablecer la contraseña.** Abrí el `.eml` más reciente: su asunto es «Recuperacion de contrasena». Copiá el código en **Código de recuperación**, escribí y confirmá la contraseña nueva y pulsá **Restablecer contraseña**. **Vas a ver** «Listo.», «La contraseña se actualizó.» y «Ya podés iniciar sesión con la contraseña nueva.». Pulsá **Iniciar sesión** y entrá con la contraseña nueva. Cada código vence, se consume una sola vez y pedir otro invalida el anterior.

**Verificado el 24/11/2026:**
- los cinco pasos, con la cuenta `lucia.guion@demo.eventaura.example`, sobre una base armada con la sección 1. Los mensajes son exactamente los que figuran arriba;
- el alta y la recuperación generaron cada una un `.eml` nuevo, el más reciente de la carpeta, con `To:` igual a la cuenta;
- el código vacío dio el mensaje de código no válido;
- después de restablecer, la cuenta entró con la contraseña nueva;
- `errores.log` no registró ningún error durante el recorrido.

**Verificado otra vez el 26/11 a la noche,** sobre el ejecutable de `5890e70` y una base `_Demostracion` nueva con la semilla rehecha (`docs/verificaciones/guion-2026-11-26-noche/`):
- los pasos 4 y 5 con `malena.rios@demo.eventaura.example`: el `.eml` más reciente tenía `To:` igual a la cuenta y el asunto «Recuperacion de contrasena - EventAura»;
- el restablecimiento, con los textos del paso 5;
- el ingreso a «Mi cuenta» con la contraseña nueva;
- la pantalla de recuperación no muestra la ruta de la bandeja.

**Sin verificar en esta pasada:**
- la respuesta con un correo inexistente;
- el tiempo mínimo de respuesta;
- que pedir un código nuevo invalide el anterior.

Esos tres casos los cubren las pruebas automáticas de la batería.

## 3. Comprar de punta a punta

1. **Abrir Brisa Norte.** Iniciá sesión como Paula (`plata@eventaura.com` / `Cliente123`) y, en el menú lateral, pulsá **Eventos disponibles**. Con la semilla de demostración hay 34 eventos futuros: escribí `Brisa` en el buscador y pulsá **Buscar**. En la tarjeta **Brisa Norte en Rosario**, pulsá **Ver entradas**. **Vas a ver** la ficha con su portada, la fecha (60 días después de armar la base) a las 21:00, el local («Galpón 17 · Estévez Boero 600, Rosario») y el mapa con el escenario sobre las zonas de los sectores.
2. **Armar el paquete.** Pulsá la zona **Campo** y después **Armar paquete**. **Vas a ver** el indicador `2 Armá`, «Tu nivel: Plata · 5,0 % de descuento» y la grilla con VIP, Platea y Campo. En la columna **Cantidad (escribí aquí)** de la fila **Campo** escribí `2` y pulsá Enter. Elegir la zona en el mapa no carga la cantidad: hay que escribirla. Pulsá **Ver servicios** y marcá **Hospedaje · $ 45.000**, **Traslado · $ 12.000** y **Seguro de entrada (devolución hasta 48 h antes)**. Dejá **Merchandising** y **VIP** sin marcar.
3. **Comprobar el resumen.** Con la base de la sección 1, el desglose es:

   | Línea | Importe |
   |---|---:|
   | 2 x Campo | $ 50.000,00 |
   | Desc. Plata 5,0 % | -$ 2.500,00 |
   | Subtotal entradas | $ 47.500,00 |
   | Hotel Ríos 1 noche | $ 45.000,00 |
   | Traslado ida y vuelta | $ 12.000,00 |
   | Cargo por servicio | $ 7.125,00 |
   | Seguro (2 entradas) | $ 10.000,00 |
   | **TOTAL** | **$ 121.625,00** |

   El cargo por servicio es el 15 % de las entradas con descuento: los servicios no lo generan. Pulsá **Comprar**.
4. **Pagar.** Se abre **Pago seguro** con «Total a pagar: $ 121.625,00» y la cuenta regresiva de la reserva (10 minutos). Completá titular `Paula Plata`, número `4111 1111 1111 1111`, vencimiento `12/29` y código `123`, y pulsá **Pagar**. **Vas a ver** `4 Listo`, «¡Compra confirmada!», «Pedido EA-…», el comprobante con «TOTAL PAGADO $ 121.625,00» y «Tarjeta •••• 1111», y «2 entradas en PDF con QR: Guardadas en Documentos.». La tarjeta es de prueba: no se procesa ningún cargo.
   **La tarjeta de prueba.** El pago es simulado (`Repo/PasarelaSimulada.cs` y `GestorCompras.ValidarTarjeta`):

   | Campo | Qué acepta | Si no |
   |---|---|---|
   | Titular | Cualquier texto que no esté vacío | «Ingresá el nombre del titular de la tarjeta.» |
   | Número | De 13 a 19 dígitos; se ignoran espacios y guiones. **No se valida Luhn:** cualquier número de ese largo pasa | «El número de tarjeta debe tener entre 13 y 19 dígitos.» |
   | Vencimiento | Exactamente `MM/AA`, **con la barra**: `1228` no sirve. Vale hasta el último día de ese mes | «El vencimiento debe tener el formato MM/AA.» o «La tarjeta está vencida.» |
   | Código | 3 o 4 dígitos | «El código de seguridad debe tener 3 o 4 dígitos.» |

   Con esos datos bien, **cualquier número se aprueba salvo los terminados en `0000`**, que se rechazan con «Rechazada por el emisor (simulación: tarjeta terminada en 0000).» y liberan el cupo (RN-32). **Para la demostración: `4111 1111 1111 1111` · `12/29` · `123` se aprueba; la misma terminada en `0000` (`4111 1111 1111 0000`) se rechaza.** Un error de formato no gasta un intento de pago. Desde `6bd5777` (T-41), **Pago seguro** muestra estos datos de prueba y pone sola la barra del vencimiento: al escribir `1229` queda `12/29`. Verificado en ejecución el 26/11.

5. **Los PDF.** Pulsá **Abrir carpeta**: los tickets están en `Documentos\A1.Tickets EVENTAURA`, uno por entrada (`Ticket_EA-…_Campo_1.PDF`, `…_2.PDF`), cada uno con un QR distinto. Pulsá **Aceptar**: la aplicación vuelve a **Eventos disponibles**.

**Verificado el 24/11/2026:**
- los cinco pasos, con el total exacto de $ 121.625,00 y el pedido EA-000121;
- los dos PDF se decodificaron con `tools/VerificarQrTickets.py`: dos códigos distintos, cada uno igual al texto de su PDF.

**No verificado:**
- **Abrir carpeta**, que abre el Explorador de Windows: se comprobaron los archivos directamente;
- la ficha al pasar el puntero por una zona.

**Atención en pantalla:** dentro de la navegación del cliente, el catálogo y la compra quedan debajo del título «Mi cuenta», corridos hacia abajo. En el catálogo, los botones **Ver entradas** de la primera fila quedan cortados por el borde inferior. Por eso conviene usar el buscador. Está anotado para Codex.

**Pago, Suscripción y Cambiar contraseña (26/11).** **Pago seguro** sigue en Windows Forms. **Mi suscripción** es vista web desde `a9f9c1b`: muestra dos tarjetas de plan, y Enter sobre el plan elegido abre la confirmación. **Cambiar contraseña** sí es vista web (`cambiar-clave.html`), igual que la recuperación (`recuperar-clave.html`).

## 4. Seguro y devolución

**Comprar sin seguro.** Iniciá otra compra de Brisa Norte (1 Campo) y dejá **Seguro de entrada** sin marcar. Al pulsar **Comprar** se abre el cuadro **Seguro de entrada**:

> No agregaste el seguro de entrada. Solo se puede contratar ahora: después de pagar no se puede incorporar.
>
> ¿Continuar sin seguro?

Elegí **Sí** y pagá. Con 1 Campo, Paula paga $ 27.312,50: $ 25.000 menos el 5 %, más el 15 % de cargo. No afirmes que el seguro se puede sumar después: no se puede.

**Devolver una entrada.** Hace falta una compra con seguro, confirmada y a más de 48 horas del evento: la del paso 3 sirve.
1. En **Mis entradas**, elegí el pedido en **Historial Compras**. Abajo aparece «Entradas del pedido EA-…» con la columna **Devolver**.
2. Marcá **Devolver** en una entrada. El botón pasa a **Devolver 1 entrada(s)**: pulsalo.
3. El cuadro **Devolver entradas** dice: «¿Devolver 1 entrada(s)? Se reintegra el precio de cada entrada con su descuento. Si devolvés todas las que quedan, también los servicios. El cargo por servicio y el seguro no se reintegran. La devolución no se puede deshacer.».
4. Elegí **Sí**. **Vas a ver** «Devolución registrada. Se reintegran $ 23.750,00.» y la entrada pasa a **Reembolsada**.

En un pedido sin seguro, la interfaz no deja devolver: aunque marques la casilla, el botón **Devolver** queda deshabilitado.

**Verificado el 24/11/2026:**
- el aviso del seguro y la compra sin seguro (pedido EA-000122, $ 27.312,50);
- la devolución de una entrada del pedido EA-000121, con el reintegro de $ 23.750,00 y el estado Reembolsada;
- el botón deshabilitado en el pedido sin seguro.

**Verificado otra vez el 26/11 a la noche,** con Malena, que es Bronce, sobre el armador web:
- **compra sin seguro:** **Continuar al pago** muestra dentro del armador el aviso «No agregaste el seguro de entrada. Solo se puede contratar ahora: después de pagar no se puede incorporar.», con **Agregar seguro** y **Seguir sin seguro**. Ya no es un cuadro aparte. Con **Seguir sin seguro**, 1 Campo se pagó en EA-000320: $ 25.000 más $ 3.750 de cargo, **$ 28.750,00**. Para Paula, que es Plata, sigue valiendo el importe de arriba;
- **compra con seguro:** EA-000321, 1 Campo, **$ 33.750,00** con «Seguro $ 5.000,00», sin el aviso;
- **devolución:** en **Mis entradas** se elige la tarjeta del pedido y debajo aparece «Entradas del pedido EA-…», con una casilla por entrada. Al marcarla aparece **Devolver 1 entrada(s)**; abre el cuadro **Devolver entradas**, y con **Sí**: «Devolución registrada. Se reintegran $ 25.000,00.» La entrada pasa a **Reembolsada** y la tarjeta dice «devuelto $ 25.000,00».

**Atención en pantalla:** la sección del menú se llama **Mis entradas**, pero el título dice «Mis eventos» y debajo repite «Historial Compras». Está anotado como T-46.

## 5. QR de ingreso y privacidad entre clientes

**El ingreso solo se acepta desde 6 horas antes hasta 12 horas después del evento** (parámetros `INGRESO_HORAS_ANTES` e `INGRESO_HORAS_DESPUES`).

**Con la semilla de demostración desde el 27/11 (T-56) no hay que preparar nada,** si la base se armó el
mismo día.
- **Los eventos:** el Organizador de la demostración tiene **Peña de los viernes** (Galpón 11, empezó
  media hora antes de armar la base) y **Cumbia en el andén** (Galpón 17, hora y media antes).
- **Las entradas:** ocho por evento, con códigos cortos para tipear: `EA-HOY-1-01` a `EA-HOY-1-08` y
  `EA-HOY-2-01` a `EA-HOY-2-08`. Las de número impar ya ingresaron; **las pares están sin usar**.

**Verificado el 27/11 a las 18:21:**
- `EA-HOY-2-02` en Cumbia en el andén: «Ingreso válido. Bienvenido.», y el contador pasó de 4 a 5;
- el mismo código otra vez: «La entrada ya ingresó el 27/11/2026 18:21:40.»;
- `EA-HOY-1-04`, que es de la Peña, en Cumbia: «La entrada corresponde a otro evento.».

El selector arranca en el evento más antiguo, que es Cumbia en el andén.

**Sin la semilla de T-56** (una base vieja, o armada otro día), hay que preparar un evento: lo que
sigue. El formulario **Agregar evento** pide solo la fecha: la hora del evento queda en la hora en que se abrió el formulario (anotado para Codex). Hay dos caminos:
1. **El evento de la sección 7.** Paula, ya Organizadora, crea su evento y Ana lo aprueba. Hay que crearlo el día de la presentación unas horas antes, o crearlo y después ajustar su hora en la base de demostración (nunca en otra base):

   ```sql
   UPDATE Eventos SET Fecha = DATEADD(MINUTE, 180, CAST(GETDATE() AS smalldatetime))
   WHERE Nombre = 'Noche de prueba de ingreso';
   ```

2. **Una entrada para ese evento.** Un cliente (por ejemplo, la cuenta creada en la sección 2) compra una entrada. El código para el control de ingreso está en **Mis entradas**, en la columna **Código**, y en el texto del PDF: empieza con `EA-`.

**El control de ingreso.** Iniciá sesión con el Organizador dueño del evento y pulsá **Control de ingreso**.
1. En **Evento con ingreso abierto** aparecen solo sus eventos dentro de la ventana.
2. Pegá el código en **Código del ticket (lector USB o texto del PDF)** y pulsá **Registrar ingreso**. **Vas a ver** «Ingreso válido. Bienvenido.» y «Ingresos registrados: 1».
3. Repetí el mismo código. **Vas a ver** «La entrada ya ingresó el {dd/MM/aaaa HH:mm:ss}.».

El Administrador de plataforma no tiene locales y no hace el control de ingreso.

**Privacidad entre clientes.** Iniciá como `oro@eventaura.com` y abrí **Mis entradas**: aparecen solo los pedidos de Oscar, y ninguno de los de Paula. La aplicación no ofrece ninguna acción para elegir a otro cliente. Si una operación intenta leer datos de otra cuenta, la regla responde «Solo podés operar sobre los datos de tu propia cuenta.». Ese intento forzado se verifica en la batería; no es un botón de la interfaz.

**Verificado el 24/11/2026**, con el evento «Noche de prueba de ingreso» de Paula, con la hora ajustada por SQL a tres horas después, y la entrada comprada por la cuenta de la sección 2:
- «Ingreso válido. Bienvenido.»;
- el segundo intento: «La entrada ya ingresó el 24/11/2026 16:56:41.»;
- el QR de otro evento: «La entrada corresponde a otro evento.»;
- un código inventado: «El código no existe.»;
- Oscar no ve los pedidos EA-000121 ni EA-000122 de Paula.

**No verificado:**
- el QR reembolsado del mismo evento: el reembolsado disponible era de otro evento y dio «La entrada corresponde a otro evento.», porque ese control va primero;
- una entrada pendiente o vencida;
- el ingreso fuera de la ventana horaria.

## 6. Suscripción, beneficios y lista de espera

1. **Contratar.** Como Paula, abrí **Mi suscripción**. Sin suscripción activa dice «No tenés una suscripción activa.» y muestra los beneficios: seguro de entrada sin cargo, preventa exclusiva y prioridad en las listas de espera, «Sin descuento extra: rige el de tu nivel.». Elegí **Mensual: $ 9.000 por mes** y pulsá **Contratar**. El cuadro dice «¿Contratar el plan Mensual por $ 9.000,00? La suscripción no se renueva automáticamente al vencer.». Elegí **Sí**. **Vas a ver** «Suscripción Mensual contratada. Vence el {fecha}. No se renueva automáticamente.» y «Plan Mensual activo». Con una suscripción activa, **Contratar** queda deshabilitado: no se puede contratar una segunda.
2. **Seguro bonificado.** Armá una compra y marcá **Seguro de entrada**: el resumen muestra «Seguro sin cargo (1 entradas)» y el total no cambia. Para salir sin pagar, pulsá **Volver al listado**: el cuadro pregunta «Si volvés al listado se descarta el paquete que armaste. ¿Querés volver?».
3. **Preventa.** El Organizador puede fijar el fin de la preventa en **Administrar evento** (**Preventa para suscriptores hasta**, **Guardar preventa**). Hasta ese momento, el evento se vende solo a suscriptores.
   1. Como Organizador: **Mis locales**, **Galpón 17**, **Ver eventos**, **Festival del río**,
      **Administrar Evento**. Marcá la casilla de **Preventa para suscriptores hasta**, poné una fecha
      futura y pulsá **Guardar preventa**. **Vas a ver** «Preventa para suscriptores hasta el {dd/MM/aaaa HH:mm}.».
   2. Como Paula **sin suscripción:** la tarjeta del catálogo sigue diciendo «Disponible», sin marca
      de preventa. La ficha sí la nombra: «Preventa para suscriptores hasta {dd/MM HH:mm}». Elegí un
      sector y pulsá **Armar paquete**. **Vas a ver** ««Festival del río» está en preventa exclusiva para
      suscriptores hasta el {dd/MM/aaaa} a las {HH:mm}. Contratá una suscripción desde «Mi suscripción» o
      volvé cuando termine la preventa.», y no se abre el armador.
   3. Con la suscripción contratada (paso 1), lo mismo abre el armador con el paquete en cero.

   **Verificado el 27/11 a las 18:56**, con la preventa hasta el 01/12/2026 18:56
   (`docs/verificaciones/guion-2026-11-27/preventa-*.png`). Que el catálogo no marque la preventa
   queda en T-55.
4. **Lista de espera.** Buscá **Clásico Rosarino** (agotado: la ficha muestra los tres sectores «AGOTADO») y pulsá **Armar paquete**.
   1. **Vas a ver** «Entradas agotadas. Anotate en la lista de espera. Los avisos de disponibilidad se muestran al iniciar sesión.».
   2. Pulsá **Anotarme en la lista de espera**. **Vas a ver** «Te anotaste en la lista de espera de «Clásico Rosarino». Podés consultar tu posición. Si vuelve a haber entradas, te lo mostramos al iniciar sesión.», y el botón pasa a **Ya estás en la lista de espera**.
   3. Pulsá el enlace **Consultar mi posición**, sobre el texto subrayado. **Vas a ver** «Tu posición actual en la lista es {N}.».
   4. En **Inicio**, la tarjeta **Lista de espera** muestra los eventos y la cantidad de inscripciones. Con la semilla de demostración, la lista de Clásico Rosarino ya tiene tres clientes anotados; Paula no está en ninguna hasta este paso.
5. **Prioridad temporal.** Cuando se devuelve una entrada de un sector agotado, durante 15 minutos el cupo liberado se reserva para los suscriptores anotados en la lista de ese evento. No hay forma de adelantar el reloj: para mostrarlo en vivo hay que esperar 15 minutos. Si no, explicá la regla y mostrá el caso de la batería. No digas que la posición garantiza ser el único comprador, ni que se manda un correo externo.

**Verificado el 24/11/2026:**
- la contratación del plan mensual (vence el 24/12/2026) y **Contratar** deshabilitado después;
- «Seguro sin cargo» en el resumen;
- el cuadro de «Volver al listado»;
- anotarse en Clásico Rosarino, la posición 1 y la tarjeta del inicio con «2 inscripciones».

**Verificado otra vez el 26/11 a la noche (paso 1, vista web de `a9f9c1b`):**
- con el foco en **Mensual**, **Enter** abre el cuadro **Contratar suscripción**;
- con **Sí**, la pantalla pasa a «Plan Mensual activo · Vence el 26/12/2026 · No se renueva automáticamente»;
- **Contratar** desaparece y queda **Cancelar suscripción**: ya no es un botón deshabilitado;
- no apareció un segundo cuadro de éxito: la confirmación es ese texto en la pantalla.

**Codex está reemplazando estos cuadros del sistema por diálogos propios.** Cuando lo entregue, este paso hay que
volver a recorrerlo.

**No verificado:**
- la prioridad temporal (paso 5), que necesita 15 minutos de espera real.

## 7. Tres perfiles y administración

### Solicitar ser Organizador

1. Iniciá sesión con una cuenta Cliente sin solicitud pendiente, por ejemplo Paula, y pulsá **Solicitar ser Organizador**. Se abre la ventana **Solicitar perfil de Organizador**.
2. Completá:
   - responsable: `Persona Ficticia de Demostración`;
   - CUIT: `30000000007`;
   - teléfono: `+5493410000000`;
   - nombre del local: `Local Ficticio de Demostración`;
   - dirección: `Dirección inventada 000, Rosario`;
   - capacidad: `500`;
   - CBU: `0000000000000000000000`.

   Son valores de demostración con dígitos verificadores válidos: no ingreses datos reales.
3. Pulsá **Enviar código**. **Vas a ver** «Si el teléfono es válido, guardamos un SMS simulado fuera de EventAura. Abrí el archivo del mensaje para continuar.». El código **no** aparece en el formulario: está en un archivo `.sms.txt` de la misma carpeta de la bandeja simulada (sección 2), el más reciente, con las líneas «SMS simulado para +54…», «Código:» y «Vence:». Copialo en **Código de verificación** y pulsá **Confirmar teléfono**. **Vas a ver** «Teléfono verificado.».
4. Pulsá **Adjuntar documentación** y, en el cuadro **Elegí la documentación**, elegí `Pruebas/Capturas-Fase8b/despues-100/frmMenuCliente.png` (26 KB). **Vas a ver** «Documentación adjunta y validada.».
5. Pulsá **Enviar solicitud**. **Vas a ver** «Recibimos tu solicitud. Tu cuenta sigue siendo Cliente mientras esté pendiente.», sin número de solicitud. La semilla de demostración trae además solicitudes pendientes, por ejemplo la de Bruno para «Espacio Ribera», si querés mostrar la revisión sin crear otra.

**No muestres en vivo un rechazo de este formulario.** Hoy, un CUIT inválido, el teléfono sin confirmar o un código de teléfono incorrecto muestran «Ocurrió un error inesperado y la operación no se completó…», en lugar del mensaje de la regla (anotado para Codex). La solicitud no se guarda, pero el mensaje es engañoso.

### Revisar solicitudes — Administrador de plataforma

Iniciá como Ana (`admin@eventaura.com` / `Admin1234`) y pulsá **Solicitudes de organizador**.
1. Se abre **Revisión de solicitudes**: a la izquierda, la lista de locales pedidos; en el centro, el responsable, el CUIT, el teléfono, el local, la dirección, la capacidad, el CBU o alias y la documentación; a la derecha, la imagen adjunta.
2. Elegí la solicitud y escribí un motivo en el cuadro, debajo de «Escribí un motivo antes de aprobar o rechazar.».
3. Pulsá **Aprobar y crear local**. **Vas a ver** «Solicitud aprobada y local creado.».

Al volver a iniciar sesión, la cuenta entra como Organizador: «Tu espacio de organización», con su local.

**No pulses Rechazar con el motivo vacío:** hoy muestra «Ocurrió un error inesperado…» en lugar de «Escribí el motivo del rechazo.». La solicitud no se rechaza, pero el mensaje es engañoso (anotado para Codex).

### Locales, eventos y revisión del primer evento — Organizador

1. Como el Organizador nuevo, pulsá **Mis locales**, elegí el local y pulsá **Ver eventos**. Sin eventos dice «Todavía no hay eventos en este local. Creá uno para empezar a ofrecer entradas.».
2. Pulsá **Agregar Evento**. Completá **Nombre evento**, la **Fecha** (solo el día: ver la sección 5) y la **Categoría**, y pulsá **Registrar**. **Vas a ver** «Evento guardado como borrador. Agregale un sector para publicarlo.» y el evento en estado **Borrador**.
3. Elegilo y pulsá **Administrar Evento**. Si pulsás **Publicar** sin sectores: «No se puede publicar el evento: necesita al menos un sector con capacidad mayor que cero.». Pulsá **Agregar sector**, completá **Nombre**, **Capacidad** y **Precio**, en ese orden en pantalla, y pulsá **Agregar sector**. **Vas a ver** «Sector agregado correctamente. Ya podés asignarle entradas.». Pulsá **Volver**.
4. Pulsá **Publicar**. Como es el primer evento de un Organizador nuevo: «El primer evento se envió a revisión del Administrador.». El evento queda **EnRevision**: no aparece en el catálogo; al buscarlo, un cliente ve «No encontramos eventos para esa búsqueda…».
5. **Rechazo.** Ana pulsa **Eventos en revisión**: se abre **Primer evento de cada organizador**, con el nombre, la fecha y «Al aprobarlo, aparece en el catálogo. Si se rechaza, vuelve a Borrador con el motivo.». Si pulsa **Rechazar y devolver** sin motivo: «Escribí el motivo del rechazo.», y el evento no cambia. Con el motivo escrito en **Motivo del rechazo (obligatorio)**, el evento vuelve a **Borrador** y la lista dice «No hay eventos pendientes.».
6. El Organizador ve el evento en **Borrador**, con el motivo en la columna **Motivo del rechazo**. Lo corrige y vuelve a pulsar **Publicar**: como todavía no tuvo un evento aprobado, vuelve a **EnRevision**.
7. **Aprobación.** Ana pulsa **Aprobar y publicar**: el evento queda **Publicado** y aparece en el catálogo.

El Organizador de la semilla (`organizador@eventaura.com`) ya tiene una publicación aprobada: sus eventos nuevos pasan directo a **Publicado**.

### Administración de plataforma

En el panel de Ana se ven los indicadores globales y los pendientes de revisión.
- **Reportes globales** consulta todos los eventos.
- **Registro de auditoría** muestra quién hizo qué, sobre qué entidad, cuándo y con qué resultado. **Atención:** hoy la columna **Fecha y hora** muestra la hora UTC, tres horas más que la de la PC (anotado para Codex). Si el jurado lo nota, explicalo así.
- **Crear administrador** crea otra cuenta privilegiada.

El Administrador revisa solicitudes y aprueba primeros eventos, pero no administra locales ni controla ingresos.

**Verificado el 24/11/2026:**
- el recorrido de la solicitud de Paula, con el código del `.sms.txt`, el adjunto y el envío;
- la aprobación por Ana y el ingreso de Paula como Organizador;
- la creación del evento, publicar sin sectores, el sector y el envío a revisión;
- que el evento no está en el catálogo mientras está en revisión;
- el rechazo sin motivo y con motivo;
- el evento en Borrador con el motivo, la republicación a revisión y la aprobación hasta Publicado;
- el registro de auditoría, con las acciones de los tres perfiles en orden («Gestión de eventos: aprobar primer evento», «enviar a revisión», «rechazar primer evento», «Inicio de sesión»);
- el mensaje genérico en los rechazos del formulario de solicitud y en el rechazo de solicitud sin motivo.

**No verificado:**
- el aviso de éxito de **Aprobar y publicar** y el de **Rechazar y devolver**: no se llegó a leer, pero el estado del evento se confirmó en la base;
- **Reportes globales**, **Crear administrador** y los reportes del Organizador;
- **Registrar local** desde el Organizador.

## 8. Lo que tiene que fallar

Probá estos rechazos solo con datos de demostración. Los textos entre comillas son el mensaje esperado; algunos agregan una fecha, nombre o cantidad dinámica indicada entre llaves. La columna «24/11» dice si se vio en pantalla el 24/11/2026.

| Qué intentar | Respuesta que tiene que aparecer | 24/11 |
|---|---|---|
| Iniciar sesión con un correo existente y contraseña incorrecta; repetir con uno inexistente | En ambos casos, exactamente `Mail o contraseña incorrectos.`, en el mismo tiempo. No se muestra el número de intentos restantes. | Sí, los dos casos, 1,2 s cada uno |
| Registrar un correo que ya pertenece a una cuenta | La pantalla responde igual que con un correo nuevo («Verificá tu correo», «Si la cuenta existe, enviamos un código…»), para no revelar qué cuentas existen. No se crea una segunda cuenta. | Sí. El guion anterior decía `Ya existe una cuenta registrada con ese mail.`: ese mensaje ya no se muestra en el alta |
| Comprar desde una cuenta sin correo verificado | `Verificá tu correo antes de iniciar una compra.` | No |
| Registrar dos veces el mismo QR | `La entrada ya ingresó el {dd/MM/aaaa HH:mm:ss}.` | Sí; 27/11 también, con `EA-HOY-2-02` |
| Devolver una entrada ya ingresada | `No podés devolver una entrada que ya se usó para ingresar.` | No |
| Devolver sin seguro | La interfaz no lo permite: el botón **Devolver** queda deshabilitado. La regla responde `Solo se pueden devolver entradas con seguro, y el seguro se contrata únicamente durante la compra.` (batería). | Sí, el botón deshabilitado |
| Intentar agregar seguro después de pagar | No se ofrece esa operación; el seguro solo se decide durante el armado. | Sí, el aviso del armado |
| Un cliente leer u operar datos de otra cuenta | `Solo podés operar sobre los datos de tu propia cuenta.` | No; solo se vio que Oscar no ve los pedidos de Paula |
| Controlar el ingreso de un evento ajeno | `Solo podés controlar el ingreso de eventos de tus locales.` | No |
| Comprar durante la preventa con una cuenta no suscriptora | `«{evento}» está en preventa exclusiva para suscriptores hasta el {dd/MM/aaaa a las HH:mm}. Contratá una suscripción desde «Mi suscripción» o volvé cuando termine la preventa.` | **27/11: sí**, Festival del río |
| No suscriptor intenta comprar un cupo liberado dentro de los 15 minutos de prioridad | `El lugar liberado está reservado temporalmente para suscriptores inscriptos en la lista de espera. Intentá al finalizar la ventana de prioridad.` | No |
| Suscriptor intenta anotarse cuando aún quedan entradas | `El evento todavía tiene entradas: la lista de espera se habilita cuando se agota.` | No |
| Anotarse en la lista de espera de un evento pasado o no publicado | `El evento ya pasó o no está publicado: no admite inscripciones en la lista de espera.` | No |
| Ingresar un código de verificación o recuperación incorrecto, vencido o ya consumido | `El código no es válido o venció. Solicitá uno nuevo.` | Sí, con el código vacío |
| Usar una contraseña por debajo del mínimo de fortaleza | `La contraseña no alcanza la fortaleza mínima. Sumá variedad de mayúsculas, minúsculas, números o símbolos.` | No |
| Intentar contratar una segunda suscripción activa | La interfaz no lo permite: **Contratar** queda deshabilitado. La regla responde `Ya tenés una suscripción activa: no se pueden tener dos al mismo tiempo.` (batería). | Sí, el botón deshabilitado |
| Comprar más entradas que las disponibles | `En el sector {sector} quedan {N} entradas.` | Sí: «En el sector General quedan 2 entradas.» (Taller de fotografía urbana) |
| Comprar más de seis entradas en una operación | `Se pueden comprar como máximo 6 entradas por operación.` | Sí |
| Pagar servicios sin entradas | **Comprar** queda deshabilitado sin entradas. La regla responde `El paquete debe tener al menos una entrada: los servicios no se venden solos.` (batería). | Sí, el botón deshabilitado |
| Cliente con una solicitud pendiente intenta abrir funciones de Organizador | `Esta operación es solo para el Organizador.` La cuenta conserva el perfil Cliente hasta la aprobación; el menú del cliente no ofrece esas funciones. | No |
| Organizador intenta revisar una solicitud o aprobar un evento | `Esta operación es solo para el Administrador` | No |
| Administrador intenta una operación exclusiva del Organizador | `Esta operación es solo para el Organizador.` | No |
| Publicar un evento sin sectores con capacidad positiva | `No se puede publicar el evento: necesita al menos un sector con capacidad mayor que cero.` El evento queda en Borrador. | Sí |
| CUIT con dígito verificador incorrecto | `El CUIT no es válido. Revisá sus 11 dígitos y el dígito verificador.` **Aparece en el shell, detrás del diálogo**, durante 3 s (T-77): para verlo, corré el diálogo a un costado. | **27/11: sí**, con `20123456781` |
| CBU con dígitos verificadores incorrectos, o alias de menos de 6 caracteres | `Ingresá un CBU válido de 22 dígitos o un alias bancario de 6 a 20 caracteres.` Detrás del diálogo (T-77). **Ojo:** 22 ceros pasa, porque sus dígitos verificadores dan bien. | **27/11: sí**, con `1234567890123456789012` y con `ab` |
| Enviar la solicitud sin documentación adjunta | `Completá los datos del responsable y del local.` No dice que falta la documentación (T-55). Detrás del diálogo | **27/11: sí** |
| Enviar la solicitud sin confirmar el teléfono | `Verificá este teléfono con el código enviado antes de presentar la solicitud.` Detrás del diálogo (T-77) | **27/11: sí** |
| Código de teléfono incorrecto | **Hoy se ve** el mensaje genérico en lugar del de la regla. | Sí: mensaje genérico |
| Adjuntar un archivo que no sea PNG o JPEG, o que supere 512 KB | Debería ser `Adjuntá una imagen PNG o JPEG válida, comprimida y de hasta 512 KB.`. Usa el mismo camino que el CUIT. | No; probablemente da el mensaje genérico |
| Rechazar una solicitud con el motivo vacío | Debería ser `Escribí el motivo del rechazo.`. **Hoy se ve** el mensaje genérico. | Sí: mensaje genérico |
| Vender un evento en revisión o no publicado | No aparece en el catálogo. La regla responde `El evento no está disponible para la venta: ya pasó o no está publicado.` (batería). | Sí, que no aparece |
| Aprobar otra vez un evento que ya no está en revisión | `El evento ya no está pendiente de revisión.` | No |
| Rechazar un evento en revisión sin escribir un motivo | `Escribí el motivo del rechazo.` El evento no cambia de estado. | Sí |
| Un Organizador intenta rechazar su propio evento o el de otro | `Esta operación es solo para el Administrador` | No |
| Comprar en un evento pasado o no publicado | `El evento no está disponible para la venta: ya pasó o no está publicado.` | No |
| Usar un QR inexistente | `El código no existe.` | Sí |
| Usar un QR de otro evento | `La entrada corresponde a otro evento.` | Sí; 27/11 también, con `EA-HOY-1-04` |
| Usar un QR reembolsado del mismo evento | `La entrada está reembolsada.` | No |
| Usar una entrada pendiente o vencida | `La entrada está pendiente o vencida.` | No |
| Registrar un ingreso fuera de la ventana | `Fuera del horario de ingreso o evento no disponible.` | No |

## 9. Duración y límites de la demostración

| Parte | Tiempo aproximado |
|---|---:|
| Preparación, compilación y acceso | 5–10 min si la base ya existe; más si hay que crearla |
| Registro, verificación y recuperación | 4–6 min |
| Compra completa y comprobantes | 5–7 min |
| Ingreso y devolución | 4–6 min |
| Suscripción y lista de espera | 4–6 min; 15 minutos adicionales para observar en vivo el vencimiento de prioridad |
| Solicitud de Organizador y revisión por plataforma | 7–10 min |
| Local y evento del Organizador, publicación y revisión del primer evento | 5–8 min |
| Reportes propios/globales, auditoría y alta de administrador | 5–7 min |
| Rechazos seleccionados | 3–5 min |

El recorrido completo dura unos **42–65 minutos**, sin contar preparación de base ni los 15 minutos de espera real de prioridad. Para una exposición de quince minutos, elegí compra y comprobante, ingreso de un QR, el panel del Organizador, y el panel del Administrador mostrando la solicitud/evento en revisión y la auditoría. El alta de cuenta, recuperación y la solicitud nueva pueden quedar para preguntas o una segunda pasada.

## 10. Cosas que no conviene presentar como si fueran otra cosa

- La bandeja de correo es simulada; no llega un mensaje a Internet. `EnviadorSmtp` existe, pero no está activado ni configurado.
- El pago está simulado; no hay autorización bancaria ni cargo real.
- La prioridad funciona con una ventana real de 15 minutos. Si no querés esperar, explicá la regla y mostrale los casos de la batería; no cambies la hora de la base y digas que transcurrieron 15 minutos.
- El rediseño de navegación de una sola ventana cubre el recorrido del cliente. Las pantallas de administración todavía se abren como formularios separados.
- Las portadas de la semilla son generadas. La carga de imagen propia se demuestra desde administración con un archivo de imagen válido.
- No fuerces errores editando la base durante la presentación ni uses una compra ya reembolsada para probar ingreso. Para el QR, prepará antes un evento dentro de la ventana de ingreso y una entrada confirmada y no usada (sección 5).
- Los rechazos del formulario de solicitud de Organizador ya dan el mensaje de la regla (verificado el 27/11), pero aparecen en el shell, detrás del diálogo, y duran 3 s (T-77). Hasta que se corrija, si los mostrás, corré antes el diálogo a un costado.
