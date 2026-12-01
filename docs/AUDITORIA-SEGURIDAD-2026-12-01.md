# Auditoría de seguridad dirigida, 01/12/2026

Claude Code, a pedido de JC. Sobre el código de `muestra-2` (`7cc5c99`; último commit de producto, `49e4976`), desde un clon
limpio. No se tocó `Visual/`, `Repo/` ni `Datos/`. Complementa `AUDITORIA-SEGURIDAD.md` (11/11) y
`AUDITORIA-RIESGOS-DEFENSA.md` (24/11). Los números de línea son de `49e4976`.

## Cómo se probó

- **Ejecutando, desde afuera:** un programa aparte, con los `.dll` compilados y la API pública de `Negocio`, sin acceso a lo
  interno (ve lo mismo que ve `Visual`). Llama a las operaciones sin sesión, con otro perfil, con ids ajenos y con objetos
  alterados. Base `BddEventAura_T56_Demostracion`, de pruebas. Programa y salidas:
  `docs/verificaciones/seguridad-2026-12-01/`.
- **En pantalla**, sobre `Visual.exe`, lo que depende de la interfaz. Y **leyendo**: cada renglón dice cuál.
- **Límite, como en noviembre:** la aplicación se conecta directo a SQL Server con la cuenta de Windows de quien la usa. Quien
  puede ejecutar código propio contra los `.dll` también puede abrir la base. Por eso **lo que no se alcanza desde la interfaz
  no pasa de P2**, aunque el efecto sea grave.

## Estado después del arreglo (01/12, `64573ae`)

**Los dos P1 y los siete P2 cierran, verificados ejecutando** (`docs/TICKETS.md`, «Verificación de `64573ae`»). SEG-22 y SEG-23, hechos en `BaseDatos/`. SEG-10 a SEG-21 siguen abiertos (P3).
Lo que sigue describe `muestra-2`, antes del arreglo.

## Resumen

| Severidad | Cantidad | Cuáles |
|---|---|---|
| P0 | 0 | — |
| **P1** | **2** | SEG-01 (T-120) y SEG-07 (T-126) |
| P2 | 7 | SEG-02 a SEG-06, SEG-08 y SEG-09 (T-121 a T-125, T-127 y T-128) |
| P3 | 14 | SEG-10 a SEG-23 (T-129, agrupados; dos son de JC) |

**Lo que resistió:** 181 intentos rechazados de 187 llamadas con otro perfil o con ids ajenos. Los 6 que pasaron son dos
por diseño o sin regla que los prohíba (SEG-18) y los de SEG-19, SEG-20. **RN-48 y RN-49 se cumplen en `Negocio`, no solo en el menú.**

---

## P1

### SEG-01 · Un Organizador puede dejar sin el reporte de ventas al Administrador · T-120
- **Qué pasa:** un local acepta cualquier capacidad hasta 2.147.483.647. La suma de los sectores se hace en `int`: dos de
  2.000.000.000 desbordan a un número negativo y **pasan** el control de RN-38. Desde ese momento **RPT-01 global falla para el
  Administrador** («Arithmetic overflow error converting expression to data type int»), aunque el evento siga en Borrador.
  Publicar o consultar ese evento también falla. El Administrador no puede borrarlo: los eventos son del Organizador.
- **Se alcanza desde la interfaz:** Registrar local (`frmRegistrarLocal.cs:50`) y Agregar sector (`frmAgregarSector.cs:102`) solo
  piden un entero. No hace falta mala intención: alcanza con un dedo apoyado en el cero.
- **Evidencia:** `desb.txt`; `seg-desborde-panel.png`: con esos dos sectores en un evento en
  Borrador, **el Panel de plataforma del Administrador queda vacío**, sin ningún mensaje (el panel ejecuta RPT-01 al entrar).
- **Causa:** `Repo/GestorEventos.cs:334` (`capacidadOcupada + capacidadNueva` en `int`, sin `checked`),
  `Repo/GestorLocales.cs:60` (solo rechaza negativos) y `Datos/RepositorioReportes.cs:45, 47 y 193` (`SUM(s.Capacidad)` en `int`).
- **Cambio mínimo:** (1) en `GestorLocales.Registrar`, tope de 1.000.000, el mismo que ya usa la solicitud
  (`frmSolicitudOrganizador.cs:18`), y el mismo tope en `GestorSolicitudesOrganizador.Solicitar:85`; (2) en
  `VerificarCapacidadLocal`, sumar en `long`; (3) `SUM(CAST(s.Capacidad AS BIGINT))` en los tres lugares.
