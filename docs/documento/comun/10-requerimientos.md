# Definición de requerimientos

## Requerimientos funcionales

**Cómo leer la tabla.**
- **Actor:** quién inicia el requerimiento. C es el cliente, O el organizador, A el administrador de la plataforma y V
  un visitante sin sesión.
- **Criterio de aceptación:** qué tiene que pasar para darlo por cumplido.

Las reglas que hace cumplir cada requerimiento están en la tabla de priorización y trazabilidad. Los casos de prueba de
cada uno, en el Anexo I. RF-14 a RF-22 se incorporaron en la iteración 2.

Tabla: Requerimientos funcionales

| ID | Requerimiento | Actor | Descripción | Criterio de aceptación |
|---|---|---|---|---|
| RF-01 | Registro de usuarios | V | Crear una cuenta de cliente con correo y contraseña | Rechaza un correo con formato inválido o ya registrado y una contraseña débil. Crea la cuenta en nivel Bronce y envía el código de verificación |
| RF-02 | Inicio de sesión | V | Ingresar con correo y contraseña al menú del perfil | Con datos correctos abre el menú del perfil. Después de 5 intentos fallidos seguidos, bloquea la cuenta 15 minutos |
| RF-03 | Búsqueda de eventos | C | Buscar espectáculos por nombre, categoría, fecha o lugar | Muestra solo eventos publicados y futuros que cumplen todos los filtros; sin coincidencias, lo informa |
| RF-04 | Selección de entradas | C | Elegir cantidad de entradas por sector | No admite más entradas que el cupo libre del sector, más de 6 por operación ni más de 6 por evento y cliente |
| RF-05 | **Armado de paquetes personalizados (core)** | C | Combinar entradas con servicios complementarios y seguro, ver el resumen con el descuento e iniciar la compra | CA-01 a CA-11 (capítulo de criterios de aceptación) |
| RF-06 | Simulación de pago seguro | C | Pagar con tarjeta mediante una pasarela simulada | Guarda solo los últimos 4 dígitos y un token. Registra cada pago con su estado; un rechazo libera el cupo de inmediato |
| RF-07 | Confirmación de compra | C | Confirmar la compra y emitir el comprobante | Con pago aprobado confirma la compra y genera un comprobante PDF con un QR distinto por entrada, válido para un único ingreso |
| RF-08 | Descuentos por nivel de fidelidad | C | Aplicar el descuento del nivel del cliente | El resumen muestra el nivel y el descuento (Plata 5 %, Oro 7,5 %), aplicado solo a las entradas |
| RF-09 | Recomendaciones personalizadas | — | Sugerir eventos según el historial | *Won't have*: no se construye en esta versión |
| RF-10 | Lista de espera | C | Anotarse en la lista de un evento agotado | Registra la inscripción una sola vez por evento y muestra la posición. Si el evento vuelve a tener entradas, avisa al iniciar sesión; el aviso no reserva el lugar |
| RF-11 | Reportes de ventas | O, A | Consultar los cinco reportes de gestión | Muestra tablas filtradas por período (RPT-01 suma barras en pantalla), exportables a PDF. El organizador ve solo sus eventos |
| RF-12 | Gestión de eventos | O | Crear, publicar, suspender y eliminar eventos con sus sectores, precios, servicios y preventa | No publica un evento sin un sector con capacidad. No elimina un evento con ventas: ofrece suspenderlo |
| RF-13 | Suscripciones | C | Contratar un plan mensual o anual | No admite dos suscripciones activas. Da beneficios en especie (seguro sin cargo, preventa y prioridad en la lista de espera), sin descuento porcentual |
| RF-14 | Verificación del correo | C | Confirmar el correo con un código de un solo uso | No permite comprar sin el correo verificado. El código vence, admite intentos limitados y no sirve dos veces |
| RF-15 | Recuperación de la contraseña | V | Restablecer la contraseña con un código enviado al correo | Responde lo mismo exista o no la cuenta. Valida la contraseña nueva como el registro y audita cada intento |
| RF-16 | Registro de auditoría | A | Consultar las operaciones registradas | Filtra por período, acción y usuario. Ningún otro perfil accede al registro |
| RF-17 | Protección de la sesión y de la contraseña | Todos | Cerrar la sesión inactiva y exigir contraseñas fuertes | Avisa antes de cerrar y cierra al vencer el plazo. Rechaza una contraseña debajo del puntaje mínimo y muestra la fortaleza mientras se escribe |
| RF-18 | Mapa de sectores | C | Elegir el sector en un mapa con precio y disponibilidad | Elegir en el mapa agrega al paquete igual que la tabla. Un sector agotado no se puede elegir |
| RF-19 | Portadas de los eventos | O | Cargar una imagen de portada por evento | Rechaza lo que no es imagen o supera el tamaño máximo. Un evento sin portada muestra una generada |
| RF-20 | Solicitud para ser organizador | C, A | Pedir el perfil de organizador; el administrador la aprueba o la rechaza | Exige teléfono confirmado y CUIT y CBU válidos. La decisión requiere un motivo; aprobar cambia el perfil y crea el local |
| RF-21 | Publicación y revisión del primer evento | O, A | Publicar cuando el organizador lo decide; el primero pasa por revisión | El primer evento queda en revisión hasta que un administrador lo aprueba o lo rechaza con motivo; el rechazado vuelve a borrador |
| RF-22 | Tres perfiles de usuario | Todos | Distinguir cliente, organizador y administrador, cada uno con su menú | Cada perfil accede solo a sus operaciones; el organizador, solo a sus locales; solo un administrador crea otro |

