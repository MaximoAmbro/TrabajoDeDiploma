# Iteración 1: armado de paquetes personalizados (RF-05)

Este capítulo desarrolla la iteración 1 con la cadena completa de artefactos. Cada nombre de clase, método, tabla, estado y regla sale del código entregado; la columna «Dónde se aplica» o «Clase o archivo real» de las tablas dice en qué archivo se verificó. Las figuras se generan desde `docs/diagramas/fuentes/` con PlantUML.

Las imágenes salen de los diagramas fuente (`docs/diagramas/fuentes/`) y se regeneran con `tools/Diagramas/Renderizar.py`, que mide la letra impresa de cada una.

## Procesos de negocio

### Diagrama de actividad (punto a de la guía)

El proceso que soporta la iteración es «armar y comprar un paquete». Participan dos carriles: el Organizador, que deja el evento publicado con sectores, cupos y servicios, y el Cliente, que arma el paquete y lo confirma. La pasarela de pago es parte del sistema (simulada, ver aclaraciones) y por eso no tiene carril propio.

![Diagrama de actividad: armado y compra de un paquete](../../diagramas/actividad-1-armado.png)

Tabla: Pasos del proceso de armado y compra

| Paso | Carril | Actividad | Regla que la gobierna |
|---|---|---|---|
| 1 | Organizador | Publica el evento con sectores, precios y capacidad | RN-08 |
| 2 | Organizador | Habilita los servicios complementarios del evento | RN-14 |
| 3 | Cliente | Elige el evento en el catálogo; si está agotado se ofrece la lista de espera | RN-10 |
| 4 | Cliente | Elige sector y cantidad de entradas | RN-12, RN-13, RN-55 |
| 5 | Cliente | Agrega servicios y decide el seguro | RN-14, RN-28 |
| 6 | Sistema | Calcula el descuento por nivel y el total | RN-16, RN-19 a RN-22 |
| 7 | Cliente | Confirma: se reserva el cupo | RN-08, RN-15 |
| 8 | Cliente | Paga (parte 2 del caso de uso) | RN-17, RN-30 a RN-32 |


### Diagrama de transición de estados (punto b de la guía)

La entidad con ciclo de vida de la iteración es la **entrada** (una fila de `Entradas` por unidad comprada). Sus estados coinciden en las cuatro listas: el diagrama, la clase `Entrada`, el enum `EstadoEntrada` (`Entidade/EstadoEntrada.cs`) y la restricción `CK_Entradas_Estado` de `BaseDatos/01-esquema.sql`: **Pendiente, Confirmada, Reembolsada, Vencida**. La compra (`CK_Compras_Estado`) usa los mismos cuatro valores y cambia de estado en la misma transacción que sus entradas.

![Diagrama de transición de estados de la entrada](../../diagramas/estados-entrada.png)

Tabla: Transiciones de la entrada con su regla

| Transición | Evento que la dispara | Regla de negocio | Dónde se aplica |
|---|---|---|---|
| (inicio) → Pendiente | El cliente confirma el paquete; los precios se congelan | RN-15, RN-16 | `GestorCompras.Iniciar` → `RepositorioCompras.Iniciar` |
| Pendiente → Pendiente | La pasarela rechaza el pago: se devuelve el cupo y la compra queda para reintentar | RN-32 | `GestorCompras.Confirmar` |
| Pendiente → Confirmada | La pasarela aprueba: se asigna el QR a cada entrada | RN-17, RN-18 | `GestorCompras.Confirmar`, `GeneradorQR` |
| Pendiente → Vencida | Vencen los 10 minutos de reserva, o se da de baja el evento o el sector | RN-15 | `RepositorioCompras` (vencimiento de reservas) |
| Confirmada sin ingreso → Confirmada ingresada | Primera lectura válida del QR dentro de la ventana | RN-18 | `GestorIngresos` |
| Confirmada sin ingreso → Reembolsada | El cliente la devuelve con seguro y faltando más de 48 h | RN-28, RN-29 | `GestorCompras.Reembolsar` y el `UPDATE … WHERE FechaIngreso IS NULL` de `RepositorioCompras.Reembolsar` |
| Vencida → (fin) | Baja del evento: se borra la fila | RN-15 | baja del evento |


