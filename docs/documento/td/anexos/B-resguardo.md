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


## Instructivo de resguardo (diseño)

1. Verificar que no haya una restauración en curso.
2. Ejecutar el resguardo completo de la base hacia la carpeta de resguardos, con suma de verificación.
3. Ejecutar la verificación de la copia.
4. Anotar fecha, archivo, tamaño y resultado en el registro de resguardos.
5. Copiar el archivo al segundo soporte.

## Instructivo de restauración (diseño)

1. Avisar y cerrar la aplicación para que no haya conexiones.
2. Restaurar el último completo sin recuperar; aplicar el último diferencial si lo hay y, si hay copias del registro, hasta el instante pedido.
3. Ejecutar el verificador de esquema y las consultas de integridad (`tools/ComprobarDemostracion.sql` como referencia de control).
4. Abrir la aplicación con una cuenta de prueba y comprobar una compra de lectura.
5. Registrar la restauración y su motivo.

## Prueba de la política

Se probará restaurando una copia en una base de prueba y comparando recuentos de tablas contra la original. [[PENDIENTE CÓDIGO: la prueba y el procedimiento automatizado no existen todavía]]
