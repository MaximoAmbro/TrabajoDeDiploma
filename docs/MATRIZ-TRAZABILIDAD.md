# Matriz de trazabilidad: regla → caso de prueba → evidencia

**Generada** con `python tools/GenerarMatrizTrazabilidad.py`; no se edita a mano. Fuentes: `docs/02-reglas-negocio.md` (reglas), `docs/04-casos-prueba.md` (columna «Reglas» de cada caso), los comentarios `// CP-xx … RN-yy` de `Pruebas/*.cs` y la fila de resumen de `docs/TICKETS.md`.

**Evidencia de ejecución común a todos los casos:** la batería completa, **572 de 572 en dos corridas seguidas** sobre `d97b1bf` (14/12/2026, rama `JC-ajustes`), desde un clon limpio de GitHub, por el autor (`docs/verificaciones/ajustes/bateria1.log` y `bateria2.log`). La versión etiquetada anterior, `muestra-9` (código `0ff68df`), dio 570 de 570 dos veces, del autor y de la B3 (`docs/verificaciones/final/`, `docs/verificaciones/b3/final/`). Un caso listado acá pasó en esas corridas.

**Límites de esta matriz:**

- Liga por **mención**: un caso cuenta para una regla si su fila del catálogo o su comentario la nombra. No mide cuánto de la regla cubre el caso. Una regla con un solo caso puede tener ramas sin probar.
- Un caso del código que no figura en el catálogo se marca con *; T-31 y T-152 siguen abiertos por eso.
- Los tickets son los que nombran la regla en su fila de resumen: defectos, decisiones o verificaciones en pantalla.

## Resumen

| Dato | Valor |
|---|---|
| Reglas vigentes | 53 (más 2 dadas de baja: RN-27, RN-42) |
| Con al menos un caso | 51 |
| **Sin ningún caso** | **2**: RN-07, RN-33 |
| Con un solo caso | 5: RN-13, RN-23, RN-24, RN-26, RN-47 |
| Casos en el catálogo | 373 |
| Casos del código sin fila en el catálogo | 0 |

## Matriz

