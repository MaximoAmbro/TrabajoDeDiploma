# Iteración 1: armado de paquetes personalizados (RF-05)

Este capítulo desarrolla la iteración 1 con la cadena completa de artefactos. Cada nombre de clase, método, tabla, estado y regla sale del código entregado; la columna «Dónde se aplica» o «Clase o archivo real» de las tablas dice en qué archivo se verificó. Las figuras se generan desde `docs/diagramas/fuentes/` con PlantUML.

[[LOTE 2: quedan por escribir la tabla de conceptos del dominio, el dominio actualizado, el texto de las secuencias de pago y emisión, el diagrama de clases y la implementación con el DER y su tabla de relaciones. Las fuentes de la secuencia de reserva y del DER ya están corregidas; las imágenes se regeneran en el lote 4]]

## Procesos de negocio

### Diagrama de actividad (punto a de la guía)

El proceso que soporta la iteración es «armar y comprar un paquete». Participan dos carriles: el Organizador, que deja el evento publicado con sectores, cupos y servicios, y el Cliente, que arma el paquete y lo confirma. La pasarela de pago es parte del sistema (simulada, ver aclaraciones) y por eso no tiene carril propio.

![Diagrama de actividad: armado y compra de un paquete](../../diagramas/actividad-1-armado.png)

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

Tabla: Pasos del proceso de armado y compra

### Diagrama de transición de estados (punto b de la guía)

La entidad con ciclo de vida de la iteración es la **entrada** (una fila de `Entradas` por unidad comprada). Sus estados coinciden en las cuatro listas: el diagrama, la clase `Entrada`, el enum `EstadoEntrada` (`Entidade/EstadoEntrada.cs`) y la restricción `CK_Entradas_Estado` de `BaseDatos/01-esquema.sql`: **Pendiente, Confirmada, Reembolsada, Vencida**. La compra (`CK_Compras_Estado`) usa los mismos cuatro valores y cambia de estado en la misma transacción que sus entradas.

![Diagrama de transición de estados de la entrada](../../diagramas/estados-entrada.png)

| Transición | Evento que la dispara | Regla de negocio | Dónde se aplica |
|---|---|---|---|
| (inicio) → Pendiente | El cliente confirma el paquete; los precios se congelan | RN-15, RN-16 | `GestorCompras.Iniciar` → `RepositorioCompras.Iniciar` |
| Pendiente → Pendiente | La pasarela rechaza el pago: se devuelve el cupo y la compra queda para reintentar | RN-32 | `GestorCompras.Confirmar` |
| Pendiente → Confirmada | La pasarela aprueba: se asigna el QR a cada entrada | RN-17, RN-18 | `GestorCompras.Confirmar`, `GeneradorQR` |
| Pendiente → Vencida | Vencen los 10 minutos de reserva, o se da de baja el evento o el sector | RN-15 | `RepositorioCompras` (vencimiento de reservas) |
| Confirmada sin ingreso → Confirmada ingresada | Primera lectura válida del QR dentro de la ventana | RN-18 | `GestorIngresos` |
| Confirmada sin ingreso → Reembolsada | El cliente la devuelve con seguro y faltando más de 48 h | RN-28, RN-29 | `GestorCompras.Reembolsar` y el `UPDATE … WHERE FechaIngreso IS NULL` de `RepositorioCompras.Reembolsar` |
| Vencida → (fin) | Baja del evento: se borra la fila | RN-15 | baja del evento |

Tabla: Transiciones de la entrada con su regla

El ingreso no es un estado de venta: la entrada sigue Confirmada y solo se completa `FechaIngreso`. Por eso una entrada ingresada ya no se devuelve, y una segunda lectura del mismo QR se rechaza (RN-18).

## Especificación del requerimiento core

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

Tabla: Especificación de RF-05

## Guion de la interfaz de usuario

La pantalla del armador es la vista web `Visual/Web/armador-paquete.html`, alojada en `FrmCompraCliente`. Los números del guion son los elementos de la pantalla en el orden en que el cliente los usa; el identificador entre paréntesis es el del HTML.

![Armador de paquetes con un sector elegido](../../capturas/final/armador-paquete.png)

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

Tabla: Guion del armador de paquetes

![Resumen del paquete antes de pagar](../../capturas/final/armador-resumen.png)

![Aviso de tope de entradas por evento](../../capturas/final/n7-tope.png)

[[PENDIENTE CÓDIGO: muestra-6. Si cambian las capturas 42, 43, 45 o 49, se reemplazan las de esta sección]]

## Análisis de requisitos: modelo de casos de uso

### Diagrama de casos de uso y justificación de las relaciones

![Casos de uso del cliente](../../diagramas/casos-uso-cliente.png)

| Relación | Tipo | Justificación |
|---|---|---|
| Comprar paquete → Aplicar descuento por nivel | include | El descuento se calcula en todas las compras, aunque sea 0 %: `GestorCompras.Iniciar` llama a `GestorFidelizacion.CalcularDescuento` sin condición |
| Comprar paquete → Pagar la compra | include | Una compra no se confirma sin pago aprobado (RN-17) |
| Contratar seguro → Comprar paquete | extend | Es opcional y solo ocurre si el cliente lo elige durante la compra (RN-28) |
| Inscribirse en lista de espera → Comprar paquete | extend | Solo se ofrece cuando el evento está agotado (RN-10) |
| Devolver entrada → Ver historial de compras | extend | Solo procede con seguro y faltando más de 48 h (RN-28, RN-29) |