- **Prueba que hoy falla:** con un local de `int.MaxValue`, agregar dos sectores de 2.000.000.000 tiene que dar RN-38; y con esas
  filas puestas por SQL, RPT-01 del Administrador tiene que ejecutarse.

### SEG-07 · La inactividad no cuenta el uso de las vistas web y, al vencer, cierra la aplicación entera · T-126
Son dos fallas que se suman:
1. **Usar una vista web no cuenta como actividad.** Con `SESION_INACTIVIDAD_MIN` en 2, haciendo clic y Tab **dentro de la ficha web cada 10 s**, a los 88 s
   apareció «Tu sesión se cerrará por inactividad dentro de 30 segundos. Usá la pantalla para continuar.» y a los 117 s se cerró. RN-46 dice que «cualquier
   actividad reinicia el plazo». Con los 15 minutos reales, pasa a quien no toca nada nativo (menú lateral, barra): catálogo, armador, reportes o control de ingreso.
2. **Al vencer no vuelve al acceso: termina el proceso.** `errores.log`, 12:11:21: se cierra `frmBienvenida` y después `frmMenuCliente`, «última ventana / menú»,
   `ProcessExit`, código 0. El mensaje «Cerramos tu sesión por inactividad…» no se llega a ver, y lo que se estaba armando se pierde.
   **También sin tocar nada** (`inact.txt`, 12:41:41): la sesión de Cliente avisó y a los 115 s terminó el proceso. El Organizador y el Administrador avisaron, pero a los
   152 s seguían abiertos: no cerraron a tiempo. Puede ser que el aviso, al aparecer bajo el puntero, genere un movimiento de mouse que reinicia el plazo: **no probado**.
- **Se alcanza desde la interfaz** con uso normal. **Evidencia:** `seg1.txt`, `inact.txt`.
- **Causa:** (1) `Visual/ControlSesionInactiva.cs:26-33`: `PreFilterMessage` solo ve mensajes de ventanas WinForms; WebView2 recibe el mouse y el teclado en otro
  proceso, y `PanelWebMotor.Recibir` no registra actividad. (2) `:50`: cierra **todas** las ventanas salvo el acceso, incluida `frmBienvenida`, que es la principal de
  `Application.Run` (`Program.cs:24`).
- **Cambio mínimo:** (1) en el reloj de un segundo, usar `GetLastInputInfo` cuando la ventana del frente es de la aplicación, en lugar de los mensajes; (2) excluir del
  cierre a `frmBienvenida`: ocultarla, mostrar el acceso **antes** de cerrar el resto.
- **Por qué importa para la muestra:** quien expone puede hablar varios minutos sobre una vista. Es compatible con T-38 («se cerró sola sin dejar registro»), **sin que esté
  probado que sea la misma causa**: en T-38 no había registro de cierre.
- **Pruebas que hoy fallan:** (a) con el plazo en 2 minutos, un mensaje de la vista web cada 10 s no tiene que cerrar la sesión; (b) al vencer, el proceso sigue vivo,
  la ventana visible es el acceso y muestra el aviso. CP-174 solo prueba el cálculo, no la pantalla.

## P2

### SEG-02 · La compra usa el precio, el nivel y las cantidades del objeto que recibe · T-121
- **Qué pasa:** `GestorCompras.Iniciar` no vuelve a leer nada de la base. Con el paquete alterado: **dos entradas de $ 25.000 se
  pagaron a $ 2,19 y quedaron Confirmadas con sus dos QR**; nivel Oro puesto a mano en una clienta Plata, descuento de 7,5 %; servicio a
  $ 0; tres entradas pagando una, con un renglón de cantidad −2; total **negativo** (−$ 109,25) con un precio negativo.
- **No se alcanza desde la interfaz:** la pantalla arma el paquete con `AgregarEntradas`, que sí lee el precio. Por eso P2.
- **Evidencia:** `precio.txt`, casos 1 a 6. El caso 5 (dos renglones de 4) sí lo frena RN-12.
- **Causa:** `Repo/GestorCompras.cs:37-83` y `GestorPaquetes.Validar` (`:126`), que comprueba sectores y cupo pero no precios ni
  cantidades positivas; `GestorFidelizacion.cs:97` usa `c.Nivel` del objeto. RN-41 dice que no se acepta «un objeto de usuario
  alterado por quien llama»; RN-16 congela el precio **al iniciar**, así que releerlo ahí es lo correcto.
