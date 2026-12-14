# Lo destacado de EventAura: qué explicar y cómo probarlo

**Para Máximo, en la defensa.** Cada afirmación dice **dónde está en el código** y **qué caso de prueba la sostiene**
(catálogo: `docs/04-casos-prueba.md`); donde no hay caso propio, lo dice. Si el profesor pide verlo, abrí el archivo o
nombrá el caso. Versión: tag `muestra-10` (código `d97b1bf`; respaldo `muestra-9`, código `0ff68df`). Lo que **no** existe está dicho en
la sección 4: no lo afirmes. Revisado el 14/12 contra el código después de T-235 a T-237 de la B3.

## 1. Seguridad

| Qué | Dónde | Prueba |
|---|---|---|
| **Contraseñas con hash PBKDF2** (HMAC-SHA256, 310.000 iteraciones, sal aleatoria de 16 bytes por usuario). Nunca se guarda la contraseña. Un hash viejo con menos iteraciones se reescribe al iniciar sesión | `Repo/Seguridad.cs` | CP-107 (hashes dañados no autentican), CP-108 (rehash de 100.000 a 310.000), CP-67 |
| **Bloqueo por intentos:** 5 fallos seguidos bloquean la cuenta 15 minutos (parámetros `LOGIN_INTENTOS_MAX`, `LOGIN_BLOQUEO_MIN`; RN-04). Resiste intentos simultáneos | `Repo/GestorUsuarios.cs` | CP-28, CP-422 (simultáneos) |
| **Verificación por código** de correo y de recuperación de contraseña: vence a los 10 minutos (`CORREO_CODIGO_MIN`, RN-44) | `Repo/GestorCodigosCorreo.cs` | CP-169 (código de recuperación vencido), CP-367 (reenvío de un código de verificación vencido) |
| **Teléfono del Organizador** confirmado con código por SMS **simulado** (queda en un archivo) antes de la solicitud (RN-51) | `Repo/GestorSolicitudesOrganizador.cs` | CP-191, CP-195 |
| **Enviador real o simulado:** la interfaz `IEnviadorCodigos` tiene `EnviadorSimulado` (archivo en `BandejaSimulada`) y `EnviadorSmtp` (Gmail, STARTTLS). Si el correo no sale, el código no se gasta | `Repo/IEnviadorCodigos.cs`, `Visual/EnviadorSmtp.cs` | CP-476 (SMTP falso propio de la prueba), CP-477 (servidor caído), CP-488 |
| **Sesión con vencimiento:** 15 minutos sin actividad la cierran, con aviso previo (`SESION_INACTIVIDAD_MIN`, RN-46) | `Repo/GestorSesion.cs` | CP-174, CP-413 (actividad dentro de las vistas web) |
| **Reserva con vencimiento:** el cupo se reserva 10 minutos al pagar (`RESERVA_MINUTOS`, RN-15); si vence, la compra queda Vencida y el cupo vuelve | `Repo/GestorCompras.cs` | CP-34, CP-43 |
| **QR único por entrada:** `EA-` + 32 hexadecimales, con índice único en la base (`UX_Entradas_CodigoQR`, RN-18). Un QR ingresa una sola vez, aunque diez puertas lo escaneen a la vez | `Repo/GeneradorQR.cs`, `BaseDatos/01-esquema.sql`, `Repo/GestorIngresos.cs` | CP-32, CP-104 (diez puertas, cien rondas) |
| **Tarjeta:** solo se guardan los últimos 4 dígitos y un token; el pago es simulado | `Repo/PasarelaSimulada.cs` | CP-32 |
| **Perfiles:** Cliente, Organizador y Administrador. El alta pública crea siempre Cliente | `Repo/GestorUsuarios.cs` | CP-44, CP-174 (el cliente no consulta auditoría), CP-503 (el cliente no puede resguardar) |
| **Aislamiento por propietario:** el Organizador ve solo las ventas de sus eventos (CP-182) y en Control de ingreso no se listan ni registran eventos de otro organizador (CP-123) | `Repo/GestorReportes.cs`, `Repo/GestorIngresos.cs` | CP-182, CP-123 |
| **Sin secretos en el repositorio:** la verificación independiente escaneó el repositorio y no encontró claves, tokens ni correos reales (T-234, T-238) | — | Sin caso automático: escaneo de la B3 en `docs/TICKETS.md` |

