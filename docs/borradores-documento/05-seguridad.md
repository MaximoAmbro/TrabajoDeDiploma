# Seguridad: auditoría dirigida y resultados

**Notas.** La fuente es `docs/AUDITORIA-SEGURIDAD-2026-12-01.md`, con las salidas en
`docs/verificaciones/seguridad-2026-12-01/`. Los arreglos se verificaron ejecutando sobre `64573ae`
(`docs/TICKETS.md`, «Verificación de `64573ae`»). Va en el capítulo de pruebas, después de «Metodología de verificación»
(p. 109), o como anexo si no entra. No nombra la PC, la instancia ni las cuentas reales. Escrito por Claude Code el
02/12/2026, para que JC lo revise.

## Texto para el documento

### Auditoría de seguridad

El 01/12/2026 se auditó la aplicación con una prueba dirigida, sobre el código congelado de `muestra-2` y desde un clon
limpio, contra una base de prueba. Se trabajó de dos maneras:

- **Desde afuera de la interfaz.** Un programa aparte usó los mismos ensamblados compilados y solo la API pública de la
  capa de negocio, la misma que ve la capa visual. Llamó a las operaciones sin sesión, con otro perfil, con
  identificadores de otro dueño y con objetos alterados.
- **En pantalla**, sobre la aplicación real, para lo que depende de la interfaz.

**Alcance.** La aplicación se conecta en forma directa a SQL Server con la cuenta de Windows de quien la usa. Quien
puede ejecutar código propio contra los ensamblados también puede abrir la base. Por eso un hallazgo que no se alcanza
desde la interfaz se clasificó, como máximo, como de prioridad 2, aunque su efecto sea grave.

**Autorización.** Se hicieron **187 llamadas** con un perfil sin permiso o sobre datos de otro dueño: compras, códigos
QR, pagos, seguros, reembolsos, suscripciones, niveles, lista de espera, eventos, sectores, locales, ingresos,
solicitudes, auditoría, reportes y alta de administradores. La capa de negocio **rechazó 181**, aplicando RN-34, RN-41,
RN-45, RN-48 y RN-49. Las reglas de acceso por perfil se cumplen en la capa de negocio, y no solo en el menú. De las
6 que pasaron, dos no tienen regla que las prohíba: un Organizador o un Administrador puede comprar llamando a la
operación, aunque su menú no la ofrezca. Las otras cuatro dependen de la sesión, que no vuelve a leer el perfil ni
controla la inactividad en la capa de negocio. Quedan como limitaciones declaradas.

**Lo que resistió.**

- *Acceso a datos.* Todas las consultas usan parámetros. No se encontró texto SQL armado con datos del usuario.
  Un evento llamado `x'); DROP TABLE Pagos;--` se guarda como texto, y la tabla sigue intacta.
- *Contraseñas.* Se guardan con PBKDF2-HMAC-SHA256, 310.000 iteraciones y una sal de 16 bytes por cuenta, y se comparan
  en tiempo constante. La cuenta se bloquea 15 minutos al quinto intento fallido, con un mensaje único que no revela si
  la cuenta existe. El tiempo de respuesta tampoco lo revela.
- *Códigos de verificación.* Son de 6 dígitos, de un generador criptográfico, y se guardan solo como hash. Se rechazan el
  código usado, el vencido, el anterior a uno nuevo y el correcto después de 5 intentos fallidos.
- *Datos de pago.* Se guardan solo los últimos cuatro dígitos y un token. El número completo y el código de seguridad no
  quedan en la base, en el registro de errores ni en el autocompletado de la vista web.
- *Registros.* El registro de errores no contiene contraseñas, hashes, códigos ni tarjetas, y el usuario nunca ve una
  traza técnica.
- *Vistas web.* La política de contenido es `default-src 'none'`: sin navegación externa, ventanas, descargas ni
  permisos, y los datos se insertan como texto. Un evento llamado `<img src=x onerror=…>` se muestra como texto.
- *Archivos.* Los PDF se guardan en una carpeta fija, con nombres que arma la aplicación. Un adjunto llamado
  `..\..\x\a.png` se guarda como texto y nunca se usa como ruta.

**Hallazgos y corrección.**

| Prioridad | Cantidad | Estado |
|---|---|---|
| P0 | 0 | — |
| P1 | 2 | **Corregidos y verificados** |
| P2 | 7 | **Corregidos y verificados** |
| P3 | 14 | 2 corregidos; 12 declarados como limitación |

Los dos de prioridad 1:

- Un Organizador podía cargar una capacidad enorme y dejar vacío el reporte de ventas del Administrador.
- La inactividad no contaba el uso de las vistas web. Al vencer, cerraba la aplicación entera.

Los siete de prioridad 2:

- La compra tomaba el precio, el nivel y las cantidades del objeto recibido.
- El contador de intentos se perdía con intentos simultáneos.
- Los pedidos de códigos no tenían límite.
- Crear un administrador no quedaba en la auditoría.
- La vista web guardaba los mails escritos y se los ofrecía al usuario siguiente.
- «Reenviar código» del alta revelaba si el mail ya tenía cuenta.
- Se podía pagar un evento suspendido.

Todos se corrigieron. Cada corrección se verificó ejecutando la operación original, que antes pasaba, y comprobando el
resultado en la base. [[DATO: commit congelado de `muestra-3`; los arreglos son de `64573ae` y siguen en ese commit]]

De prioridad 3, dos se resolvieron en la base: la cuenta de conexión ya no puede modificar ni borrar la tabla de
auditoría, y se documentó el permiso mínimo de esa cuenta. Los otros doce (validaciones de CBU, CUIT, mail y largos;
política de contraseñas; relectura de la sesión; inactividad en la capa de negocio; y el registro de errores) figuran en
«Limitaciones conocidas». Ninguno se alcanza con un uso normal de la interfaz.

**Riesgo aceptado.** El repositorio es público, y en commits anteriores y en la configuración de ejemplo figura el nombre
de la instancia SQL de un integrante. No contiene contraseñas, porque la conexión usa autenticación de Windows. Se
decidió no reescribir el historial (JC, 02/12/2026).