- **Cambio mínimo:** al principio de `Iniciar`, `c = GestorFidelizacion.Instance.ObtenerCliente(c.Id)` y rehacer el paquete: por
  cada renglón, rechazar `CantidadVendida <= 0` y tomar `Precio` de `RepositorioSectores`; por cada servicio, el de `ServiciosDe`.
- **Prueba que hoy falla:** `p.Entradas[0].Precio = 1m` y confirmar: `BaseEntradas` tiene que ser la del sector. Y con un renglón
  de cantidad −2: excepción.

### SEG-03 · El contador de intentos de inicio de sesión se pierde con intentos simultáneos · T-122
- **Qué pasa:** 24 contraseñas malas en 6 hilos contaron **4 y no bloquearon** la cuenta. RN-04 dice 5 intentos y 15 minutos.
- **Se alcanza** con varias ventanas de la aplicación a la vez, en una o en varias PC. De a uno funciona bien (bloquea al quinto).
- **Evidencia:** `carrera.txt`. **Causa:** `Repo/GestorUsuarios.cs` (`RegistrarIntentoFallido`) lee, suma en memoria y graba
  (`Datos/RepositorioUsuarios.cs:171`).
- **Cambio mínimo:** un solo `UPDATE Usuario SET IntentosFallidos = IntentosFallidos + 1, BloqueadoHasta = CASE WHEN
  IntentosFallidos + 1 >= @Max THEN @Hasta ELSE BloqueadoHasta END … OUTPUT INSERTED.*`.
- **Prueba que hoy falla:** 24 intentos en paralelo: la cuenta tiene que quedar bloqueada.

### SEG-04 · Los códigos no tienen límite de pedidos · T-123
- **Qué pasa:** cada código admite 5 intentos, pero se puede pedir otro enseguida y el contador vuelve a cero. **12 códigos y 60
  intentos en 45,5 s**, sin freno; después, un código nuevo sirve. A ese ritmo, unas 4.700 pruebas por hora sobre 900.000 códigos: adivinar
  uno llevaría días, y quedan en la auditoría. Los 30 s de espera del alta son de la pantalla (`frmCrearUsuario.cs:247`); la recuperación
  no tiene espera. Con SMTP, además, deja mandar correos a un tercero sin tope.
- **Evidencia:** `cod.txt`. **Causa:** `Repo/GestorCodigosCorreo.cs` (`Emitir`) y `RepositorioCodigosCorreo.Emitir:30`.
- **Cambio mínimo:** en `Emitir`, contar los códigos de esa cuenta y propósito en la última hora; con 5 o más, no emitir y
  responder igual (RN-44 no debe revelar la cuenta). Parámetro nuevo en `Parametros`: **lo autoriza JC** (`BaseDatos/`).
- **Prueba que hoy falla:** pedir seis veces: el sexto no tiene que crear fila en `CodigosCorreo`.

### SEG-05 · Crear un administrador no queda en la auditoría · T-124
- **Qué pasa:** la operación más sensible no deja renglón. Tampoco: registrar un local, contratar o cancelar una suscripción, el
  cambio de contraseña **rechazado**, los QR rechazados en la puerta ni ningún intento de acceso negado (RN-34, RN-41, RN-45).
- **Evidencia:** `aud.txt` («0 renglones: CREAR ADMINISTRADOR»). **Causa:** `Repo/GestorUsuarios.cs` (`CrearAdministrador`).
- **Alcance de RN-45:** nombra inicio de sesión, cambio de contraseña, compras, devoluciones, control de ingreso y gestión de
  eventos. El ingreso **rechazado** por QR sí es control de ingreso y tampoco se registra (`GestorIngresos.cs:33`).
- **Cambio mínimo:** `GestorAuditoria.Instance.Registrar("Crear administrador", "Usuario", id)` después de `Registrar`; y uno en
  `GestorIngresos.Registrar` con el motivo del rechazo, sin el código.
- **Prueba que hoy falla:** contar `Auditoria` antes y después de `CrearAdministrador`: tiene que sumar 1.

