# Resumen ejecutivo {-}

Este documento es la entrega de Trabajo de Diploma de EventAura, un sistema de venta de entradas para espectáculos de Rosario cuyo diferencial es el armado personalizado de paquetes (entrada, hospedaje, traslado, merchandising y experiencia VIP en una sola operación). Comparte con la entrega de Ingeniería de Software los capítulos 1 a 11 y la primera iteración (armado de paquetes, RF-05) y agrega una **segunda iteración distinta: la publicación de eventos con revisión del primer evento de cada organizador (RF-21)**.

En la segunda iteración, el Organizador publica un evento cuando él lo decide; el primero de cada organizador queda en revisión, sin aparecer en el catálogo ni admitir ventas, hasta que un Administrador lo aprueba o lo rechaza con un motivo. El evento tiene cuatro estados (Borrador, EnRevision, Publicado, Suspendido) y reglas que se verifican en el código y en la base.

Los anexos propios de esta entrega son **Auditoría** (qué registra hoy el sistema y qué falta: el cierre de sesión y los valores anteriores de cada cambio), **Resguardo y restauración** (política y procedimientos, redactados como diseño porque el código todavía no los trae) y los anexos de patrones, reporte e instructivo.

**Honestidad técnica.** El SMS y la pasarela de pago son simulados; el correo es real por SMTP en la demostración, con un modo simulado como plan B. Lo que depende de código que no existe se marca como «PENDIENTE CÓDIGO» con el ticket que lo cubrirá y no se declara implementado. La versión entregada es `muestra-6`: 546 de 546 en dos corridas seguidas sobre un clon limpio de `8a1e0e1`, etiquetado `muestra-6` tras la verificación independiente del 13/12.
