# Alcance del proyecto

## Descripción funcional

El **cliente** se registra con su correo y lo confirma con un código. Busca espectáculos por nombre, categoría, fecha o
lugar, y abre la ficha del evento, donde ve los sectores con su precio y su disponibilidad. Elige las entradas y suma
servicios complementarios: hospedaje, traslado, merchandising o experiencia VIP. Puede agregar un seguro que le permite
devolver la entrada hasta 48 horas antes. Antes de pagar ve el resumen con el descuento que le corresponde por su nivel
de cliente.

Al iniciar el pago, las entradas quedan reservadas por un plazo. Si el pago se aprueba, recibe un comprobante con un
código QR por entrada. Si el evento está agotado, se anota en una lista de espera. También puede contratar una
suscripción, que le da preventa, seguro sin cargo y prioridad en la lista de espera.

El **organizador** es un cliente que pidió serlo y fue aprobado. Registra sus locales y crea eventos con sectores,
precios y servicios. Publica cuando quiere: su primer evento lo revisa la ticketera antes de salir a la venta. El día del
evento controla el ingreso con el código de cada entrada. Además, consulta los reportes y las listas de espera de sus
propios eventos.

El **administrador de la plataforma**:
- aprueba o rechaza las solicitudes de los organizadores y sus primeros eventos;
- consulta los reportes globales y el registro de auditoría;
- crea otros administradores.

## Inclusiones

Tabla: Funcionalidad incluida, por perfil

| Perfil | Incluye | Requerimientos |
|---|---|---|
| Todos | Registro con verificación del correo; inicio de sesión con bloqueo por intentos; recuperación y cambio de la contraseña; cierre de la sesión por inactividad | RF-01, RF-02, RF-14, RF-15, RF-17 |
| Cliente | Búsqueda y filtros; ficha del evento con mapa de sectores; armado del paquete con servicios y seguro; descuento por nivel; reserva con vencimiento; pago con tarjeta (simulado); comprobante con QR; historial y devolución por entrada; suscripción; lista de espera; solicitud para ser organizador | RF-03 a RF-08, RF-10, RF-13, RF-18, RF-20 |
| Organizador | Locales; eventos con sectores, precios, servicios, portada y preventa; publicación y suspensión; control de ingreso; reportes y listas de espera de sus eventos | RF-11, RF-12, RF-19, RF-21 |
| Administrador | Revisión de solicitudes y de primeros eventos; reportes globales; registro de auditoría; alta de administradores | RF-11, RF-16, RF-20 a RF-22 |

## Exclusiones

Lo que el producto no hace en esta versión. Queda planteado para iteraciones futuras.

Tabla: Funcionalidad excluida y motivo

| Exclusión | Motivo | Iteración futura |
|---|---|---|
| Cobro real con una pasarela de pago | Requiere un contrato con el proveedor. El pago se simula con tokenización y solo se guardan los últimos 4 dígitos | Integración con la pasarela |
| Envío del comprobante y de los avisos por correo | El correo se usa solo para los códigos de un solo uso (aclaración A-2). El comprobante se descarga en PDF y los avisos de lista de espera aparecen al iniciar sesión | Notificaciones |
| Mensajes de texto al teléfono | El código telefónico del organizador queda en una bandeja simulada | Notificaciones |
| Recomendaciones personalizadas (RF-09) | Clasificado *Won't have* en la priorización | — |
| Cobro de la suscripción | Registra el plan y su precio, pero no pasa por el pago (nota de RF-13) | Integración con la pasarela |
| Reclamo del seguro por cancelación del evento | El seguro cubre la devolución voluntaria; la cancelación queda fuera | Postventa |
| Grupos y permisos configurables | Los tres perfiles son fijos (Anexo B) | Seguridad |
| Aplicación móvil y sitio web público | La entrega es una aplicación de escritorio para Windows | — |
| Facturación, contabilidad, pagos a proveedores, ERP o CRM | No es parte del negocio de la ticketera que se informatiza | — |
| Logística del evento (artistas, catering, armado del recinto) | Es responsabilidad del organizador | — |
