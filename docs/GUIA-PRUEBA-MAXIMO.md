# Guía para probar EventAura (`muestra-6`)
> **Para la demostración del 15/12 se usa `muestra-6`.** `muestra-7` no se creó (13/12): ver `docs/verificaciones/b3/B3-MEJORAS.md`.

Para JC y Máximo. Cada uno la prueba en su PC, por separado. Lleva unos 20 minutos la primera vez y 10 las siguientes.
Clonar y compilar se ejecutaron el 01/12/2026 desde GitHub, en una carpeta nueva: clonar 9 s, compilar 4 s más (con los
paquetes ya descargados; la primera vez tarda más) y armar la base 1 s.

**Qué es `muestra-6`:** la versión **definitiva** para probar, presentar y tomar las capturas. El código es el de
`8a1e0e1` (12/12): **546 de 546** pruebas en dos corridas seguidas, desde un clon limpio (13/12). Trae la cartelera de
demostración de **52 eventos** con fotos, filtros y búsqueda sin tildes, el mapa de sectores, el QR en Mis entradas, el tope de capacidad
con «quedan N» al agregar un sector y RPT-05 con todo el historial. **No tiene defectos P1 ni P2 conocidos.** Lo que ya
se sabe está en `docs/verificaciones/b3/LEEME.md`, `docs/NOTAS-MUESTRA-5.md` y en el punto 5: **no hace falta reportarlo**.

## 1. Clonar en una carpeta corta

```powershell
git clone -b muestra-6 https://github.com/MaximoAmbro/TrabajoDeDiploma.git C:\EventAura
cd C:\EventAura
git describe --tags             # tiene que decir muestra-6
```

- Git avisa «refs/tags/muestra-6 … is not a commit!» y «detached HEAD»: **es normal**, porque es una etiqueta.
- La carpeta tiene que ser corta (`C:\EventAura`). Con una ruta larga no compila.
- Es una copia aparte: no toca tu carpeta de trabajo ni tu `App.config`.

## 2. Abrir la demostración: una sola orden

**Para ver la demostración, ejecutá `tools\IniciarDemostracion.ps1`.** Es el único camino: no hace falta compilar
aparte, ni armar la base a mano, ni editar ningún `.config`. En la carpeta del paso 1:

```powershell
powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -Servidor '<tu instancia>'
```

- **`-Servidor`:** la instancia de SQL Server de tu PC. Si no lo ponés, prueba `.\SQLEXPRESS`, la instancia del
  `Visual.exe.config` compilado y `(localdb)\MSSQLLocalDB`, en ese orden, y usa la primera que responde.
- **Qué hace:**
  1. comprueba SQL Server;
  2. **borra y vuelve a crear `BddEventAura_Demostracion`** con fechas relativas a hoy. No toca `BddEventAura` ni
     `BddEventAura_Pruebas`;
  3. compila si hace falta. La primera vez tarda unos minutos porque descarga los paquetes;
  4. copia el ejecutable a `%LOCALAPPDATA%\EventAura\Demostracion` y apunta **solo esa copia** a la base de
     demostración. Tu `Visual\bin\Debug` y tu `App.config` quedan como estaban;
  5. abre la aplicación e imprime la tabla de cuentas.
- **Qué tiene que decir antes de abrir:** 2 eventos con el ingreso abierto, 8 entradas `EA-HOY` sin usar, una tabla
  de eventos por categoría con **TOTAL 60** (58 de cartelera y 2 en revisión), **52 eventos futuros en el
  catálogo** y **«Problemas: ninguno»**. Si encuentra un problema, no abre la aplicación.
- **Hacelo el mismo día que probás:** el control de ingreso cierra 12 horas después de que empieza el evento.
- **Para volver a empezar de cero**, cerrá la aplicación y repetí la orden. **Para volver a abrirla sin perder lo
  que hiciste**, agregá `-SinRearmar`.
- Si dice que la demostración ya está abierta, cerrala con la X y repetí.

> **Las cuentas que creaste en otra base no existen en la demostración; usá las cuentas de la tabla.**
> **Mirá la barra de título:** tiene que terminar en «· Demostración». Si dice «· Trabajo», o si ves 2 eventos y no
> 52, abriste tu base de trabajo y no la de demostración: cerrá esa ventana y usá la orden de arriba.

### Correo de verificación: real o simulado

- **Simulado** (lo que hace la orden de arriba, o con `-Simulado`): el código de una cuenta nueva queda en un archivo
  de `%LOCALAPPDATA%\EventAura\BandejaSimulada`. No hace falta internet.