### SEG-06 · WebView2 guarda los mails y los nombres que se escriben y los ofrece al siguiente usuario · T-125
- **Qué pasa:** el motor guarda lo que se escribe en los formularios, por campo, en
  `%LOCALAPPDATA%\EventAura\WebView2\…\Web Data`, sin cifrar. En esta PC hay **22 valores: 13 mails, 4 apellidos y 5 nombres** de
  cuentas distintas. En una PC compartida, el acceso se los ofrece a quien sigue, aunque la aplicación cuide de no revelar qué
  cuentas existen. **Visto en el acceso:** con «or» escrito, la lista de WebView2 aparece **encima del
  campo Contraseña** con `or***@eventaura.com` (`autocompletado.txt`). Además de mostrar cuentas ajenas, tapa el campo siguiente.
- **No se guardan** contraseñas (0), tarjetas (0 filas en `credit_cards`; el formulario de pago tiene `autocomplete="off"` y no
  aparece ningún campo suyo) ni códigos.
- **Evidencia:** `webview-datos.txt`. **Causa:** `Visual/Web/PanelWebMotor.cs:114-118`: no apaga el autocompletado.
- **Cambio mínimo:** ahí mismo, `core.Settings.IsGeneralAutofillEnabled = false; core.Settings.IsPasswordAutosaveEnabled = false;`.
  Lo ya guardado se borra con `core.Profile.ClearBrowsingDataAsync(CoreWebView2BrowsingDataKinds.GeneralAutofill)`.
- **Prueba que hoy falla:** por reflexión, `IsGeneralAutofillEnabled` del motor del acceso tiene que ser falso.


### SEG-08 · «Reenviar código» del alta dice si el mail ya tiene cuenta · T-127
- **Qué pasa:** el alta cuida de responder igual con un mail nuevo y con uno existente. Pero a los 30 segundos, **«Reenviar código»** con un mail
  nuevo reenvía («Podés pedir otro código en 27 s.») y con uno que ya tenía cuenta muestra **«Mail o contraseña incorrectos.»**. Es todo lo que hace
  falta para saber quién tiene cuenta. Además **suma un intento fallido** a la cuenta ajena (0 → 1): cinco reenvíos la bloquean 15 minutos.
- **Se alcanza desde la interfaz**, sin cuenta. **Evidencia:** `seg-reenvio-nuevo.png`, `seg-reenvio-existente.png`, `seg1-a.txt`.
- **Causa:** `Visual/_Inicio/frmCrearUsuario.cs:253`: para reenviar sin sesión, inicia sesión con la contraseña recién escrita.
- **Cambio mínimo:** un método en `GestorCodigosCorreo`, `ReenviarVerificacion(mail)`, que busque la cuenta, emita si existe y no está verificada, espere
  lo mismo que el alta y no lance nada; llamarlo en lugar de `Autenticar`.
- **Prueba que hoy falla:** alta con el mail de `oro@`, reenviar: mismo texto que con un mail nuevo e `IntentosFallidos` sin cambios.

### SEG-09 · Se puede pagar un evento suspendido · T-128
- **Qué pasa:** con la reserva hecha, si el Organizador suspende el evento, **el pago se confirma igual** y emite los QR.
- **Se alcanza desde la interfaz:** el cliente está en Pago (hasta 10 minutos) y el Organizador suspende desde otra PC.
- **Evidencia:** `precio.txt`, caso 7. **Causa:** `Repo/GestorCompras.cs` (`Confirmar`) comprueba el plazo y el estado de la compra,
  no el del evento. RN-09 exige evento publicado para vender; no dice qué pasa con una reserva ya tomada: **es decisión de JC**.
- **Cambio mínimo:** antes de cobrar, releer el evento de las entradas; si no está Publicado, liberar la reserva y lanzar RN-09.
- **Prueba que hoy falla:** suspender entre `Iniciar` y `Confirmar`: excepción RN-09 y cero pagos.

## P3 (T-129)

