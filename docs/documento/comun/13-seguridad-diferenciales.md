# Seguridad y diferenciales del producto {-}

Este capítulo reúne, en una sola vista, lo que EventAura hace para proteger los datos y lo que lo distingue. Cada fila indica con qué se comprueba; las limitaciones están declaradas en las aclaraciones.

## Seguridad aplicada {-}

Tabla: Medidas de seguridad construidas y cómo se comprueban

| Riesgo que se atiende | Medida | Se comprueba con |
|---|---|---|
| Contraseñas robadas de la base | No se guardan legibles: PBKDF2-HMAC-SHA256, 310.000 iteraciones y sal por cuenta; mínimo 8 caracteres con letra y dígito | RN-02, RNF-04 |
| Adivinar contraseñas | La cuenta se bloquea 15 minutos tras 5 intentos fallidos | RN-04 |
| Cuentas con correo ajeno o clave olvidada | Códigos de 6 dígitos, de un solo uso, guardados como hash, con vencimiento y tope de intentos | RN-43, RN-44 |
| Sesión abierta en un equipo compartido | Cierre por 15 minutos de inactividad, con aviso 60 segundos antes | RN-46 |
| Acceder a lo de otro perfil u otra persona | Autorización en la capa de negocio, no solo en el menú | RN-34, RN-41, RN-48, RN-49 |
| Inyección de SQL | Todo el SQL está en la capa de datos y usa parámetros | RNF-04 y la regla de capas |
| Datos de tarjeta | Solo los últimos 4 dígitos y un token; nunca el número completo ni el código de seguridad | RN-30, CP-32 |
| Reusar una entrada | Un QR único por entrada, válido para un solo ingreso | RN-18 |

## Diferenciales verificados {-}

Tabla: Qué distingue a EventAura y cómo se verificó

| Diferencial | Qué hace | Evidencia |
|---|---|---|
| Armado de paquetes | Entrada, hospedaje, traslado, merchandising y experiencia VIP en una sola operación, con el total a la vista | RF-05; CA-01 a CA-11 |
| Sin sobreventa | Reserva del cupo dentro de una transacción, con un `UPDATE` condicionado y un bloqueo por cliente | CP-31, CP-33, CP-448 |
| Publicación controlada | El primer evento de cada organizador lo revisa un Administrador | RF-21; CA-12 a CA-17 |
| Auditoría que no se reescribe | Quién, qué y cuándo, con valor anterior y nuevo en los cambios de eventos y en las devoluciones; un disparador de la base rechaza modificar o borrar registros | RN-45; `TR_Auditoria_SoloAltas`; CP-499 a CP-502 |
| Resguardo que se prueba restaurando | Script con suma de control, verificación del archivo y restauración en una base aparte; por defecto solo toca bases de prueba | CP-503 a CP-507 y CP-513; se opera sin pantalla |
| Correo real o simulado | En modo real los códigos salen por SMTP; si el envío falla, la pantalla lo avisa y el código no se gasta | CP-476 a CP-478; el SMS es simulado |
| Patrones usados en el código | Singleton en gestores y repositorios, Strategy en exportación, envío de códigos y verificación, Decorator en el registro de envíos | Anexo de Patrones; CP-498, CP-512 |
| Pruebas | 572 de 572 en dos corridas seguidas, la mayoría de integración contra SQL Server; las de pantalla abren los formularios reales y las críticas usan clics y teclas reales | `muestra-10`; mutación: 73 de 77 (16/11) |

## Dónde se gestiona {-}

Los objetivos medibles (umbral y fecha) están en el capítulo 2; los criterios de aceptación, en el capítulo 6; los riesgos, con probabilidad, impacto y respuesta, en el capítulo 8.