El ingreso no es un estado de venta: la entrada sigue Confirmada y solo se completa `FechaIngreso`. Por eso una entrada ingresada ya no se devuelve, y una segunda lectura del mismo QR se rechaza (RN-18).

## Especificación del requerimiento core

Tabla: Especificación de RF-05

| Campo | Contenido |
|---|---|
| Identificador | RF-05 |
| Nombre | Armado personalizado de paquetes |
| Descripción | El cliente arma en una sola operación un paquete con entradas de uno o más sectores de un evento, servicios complementarios (hospedaje, traslado, merchandising, experiencia VIP) y, si quiere, seguro de devolución; ve el total con su descuento antes de confirmar y, al confirmar, el cupo queda reservado hasta el pago |
| Actor | Cliente con sesión iniciada y correo verificado (RN-41, RN-43) |
| Prioridad | Must (capítulo 10) |
| Objetivos | OE-1, OE-2, OE-3 |
| Reglas | RN-08, RN-10, RN-12 a RN-16, RN-19 a RN-22, RN-28, RN-35, RN-37, RN-39, RN-41, RN-43, RN-55 |
| Entradas | evento; sector y cantidad por sector; servicios elegidos; seguro sí o no |
| Salidas | compra Pendiente con su total congelado y el cupo reservado, o un aviso que nombra la regla que impidió seguir |
| Criterios de aceptación | CA-01 a CA-11 (capítulo 6) |
| Casos de prueba | los enlazados en la tabla de CA y en el anexo de trazabilidad |


## Guion de la interfaz de usuario

La pantalla del armador es la vista web `Visual/Web/armador-paquete.html`, alojada en `FrmCompraCliente`. Los números del guion son los elementos de la pantalla en el orden en que el cliente los usa; el identificador entre paréntesis es el del HTML.

![Armador de paquetes con un sector elegido](../../capturas/final/armador-paquete.png)

Tabla: Guion del armador de paquetes

| N.º | Elemento (id) | Qué hace | Regla o validación |
|---|---|---|---|
| 1 | Portada, categoría y nombre del evento (`evento-portada`, `evento-nombre`) | Identifica el evento elegido en el catálogo | — |
| 2 | Tope y entradas previas (`max-entradas`, `entradas-previas`) | Muestra cuántas entradas puede sumar el cliente en ese evento | RN-12, RN-55 |
| 3 | Cupo y sectores (`cupo`, `sectores`) | Elige la cantidad por sector; el cupo disponible se ve en el momento | RN-08, RN-12 |
| 4 | Servicios (`servicios`) | Suma o quita los servicios habilitados del evento | RN-14 |
| 5 | Seguro (`seguro`, `seguro-precio`) | Agrega el seguro de devolución con su precio | RN-28, RN-37 |
| 6 | Nivel del cliente (`nivel-chip`, `niveles`) | Muestra el nivel de fidelidad y explica cómo funciona | RN-19, RN-20 |
| 7 | Desglose, total y ahorro (`desglose`, `total`, `ahorro`) | Detalla entradas, servicios, cargo, seguro y descuento | RN-16, RN-21, RN-22 |
| 8 | Confirmación del seguro (`agregar-seguro`, `seguir-sin-seguro`) | Antes de pagar, ofrece el seguro una vez más | RN-28 |
| 9 | Mensaje de error (`error`) | Muestra la regla que impidió seguir, por ejemplo el tope o el cupo agotado | RN-55, RN-08 |
| 10 | Continuar al pago (`continuar`) | Inicia la compra y reserva el cupo; deshabilitado sin entradas | RN-13, RN-15 |
| 11 | Volver a eventos (`volver`) | Vuelve al catálogo sin reservar | — |


![Resumen del paquete antes de pagar](../../capturas/final/armador-resumen.png)

![Aviso de tope de entradas por evento](../../capturas/final/n7-tope.png)

[[PENDIENTE CÓDIGO: muestra-6. Si cambian las capturas 42, 43, 45 o 49, se reemplazan las de esta sección]]

## Análisis de requisitos: modelo de casos de uso

### Diagrama de casos de uso y justificación de las relaciones

![Casos de uso del cliente](../../diagramas/casos-uso-cliente.png)

