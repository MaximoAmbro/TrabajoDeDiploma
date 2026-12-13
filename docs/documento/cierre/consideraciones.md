# Consideraciones y aclaraciones {-}

## Consideraciones

- El documento corresponde a la entrega de Ingeniería de Software y desarrolla una iteración completa: el armado personalizado de paquetes (RF-05). La segunda iteración, la publicación de eventos con revisión del primer evento, pertenece a la entrega de Trabajo de Diploma.
- Todo nombre de clase, método, tabla, estado y regla de este documento sale del código y del script de la base entregados. Donde el documento anterior (versión 2.4) decía otra cosa, se corrigió el documento.
- Las reglas de negocio no se copian: se incluyen desde `docs/02-reglas-negocio.md`, para que el documento y el repositorio no se contradigan.
- Las cifras de la batería corresponden a la etiqueta `muestra-7` (13/12). Las capturas son de `muestra-6`, salvo la de auditoría, tomada con los cambios de `muestra-7`.

## Aclaraciones: lo simulado, lo real y los límites

Tabla: Aclaraciones

| N.º | Aclaración |
|---|---|
| A-1 | **Caso de negocio, minutas y perfiles.** La plataforma, las minutas de reunión y el estudio de usabilidad son simulados por diseño, y la cátedra lo acepta. Las minutas están rotuladas como simuladas. El estudio de usabilidad mide la interfaz sobre la aplicación real y de esa medición deriva los resultados por perfil. |
| A-2 | **Correo.** El correo se usa solo para enviar códigos (verificación y recuperación). En la demostración el envío es real, por SMTP, con una cuenta dedicada; el modo simulado (bandeja en archivos) es el plan B sin internet. Si el envío falla, la pantalla dice «No pudimos enviar el correo. Revisá tu conexión y reintentá.» y el código no se gasta. El correo no se usa para enviar el ticket ni avisos. |
| A-3 | **Mensajes de texto.** Siempre simulados: no hay proveedor de SMS. |
| A-4 | **Auditoría.** Registra las operaciones principales, con inicio y cierre de sesión y el valor anterior y nuevo en los cambios de eventos y en las devoluciones. No filtra por entidad ni se exporta a PDF. |
| A-5 | **Pago.** La pasarela es simulada: una tarjeta terminada en 0000 se rechaza y las demás se aprueban. Solo se guardan los últimos cuatro dígitos y un token; nunca el número completo ni el código de seguridad. |
| A-6 | **Limitaciones conocidas.** Ventanas de tamaño fijo en «Mi cuenta» y el panel del Organizador; la lista de espera del Organizador quedó en Windows Forms; un parámetro (5 códigos por hora) está fijo en el código (T-141); sin WebView2 la aplicación usa las pantallas originales. El alta de cuenta revela si un correo ya está registrado, por decisión de diseño (anexo B). La prueba CP-357 falló de forma intermitente en el catálogo (T-202, P2); el ticket quedó cerrado el 11/12 con causa en el arnés de pruebas (esperaba antes de que el foco cambiara), no en el producto. T-204 (arnés, CP-475), T-205 (alta con el correo caído) y T-206 (control nativo tras aprobar un evento) fueron corregidos por el autor el 11/12. La verificación del 12/12 encontró además que una prueba de interfaz (CP-148) dependía de qué ventana tuviera el frente (T-213, del arnés) y que el guion de la presentación decía 34 eventos en lugar de 52 (T-214); el autor corrigió los dos. Las correcciones quedaron en `muestra-6` (13/12), sin defectos P0 ni P1 abiertos. En `muestra-7` sigue abierto como limitación el resumen del armador a 1200×790, cuyo último renglón se alcanza con la barra de la lista (T-210); la falla del arnés que dejaba CP-148 esperando (T-216) se corrigió: ahora falla en 45 s y cierra sus ventanas. |
| A-7 | **Uso de herramientas de IA.** [[DATO JC: cómo se declara el uso de asistentes de IA en la construcción y en la documentación]] |


## Fuera de alcance

Pasarela de pago real, envío del ticket y de avisos por correo, SMS reales, recomendaciones personalizadas (RF-09), cobro automático de suscripciones, gestión de reclamos del seguro, grupos y permisos configurables, aplicación móvil, integración con sistemas externos y logística de hospedaje y traslado. El detalle está en el capítulo 3.