## 2. Auditoría

- Registra el **inicio de sesión**, correcto y rechazado (`Repo/GestorUsuarios.cs`, líneas 60 y 65), el **cierre de
  sesión** (CP-499), los **envíos de código** (CP-512) y la **gestión de eventos** (CP-500, CP-516), con quién, cuándo y
  el resultado: `Repo/GestorAuditoria.cs`. Búsqueda por correo, acción y período: CP-501.
- Guarda **valor anterior y valor nuevo** («Estado: En revisión → Estado: Publicado»): CP-500, CP-516 (contra SQL).
- La pantalla muestra lo mismo que SQL, con la persona por su nombre: CP-508, CP-514 (tres tamaños de ventana).

## 3. Resguardo y restauración

`Repo/GestorResguardo.cs` y `tools/Resguardo.ps1`; política en `docs/RESGUARDO-Y-RESTAURACION.md`.
- Solo el Administrador; el `.bak` se **verifica** y guarda cuántas filas tiene cada tabla: CP-503.
- Restaurar en otra base deja las filas del resguardo; sin `-Reemplazar` no pisa nada: CP-504.
- Un `.bak` dañado se detecta: CP-505. Retención de los más nuevos: CP-506. Verificación por script: CP-507.
- El script se niega a tocar bases que no sean de prueba, salvo con `-Demostracion`: CP-513.

## 4. Patrones de diseño (GoF) que existen de verdad

| Patrón | Dónde | Prueba |
|---|---|---|
| **Singleton** | Los gestores de `Repo/` y los repositorios de `Datos/` exponen `Instance` (por ejemplo `GestorAuditoria.Instance`, `GestorParametros.Instance`) | Estructural: sin caso propio; lo usan todas las pruebas de negocio |
| **Strategy** | `IEnviadorCodigos`: se usa `EnviadorSimulado` o `EnviadorSmtp` (`Visual/EnviadorSmtp.cs`, que lo comenta como «Strategy») sin cambiar a quien lo llama | CP-476, CP-477 (con `EnviadorSmtp`) |
| **Decorator** | `Repo/EnviadorConRegistro.cs` envuelve a cualquier `IEnviadorCodigos` y registra el envío en Auditoría, salga bien o mal (T-209) | CP-512 |
| **Jerarquía polimórfica + interfaz de salida** | `Repo/Reporte.cs` es abstracta, con cinco reportes concretos (RPT-01 a RPT-05); `IExportador` (`Visual/ExportadorPDF.cs`) separa *qué* se informa de *cómo* se entrega | CP-88 (cifras del anexo A02) |

**No existen** (no los afirmes): Composite del árbol de permisos y Observer del cambio de idioma; los anexos de
permisos e idiomas no se construyeron.

## 5. Arquitectura en capas

`Visual` (WinForms + WebView2) → `Negocio` (`Repo/`, gestores) → `Datos` (repositorios, único lugar con SQL, siempre
con parámetros) → SQL Server; `Entidades` son clases sin lógica. Los números de las reglas (15 % de cargo, 10 minutos
de reserva, tope de 6 entradas) están en la tabla `Parametros` (`BaseDatos/02-semilla.sql`), no en el código.

## 6. Pruebas

- **570 ejecuciones de 366 métodos de prueba** (67 de ellos con `DataRow`), contados por reflexión sobre `Pruebas.dll`
  (`docs/verificaciones/final/conteos.log`). **570/570 en dos corridas seguidas** desde un clon limpio, del autor y de
  la B3: `docs/verificaciones/final/`, `docs/verificaciones/b3/`.
  Esas cifras son de `muestra-9`. La rama `JC-ajustes` suma CP-521 y CP-522: **572 ejecuciones de 368 métodos**,
  572/572 dos veces en clon limpio (`docs/verificaciones/ajustes/`), verificadas por la B3 (dos baterías más, 572/572, y 368 métodos por reflexión): son las cifras de `muestra-10`.
