# Guía de recorrido por rol

Qué espera encontrar alguien que usa por primera vez una plataforma de venta de entradas como Passline, y en qué
orden lo va a buscar. Es el guion de la **exploración de usuario nuevo** de la Fase 2 de `muestra-4`. Los hallazgos
van a `docs/AUDITORIA-RECORRIDO-2026-12-04.md`.

No reemplaza a `Pruebas/GUION-DEMOSTRACION.md`. El guion dice qué mostrar y qué tiene que aparecer. Esta guía dice qué
buscaría alguien que no conoce la aplicación, y qué cuenta como roto, vacío, confuso, feo, lento o inconsistente.

## Antes de empezar

1. `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1`. Rearma la base con las fechas de hoy y
   abre la aplicación apuntada a ella.
2. **Cuentas nuevas desde cero**, creadas en la base de demostración. Las de la tabla de la orden se usan solo donde
   la guía lo dice: el Administrador de la semilla, que aprueba al Organizador nuevo, y `oro@`, porque llegar a Oro
   lleva siete compras.
3. Escala de Windows al 100 %. Ventana normal y también maximizada, y al menos una vez achicada al mínimo que permita.
4. **Para registrar un hallazgo:**
   - captura solo de la ventana;
   - pasos;
   - qué se esperaba y qué pasó;
   - prioridad:
     - **P1:** impide terminar el recorrido o pierde datos;
     - **P2:** se ve roto, engaña al usuario o contradice una regla;
     - **P3:** pulido.

   No se arregla nada durante el recorrido.

**Tiempo:** unos 90 minutos en total:
- Cliente nuevo: 30;
- Organizador nuevo: 30;
- Administrador: 15;
- Cliente Oro: 15.

## Lo que se mira en todas las pantallas

| Tema | Qué cuenta como hallazgo |
|---|---|
| Textos | Tildes perdidas, «?» en lugar de una letra, voseo y tuteo mezclados, mayúsculas al azar, un plural mal («1 disponibles»), textos en inglés, cortados o con «…» que esconden algo necesario |
| Estados vacíos | Una lista vacía sin explicación, una tarjeta o un gráfico en blanco, un filtro que lleva a «sin resultados» sin una salida |
| Errores | Un mensaje técnico (excepción, SQL, ruta), un aviso que tapa el campo, o un error que no dice qué hacer después |
| Foco y teclado | El foco no está en el primer campo. Tab salta en un orden raro o se pierde. Enter no envía. Esc no cierra el cuadro o cierra más de lo esperado. No se ve dónde está el foco |
| Navegación | No hay forma de volver, «Volver» lleva a otro lugar, la X cierra toda la aplicación, quedan dos ventanas abiertas |
| Ventana | Al achicarla, maximizarla o moverla a otra pantalla: controles fuera de la vista, barras de desplazamiento innecesarias, restos de dibujo, bordes de controles viejos detrás de la vista web |
| Consistencia | El mismo dato con dos valores en dos pantallas (precio, cupo, nivel, total). El mismo botón con dos nombres. Dos filtros que hacen lo mismo |
| Imagen | Una letra o un cuadro vacío en lugar de una foto, fotos deformadas, cortadas o pixeladas |
| Tiempo | Más de 2 segundos sin respuesta visible, pantalla negra o vieja mientras carga |
| Sesión | Después de 15 minutos sin uso, el aviso de los 60 segundos y el cierre. Qué pasa con lo que estaba a medio hacer |

## 1. Cliente nuevo (30 minutos)