Tabla: Justificación de include y extend

| Relación | Tipo | Justificación |
|---|---|---|
| Comprar paquete → Aplicar descuento por nivel | include | El descuento se calcula en todas las compras, aunque sea 0 %: `GestorCompras.Iniciar` llama a `GestorFidelizacion.CalcularDescuento` sin condición |
| Comprar paquete → Pagar la compra | include | Una compra no se confirma sin pago aprobado (RN-17) |
| Contratar seguro → Comprar paquete | extend | Es opcional y solo ocurre si el cliente lo elige durante la compra (RN-28) |
| Inscribirse en lista de espera → Comprar paquete | extend | Solo se ofrece cuando el evento está agotado (RN-10) |
| Devolver entrada → Ver historial de compras | extend | Solo procede con seguro y faltando más de 48 h (RN-28, RN-29) |


### Especificación de los casos de uso

Tabla: Especificación del CU Comprar paquete

| Campo | CU «Comprar paquete» |
|---|---|
| Actor principal | Cliente |
| Precondiciones | Sesión iniciada (RN-41); correo verificado (RN-43); evento publicado y vigente (`GestorPaquetes.VerificarEventoVigente`) |
| Disparador | El cliente elige «Comprar» en la ficha de un evento |
| Flujo principal | 1. El sistema muestra el armador con sectores, cupo, servicios, seguro y nivel. 2. El cliente elige cantidades por sector. 3. El sistema recalcula el total y el descuento. 4. El cliente agrega servicios y decide el seguro. 5. El cliente elige «Continuar al pago». 6. El sistema valida las reglas, congela precios y reserva el cupo: la compra queda Pendiente. 7. Se incluye «Pagar la compra». 8. Con el pago aprobado, las entradas quedan Confirmadas con su QR y se emite el ticket PDF |
| Flujos alternativos | 2a. La cantidad supera el tope por evento: aviso RN-55 y no se reserva. 6a. Otro cliente tomó el último cupo: aviso de cupo agotado (RN-08). 6b. El cupo liberado está reservado a suscriptores en espera: aviso RN-35. 6c. El evento está en preventa y el cliente no es suscriptor: aviso RN-39. 7a. Pago rechazado: el cupo se devuelve y la compra queda para reintentar (RN-32) |
| Postcondiciones | Compra Confirmada con importes congelados, pago registrado sin el número de tarjeta (RN-30, RN-31), entradas con QR y la operación auditada |
| Reglas | las de RF-05 (sección anterior) |


Tabla: Especificación del CU Aplicar descuento por nivel

| Campo | CU «Aplicar descuento por nivel» (include) |
|---|---|
| Actor | ninguno: lo invoca Comprar paquete |
| Flujo | 1. Se lee el nivel persistido del cliente (`GestorFidelizacion.ObtenerCliente`). 2. Se aplica el porcentaje del nivel solo sobre las entradas. 3. Los servicios, el cargo y el seguro no se descuentan. 4. Se devuelve el desglose (`ResumenDescuento`) |
| Reglas | RN-19 a RN-22 |


Tabla: Especificación del CU Contratar seguro

| Campo | CU «Contratar seguro» (extend) |
|---|---|
| Punto de extensión | paso 4 de Comprar paquete, y otra vez antes del paso 5 |
| Condición | el cliente elige agregarlo |
| Flujo | 1. El sistema muestra el precio. 2. El cliente lo agrega. 3. Se suma al total y, al confirmar, se graba una póliza por entrada |
| Reglas | RN-28; con suscripción activa el seguro no tiene cargo (RN-37) |


## Análisis de requisitos: modelo de dominio

El modelo de dominio conceptual muestra los conceptos del negocio sin atributos técnicos ni métodos: evento, local, sector, servicio, paquete, cliente con su nivel, compra, entrada, pago y seguro.

![Modelo de dominio conceptual](../../diagramas/dominio-conceptual.png)

Tabla: Conceptos del dominio de la iteración