| # | Qué | Dónde | Arreglo |
|---|---|---|---|
| SEG-10 | **CBU de 22 ceros** y alias `......` o `------` pasan (ampliación de T-55) | `GestorSolicitudesOrganizador.cs:140-153` | Rechazar todos iguales; el alias tiene que tener una letra |
| SEG-11 | **CUIT `00000000000`** y 82 prefijos inexistentes pasan; `abc30000000007` también, porque se ignoran las letras | `:128` | Prefijos 20, 23, 24, 25, 26, 27, 30, 33 y 34; rechazar letras |
| SEG-12 | **El mail no se valida en `Negocio`:** pasan `x946`, `a b@c`, `<b>…` y uno con un salto de línea y `Bcc:`. El `.eml` simulado limpia el salto | `GestorUsuarios.cs` (`Registrar`) | `MailAddress` y sin caracteres de control |
| SEG-13 | **Textos largos** (nombre de 500, evento de 400) llegan a SQL y el usuario ve «No se pudo conectar con la base de datos», que es falso | `ManejadorErrores.MensajeParaUsuario` | Validar el largo; distinguir el error 2628/8152 |
| SEG-14 | `CodigosCorreo.EnviarVerificacion(id, correo)` es público, **no mira la sesión ni que el correo sea el de la cuenta**: se verificó una cuenta con un código mandado a otra dirección. La interfaz siempre pasa el de la cuenta | `GestorCodigosCorreo.cs` (`EnviarVerificacion`) | Leer el mail de la base; no recibirlo |
| SEG-15 | Una solicitud de Organizador se acepta **sin correo verificado**, con un PNG de 11 bytes roto y capacidad máxima. La interfaz recomprime la imagen, así que el PNG roto no llega por ahí | `GestorSolicitudesOrganizador.cs:70-97` | Exigir `CorreoVerificado`; decodificar la imagen; tope de capacidad |
| SEG-16 | Portada: `CambiarImagenPortada` acepta cualquier contenido de hasta 512 KB | `GestorEventos.cs:196` | Usar `CabeceraImagenValida` |
| SEG-17 | **Política de contraseñas:** `Password1`, `Cliente123` y `Eventaura1` pasan RN-02 y RN-47. Recuperar deja poner la misma de antes | `GestorUsuarios.cs` (`PuntajeFortaleza`) | Lista corta de prohibidas. Ojo: las cuentas de la semilla usan dos de ellas |
| SEG-18 | Un Organizador o un Administrador **puede comprar y suscribirse** llamando a la operación (su menú no lo ofrece). Ninguna regla lo prohíbe | `GestorSesion.RequerirUsuario` | Decide JC |
| SEG-19 | La sesión **no se vuelve a leer:** un Administrador degradado en la base sigue operando hasta salir | `GestorSesion.cs` | Releer el perfil en las operaciones de Administrador |
| SEG-20 | La inactividad se aplica **solo en la pantalla:** con la sesión vencida hace 45 minutos, `Negocio` responde | `GestorSesion.Requerir*` | Comprobar `DebeCerrarPorInactividad` en cada `Requerir` |
| SEG-21 | `errores.log`: las excepciones de `AppDomain` se escriben **con su mensaje** (los otros caminos, solo tipo y traza). Un error de SQL puede incluir un valor | `ManejadorErrores.cs:43` | Escribir tipo y traza, como `Registrar` |
| SEG-22 | **La auditoría no se puede tocar desde la aplicación** (la API pública es solo `Consultar`; no hay `UPDATE` ni `DELETE` en `Datos/`), pero **la cuenta de conexión sí puede**: modificó y borró una fila (se revirtió). No hay disparadores. **Requiere `BaseDatos/`: JC** | `01-esquema.sql:300` | Disparador `INSTEAD OF UPDATE, DELETE` que lance error |
| SEG-23 | **La cuenta de conexión es `sysadmin` y `db_owner`** en esta PC. `TrustServerCertificate=True` acepta cualquier certificado. **Es de instalación: JC** | `App.config` | Un usuario con `SELECT`, `INSERT`, `UPDATE`, `DELETE` por tabla, sin `UPDATE`/`DELETE` en `Auditoria` ni `Pagos`. Queda como recomendación |

## Punto por punto

### a. Acceso a datos
- **Consultas: todas parametrizadas.** Se buscaron concatenaciones e interpolaciones en todo `Datos/` (91 llamadas a `CrearComando`). Las que quedan pegan constantes del código
  (`ColumnasCompra`, nombres de parámetros `@Estado0…`, `CondicionAgotado("@ID")` y `("e.ID")`). No hay `SqlCommand` ni `SqlConnection` fuera de `Datos/`.
- **Probado:** un evento llamado `x'); DROP TABLE Pagos;--` se guarda como texto y la tabla sigue. `%`, `_`, `'` y `[` en el buscador no devuelven de más (0 de 25).
- **Cadena de conexión sin credenciales:** autenticación de Windows en los dos `App.config`. No hay claves en el repositorio. Privilegios: SEG-23.

