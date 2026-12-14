# Conclusiones {-}

EventAura entrega, como producto verificable, el armado personalizado de paquetes de entradas, hospedaje, traslado, merchandising y experiencia VIP en una sola operación, con descuento por nivel de fidelidad, reserva de cupo con vencimiento, pago simulado con tokenización y ticket con QR por entrada.

**Qué se logró.** De los 22 requerimientos funcionales, 21 están construidos. De las 53 reglas de negocio vigentes, 51 tienen al menos un caso automático (RN-07 y RN-33 no), en una batería de pruebas de integración con la base real y de interfaz con entrada real. La reserva de cupo se resuelve con un `UPDATE` condicionado dentro de una transacción con un bloqueo por cliente, y las pruebas CP-31, CP-33 y CP-448 comprueban que no hay sobreventa ni se supera el tope de 6 entradas por evento. La versión entregada, `muestra-8`, commit `f0800eb` (código idéntico a `0ff68df`), pasa 570 de 570 en dos corridas seguidas sobre un clon limpio, con la verificación independiente del 13/12.

**Cuánto costó.** Se construyeron 368 horas de las 400 estimadas con el requerimiento que quedó afuera, lo que da $11.224.000 contra $12.200.000 al valor hora de la Resolución 123 del Colegio de Ingenieros Especialistas de Santa Fe ($30.500, analista programador junior). [[DATO JC: confirmar el valor hora y las horas reales de cada integrante]]

**Qué aprendimos.**
- Que la batería sola no alcanza: defectos como T-182 los encontró un recorrido independiente sobre la aplicación real, y las pruebas de interfaz con entrada real nacieron de esos casos.
- Que una decisión de diseño visible vale más que una oculta: el alta avisa que el correo ya existe (claridad) y la recuperación no lo revela (privacidad), y las dos tienen su prueba.
- Que el documento se contradice cuando se copia: por eso las reglas se incluyen desde un solo archivo.

**Qué falta.** Lo declarado en las aclaraciones A-4, A-6, A-8 y A-9 (el módulo de grupos y permisos es la brecha principal) y la segunda iteración, que corresponde a la entrega de Trabajo de Diploma.