| Concepto | Definición en el negocio |
|---|---|
| Evento | Espectáculo en un local y una fecha, con estado de publicación y, a veces, fin de preventa |
| Local | Lugar físico con una capacidad máxima; lo registra un organizador |
| Sector | Zona de un evento con precio y capacidad propios |
| Servicio complementario | Hospedaje, traslado, merchandising o experiencia VIP que un evento habilita |
| Paquete | Lo que el cliente arma antes de comprar: entradas de uno o más sectores, servicios y seguro. No se guarda: solo existe hasta confirmar |
| Cliente | Usuario que compra; tiene un nivel de fidelidad (Bronce, Plata, Oro) |
| Compra | La operación que confirma un paquete, con sus importes congelados y su estado |
| Entrada | Una unidad comprada, con su QR; es la que tiene ciclo de vida |
| Pago | Cada intento de cobro de una compra, aprobado o rechazado |
| Seguro | Póliza de devolución, una por entrada |


## Análisis del diseño preliminar

### Diagrama de robustez

![Diagrama de robustez del CU Comprar paquete](../../diagramas/robustez-comprar-paquete.png)

Tabla: Objetos del diagrama de robustez

| Objeto | Tipo ICONIX | Clase o archivo real | Responsabilidad en el CU |
|---|---|---|---|
| Pantalla de compra | Frontera | `Visual/Cliente/FrmCompraCliente.cs` con `Web/armador-paquete.html` | Armar el paquete y mostrar el total |
| Pantalla de pago | Frontera | `Visual/Cliente/frmPago.cs` | Cargar la tarjeta |
| Pantalla de confirmación | Frontera | `Visual/Web/confirmacion.html` | Mostrar la compra confirmada y el ticket |
| GestorEventos | Control | `Repo/GestorEventos.cs` | Traer el evento, sus sectores y su cupo |
| GestorPaquetes | Control | `Repo/GestorPaquetes.cs` | Preparar el paquete y verificar la preventa |
| GestorFidelizacion | Control | `Repo/GestorFidelizacion.cs` | Obtener el cliente y calcular el descuento |
| GestorListaEspera | Control | `Repo/GestorListaEspera.cs` | Inscribir si el evento está agotado |
| GestorCompras | Control | `Repo/GestorCompras.cs` | Iniciar, confirmar y auditar la compra |
| GestorSesion | Control | `Repo/GestorSesion.cs` | Exigir sesión iniciada |
| GestorUsuarios | Control | `Repo/GestorUsuarios.cs` | Exigir correo verificado |
| PasarelaSimulada | Control | `Repo/PasarelaSimulada.cs` | Aprobar o rechazar el pago |
| GeneradorQR | Control | `Repo/GeneradorQR.cs` | Asignar el QR a cada entrada |
| Evento, Sector, Servicio | Entidad | `Entidade/` y tablas `Eventos`, `Sectores`, `ServiciosEvento` | Datos del catálogo |
| Paquete | Entidad | `Entidade/Paquete.cs` (no se persiste) | Lo que el cliente armó |
| Cliente, Inscripción | Entidad | `Entidade/` y tablas de usuarios y de listas de espera | Nivel y espera |
| Compra, Entrada, Pago, Seguro | Entidad | tablas `Compras`, `Entradas`, `Pagos`, `Seguros` | La operación y su resultado |


### Diagrama de dominio actualizado

El dominio actualizado agrega los atributos y las multiplicidades que descubrió el análisis de robustez, con asociaciones nombradas (el cliente **arma** un paquete, la compra **emite** entradas). No lleva claves foráneas ni clases de software: eso es diseño y está en el diagrama de clases.

![Dominio actualizado: la compra](../../diagramas/dominio-actualizado-2-compra.png)

Lo que importa para el requerimiento: una compra emite una o más entradas; un paquete se confirma como una compra o ninguna; una entrada tiene un seguro o ninguno; un cliente puede armar varios paquetes y realizar varias compras.

## Diseño detallado

### Diagramas de secuencia

El caso de uso «Comprar paquete» se muestra en seis figuras por capas (Visual → Negocio → Datos → base) para que cada una se lea a 8 pt o más. Los mensajes están numerados y usan los nombres reales de métodos; los fragmentos `opt`, `loop` y `alt` marcan el tope de entradas, la creación de una entrada por unidad y el resultado de cada paso.