## Priorización y trazabilidad

La priorización usa **MoSCoW**. El esfuerzo se estimó en puntos de una escala relativa, a 4 horas por punto. Los puntos
de RF-14 a RF-22 no son una estimación: se **midieron** después de construirlos (capítulo de cronograma).

Tabla: Priorización y trazabilidad de los requerimientos funcionales

| ID | MoSCoW | Puntos | Objetivo | Reglas | Casos de uso |
|---|---|---|---|---|---|
| RF-01 | Must | 2 | OE-5 | RN-01 a RN-03, RN-47 | CU-04 |
| RF-02 | Must | 3 | OE-5 | RN-04, RN-41 | CU-05 |
| RF-03 | Must | 5 | OE-1 | RN-09 | CU-01 |
| RF-04 | Must | 5 | OE-3 | RN-08, RN-10, RN-12, RN-55 | CU-01 |
| RF-05 | Must | 13 | OE-1, OE-2, OE-3 | RN-13 a RN-16, RN-28, RN-29, RN-55 | CU-01, CU-13 |
| RF-06 | Must | 8 | OE-2, OE-5 | RN-17, RN-30 a RN-33 | CU-01 |
| RF-07 | Must | 5 | OE-2 | RN-17, RN-18 | CU-01, CU-12 |
| RF-08 | Should | 5 | OE-2 | RN-19 a RN-24 | CU-01, CU-03 |
| RF-09 | Won't | 8 | — | — | — |
| RF-10 | Could | 3 | OE-3 | RN-10, RN-35, RN-36 | CU-07 |
| RF-11 | Should | 8 | OE-6 | RN-34 | CU-08 |
| RF-12 | Must | 8 | OE-3 | RN-06, RN-07, RN-09, RN-11, RN-38, RN-48, RN-49 | CU-02, CU-10, CU-11 |
| RF-13 | Should | 5 | OE-2 | RN-25, RN-26, RN-37, RN-39 | CU-06 |
| RF-14 | Must | 1 | OE-5 | RN-43, RN-44 | CU-04, CU-14 |
| RF-15 | Must | 2 | OE-5 | RN-44 | CU-15 |
| RF-16 | Must | 1 | OE-5 | RN-45 | CU-20 |
| RF-17 | Must | 1 | OE-5 | RN-40, RN-46, RN-47 | CU-09 |
| RF-18 | Should | 1 | OE-1 | RN-08 | CU-01 |
| RF-19 | Should | 1 | OE-1 | — | CU-02 |
| RF-20 | Must | 3 | OE-5 | RN-50 a RN-53 | CU-16, CU-18 |
| RF-21 | Must | 2 | OE-3 | RN-06, RN-54 | CU-17, CU-19 |
| RF-22 | Must | 1 | OE-5 | RN-05, RN-48, RN-49 | CU-21 |

**Distribución de lo estimado (RF-01 a RF-13, 78 puntos):** *Must* 49 (62,8 %), *Should* 18 (23,1 %), *Could* 3
(3,8 %) y *Won't* 8 (10,3 %). RF-09 nació como *Could* y pasó a *Won't*. De la ampliación medida (RF-14 a RF-22,
13 puntos), 11 son *Must* y 2 son *Should*.