| # | Paso | Qué se espera de una plataforma de entradas |
|---|---|---|
| 1.1 | Abrir la aplicación | Una bienvenida que muestre eventos reales de la cartelera, con fotos, y dos caminos claros: entrar o crear una cuenta |
| 1.2 | Crear la cuenta: nombre, apellido, correo y contraseña. Probar mal un dato por vez: correo sin «@», contraseña corta, las dos contraseñas distintas y un correo ya usado | Cada error junto a su campo, en castellano, sin perder lo que ya se escribió. El nombre escrito en minúsculas o con espacios de más (`juan cruz  riggio`) queda prolijo: «Juan Cruz Riggio» |
| 1.3 | Verificar el correo con el código de `%LOCALAPPDATA%\EventAura\BandejaSimulada`. Probar un código mal y uno vencido o repetido | Se entiende dónde buscar el código y cuánto dura. Un código mal dice cuántos intentos quedan |
| 1.4 | Primer ingreso | Un inicio que dice quién soy, mi nivel (Bronce) y qué hacer ahora. No hay tarjetas vacías sin explicación |
| 1.5 | Catálogo: recorrerlo entero | Cada evento con foto, nombre, fecha, lugar y «desde $». Los agotados se ven como agotados y quedan al final. El total coincide con lo que se ve |
| 1.6 | Buscar por texto (`jazz`, `Brisa`, una palabra que no exista, una con tilde y sin ella) | Resultados al escribir o con Enter. «Sin resultados» con una forma de limpiar. Una búsqueda sin tilde encuentra la palabra con tilde, o al menos queda claro que no |
| 1.7 | Filtros: categoría, ciudad, fecha (hoy, fin de semana, este mes), precio y «solo disponibles». Combinarlos y limpiarlos | **Un solo juego de filtros.** Un chip solo si tiene eventos. El conteo cambia con cada filtro. «Limpiar filtros» vuelve a todo |
| 1.8 | Orden: fecha, precio de menor a mayor y de mayor a menor | El orden se respeta en toda la lista, no solo en la primera fila |
| 1.9 | Ficha del evento | Foto grande, descripción, fecha y hora, lugar con dirección, sectores con precio y cupo, y eventos relacionados. Un evento agotado ofrece la lista de espera |
| 1.10 | Elegir sector en el mapa | El mapa coincide con la lista: color, cercanía al escenario o a la cancha, precio y disponibles. El elegido queda marcado. Con poco cupo, «Últimas entradas» |
| 1.11 | Cantidad | El «+» se detiene en el tope (6 por evento, RN-55) y lo dice. Con entradas ya compradas, dice cuántas me quedan |
| 1.12 | Armar el paquete: hospedaje, traslado, merchandising, VIP | El total cambia a la vista. Se entiende qué es cada servicio y cuánto suma. La cabecera muestra la foto del evento, no una letra |
| 1.13 | Seguro | Se entiende qué cubre y cuánto cuesta. Se puede seguir sin seguro |
| 1.14 | Pago con la tarjeta de prueba. Probar antes la rechazada (`…0000`), una vencida y un código de seguridad corto | El reloj de la reserva está a la vista. El rechazo no pierde la reserva ni duplica la compra. Nunca se muestra el número completo |
| 1.15 | Compra confirmada | Número de pedido, total, últimos cuatro dígitos y dónde quedan las entradas |
| 1.16 | Mis entradas | Cada entrada con su QR, evento, fecha, sector y estado. El PDF se abre y el QR se lee. La devolución se ofrece solo cuando corresponde, con el monto que se devuelve |
| 1.17 | Suscripción: ver planes, contratar y cancelar. Probar Esc en el cuadro de confirmación | Qué incluye cada plan, el precio y cuándo se renueva. Esc cierra solo el cuadro |
| 1.18 | Lista de espera en un agotado | Anotarse, ver que estoy anotado y poder salir |
| 1.19 | Mi cuenta: cambiar la contraseña y cerrar la sesión | Pide la actual. Muestra el error junto al campo. Cerrar la sesión vuelve a la bienvenida |
| 1.20 | Dejar la sesión 15 minutos sin uso a mitad de una compra | Aviso a los 14 minutos. Al vencer, vuelve al acceso y libera la reserva |

## 2. Organizador nuevo (30 minutos)

Empieza como un cliente nuevo, creado desde cero, con otro correo.