La secuencia de reserva se corrigió respecto de la versión 2.4: el paso `Validar(p)` es hoy `PrepararParaCompra(p, validarTope)`, que verifica el evento (RN-09), aplica RN-12 y RN-13 y llama a `ValidarTopeEntradasParaEvento` para el tope por cliente y evento (RN-55). La reserva es una sola transacción en `RepositorioCompras.Iniciar`: `sp_getapplock` por cliente, segunda verificación del tope, inserción de compra, servicios y entradas, y `ReservarCompra`, que hace un `UPDATE` condicionado a que quede cupo.

![Secuencia 1 de 6: precondiciones y tope por evento](../../diagramas/secuencia-compra-1-reserva.png)

![Secuencia 2 de 6: descuento y entradas pendientes](../../diagramas/secuencia-compra-1b-descuento.png)

![Secuencia 3 de 6: reserva transaccional del cupo](../../diagramas/secuencia-compra-1c-reserva.png)

![Secuencia 4 de 6: validaciones previas al cobro](../../diagramas/secuencia-compra-2-pago.png)

![Secuencia 5 de 6: cobro por la pasarela](../../diagramas/secuencia-compra-2b-cobro.png)

![Secuencia 6 de 6: emisión de las entradas](../../diagramas/secuencia-compra-3-emision.png)

### Diagrama de clases

Los diagramas de clases muestran la visibilidad de cada operación (`+` pública, `#` protegida, `~` interna), la multiplicidad de cada asociación y el estereotipo de patrón de cada clase. Los gestores y los repositorios llevan `<<Singleton>>`; la pasarela y el exportador, `<<Strategy>>` donde corresponde (capítulo de patrones, anexo F). Se muestran las tres capas que intervienen:

![Clases del dominio de la compra (Entidades)](../../diagramas/clases-2-dominio-compra.png)

![Clases de negocio de la compra (Gestores)](../../diagramas/clases-4-negocio-compra.png)

![Clases de datos: repositorios y conexión](../../diagramas/clases-7-datos.png)

Tabla: Relaciones del diagrama de clases de la iteración

| Origen | Destino | Relación | Multiplicidad | Navegabilidad | Dónde se ve en el código |
|---|---|---|---|---|---|
| Visual (`FrmCompraCliente`) | `GestorCompras` | usa | 1 a 1 | del formulario al gestor | `GestorCompras.Instance.Iniciar` |
| `GestorCompras` | `GestorSesion`, `GestorUsuarios`, `GestorPaquetes`, `GestorFidelizacion`, `GestorAuditoria` | dependencia | 1 a 1 | del gestor a cada colaborador | llamadas en `Iniciar` y `Confirmar` |
| `GestorCompras` | `PasarelaSimulada`, `GeneradorQR` | dependencia | 1 a 1 | del gestor al servicio | `Cobrar`, `NuevoCodigo` |
| `GestorCompras` | `RepositorioCompras`, `RepositorioEntradas`, `RepositorioPagos`, `RepositorioEventos` | dependencia | 1 a 1 | del gestor al repositorio | `Instance` de cada uno |
| `Compra` | `Usuario` | asociación | 0..* a 1 | de la compra al usuario | `Compra.IdUsuario` |
| `Pago` | `Compra` | asociación | 0..* a 1 | del pago a la compra | `Pago.IdCompra` |
| `Paquete` | `Entrada` | agregación | 0..1 a 0..* | del paquete a sus entradas | `Paquete.Entradas` |
| `Paquete` | `Servicio` | asociación | 0..* a 0..* | del paquete a los servicios | `Paquete.Servicios` |
| `CompraServicio` | `Compra`, `Servicio` | asociación | 0..* a 1 | de la línea a ambos | `IdCompra`, `IdServicio` |


## Implementación

### Código

Tabla: Archivos que implementan RF-05