| Regla | Qué dice (resumido) | Casos de prueba | Archivos de prueba | Tickets | Cobertura |
|---|---|---|---|---|---|
| RN-01 | Un correo identifica unívocamente a un usuario: no pueden coexistir dos cuentas con el mismo correo. | CP-26, CP-203, CP-485, CP-486, CP-487, CP-491, CP-492 | PruebasCorreoSmtp, PruebasCuentas, PruebasSeguridadCuenta, PruebasUnicidadCorreo | — | 7 casos |
| RN-02 | La contraseña tiene 8 caracteres como mínimo, con al menos una letra y un dígito. | CP-15, CP-170, CP-172, CP-211 | PruebasInterfaz, PruebasSeguridadCuenta, PruebasVistasVisibles | — | 4 casos |
| RN-03 | Toda cuenta nueva se crea con nivel Bronce y sin suscripción activa. | CP-26, CP-45 | PruebasCuentas | — | 2 casos |
| RN-04 | Tras 5 intentos fallidos consecutivos la cuenta se bloquea por 15 minutos. | CP-28, CP-68, CP-95, CP-96, CP-114, CP-124, CP-130, CP-422 | PruebasCuentas, PruebasGrupoALogin, PruebasGuardasMutacion, PruebasK7K8, PruebasRevisionSeguridad, PruebasSeguridad | T-122 | 8 casos |
| RN-05 | Un usuario tiene un único perfil excluyente: Cliente, Organizador o Administrador de plataforma | CP-44, CP-55, CP-66, CP-154, CP-155, CP-166, CP-183 | PruebasAutorizacionOrganizador, PruebasGrupoALogin, PruebasIdentidadAura, PruebasInterfaz, PruebasRechazosNegocio, PruebasVistasVisibles | T-164 | 7 casos |
| RN-06 | Un evento publicado tiene siempre al menos un sector con capacidad mayor que cero | CP-56, CP-73, CP-74, CP-75, CP-82, CP-205, CP-500 | PruebasAuditoriaCambios, PruebasGrupoAPreventa, PruebasGrupoAPropietario, PruebasPublicacionEventos, PruebasRechazosNegocio | — | 7 casos |
| RN-07 | La capacidad total de un evento es la suma de las capacidades de sus sectores. | — | — | — | **SIN CASO** |
| RN-08 | Las entradas vendidas de un sector nunca superan su capacidad. | CP-31, CP-151, CP-181, CP-446 | PruebasCompra, PruebasIntegridadEntradas, PruebasInteraccionPantallas, PruebasMapaSectores | T-152 | 4 casos |
| RN-09 | Un evento con fecha pasada no se crea, no se publica y no admite ventas ni inscripciones en lista de espera. | CP-30, CP-199, CP-204, CP-383, CP-384, CP-427, CP-431, CP-438, CP-460 | PruebasCompra, PruebasGrupoAPropietario, PruebasInteraccionPantallas, PruebasPublicacionEventos | T-139 | 9 casos |
| RN-10 | Un evento está agotado cuando todos sus sectores alcanzaron su capacidad; ahí se habilita la lista de espera. | CP-13, CP-24, CP-37, CP-407, CP-472, CP-473, CP-480 | PruebasInteraccionPantallas, PruebasInterfaz, PruebasReportes, PruebasT45Detalles | T-185, T-186, T-232 | 7 casos |
| RN-11 | Un evento con entradas vendidas no se elimina: se suspende o se reprograma. | CP-21, CP-500 | PruebasAuditoriaCambios, PruebasInterfaz | — | 2 casos |
| RN-12 | Máximo 6 entradas por operación y por evento, sumando todos los sectores elegidos. | CP-31, CP-417, CP-447, CP-497 | PruebasCompra, PruebasGuionDemostracion, PruebasInteraccionPantallas | T-152 | 4 casos |
| RN-13 | Un paquete debe contener al menos una entrada; los servicios no se venden sueltos. | CP-31 | PruebasCompra | — | un caso |
| RN-14 | Un servicio complementario solo se incorpora si el evento lo tiene habilitado. | CP-24, CP-57 | PruebasInterfaz, PruebasRechazosNegocio | — | 2 casos |
| RN-15 | Al iniciar el pago las entradas quedan reservadas 10 minutos; vencido el plazo el cupo se libera. | CP-34, CP-43, CP-406, CP-429 | PruebasCompra, PruebasInteraccionPantallas, PruebasT45Detalles | — | 4 casos |
| RN-16 | El precio se congela al iniciar la compra | CP-07, CP-416 | PruebasCompra, PruebasFidelizacion | — | 2 casos |
| RN-17 | Una compra se confirma solo si la pasarela devuelve estado aprobado. | CP-32, CP-33 | PruebasCompra | — | 2 casos |
| RN-18 | Cada entrada vendida genera un QR único e irrepetible, válido para un único ingreso. | CP-32, CP-65, CP-99, CP-100, CP-101, CP-102, CP-103, CP-104, CP-110, CP-111, CP-123, CP-131, CP-132, CP-133 y 8 más | PruebasCompra, PruebasGuardasMutacion, PruebasIngresos, PruebasIntegridadEntradas, PruebasInteraccionPantallas, PruebasInterfaz, PruebasK7K8, PruebasReembolsoConIngreso | — | 22 casos |
| RN-19 | El nivel se determina por compras confirmadas en ventana móvil de 12 meses: Bronce 0–2, Plata 3–6, Oro 7+. | CP-01, CP-02, CP-03, CP-04, CP-06, CP-497 | PruebasFidelizacion, PruebasGuionDemostracion | — | 6 casos |
| RN-20 | Descuento por nivel: Bronce 0 %, Plata 5 %, Oro 7,5 %. | CP-01, CP-02, CP-03, CP-04, CP-11, CP-115 | PruebasFidelizacion, PruebasRevisionSeguridad | — | 6 casos |
| RN-21 | El descuento se aplica solo sobre el valor de las entradas | CP-05, CP-11 | PruebasFidelizacion | — | 2 casos |
| RN-22 | El nivel se recalcula al confirmarse cada compra y rige desde la operación siguiente. | CP-08, CP-416 | PruebasCompra, PruebasFidelizacion | — | 2 casos |
| RN-23 | El nivel se reevalúa el primer día de cada mes | CP-09 | PruebasFidelizacion | — | un caso |
| RN-24 | Solo computan las compras confirmadas y no reembolsadas. | CP-09 | PruebasFidelizacion | — | un caso |
| RN-25 | Un cliente no mantiene dos suscripciones activas en simultáneo. | CP-58, CP-77, CP-78 | PruebasGrupoASuscripcion, PruebasRechazosNegocio | — | 3 casos |
| RN-26 | La suscripción no se renueva automáticamente. | CP-121 | PruebasReglasD5 | — | un caso |
| RN-27 | DADA DE BAJA | — | — | — | dada de baja |
| RN-28 | El seguro se contrata solo durante la compra; no admite incorporación posterior. | CP-122, CP-147 | PruebasReglasD5, PruebasSeguroUnico | — | 2 casos |
| RN-29 | El seguro habilita devolución hasta 48 horas antes del evento | CP-59, CP-101, CP-111, CP-133, CP-365, CP-509, CP-510, CP-518 | PruebasAuditoriaCambios, PruebasGuardasMutacion, PruebasIngresos, PruebasInteraccionPantallas, PruebasRechazosNegocio, PruebasReembolsoConIngreso | — | 8 casos |
| RN-30 | No se almacena el número completo de tarjeta: solo los últimos 4 dígitos y el token. | CP-32, CP-369 | PruebasCompra, PruebasInteraccionPantallas | — | 2 casos |
| RN-31 | Toda operación de pago se registra con su estado resultante. | CP-32, CP-33 | PruebasCompra | — | 2 casos |
| RN-32 | Un pago rechazado libera de inmediato el cupo reservado por RN-15. | CP-33, CP-406, CP-464 | PruebasCompra, PruebasInteraccionPantallas, PruebasT45Detalles | — | 3 casos |
| RN-33 | Todos los importes se expresan en pesos argentinos. | — | — | — | **SIN CASO** |
| RN-34 | El administrador de plataforma accede a la administración global y a los reportes globales; los organizador… | CP-35, CP-126, CP-143, CP-144, CP-146, CP-162, CP-165, CP-182, CP-184, CP-187, CP-190, CP-193, CP-503, CP-515 | PruebasAutorizacionOrganizador, PruebasGuardasMutacion, PruebasRechazoIngreso, PruebasReportes, PruebasResguardo, PruebasSolicitudesOrganizador, PruebasVistasVisibles | — | 14 casos |
| RN-35 | La lista de espera se ordena primero por los clientes que se inscribieron con suscripción activa y después… | CP-83, CP-84, CP-117, CP-125, CP-374, CP-443 | PruebasGrupoAListasYMenus, PruebasListaEsperaCliente, PruebasPrioridadTemporal | — | 6 casos |
| RN-36 | Un cliente se inscribe una sola vez en la lista de espera de un mismo evento. | CP-37, CP-407 | PruebasReportes, PruebasT45Detalles | — | 2 casos |
| RN-37 | La suscripción no otorga descuento porcentual y no se acumula con el descuento por nivel | CP-10, CP-79, CP-80 | PruebasFidelizacion, PruebasGrupoASuscripcion | — | 3 casos |
| RN-38 | La suma de las capacidades de los sectores de un evento no puede superar la capacidad del local donde se re… | CP-60, CP-75, CP-414, CP-415, CP-432, CP-439, CP-465 | PruebasGrupoAPropietario, PruebasInteraccionPantallas, PruebasRechazosNegocio | — | 7 casos |
| RN-39 | Preventa | CP-61, CP-69, CP-81, CP-82, CP-437, CP-500 | PruebasAuditoriaCambios, PruebasGrupoAPreventa, PruebasGrupoAPropietario, PruebasInteraccionPantallas, PruebasRechazosNegocio | — | 6 casos |
| RN-40 | Para cambiar una contraseña se debe comprobar la contraseña actual | CP-95, CP-97, CP-98, CP-124 | PruebasK7K8, PruebasSeguridad | — | 4 casos |
| RN-41 | Las operaciones sobre datos privados de una cuenta solo pueden devolverlos o modificarlos para el usuario a… | CP-91, CP-92, CP-94, CP-113, CP-117, CP-118, CP-127, CP-128, CP-129, CP-137, CP-138, CP-139, CP-140, CP-161 | PruebasGuardasMutacion, PruebasListaEsperaCliente, PruebasRevisionSeguridad, PruebasSeguridad, PruebasVistasVisibles | — | 14 casos |
| RN-42 | DADA DE BAJA | — | — | — | dada de baja |
| RN-43 | Una cuenta de Cliente debe verificar el correo antes de iniciar una compra | CP-167, CP-168, CP-207, CP-208, CP-356, CP-364, CP-367, CP-368, CP-376, CP-489, CP-491 | PruebasCorreoSmtp, PruebasInteraccionPantallas, PruebasSeguridadCuenta, PruebasSolicitudesOrganizador, PruebasT45Detalles, PruebasVistasVisibles | T-205 | 11 casos |
| RN-44 | Los códigos de verificación de correo, recuperación de contraseña y confirmación telefónica son de un solo… | CP-169, CP-170, CP-171, CP-173, CP-176, CP-200, CP-201, CP-202, CP-207, CP-208, CP-356, CP-367, CP-423, CP-426 y 5 más | PruebasCorreoSmtp, PruebasInteraccionPantallas, PruebasSeguridad, PruebasSeguridadCuenta, PruebasSolicitudesOrganizador, PruebasVistasVisibles | — | 19 casos |
| RN-45 | Las operaciones de inicio de sesión, cambio de contraseña, compras, devoluciones, control de ingreso y gest… | CP-174, CP-175, CP-189, CP-196, CP-206, CP-424, CP-425, CP-498, CP-499, CP-500, CP-501, CP-508, CP-509, CP-516 | PruebasAuditoriaCambios, PruebasCorreoSmtp, PruebasInteraccionPantallas, PruebasSeguridadCuenta, PruebasSolicitudesOrganizador, PruebasVistasVisibles | — | 14 casos |
| RN-46 | Una sesión sin actividad se cierra al cumplirse `SESION_INACTIVIDAD_MIN` | CP-174, CP-413, CP-474, CP-475 | PruebasInteraccionPantallas, PruebasSeguridadCuenta | T-126 | 4 casos |
| RN-47 | Una contraseña nueva debe cumplir la longitud y composición mínima de RN-02 y alcanzar el puntaje configura… | CP-172 | PruebasSeguridadCuenta | — | un caso |
| RN-48 | La gestión de locales, eventos y control de ingreso requiere perfil Organizador. | CP-93, CP-94, CP-99, CP-123, CP-141, CP-142, CP-184, CP-198 | PruebasGuardasMutacion, PruebasIngresos, PruebasK7K8, PruebasPublicacionEventos, PruebasSeguridad, PruebasSolicitudesOrganizador | — | 8 casos |
| RN-49 | Un Organizador solo puede consultar o modificar locales, eventos, sectores, ingresos y listas de espera per… | CP-123, CP-179, CP-182 | PruebasAutorizacionOrganizador, PruebasGrupoAReportes, PruebasK7K8 | — | 3 casos |
| RN-50 | Solo una cuenta Cliente puede presentar una solicitud para ser Organizador y no puede mantener más de una s… | CP-184, CP-440 | PruebasInteraccionPantallas, PruebasSolicitudesOrganizador | — | 2 casos |
| RN-51 | Antes de presentar la solicitud, el responsable debe ingresar un teléfono argentino válido y confirmarlo me… | CP-191, CP-195, CP-202, CP-355, CP-440 | PruebasInteraccionPantallas, PruebasSolicitudesOrganizador | — | 5 casos |
| RN-52 | La solicitud valida el dígito verificador del CUIT y del CBU; también admite un alias bancario con el forma… | CP-177, CP-178, CP-179, CP-180, CP-185, CP-186, CP-192, CP-194, CP-430, CP-433, CP-440 | PruebasGrupoAReportes, PruebasInteraccionPantallas, PruebasSolicitudesOrganizador | — | 11 casos |
| RN-53 | Solo el Administrador de plataforma puede aprobar o rechazar solicitudes de Organizador | CP-188, CP-189, CP-196, CP-433 | PruebasInteraccionPantallas, PruebasSolicitudesOrganizador | — | 4 casos |
| RN-54 | La primera publicación de un Organizador se envía a revisión del Administrador y no aparece en el catálogo… | CP-74, CP-82, CP-198, CP-199, CP-204, CP-471 | PruebasGrupoAPreventa, PruebasGrupoAPropietario, PruebasInteraccionPantallas, PruebasPublicacionEventos | — | 6 casos |
| RN-55 | Un cliente no puede tener más de 6 entradas para un mismo evento, sumando las de compras confirmadas que no… | CP-447, CP-448, CP-449 | PruebasCompra, PruebasInteraccionPantallas | T-152, T-157 | 3 casos |

## Reglas sin caso automático: qué las respalda

Completar a mano debajo de esta línea no sirve: el archivo se regenera. La explicación de cada una va en `docs/PREGUNTAS-DE-DEFENSA.md` (pregunta sobre trazabilidad) o en un ticket.

- **RN-07:** La capacidad total de un evento es la suma de las capacidades de sus sectores.
- **RN-33:** Todos los importes se expresan en pesos argentinos.
