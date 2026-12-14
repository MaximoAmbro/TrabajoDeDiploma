# Consideraciones y aclaraciones {-}

## Consideraciones

- El documento corresponde a la entrega de Ingeniería de Software y desarrolla una iteración completa: el armado personalizado de paquetes (RF-05). La segunda iteración, la publicación de eventos con revisión del primer evento, pertenece a la entrega de Trabajo de Diploma.
- Todo nombre de clase, método, tabla, estado y regla de este documento sale del código y del script de la base entregados. Donde el documento anterior (versión 2.4) decía otra cosa, se corrigió el documento.
- Las reglas de negocio no se copian: se incluyen desde `docs/02-reglas-negocio.md`, para que el documento y el repositorio no se contradigan.
- Las cifras de la batería corresponden a la etiqueta `muestra-8` (13/12). La versión de la demostración es `muestra-9`, con el código idéntico al de `muestra-8`. Las capturas son de esa versión, salvo la del aviso de tope de entradas, de `muestra-5`.

## Aclaraciones: lo simulado, lo real y los límites

Tabla: Aclaraciones

| N.º | Aclaración |
|---|---|
| A-1 | **Caso de la consigna.** La organización, los interesados, las minutas y los datos de validación de este documento corresponden al caso simulado definido por la consigna. |
| A-2 | **Correo.** El correo se usa solo para enviar códigos (verificación y recuperación). El envío de códigos se puede configurar en modo real (SMTP, con una cuenta dedicada) o simulado (bandeja en archivos, sin internet); la demostración puede usar cualquiera de los dos. Si el envío falla, la pantalla dice «No pudimos enviar el correo. Revisá tu conexión y reintentá.» y el código no se gasta. El correo no se usa para enviar el ticket ni avisos. |
| A-3 | **Mensajes de texto.** Siempre simulados: no hay proveedor de SMS. |
| A-4 | **Auditoría.** Registra las operaciones principales, con inicio y cierre de sesión y el valor anterior y nuevo en los cambios de eventos y en las devoluciones. No filtra por entidad ni se exporta a PDF. |
| A-5 | **Pago.** La pasarela es simulada: una tarjeta terminada en 0000 se rechaza y las demás se aprueban. Solo se guardan los últimos cuatro dígitos y un token; nunca el número completo ni el código de seguridad. |
| A-6 | **Limitaciones conocidas** (qué es; alcance; motivo).<br>• Ventanas de tamaño fijo: «Mi cuenta» y panel del Organizador; no se agrandan; se priorizó el flujo de compra.<br>• Lista de espera del Organizador en Windows Forms: solo cambia el aspecto; no se rehízo como vista web.<br>• Límite de 5 códigos por hora fijo en el código: no se cambia desde `Parametros`; quedó fuera de la parametrización.<br>• Sin WebView2: se usan las pantallas originales; es el respaldo previsto.<br>• El alta revela si un correo ya está registrado: solo en el alta; decisión de diseño para que la persona sepa que ya tiene cuenta.<br>• Resumen del armador a 1200×790: el último renglón se alcanza con la barra de la lista; falta de alto disponible. |
| A-7 | **Herramientas.** [[DECLARACIÓN DE HERRAMIENTAS: JC y Máximo deciden según la política de la UAI]] |
| A-8 | **Orden de Tab en «Iniciar sesión» (abierto).** Desde Mail, Tab pasa a «¿La olvidaste?» y recién después a Contraseña; quien escribe el correo, pulsa Tab, escribe la clave y pulsa Enter llega a «Recuperar contraseña». **Alcance:** solo la navegación con teclado de esa pantalla; con un clic en Contraseña se ingresa normalmente y no afecta datos ni seguridad. **Motivo:** lo detectó la verificación independiente del 13/12 sobre la versión final; es menor, queda fuera del guion de demostración y no se cambió el código ya verificado. |
| A-9 | **Grupos y permisos configurables (Requerimientos del Proyecto 2023): no implementados.** **Lo que sí existe:** tres perfiles fijos por rol (Cliente, Organizador y Administrador de plataforma), uno por usuario (RN-05), con sus permisos aplicados en la capa de negocio (RN-34, RN-41, RN-48 y RN-49). **Alcance:** no se pueden crear grupos ni cambiar los permisos de un perfil desde la aplicación; tampoco modificar, eliminar ni resetear usuarios. **Motivo:** los requerimientos construidos definen perfiles fijos y el alcance no incluyó un módulo de administración de seguridad. |
| A-10 | **Alcance de los gráficos.** Solo RPT-01 tiene gráficos, y solo en pantalla: barras por evento, por categoría y por fecha de evento. RPT-02 a RPT-05 se muestran como tablas, el PDF exportado lleva la tabla y el párrafo de lectura sin gráficos, y el respaldo en Windows Forms no grafica. |


## Fuera de alcance

Lo que queda fuera y su motivo están en la tabla de exclusiones del capítulo 3.