| # | Paso | Qué se espera |
|---|---|---|
| 2.1 | Solicitar ser Organizador: responsable, CUIT, local, CBU e imagen del documento. Probar un CUIT mal y una imagen que no es imagen | El formulario dice para qué es cada dato. Los errores van junto a su campo y no tapan nada. Al enviar, queda claro que está **pendiente** y que no cambia el perfil todavía |
| 2.2 | Volver a entrar mientras está pendiente | Se ve el estado de la solicitud. No se puede mandar otra igual |
| 2.3 | Administrador de la semilla: aprobar la solicitud (ver sección 3) | — |
| 2.4 | Entrar de nuevo con la cuenta aprobada | Ahora es Organizador: un inicio propio con sus indicadores en cero, que explica el primer paso (crear un evento) |
| 2.5 | Crear un evento: nombre, categoría (las nueve), fecha y hora, local, descripción | Categorías y locales en listas, no a mano. Una fecha pasada se rechaza con un mensaje claro. Antes de elegir imagen, se ve una portada por categoría y no una letra |
| 2.6 | Portada: subir una imagen grande, una chica y un archivo que no es imagen | Avisa el tamaño máximo. Recorta o encuadra sin deformar. Rechaza el archivo inválido sin cerrarse |
| 2.7 | Sectores: agregar tres con precio y cupo distintos, editar uno y borrar otro | Lista ordenada por precio. No deja un precio negativo ni un cupo de cero. Un evento sin sectores lo dice: «todavía no tiene sectores» |
| 2.8 | Preventa: fecha de inicio y fin, guardar | Aviso de confirmación sin salir de la pantalla. Se entiende que es solo para suscriptores |
| 2.9 | Publicar el primer evento | Pasa a **revisión** y lo dice. No aparece todavía en el catálogo |
| 2.10 | Administrador: aprobar el evento. Volver como Organizador | Aparece como publicado. Con una cuenta de cliente, se ve en el catálogo con su foto |
| 2.11 | Control de ingreso con los códigos `EA-HOY` del Organizador de la semilla, y con la cuenta nueva sobre su propio evento | Válido, ya ingresó, de otro evento y código inexistente, cada uno con un mensaje distinto. El campo vuelve a quedar listo para el siguiente |
| 2.12 | Reportes del Organizador | Solo sus eventos. Con cero ventas, un estado vacío que lo explica y no un gráfico en blanco. Exportar a PDF |
| 2.13 | Lista de espera de un evento propio | Quién está anotado y en qué orden |
| 2.14 | Cerrar cada ventana con «Volver», con Esc y con la X | Ninguna cierra toda la aplicación |

## 3. Administrador (15 minutos)

`admin@eventaura.com`. Después, un administrador nuevo creado desde «Crear administrador».

| # | Paso | Qué se espera |
|---|---|---|
| 3.1 | Panel de plataforma | Indicadores de toda la plataforma y pendientes con su número: solicitudes y eventos en revisión |
| 3.2 | Solicitudes de Organizador: abrir una, ver la imagen, aprobar una y rechazar otra sin motivo y con motivo | Todos los datos legibles. Rechazar sin motivo no se permite. La aprobada desaparece de pendientes |
| 3.3 | Eventos en revisión: aprobar uno y rechazar otro | Igual que las solicitudes. El rechazado vuelve al Organizador con el motivo |
| 3.4 | Auditoría: buscar las acciones recién hechas | Cada una con quién, qué, cuándo y sobre qué. Filtros por fecha y por tipo. Nunca contraseñas ni códigos |
| 3.5 | Reportes globales: los cinco, con y sin filtro de fechas, y exportar a PDF | Gráfico y tabla con los mismos números. Un período sin datos lo dice. El PDF tiene tildes |
| 3.6 | Crear administrador: datos incompletos, contraseña débil y correo repetido; después uno válido. Entrar con él | Errores junto al campo. El nuevo entra con su contraseña |
| 3.7 | Intentar lo que no le corresponde: comprar entradas o administrar un local ajeno | No se ofrece, o se rechaza con un mensaje claro |

## 4. Cliente Oro (15 minutos)

`oro@eventaura.com`, con 11 compras confirmadas en los últimos 12 meses. Una cuenta nueva no llega a Oro sin siete
compras.

| # | Paso | Qué se espera |
|---|---|---|
| 4.1 | Inicio | «Oro», el descuento (7,5 %) y por qué lo tiene: cuántas compras y hasta cuándo |
| 4.2 | Armar un paquete | El descuento aparece en el desglose, solo sobre las entradas, con el mismo porcentaje del inicio |
| 4.3 | Historial: muchas compras | Ordenado por fecha. Se puede buscar o paginar. Cada compra se abre con sus entradas |
| 4.4 | Comprar en un evento hasta el tope y volver a intentarlo | «Podés comprar hasta 6 entradas por evento; ya tenés N.» No se crea una compra ni una reserva de más |
| 4.5 | Preventa con suscripción y sin ella | Sin suscripción, el rechazo de la regla con su explicación. Con suscripción, compra |
| 4.6 | Devolver una entrada con seguro | El monto devuelto coincide con la regla, y la entrada queda devuelta en Mis entradas y en el PDF |

## Al terminar

- Cada hallazgo en `docs/AUDITORIA-RECORRIDO-2026-12-04.md`, con su ticket en `docs/TICKETS.md`.
- Una lista priorizada para la próxima tanda de Codex: primero lo que impide terminar un recorrido, después lo que
  se ve roto o engaña al usuario.
- Lo que no se llegó a recorrer queda anotado como no recorrido, no como correcto.