- **Real** (`-CorreoReal`): el código llega al correo de la persona que crea la cuenta, enviado desde la cuenta de
  Gmail de EventAura (smtp.gmail.com, puerto 587, STARTTLS). La orden pide la **contraseña de aplicación** de esa
  cuenta, que JC te pasa en persona:

  ```powershell
  powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -Servidor '<tu instancia>' -CorreoReal -Remitente '<cuenta de Gmail de EventAura>'
  ```

  Antes de abrir, prueba la cuenta con Gmail **sin mandar ningún correo** e imprime el modo activo: «Modo de
  correo: REAL» con el remitente enmascarado. Si Gmail no responde o rechaza la contraseña, avisa y pregunta si seguís
  en simulado.
- **Seguridad:** la contraseña se escribe con los caracteres ocultos y vive solo en la memoria de la orden y de la
  aplicación que abre. No se guarda en disco, ni en `errores.log`, ni en la consola. Al cerrar la aplicación,
  desaparece: la próxima vez se vuelve a pedir.
- **Si el correo no sale** (sin internet, Gmail caído): la pantalla dice «No pudimos enviar el correo. Revisá tu
  conexión y reintentá.», la aplicación sigue abierta y el código no se gasta. Para seguir sin internet, cerrá y abrí
  con `-Simulado`.
- **El SMS** del teléfono del Organizador es simulado en los dos modos: queda en un archivo de la misma carpeta.
- **Entre ejecuciones:** la orden **borra y vuelve a crear** la base de demostración, así que las cuentas, compras y
  eventos que creaste antes **se pierden** (por eso recuperar la contraseña de una cuenta creada ayer no manda código:
  esa cuenta ya no existe; con correo real llega un aviso «No encontramos una cuenta»). Para conservarlos, abrí con
  `-SinRearmar`. Las cuentas de la tabla de abajo siempre están.
- Mirá también **correo no deseado**: un remitente nuevo de Gmail puede caer ahí la primera vez.

## 3. Cuentas

| Perfil | Mail | Contraseña |
|---|---|---|
| Cliente (Plata) | `plata@eventaura.com` | `Cliente123` |
| Cliente (Oro) | `oro@eventaura.com` | `Cliente123` |
| Organizador | `organizador@eventaura.com` | `Cliente123` |
| Administrador | `admin@eventaura.com` | `Admin1234` |

Cinco contraseñas mal bloquean la cuenta 15 minutos. Quince minutos sin usar la aplicación cierran la sesión.
**Tarjeta de prueba:** `Paula Plata`, `4111 1111 1111 1111`, `12/29`, `123`. La terminada en `0000` se rechaza. Nunca una real.

## 4. El recorrido de 10 minutos

La columna «Qué mirar» es lo que tiene que pasar. Si algo no pasa, anotalo con la plantilla del punto 6.

### Cliente (5 minutos): `plata@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 0:00 | Bienvenida y acceso | **Iniciar sesión** y, **sin hacer clic**, escribí la cuenta de Paula; Enter | Lo que escribís aparece en «Mail». Entra sin pantalla negra. La contraseña no se ve; el ojo la muestra |
| 0:45 | Inicio | Leé las tarjetas | «Plata», 5 % de descuento, próximas entradas, lista de espera. Nada cortado |
| 1:15 | Eventos disponibles | Buscá `jazz`, **Ver entradas** | 52 eventos sin filtro, cada uno con su foto; con `jazz`, uno, con pocas entradas. «Ver entradas» se ve entero |
| 1:45 | Ficha del evento | Elegí el sector, **Armar paquete** | El mapa marca el sector elegido y cuántas quedan |
| 2:15 | Armador | Sumá una entrada y, si hay, un servicio. **Continuar al pago** | El total cambia al tocar; descuento 5 %, cargo 15 %. El aviso del seguro no empuja el botón |
| 3:00 | Pago | **Seguir sin seguro**, datos de prueba, **Pagar** | La barra del vencimiento se pone sola; el reloj baja desde 10:00 |
| 3:45 | Compra confirmada | Leé, **Abrir carpeta** y **Volver a eventos** | Pedido `EA-…`, total, «•••• 1111». Se abre la carpeta con un PDF por entrada |
| 4:15 | Mis entradas | Mirá el pedido recién hecho | Está arriba, con sus entradas. **Ver QR** muestra el QR de cada una. Sin seguro, no deja devolver |
| 4:40 | Mi suscripción | **Mensual**, **Contratar**, y Esc en el cuadro; después, de nuevo y confirmá | Esc cierra solo el cuadro. Al confirmar: «Plan Mensual activo» |
| 5:00 | Clásico Rosarino | Buscalo, **Ver entradas**, **Ver lista de espera**, **Anotarme** | Dice agotado y deja anotarse. Después, «Ya estás en la lista de espera» |

