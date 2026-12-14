# Resumen ejecutivo {-}

Este documento es la entrega de Trabajo de Diploma de EventAura, un sistema de venta de entradas para espectáculos de Rosario cuyo diferencial es el armado personalizado de paquetes (entrada, hospedaje, traslado, merchandising y experiencia VIP en una sola operación). Comparte con la entrega de Ingeniería de Software los capítulos 1 a 11 y la primera iteración (armado de paquetes, RF-05) y agrega una **segunda iteración distinta: la publicación de eventos con revisión del primer evento de cada organizador (RF-21)**.

En la segunda iteración, el Organizador publica un evento cuando él lo decide; el primero de cada organizador queda en revisión, sin aparecer en el catálogo ni admitir ventas, hasta que un Administrador lo aprueba o lo rechaza con un motivo. El evento tiene cuatro estados (Borrador, EnRevision, Publicado, Suspendido) y reglas que se verifican en el código y en la base.

Los anexos propios de esta entrega son **Auditoría** (bitácora con cierre de sesión, consulta por usuario y valores anteriores y nuevos), **Resguardo y restauración** (política, instructivo y script probados) y los anexos de patrones, reporte e instructivo.

**Honestidad técnica.** El SMS y la pasarela de pago son simulados; el envío de códigos se puede configurar en modo real (SMTP, con una cuenta dedicada) o simulado (bandeja en archivos, sin internet); la demostración puede usar cualquiera de los dos. Los límites de cada anexo se declaran. La versión entregada es `muestra-8`: 570 de 570 en dos corridas seguidas sobre un clon limpio tras la verificación independiente del 13/12. La versión de la demostración es `muestra-9`, con el código idéntico al de `muestra-8`.
