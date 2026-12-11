# Anexo B — Seguridad

[[LOTE 3: perfiles y autorización en negocio, PBKDF2, bloqueo, códigos de un solo uso, inactividad, auditoría, manejo de secretos; límite: sin grupos ni permisos configurables]]

## Correo duplicado en el alta y en la recuperación: una decisión de diseño

El sistema trata de dos maneras distintas un correo que ya existe, y lo hace a propósito:

| Flujo | Qué ve quien lo usa | Por qué | Pruebas |
|---|---|---|---|
| Alta de cuenta (RF-01, RN-01) | «Ya existe una cuenta con ese correo.» La base garantiza una sola cuenta por correo con `UQ_Usuario_Mail`, también con mayúsculas, espacios y dos altas simultáneas | **Claridad:** sin el aviso, quien se registra dos veces cree que creó otra cuenta. Es una decisión de JC (T-201) | CP-485, CP-486, CP-487 |
| Recuperación de contraseña (RF-15, RN-44) | La pantalla responde igual exista o no la cuenta. A una dirección sin cuenta le llega un aviso, sin código, y la base no guarda ningún código | **Privacidad:** la recuperación no revela qué correos tienen cuenta (T-200) | CP-488 |

Tabla: Tratamiento del correo existente en alta y recuperación

El costo de la claridad en el alta es que ese formulario sí permite saber si un correo está registrado (enumeración). Se acepta porque el alta no entrega ningún dato de la cuenta y el inicio de sesión mantiene el bloqueo por intentos (RN-04). Se declara como limitación junto a RNF-04.

[[LOTE 3: el resto del anexo]]
