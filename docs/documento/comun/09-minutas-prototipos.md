# Minutas y prototipos de interfaz

## Minutas de reunión

**Rótulo:** las minutas M-01 a M-04 son **simuladas** (aclaración A-1). El cliente es ficticio, y las reuniones
representan cómo se habrían relevado los requerimientos que el equipo definió. Su contenido es coherente con los
requerimientos y las reglas de este documento. La M-02 resume el intercambio con la cátedra sobre el alcance [[DATO JC: confirmar si fue real y su fecha]]. Las
decisiones reales del equipo, con fecha cierta, están en la tabla de decisiones que sigue a las minutas.

### M-01. Relevamiento con el patrocinador

| Campo | Contenido |
|---|---|
| Fecha | [[DATO JC: fecha]] (simulada) |
| Participantes | Jorge Gastón Gómez (I-01, ficticio), Máximo Ambrosino, Juan Cruz Riggio |
| Objetivo | Conocer el negocio de la ticketera y lo que espera del sistema |
| Temas | Pérdida de ventas porque el cliente compra el hospedaje y el traslado en otro lado. Clientes que vuelven y no reciben ningún beneficio. Reclamos por devoluciones |
| Acuerdos | Vender paquetes armados por el cliente (RF-05). Niveles Bronce, Plata y Oro por compras de los últimos 12 meses (RN-19, RN-20). Seguro de devolución opcional (RN-28, RN-29). La compra completa tiene que llevar menos de 5 minutos (RNF-01) |
| Pendientes | Valores de los descuentos y del seguro (quedaron como parámetros configurables) |

### M-02. Alcance con la cátedra

| Campo | Contenido |
|---|---|
| Fecha | [[DATO JC: fecha]] |
| Participantes | Ing. Pablo Audoglio (I-04), Máximo Ambrosino, Juan Cruz Riggio |
| Objetivo | Validar el alcance y los artefactos de la entrega |
| Temas | Requerimiento core de la iteración; artefactos obligatorios; arquitectura en capas |
| Acuerdos | Core: armado de paquetes personalizados (RF-05). Arquitectura en cuatro capas con SQL Server. Pago simulado |
| Pendientes | [[DATO JC: devolución del Parcial 1]] |

### M-03. Organizadores y control de publicación (antes de la iteración 2)

| Campo | Contenido |
|---|---|
| Fecha | Simulada, previa al inicio de la iteración 2 (11/11/2026) |
| Participantes | Jorge Gastón Gómez (I-01), un administrador de la ticketera (I-07), Juan Cruz Riggio |
| Objetivo | Abrir la plataforma a productores y locales de la ciudad sin perder el control |
| Temas | Un tercer perfil, el organizador; riesgo de eventos fraudulentos; control de ingreso en la puerta |
| Acuerdos | Tres perfiles excluyentes (RN-05, RF-22). Solicitud con CUIT, CBU y teléfono confirmado (RF-20, RN-50 a RN-53). El primer evento de cada organizador se revisa antes de salir a la venta (RF-21, RN-54). Un QR, un ingreso (RN-18) |
| Pendientes | Plazo de respuesta a las solicitudes (fuera de alcance) |

### M-04. Seguridad de las cuentas (antes de la iteración 2)

| Campo | Contenido |
|---|---|
| Fecha | Simulada, previa al inicio de la iteración 2 (11/11/2026) |
| Participantes | Administrador de la ticketera (I-07), Máximo Ambrosino, Juan Cruz Riggio |
| Objetivo | Definir cómo se protegen las cuentas y cómo se reconstruye lo ocurrido |
| Temas | Cuentas con correos ajenos; contraseñas olvidadas; sesiones abiertas en equipos compartidos; reclamos sobre quién hizo qué |
| Acuerdos | Verificar el correo antes de comprar (RF-14, RN-43). Recuperar la contraseña con un código de un solo uso (RF-15, RN-44). Registro de auditoría consultable solo por el administrador (RF-16, RN-45). Cierre por inactividad y fortaleza mínima de la contraseña (RF-17, RN-46, RN-47) |
| Pendientes | Auditoría del cierre de sesión y de los valores anteriores de cada cambio (quedó fuera: aclaración A-4) |