### Organizador (2 minutos): **Cerrar sesión** y `organizador@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 5:45 | Inicio | Mirá los indicadores | Son solo de sus locales |
| 6:00 | Control de ingreso | Elegí **Peña de los viernes**, escribí `EA-HOY-1-02`, Enter; y otra vez el mismo | «Ingreso válido. Bienvenido.» y después «La entrada ya ingresó el…» |
| 6:40 | Control de ingreso | Elegí **Cumbia en el andén** y escribí `EA-HOY-1-04`. Después, **Registrar ingreso** con el campo vacío | «La entrada corresponde a otro evento.» Con el campo vacío, el foco vuelve al campo y el escaneo siguiente funciona |
| 7:00 | Mis locales | **Mis locales**, **Galpón 17**, **Ver eventos**, **Administrar Evento**; cerrá cada una con la X | La X vuelve a la pantalla anterior; no cierra la aplicación |

### Administrador (3 minutos): **Cerrar sesión** y `admin@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 7:45 | Panel de plataforma | Mirá los indicadores y los pendientes | Carga en menos de un segundo |
| 8:00 | Eventos en revisión | **Ciclo de cantautoras del río**: **Aprobar y publicar**. En el otro, rechazá sin motivo | El aprobado sale de la lista. Sin motivo: «Escribí el motivo del rechazo.» |
| 8:45 | Solicitudes de organizador | Elegí una y leé los datos | Responsable, CUIT, local, CBU y la imagen adjunta |
| 9:15 | Registro de auditoría | Buscá la aprobación recién hecha | Está, con el correo y la hora de la PC |
| 9:40 | Reportes globales | RPT-01, **Generar**, **Exportar PDF** | Gráfico y tabla; el PDF queda en `Documentos\A1.Reportes EVENTAURA` |

## 5. Ya anotado: no hace falta reportarlo

La lista completa, con prioridad, está en `docs/NOTAS-MUESTRA-5.md`. Todas son P3. Las más visibles:

| Qué vas a ver | Ticket |
|---|---|
| Los formularios marcan un error por vez | T-166 |
| La sesión inactiva tarda más de 15 minutos en cerrarse si la pantalla cambió sola (por ejemplo, al vencer una reserva) | T-182 |
| Reportes: con un solo evento con cupo, la lectura de RPT-05 dice «1 de los 1 eventos no están agotados» | T-185 |
| Reportes globales achicado al mínimo: se cortan «Hasta» y la casilla de RN-10 | T-186 |
| Auditoría con nombres internos («TelefonoOrg») | T-172 |
| «Mi cuenta» y el panel del Organizador no se agrandan ni se maximizan | T-133 |
| Solicitar ser Organizador: rótulos y campos un poco desalineados | T-135 |
| Al abrir algunas pantallas, el foco queda en el título y no en el primer campo: hacé clic en el campo | T-136 |
| Los enlaces son chicos, no tienen letra de acceso y no cambian con el contraste alto de Windows | T-137 |
| Ficha: barra horizontal al elegir un sector; restos de dibujo después de un aviso | T-116 |
| Pago: la vista no ocupa todo el ancho | T-87 |
| Armador: el desglose esconde el cargo en una barra propia | T-88 |
| Crear administrador: los dos ojos salen como un cuadro vacío | T-84 |
| Listas de espera (Organizador) sigue en Windows Forms, con el mismo tema | T-71 |
| Las animaciones no se ven si Windows las tiene apagadas | Configuración de Windows |

**Con escala de Windows al 150 % nadie lo probó todavía.** Si tu PC está al 150 %, decilo en el reporte.

## 6. Plantilla para reportar un problema

Copiá esto, uno por problema. Máximo se los pasa a JC.

```text
PROBLEMA N.º __            Quién: ______   Fecha y hora: ______
Pantalla:
Cuenta con la que entré:
Qué hice (paso por paso):
1.
2.
Qué esperaba:
Qué pasó (texto exacto del mensaje, si hubo):
¿Se repite? siempre / a veces / una sola vez
Escala de Windows (100 / 125 / 150 %):
Captura: solo la ventana de EventAura (Alt + Impr Pant)
```

- **La captura, con Alt + Impr Pant**: copia solo la ventana activa. No mandes el escritorio completo: el repositorio es público.
- Si la aplicación se cerró sola o mostró «Ocurrió un error inesperado», sumá las últimas líneas de
  `%LOCALAPPDATA%\EventAura\errores.log`. Ese archivo no guarda contraseñas ni códigos.
- Para empezar de cero, cerrá la aplicación y repetí la orden del paso 2.