Tabla: Justificación de include y extend

### Especificación de los casos de uso

| Campo | CU «Comprar paquete» |
|---|---|
| Actor principal | Cliente |
| Precondiciones | Sesión iniciada (RN-41); correo verificado (RN-43); evento publicado y vigente (`GestorPaquetes.VerificarEventoVigente`) |
| Disparador | El cliente elige «Comprar» en la ficha de un evento |
| Flujo principal | 1. El sistema muestra el armador con sectores, cupo, servicios, seguro y nivel. 2. El cliente elige cantidades por sector. 3. El sistema recalcula el total y el descuento. 4. El cliente agrega servicios y decide el seguro. 5. El cliente elige «Continuar al pago». 6. El sistema valida las reglas, congela precios y reserva el cupo: la compra queda Pendiente. 7. Se incluye «Pagar la compra». 8. Con el pago aprobado, las entradas quedan Confirmadas con su QR y se emite el ticket PDF |
| Flujos alternativos | 2a. La cantidad supera el tope por evento: aviso RN-55 y no se reserva. 6a. Otro cliente tomó el último cupo: aviso de cupo agotado (RN-08). 6b. El cupo liberado está reservado a suscriptores en espera: aviso RN-35. 6c. El evento está en preventa y el cliente no es suscriptor: aviso RN-39. 7a. Pago rechazado: el cupo se devuelve y la compra queda para reintentar (RN-32) |
| Postcondiciones | Compra Confirmada con importes congelados, pago registrado sin el número de tarjeta (RN-30, RN-31), entradas con QR y la operación auditada |
| Reglas | las de RF-05 (sección anterior) |

Tabla: Especificación del CU Comprar paquete

| Campo | CU «Aplicar descuento por nivel» (include) |
|---|---|
| Actor | ninguno: lo invoca Comprar paquete |
| Flujo | 1. Se lee el nivel persistido del cliente (`GestorFidelizacion.ObtenerCliente`). 2. Se aplica el porcentaje del nivel solo sobre las entradas. 3. Los servicios, el cargo y el seguro no se descuentan. 4. Se devuelve el desglose (`ResumenDescuento`) |
| Reglas | RN-19 a RN-22 |

Tabla: Especificación del CU Aplicar descuento por nivel

| Campo | CU «Contratar seguro» (extend) |
|---|---|
| Punto de extensión | paso 4 de Comprar paquete, y otra vez antes del paso 5 |
| Condición | el cliente elige agregarlo |
| Flujo | 1. El sistema muestra el precio. 2. El cliente lo agrega. 3. Se suma al total y, al confirmar, se graba una póliza por entrada |
| Reglas | RN-28; con suscripción activa el seguro no tiene cargo (RN-37) |

Tabla: Especificación del CU Contratar seguro

## Análisis de requisitos: modelo de dominio

El modelo de dominio conceptual muestra los conceptos del negocio sin atributos técnicos ni métodos: evento, local, sector, servicio, paquete, cliente con su nivel, compra, entrada, pago y seguro.

![Modelo de dominio conceptual](../../diagramas/dominio-conceptual.png)

[[LOTE 2: falta la tabla de conceptos con su definición, que se escribe junto con el dominio actualizado]]

## Análisis del diseño preliminar

### Diagrama de robustez

![Diagrama de robustez del CU Comprar paquete](../../diagramas/robustez-comprar-paquete.png)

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

Tabla: Objetos del diagrama de robustez

### Diagrama de dominio actualizado

[[LOTE 2]]

## Diseño detallado

### Diagramas de secuencia

La secuencia de reserva se corrigió en esta versión. El paso que antes figuraba como `Validar(p)` es `PrepararParaCompra(p, validarTope)`, que verifica que el evento esté vigente, aplica RN-12 y RN-13 y llama a `ValidarTopeEntradasParaEvento` para el tope por cliente y evento (RN-55). Se agregaron `ObtenerCliente`, la transacción con el bloqueo por cliente (`sp_getapplock`), la segunda verificación del tope dentro de la transacción y las cuatro salidas posibles. Los mensajes están numerados; el fragmento `opt` marca el tope, `loop` la creación de una entrada por unidad y `alt` el resultado de la reserva.

![Secuencia del CU Comprar paquete, parte 1: reserva del cupo](../../diagramas/secuencia-compra-1-reserva.png)

[[LOTE 2: texto de las partes 2 (pago) y 3 (emisión) y numeración de mensajes en esas dos fuentes]]

### Diagrama de clases

[[LOTE 2]]

## Implementación

### Código

[[LOTE 2]]

### Persistencia: diagrama de entidad-relación

[[LOTE 2: tabla de relaciones y restricciones. La fuente er-1 ya incluye `Eventos.Descripcion NVARCHAR(400)`]]