### b. Contraseñas
- **PBKDF2-HMAC-SHA256, 310.000 vueltas** (OWASP recomienda 600.000: queda como está, P4), sal de 16 bytes por cuenta y comparación en tiempo constante
  (`Seguridad.cs`). Un hash cuesta 565 ms. Sube solo si se sube la constante. Ninguna cuenta sin hash. Las 69 cuentas de demostración comparten sal
  porque la semilla copia el hash: solo vale para la semilla.
- **Bloqueo:** al quinto intento, 15 minutos; con la clave buena tampoco entra. Mensaje único, «Mail o contraseña incorrectos.», sin intentos restantes. Ver SEG-03.
- **No revela cuentas por el tiempo.** Medianas: inexistente 692 ms, existente 666, bloqueada 550; recuperación 1.010 y 1.009; alta 1.006 y 1.008. La
  bloqueada tarda unos 100 ms menos: no distingue en la práctica. Por el reenvío del alta, sí: SEG-08. Con SMTP real, el envío puede pasar del
  segundo de espera fija y solo ocurre si la cuenta existe (leído, no probado).

### c. Códigos
- 6 dígitos del generador criptográfico: 200.000 códigos, 179.133 distintos (por azar, 179.336), de 100.004 a 999.994. En la base, solo hash con 16 bytes de sal.
- **Se rechazaron:** el código de verificación usado para recuperar, el usado dos veces, el anterior después de pedir otro, el bueno tras 5 intentos malos y el vencido.
- Recuperar quita el bloqueo, y la clave vieja deja de servir. Reenvíos: SEG-04.

### d. Sesión y autorización
- **187 llamadas** (`aut.txt`): sin sesión, Cliente, Organizador y Administrador contra compras, QR, pagos, seguros, reembolsos, suscripciones, niveles, lista de espera,
  eventos, sectores, locales, ingresos, solicitudes, auditoría, reportes y alta de administrador. **181 rechazadas** con RN-34, RN-41, RN-45, RN-48 o RN-49.
- **Reportes del Organizador:** aunque se le borre el filtro al objeto, `Ejecutar` lo vuelve a poner: 15 filas propias contra 42 del Administrador. RPT-02 de un evento ajeno: 0 unidades.
- Un evento en revisión no se ve por id ni por sus sectores. Después de cerrar sesión, nada responde. Inactividad: SEG-07 y SEG-20.

### e. Datos de pago
- `Pagos` guarda `Ultimos4`, `Token` y `Motivo`. Ningún número completo ni código de seguridad en la base. No está en `errores.log` (se buscó: 0) ni en la bandeja simulada, que solo lleva códigos.
- El autocompletado de WebView2 no guardó ningún campo del pago (SEG-06). El PDF muestra los últimos cuatro.

### f. Secretos y registros
- `EVENTAURA_SMTP_*`: se leen del entorno, se usan con TLS (`EnableSsl`) y no se escriben en ningún lado. En esta PC no están definidas.
- `errores.log` (1,7 MB): 0 contraseñas, hashes, códigos o tarjetas. `Auditoria`: 0. Excepción: SEG-21.
- El usuario no ve trazas: `MensajeParaUsuario` traduce todo. El mensaje de base puede ser falso: SEG-13.

### g. Entradas y archivos
- SEG-01, SEG-10 a SEG-16. **Bien:** fechas pasadas, precios negativos, EXE renombrado, adjunto de 600 KB y segunda solicitud pendiente se rechazan. La pantalla decodifica la imagen, la
  reduce y la vuelve a comprimir (`ImagenEventoCodec`, hasta 10 MB y 40 megapíxeles).
- **Rutas:** los PDF van siempre a `Documentos`, con nombres armados por la aplicación. El nombre del adjunto (`..\..\x\a.png`) se guarda como texto y nunca se usa como ruta.
- **Vistas web:** CSP `default-src 'none'`, sin navegación externa, ventanas, descargas, permisos ni objetos del sistema; los datos entran por `textContent`. Un evento llamado `<img src=x onerror=…>` se ve como texto.

### h. Auditoría
- SEG-05 y SEG-22.

## Orden sugerido para Codex
1. T-126 y T-120. 2. T-125 (dos renglones). 3. T-127. 4. T-121. 5. T-122. 6. T-124. 7. T-128, si JC lo decide. 8. T-123 y T-129.