## Catálogo de casos de uso

Los identificadores CU que usan las tablas de este documento. El requerimiento core se especifica en detalle en la iteración que lo desarrolla.

Tabla: Catálogo de casos de uso

| ID | Caso de uso | Actor | Requerimientos |
|---|---|---|---|
| CU-01 | Comprar paquete | Cliente | RF-03 a RF-08, RF-18 |
| CU-02 | Gestionar eventos | Organizador | RF-12, RF-19 |
| CU-03 | Consultar el historial de compras | Cliente | RF-08 |
| CU-04 | Registrarse | Visitante | RF-01, RF-14 |
| CU-05 | Iniciar sesión | Todos | RF-02, RF-17, RF-22 |
| CU-06 | Gestionar suscripción | Cliente | RF-13 |
| CU-07 | Consultar listas de espera | Organizador | RF-10 |
| CU-08 | Generar reportes | Organizador, Administrador | RF-11 |
| CU-09 | Cambiar contraseña | Todos | RF-17 |
| CU-10 | Registrar local | Organizador | RF-12 |
| CU-11 | Gestionar sectores | Organizador | RF-12 |
| CU-12 | Controlar ingreso | Organizador | RF-07 |
| CU-13 | Devolver entrada | Cliente | RF-05 |
| CU-14 | Verificar el correo | Cliente | RF-14 |
| CU-15 | Recuperar contraseña | Visitante | RF-15 |
| CU-16 | Solicitar ser Organizador | Cliente | RF-20 |
| CU-17 | Publicar evento | Organizador | RF-21 |
| CU-18 | Revisar solicitudes de Organizador | Administrador | RF-20 |
| CU-19 | Revisar el primer evento | Administrador | RF-21 |
| CU-20 | Consultar el registro de auditoría | Administrador | RF-16 |
| CU-21 | Crear administrador | Administrador | RF-22 |

## Requerimientos no funcionales

Tabla: Requerimientos no funcionales

| ID | Requerimiento | MoSCoW | Criterio verificable |
|---|---|---|---|
| RNF-01 | Usabilidad | Must | El flujo de compra completo lleva menos de 5 minutos (OE-1) |
| RNF-02 | Experiencia de usuario | Must | Las acciones principales quedan siempre a la vista. Cada dato inválido se señala en el campo, con un mensaje que dice cómo corregirlo |
| RNF-03 | Compatibilidad | Should | Corre en Windows 10 u 11 con .NET Framework 4.8. Las vistas web usan WebView2 y, si falta, se ven en Windows Forms. Ninguna pantalla supera los 790 px de alto. Respeta la escala de Windows (limitación: con dos monitores a escalas distintas, el texto pierde nitidez) |
| RNF-04 | Seguridad | Must | Contraseñas con PBKDF2 y sal. Solo los últimos 4 dígitos y un token de la tarjeta. Códigos de un solo uso guardados protegidos. Todo SQL con parámetros. Autorización comprobada en la capa de negocio, no solo en la pantalla (Anexo B) |
| RNF-05 | Mantenibilidad | Must | Arquitectura en cuatro capas con dependencias en un solo sentido (Anexo A). Valores de las reglas en la tabla `Parametros`. Batería automática reproducible desde una base vacía |

## Reglas de negocio

Las reglas vienen del documento de reglas del repositorio, que es la fuente única: el código y las pruebas citan los
mismos números.

**Tipos de regla:**
- **E (estructural):** restricción de datos.
- **D (derivación):** cálculo.
- **A (acción):** habilita o impide una operación.

Hay 53 reglas vigentes, de RN-01 a RN-55. RN-27 y RN-42 están dadas de baja y sus números no se reasignan. El orden
sigue los temas, no el número.

@@incluir ../02-reglas-negocio.md :: ## Usuarios y cuentas :: ## Orden de cálculo del descuento :: 1

### Parámetros configurables

Los valores de las reglas están en la tabla `Parametros` y se pueden cambiar sin programar (supuesto S-08).

@@incluir ../02-reglas-negocio.md :: | Clave | Regla | :: ## Conflictos resueltos :: 0

### Conflictos entre reglas y criterio adoptado

@@incluir ../02-reglas-negocio.md :: | Reglas | Criterio adoptado | :: ## Análisis económico :: 0