| Capa | Archivo | Qué implementa de RF-05 |
|---|---|---|
| Visual | `Visual/Cliente/FrmCompraCliente.cs`, `Visual/Web/armador-paquete.html` y `.js` | Armador, resumen y llamada a `Iniciar` |
| Visual | `Visual/Cliente/frmPago.cs` | Carga de la tarjeta y llamada a `Confirmar` |
| Negocio | `Repo/GestorCompras.cs` | `Iniciar`, `Confirmar`, `Liberar`, `LiberarVencidas`, tope RN-55 |
| Negocio | `Repo/GestorPaquetes.cs` | `PrepararParaCompra`, `VerificarPreventa` |
| Negocio | `Repo/GestorFidelizacion.cs` | `CalcularDescuento`, `ReevaluarNivel`, `AscenderSiCorresponde` |
| Negocio | `Repo/PasarelaSimulada.cs`, `Repo/GeneradorQR.cs` | Cobro simulado y QR único |
| Datos | `Datos/RepositorioCompras.cs` | Transacción de reserva, bloqueo por cliente, confirmación atómica |
| Datos | `Datos/RepositorioSectores.cs`, `RepositorioEntradas.cs`, `RepositorioPagos.cs` | Cupo condicionado, entradas, pagos |
| Base | `BaseDatos/01-esquema.sql` | Tablas, claves, restricciones e índices |


El fragmento que sostiene OE-3 es la reserva condicionada de `RepositorioSectores.ReservarCompra`: el `UPDATE` solo se aplica si a la capacidad le quedan lugares después de descontar las entradas confirmadas y las reservas vigentes; si no, la compra se deshace y el cliente recibe «cupo agotado».

### Persistencia: diagrama de entidad-relación

El esquema de este requerimiento está en dos figuras: usuarios y catálogo (con `Eventos.Descripcion`) y compras.

![DER: usuarios y catálogo](../../diagramas/er-1-usuarios-catalogo.png)

![DER: compras](../../diagramas/er-2-compras.png)

Tabla: Relaciones del DER

| Relación | Cardinalidad | Clave foránea (nombre en el script) | Se rechaza si… |
|---|---|---|---|
| Locales → Eventos | 1 a 0..* | `Eventos.LocalID`, obligatoria | el local no existe |
| Eventos → Sectores | 1 a 0..* | `Sectores.EventoID`, obligatoria | el evento no existe |
| Usuario → Compras | 1 a 0..* | `FK_Compras_Usuario` | el usuario no existe |
| Compras → Pagos | 1 a 0..* | `FK_Pagos_Compras` | la compra no existe |
| Compras → Entradas | 0..1 a 0..* | `FK_Entradas_Compras` | la compra no existe |
| Sectores → Entradas | 0..1 a 0..* | `FK_Entradas_Sectores` | el sector no existe |
| Usuario, Eventos → Entradas | 1 a 0..* | `FK_Entradas_Usuario`, `ID_Evento` | no existen |
| Compras → CompraServicios | 1 a 0..* | `ID_Compra` | la compra no existe |
| Servicios → CompraServicios, ServiciosEvento | 1 a 0..* | `ID_Servicio` | el servicio no existe |
| Entradas → Seguros | 1 a 0..1 | `ID_Entrada` con `UX_Seguros_ID_Entrada` | ya hay póliza (RN-28) |


Tabla: Restricciones e índices verificados contra `BaseDatos/01-esquema.sql`

| Restricción | Tabla | Qué garantiza | Regla |
|---|---|---|---|
| `UQ_Usuario_Mail` (UNIQUE) | Usuario | Un correo por cuenta, también ante altas simultáneas | RN-01 |
| `UX_Entradas_CodigoQR` (índice único filtrado) | Entradas | Un QR no se repite | RN-18 |
| `UX_Seguros_ID_Entrada` (índice único) | Seguros | Una póliza por entrada | RN-28 |
| `CK_Entradas_Estado` | Entradas | Pendiente, Confirmada, Reembolsada o Vencida | RN-15 |
| `CK_Entradas_CantidadVendida` | Entradas | Cada fila es una unidad | RN-08 |
| `CK_Compras_Estado` | Compras | Los mismos cuatro estados | RN-15 |
| `CK_Pagos_Estado`, `CK_Pagos_Ultimos4` | Pagos | Aprobado o Rechazado; solo cuatro dígitos | RN-17, RN-30 |
| `CK_Eventos_Estado` | Eventos | Borrador, EnRevision, Publicado o Suspendido | RN-09 |
| `IX_Compras_Usuario_Fecha`, `IX_Pagos_Compra` (índices) | Compras, Pagos | Consulta del historial y de los pagos de una compra | RN-19 |

