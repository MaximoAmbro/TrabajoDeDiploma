# Anexo B — Seguridad

## Perfiles y autorización

Un usuario tiene un único perfil excluyente: Cliente, Organizador o Administrador de plataforma (RN-05). Las reglas de acceso se aplican en la capa de negocio y no solo en el menú: la gestión de locales, eventos y control de ingreso exige perfil Organizador (RN-48); un Organizador solo ve y modifica lo de sus propios locales (RN-49); las operaciones sobre datos privados de una cuenta solo las hace su dueño (RN-41); el Administrador accede a la administración y a los reportes globales (RN-34).

Los Requerimientos del Proyecto 2023 piden además un módulo con usuarios, grupos y permisos configurables. Ese módulo está cubierto solo en parte:

Tabla: Requisitos de seguridad de los Requerimientos 2023 y su estado

| Requisito | Estado | Dónde |
|---|---|---|
| Iniciar y cerrar sesión | Cumplido | RF-02, RF-17; ambos quedan en Auditoría |
| Cambiar y recuperar la clave | Cumplido | RF-15, RF-17 |
| Agregar usuarios | Parcial | Registro propio (RF-01) y alta de administradores (RF-22) |
| Modificar, eliminar y resetear usuarios | No implementado | — |
| Grupos y permisos configurables | No implementado: hay tres perfiles fijos con permisos definidos en la capa de negocio | RN-05, RN-34, RN-48, RN-49 |

## Contraseñas, bloqueo y códigos

Tabla: Mecanismos de seguridad de cuentas

| Mecanismo | Qué hace | Regla |
|---|---|---|
| Contraseña | Mínimo 8 caracteres con una letra y un dígito; se guarda con PBKDF2-HMAC-SHA256, 310.000 iteraciones y sal por cuenta | RN-02 |
| Bloqueo | Al quinto intento fallido la cuenta se bloquea 15 minutos, con un mensaje único que no revela si la cuenta existe | RN-04 |
| Códigos de correo | De 6 dígitos, de un solo uso, guardados como hash, con vencimiento y un máximo de intentos | RN-44 |
| Auditoría | Inicio y cierre de sesión, envío de códigos, cambio de contraseña, compras, devoluciones, ingresos y gestión de eventos quedan registrados | RN-45 |


## Qué cambió después de la auditoría del 01/12

La auditoría que sigue marcó como corregido que «Reenviar código» del alta revelaba si un correo ya tenía cuenta. El 10/12 el equipo decidió invertir esa decisión **solo para el alta** (T-201), con la justificación de la sección anterior: el alta dice «Ya existe una cuenta con ese correo.» y la recuperación sigue sin revelarlo (T-200). La limitación de enumeración se declara junto a RNF-04.

@@incluir ../borradores-documento/05-seguridad.md :: ### Auditoría de seguridad :: **Riesgo aceptado.** :: 1


## Correo duplicado en el alta y en la recuperación: una decisión de diseño

El sistema trata de dos maneras distintas un correo que ya existe, y lo hace a propósito:

Tabla: Tratamiento del correo existente en alta y recuperación

| Flujo | Qué ve quien lo usa | Por qué | Pruebas |
|---|---|---|---|
| Alta de cuenta (RF-01, RN-01) | «Ya existe una cuenta con ese correo.» La base garantiza una sola cuenta por correo con `UQ_Usuario_Mail`, también con mayúsculas, espacios y dos altas simultáneas | **Claridad:** sin el aviso, quien se registra dos veces cree que creó otra cuenta. Es una decisión del equipo (T-201) | CP-485, CP-486, CP-487 |
| Recuperación de contraseña (RF-15, RN-44) | La pantalla responde igual exista o no la cuenta. A una dirección sin cuenta le llega un aviso, sin código, y la base no guarda ningún código | **Privacidad:** la recuperación no revela qué correos tienen cuenta (T-200) | CP-488 |


El costo de la claridad en el alta es que ese formulario sí permite saber si un correo está registrado (enumeración). Se acepta porque el alta no entrega ningún dato de la cuenta y el inicio de sesión mantiene el bloqueo por intentos (RN-04). Se declara como limitación junto a RNF-04.

