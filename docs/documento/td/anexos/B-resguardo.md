# Anexo B — Resguardo y restauración

[[PENDIENTE CÓDIGO: el sistema no trae hoy ninguna herramienta de resguardo ni de restauración. Todo este anexo es diseño; ningún ticket lo cubre todavía y la terminal de código decide si se implementa]]

## Política de resguardo

Tabla: Política de resguardo

| Aspecto | Definición |
|---|---|
| Qué se resguarda | La base de datos de EventAura (SQL Server): compras, entradas, pagos (solo últimos 4 dígitos y token), eventos, cuentas y auditoría |
| Qué no se resguarda | Contraseñas en claro (no existen: se guardan con PBKDF2) y números de tarjeta (no se almacenan) |
| Responsable | El Administrador de plataforma, con el soporte del responsable técnico del equipo [[DATO JC: nombre del rol responsable]] |
| Frecuencia | Completo cada día fuera del horario de operación; diferencial cada 6 horas durante el evento de mayor venta; copia previa antes de cada cambio de esquema |
| Retención | 7 copias diarias y 4 semanales [[DATO JC: confirmar la retención]] |
| Soporte | Disco externo y una segunda copia en un servicio de almacenamiento distinto del equipo de producción |
| Verificación | Cada copia se verifica con `RESTORE VERIFYONLY ... WITH CHECKSUM`, y una vez por semana se restaura en una base de prueba |


## Tipos de resguardo

Tabla: Tipos de resguardo con ventajas y desventajas

| Tipo | Qué copia | Ventajas | Desventajas |
|---|---|---|---|
| Completo (`BACKUP DATABASE`) | Toda la base | Restauración simple y rápida de un solo archivo | Más espacio y más tiempo |
| Diferencial (`WITH DIFFERENTIAL`) | Lo cambiado desde el último completo | Rápido y chico | Necesita el completo base |
| Del registro de transacciones (`BACKUP LOG`) | Las transacciones desde la última copia | Permite volver a un instante exacto | Exige el modelo de recuperación completo y administrar la cadena |


## Catálogo de resguardos (diseño)

La Carpeta modelo (T07) pide gestionar el catálogo además de los archivos. Cada copia deja un renglón, que se guarda fuera de la base resguardada para que sobreviva a su pérdida.

Tabla: Campos del catálogo de resguardos

| Campo | Contenido |
|---|---|
| Fecha y hora | Momento de la copia, en UTC |
| Tipo | Completo, diferencial o de registro |
| Archivo y tamaño | Nombre del archivo y bytes |
| Suma de verificación | Resultado de `RESTORE VERIFYONLY ... WITH CHECKSUM` |
| Responsable | Quién la pidió, o «programada» |
| Base de referencia | Completo del que depende un diferencial |

El nombre del archivo lleva base, tipo y fecha (`EventAura_completo_AAAAMMDD_HHmm.bak`). Solo el Administrador opera el resguardo, y cada operación queda en la auditoría (anexo A).

## Objetivos de recuperación (diseño)

Tabla: Objetivos de recuperación

| Indicador | Objetivo | Cómo se logra |
|---|---|---|
| Pérdida máxima de datos (RPO) | 6 horas en día de venta alta, 24 horas el resto | Frecuencia de copias de la política |
| Tiempo máximo de recuperación (RTO) | 2 horas | Instructivo de restauración ensayado una vez por semana |

## Instructivo de resguardo (diseño)

1. Verificar que no haya una restauración en curso.
2. Ejecutar el resguardo completo de la base hacia la carpeta de resguardos, con suma de verificación.
3. Ejecutar la verificación de la copia.
4. Anotar fecha, archivo, tamaño y resultado en el registro de resguardos.
5. Copiar el archivo al segundo soporte.

## Instructivo de restauración (diseño)

1. Avisar y cerrar la aplicación para que no haya conexiones.
2. Restaurar el último completo sin recuperar; aplicar el último diferencial si lo hay y, si hay copias del registro, hasta el instante pedido.
3. Ejecutar el verificador de esquema (`VerificadorEsquema`) y las consultas de integridad (`tools/ComprobarDemostracion.sql` como referencia de control).
4. Abrir la aplicación con una cuenta de prueba y comprobar una compra de lectura.
5. Registrar la restauración y su motivo.

## Errores previstos

Tabla: Errores de resguardo y restauración

| Situación | Respuesta |
|---|---|
| La copia no pasa la verificación | No se borra la anterior; se repite y se registra el fallo |
| Falta espacio en el soporte | Se avisa al Administrador y no se trunca una copia vigente |
| El completo base de un diferencial no está | Se restaura el último completo disponible y se informa la pérdida |
| La restauración se interrumpe | La base queda en estado de restauración y se repite desde el completo |

## Prueba de la política

Se probará restaurando una copia en una base de prueba y comparando recuentos de tablas contra la original. [[PENDIENTE CÓDIGO: la prueba y el procedimiento automatizado no existen todavía]]