- La mayoría son de **integración contra SQL Server** (usan los gestores y la base reales). Contadas con grep por
  método: **98 de 366** tienen una consulta SQL escrita para contrastar el resultado; otras comprueban por los gestores
  y algunas no tocan la base (por ejemplo CP-107, hashes). Las de pantalla abren los formularios reales: **70**
  usan clics y teclas reales (SendInput) y **58** usan `PerformClick`.
- **Rojo → verde desde el 09/12:** desde esa fecha, cada arreglo tuvo primero su prueba fallando sin el arreglo (logs
  `*-rojo*.log` en `docs/verificaciones/`). Antes del 09/12 no hay un log en rojo para cada arreglo.
- **Verificación independiente (sesión B3):** otra sesión, que no programó, rehízo las baterías, las pruebas en rojo y
  el guion con SQL, y es la única que crea los tags: `docs/verificaciones/b3/`.
- Matriz: 51 de 53 reglas con al menos un caso. Mutación: de 77 defensas de seguridad rotas a propósito, las pruebas
  detectaron 73, 94,8 %, medido sobre `65225e7` (`docs/INFORME-MUTACION-SEGURIDAD.md`).

## 7. Accesibilidad y uso

- Teclado: orden de Tab, Enter y Esc verificados (CP-70, CP-354); los ojos de contraseña se alcanzan con Tab (CP-401);
  el foco arranca en el correo al iniciar sesión (CP-66).
- Textos con tildes correctas (CP-441); la búsqueda encuentra «Raíces» escribiendo `RAICES` (CP-463).
- En `muestra-9`, el orden de Tab en Iniciar sesión pasa por «¿La olvidaste?» antes de Contraseña (T-229, P3). En
  `muestra-10` está arreglado: Tab va de Mail a Contraseña (CP-522).

## 8. Catálogo de la demostración

**52 eventos publicados y futuros, en 8 categorías**, armados por `tools/IniciarDemostracion.ps1` con fechas relativas
al día. CP-497 comprueba con SQL las cifras del guion (52 eventos, 8 categorías); no controla las fotos.

## 9. Preguntas que puede hacer el profesor

1. **¿Cómo guardan las contraseñas?** Con PBKDF2-SHA256, 310.000 iteraciones y sal por usuario (`Seguridad.cs`). CP-107 y CP-108.
2. **¿Qué pasa si alguien prueba contraseñas?** A los 5 fallos la cuenta se bloquea 15 minutos, también con intentos simultáneos. CP-28, CP-422.
3. **¿Se puede reusar un QR?** No: es único en la base y entra una sola vez; con diez puertas a la vez, entra una. CP-104.
4. **¿Qué pasa si el cliente no termina de pagar?** La reserva vence a los 10 minutos y el cupo vuelve. CP-34.
5. **¿Un organizador ve datos de otro?** No: reportes e ingreso filtran por sus locales. CP-182, CP-123.
6. **¿Qué queda auditado?** Inicio y cierre de sesión, compras, ingresos, envíos de código y cambios con antes y después. CP-499, CP-516.
7. **¿Qué patrones usaron?** Singleton en gestores y repositorios, Strategy en el enviador de códigos y Decorator para auditar envíos. CP-476, CP-512. Composite y Observer no están.
8. **¿Cómo saben que las pruebas sirven?** Desde el 09/12, cada arreglo empezó con su prueba fallando; además rompimos 77 defensas y detectaron 73 (`INFORME-MUTACION-SEGURIDAD.md`).
9. **¿Si se rompe la base?** Resguardo verificado y restauración probada en otra base, con detección de archivos dañados. CP-503 a CP-505.
10. **¿El correo es real?** Puede ser real (SMTP de Gmail) o simulado. CP-476 lo prueba contra un servidor SMTP propio de la prueba y CP-477 con el servidor caído. El pago y los SMS son simulados.
