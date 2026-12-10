# Identificación del proyecto

## Nombre del proyecto

**EventAura — Plataforma de venta de entradas y paquetes personalizados para espectáculos de Rosario.**

## Siglas

**EVAU.** En el texto se usa el nombre completo, EventAura. Las siglas identifican los artefactos del proyecto:
requerimientos funcionales (RF), no funcionales (RNF), reglas de negocio (RN), casos de uso (CU), casos de prueba (CP),
criterios de aceptación (CA) y riesgos (R). El glosario reúne todos los términos.

## Motivación

En Rosario, ir a un espectáculo de otra ciudad o de otro barrio requiere varias compras separadas: la entrada en una
ticketera, el alojamiento en otra plataforma, el traslado por teléfono y el merchandising en la puerta del evento. Cada
compra tiene su propio pago y su propio riesgo. Si el evento se suspende, recuperar el dinero es un trámite distinto en
cada lugar.

Las ticketeras conocidas venden solo la entrada y cobran una comisión alta. Los productores chicos y los dueños de
locales de la ciudad no tienen un canal propio que les dé visibilidad.

EventAura nace para juntar esas compras en una sola operación: un paquete armado a la medida del cliente, con un precio
claro desde el principio. Además, premia al cliente que vuelve, con descuentos por nivel y beneficios de suscripción, y
les ofrece a los organizadores locales un canal controlado para publicar sus eventos.

## Descripción del proyecto

**Qué.** EventAura informatiza la venta de una ticketera de Rosario. El cliente busca un evento y elige entradas por
sector. Después arma un paquete con hospedaje, traslado, merchandising o experiencia VIP, contrata un seguro de
devolución y paga en una sola operación. Recibe un código QR por entrada, válido para un único ingreso.

**Quién.** Hay tres perfiles: cliente, organizador (publica eventos en sus locales y controla el ingreso) y administrador
de la plataforma (revisa a los organizadores nuevos, consulta la auditoría y los reportes globales). Lo desarrollaron
Máximo Ambrosino y Juan Cruz Riggio.

**Cómo.** Es una aplicación de escritorio en cuatro capas con base de datos relacional. Se construyó en iteraciones
incrementales, cada una verificada con pruebas automáticas.

**Cuándo y dónde.** Rosario, Santa Fe. El análisis se hizo en [[DATO JC: período del análisis]] y la construcción entre
agosto y diciembre de 2026. La entrega de Ingeniería de Software es el 15/12/2026.
