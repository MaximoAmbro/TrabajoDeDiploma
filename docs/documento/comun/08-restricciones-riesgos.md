# Restricciones y riesgos

## Restricciones del proyecto

Tabla: Restricciones del proyecto

| ID | Restricción | Sobre qué actúa | Cómo se tuvo en cuenta |
|---|---|---|---|
| RS-01 | Plazo académico fijo: la entrega de Ingeniería de Software es el 15/12/2026 | Planificación y alcance | Priorización MoSCoW: RF-09 quedó *Won't have* y el resto se ordenó por valor |
| RS-02 | Equipo de dos estudiantes con dedicación parcial | Recursos | Iteraciones cortas, cada una cerrada con una versión verificada (`muestra-N`) |
| RS-03 | Sin cliente real ni usuarios reales: el caso de negocio y el estudio de usabilidad son simulados | Validación de requerimientos | Mediciones sobre la aplicación real; los perfiles se derivan de esas mediciones (aclaración A-1) |
| RS-04 | Sin contrato con una pasarela de pago ni con un servicio de mensajes de texto | Alcance del pago y de las notificaciones | Pago y mensajes de texto simulados detrás de interfaces que se pueden reemplazar (Strategy, Anexo F) |
| RS-05 | Tecnología impuesta por la cátedra: Windows Forms, .NET Framework 4.8 y SQL Server, arquitectura en capas | Diseño | Las vistas web se incorporaron **dentro** de Windows Forms, con WebView2, sin cambiar la arquitectura (Anexo A) |
| RS-06 | Herramientas gratuitas | Costo y entorno | Visual Studio Community, SQL Server Express y PlantUML |
| RS-07 | El repositorio es público | Seguridad de la información del proyecto | Ningún archivo publicado lleva contraseñas, cadenas de conexión de las máquinas ni direcciones de correo reales. La contraseña del correo vive solo en memoria |
| RS-08 | La aplicación tiene que entrar en una pantalla de notebook | Interfaz | Formularios de 790 px de alto como máximo (CG-05) |

## Gestión de riesgos

**Método.** Los riesgos se identificaron en las revisiones de cada versión verificada y en el registro de defectos.
Cada uno se califica con dos escalas de 1 a 3:
- **probabilidad (P):** baja, media o alta;
- **impacto (I):** bajo, medio o alto.

La **exposición** es P × I. La **línea base** son los riesgos con exposición de 4 o más. Para cada riesgo se definen:
- **prevención:** baja la probabilidad;
- **minimización:** baja el impacto;
- **contingencia:** qué se hace si ocurre;
- **indicador de monitoreo:** qué se mira y cuándo se dispara.

La evidencia de los riesgos que se materializaron está en la sección D.2 del Anexo D.

Tabla: Matriz de riesgos (línea base marcada con *) {apaisada}