### Decisiones del equipo con fecha cierta

Tabla: Decisiones del equipo registradas en el repositorio

| Fecha | Decisión | Dónde consta |
|---|---|---|
| 24/11/2026 | La batería final se corre **dos veces seguidas** sobre el código congelado. Las vistas web se declaran en la arquitectura y en los requerimientos no funcionales | Documento de cierre del repositorio |
| 01/12/2026 | Se congela el código: después, solo se corrigen defectos y no se agrega funcionalidad sin pedido explícito | Criterio de congelamiento del repositorio |
| 03/12/2026 | Tope de 6 entradas por cliente y por evento, sumando compras (RN-55) | Script `17` de la base y RN-55 |
| 09/12/2026 | Una versión no se etiqueta si un recorrido independiente encuentra un defecto bloqueante (T-182) | Registro de verificación del 09/12 |
| 10/12/2026 | Los códigos de un solo uso pueden enviarse por correo real; el mensaje de texto sigue simulado (T-199) | Commit `647da99` |

## Prototipos de interfaz gráfica

Los prototipos de la versión 2.4 eran bocetos de un sitio web. Hoy se reemplazan por las **pantallas de la aplicación
construida**, capturadas sobre la versión verificada `muestra-5`. La tabla vincula cada pantalla con los requerimientos
que satisface. El guion detallado del core (las pantallas numeradas paso a paso) está en la iteración.

Tabla: Pantallas del sistema por requerimiento

| Pantalla | Perfil | Requerimientos | Captura |
|---|---|---|---|
| Bienvenida, acceso, alta y verificación del correo, recuperación | Todos | RF-01, RF-02, RF-14, RF-15 | 01 a 06 [[PENDIENTE CÓDIGO: 03 a 06 cambian con el correo real]] |
| Inicio del cliente, catálogo con filtros y portadas | Cliente | RF-03, RF-19 | 07 a 10, N1 a N4, N8 [[PENDIENTE CÓDIGO: N1 y el catálogo se rehacen con `muestra-6`: la base de demostración trae más eventos]] |
| Ficha del evento y mapa de sectores | Cliente | RF-04, RF-18 | 11, 12, N5, N6 |
| Armado del paquete, resumen y seguro | Cliente | RF-05, RF-08 | 13 a 16, N7 |
| Pago y confirmación con QR | Cliente | RF-06, RF-07 | 17 a 20 |
| Mis entradas y devolución | Cliente | RF-05 (devolución por entrada) | 21 a 23 |
| Suscripción | Cliente | RF-13 | 24 a 26 |
| Lista de espera | Cliente | RF-10 | 27 |
| Solicitud para ser organizador | Cliente | RF-20 | 28, 29 |
| Cambio de contraseña y cuenta sin verificar | Todos | RF-14, RF-17 | 30, 31 |
| Locales, eventos y sectores | Organizador | RF-12, RF-19, RF-21 | 32 a 38 |
| Control de ingreso | Organizador | RF-07 (validez del QR) | 39 a 41 |
| Listas de espera y reportes del organizador | Organizador | RF-10, RF-11 | 42, 43 [[PENDIENTE CÓDIGO: 42 y 43 se rehacen con `muestra-6`]] |
| Inicio del administrador y reportes globales | Administrador | RF-11 | 44, 45 [[PENDIENTE CÓDIGO: 45 se rehace con `muestra-6`]] |
| Alta de administrador | Administrador | RF-22 | 46 |
| Solicitudes y revisión del primer evento | Administrador | RF-20, RF-21 | 47 a 49 [[PENDIENTE CÓDIGO: 49 se rehace con `muestra-6`]] |
| Registro de auditoría | Administrador | RF-16 | 50 |

![Alta de una cuenta: datos y validación en el campo (captura 03)](../../capturas/final/alta-datos.png)

![Catálogo de eventos con portadas y filtros (captura N1)](../../capturas/final/n1-catalogo-portadas.png)

![Eventos de un local, vista del organizador (captura 35)](../../capturas/final/eventos-local.png)

![Revisión del primer evento de un organizador (captura 48)](../../capturas/final/revision.png)

![Registro de auditoría, vista del administrador (captura 50)](../../capturas/final/auditoria.png)