| ID | Riesgo | P | I | Exp. | Prevención | Minimización | Contingencia | Indicador de monitoreo | Responsable |
|---|---|---|---|---|---|---|---|---|---|
| R-01* | Dos clientes reservan a la vez el último lugar de un sector y se vende de más | 2 | 3 | 6 | Compra, entradas y cupo se graban en una sola transacción: `RepositorioSectores.Reservar` suma la reserva con un `UPDATE` condicionado a que el cupo libre alcance, que la base ejecuta de forma atómica; si no alcanza, todo se revierte (`CupoInsuficienteException`). El tope por cliente usa un bloqueo de aplicación (`sp_getapplock`) | La reserva vence a los 10 minutos y devuelve el cupo (RN-15) | Anular la compra excedente y devolver el importe | Casos de concurrencia en cada corrida (CP-104, CP-448) | Juan Cruz Riggio |
| R-02* | La máquina de exposición no tiene WebView2 o lo tiene desactualizado | 2 | 2 | 4 | Requisito declarado en la instalación (S-06) | Cada pantalla web tiene su versión Windows Forms | Exponer con el respaldo; la funcionalidad es la misma | CP-359 en cada corrida; prueba en la máquina de exposición el día anterior | Máximo Ambrosino |
| R-03* | El correo real no sale durante la demostración: sin red, la cuenta bloqueada o se supera el límite de envíos | 2 | 2 | 4 | Probar el envío el día anterior | Si el envío falla, el código no se gasta y el usuario puede reintentar | Iniciar la aplicación en modo simulado (el lanzador tiene la opción) | Mensaje «No pudimos enviar el correo» en el ensayo | Juan Cruz Riggio |
| R-04* | Un defecto que se ve en pantalla y no detecta la batería llega a la versión final. Ya ocurrió: T-182, la sesión se renovaba con una pantalla que vuelve sola | 2 | 3 | 6 | Recorrido independiente de cada versión por una sesión distinta de la que implementa | Prueba en rojo **antes** de cada arreglo; la versión no se etiqueta con un P0 o P1 abierto | Declarar el defecto como limitación conocida si no se llega a corregir | Defectos P0 o P1 abiertos (métricas de seguimiento) | Juan Cruz Riggio |
| R-05* | Las pruebas de interfaz fallan por el entorno y no por el producto: otra ventana toma el foco o la sesión de escritorio está bloqueada | 3 | 2 | 6 | El arnés toma el foco y verifica que la entrada llegó; se corre en una sesión de escritorio dedicada | Las fallas se repiten en una segunda corrida antes de abrir un defecto | Separar la falla del entorno (T-194) y documentarla | Corridas dobles que no coinciden | Juan Cruz Riggio |
| R-06* | Se pierde el fuente editable del documento. Ocurrió con la versión 2.4 | 3 | 2 | 6 | El documento se escribe en archivos de texto versionados y se arma con un script | Cada lote de trabajo termina en un commit | Rehacer el PDF desde el repositorio | El PDF se puede regenerar desde cero | Juan Cruz Riggio |
| R-07* | El documento y el código se contradicen (diagramas o métodos que no existen) | 2 | 3 | 6 | Cada nombre del documento sale del código | 16 errores frecuentes y 10 comprobaciones de coherencia antes de la entrega | Corregir el documento: el código manda | Anexo I sin fallas | Juan Cruz Riggio |
| R-08 | Se publica por error una contraseña o una cadena de conexión en el repositorio público | 1 | 3 | 3 | Los archivos de configuración local no se versionan; la contraseña del correo no se escribe en disco | Revisión del contenido antes de cada publicación | Rotar la credencial expuesta | Búsqueda de secretos antes de publicar | Juan Cruz Riggio |
| R-09 | A una escala de Windows del 150 %, alguna pantalla corta sus botones | 2 | 2 | 4 | Diseño con alto máximo de 790 px | Pruebas automáticas al 125 % y al 150 % (CP-25) | Usar la escala del 100 % en la exposición | Prueba manual al 150 % [[DATO JC: resultado]] | Juan Cruz Riggio |
| R-10 | Un integrante no puede exponer o no llega a la fecha | 1 | 3 | 3 | Guion de la exposición escrito y ensayado | Los dos integrantes conocen el producto entero | Expone el otro integrante | Ensayo completo antes del 15/12 | Máximo Ambrosino |
| R-11 | El seguro sin cargo para suscriptores genera pérdidas: el cliente se suscribe para una sola compra grande | 2 | 2 | 4 | Precio del plan mensual calculado en la factibilidad | El beneficio es un parámetro (`SUSCRIPCION_SEGURO_DESCUENTO`) | Bajar el beneficio al 50 % sin tocar el código | Suscripciones mensuales no renovadas después de una compra asegurada | Patrocinador (I-01) |
| R-12 | El primer evento de un organizador nuevo es fraudulento | 2 | 3 | 6 | Solicitud con CUIT y CBU validados y teléfono confirmado (RN-51, RN-52) | El primer evento no sale a la venta sin revisión (RN-54) | Suspender el evento: con entradas vendidas no se elimina (RN-11) | Solicitudes rechazadas y eventos devueltos a borrador | Administradores (I-07) |
