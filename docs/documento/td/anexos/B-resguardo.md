# Anexo B — Resguardo y restauración

El sistema resguarda y restaura su base con `GestorResguardo` (solo el Administrador), `RepositorioResguardo` (único lugar con `BACKUP` y `RESTORE`) y el script `tools\Resguardo.ps1`, que es la forma de operarlo: no hay una pantalla dentro de la aplicación.

## Tipos de resguardo

Tabla: Tipos de resguardo de SQL Server, ventajas y desventajas

| Tipo | Ventajas | Desventajas | Decisión |
|---|---|---|---|
| Completo | Un solo archivo restaura todo; el instructivo tiene un paso | Ocupa más y tarda más que los otros; entre dos resguardos se puede perder lo cargado | Se usa: la base de la demostración es chica y la restauración simple pesa más |
| Diferencial | Guarda solo lo cambiado desde el último completo; es más rápido y liviano | Para restaurar hacen falta el completo y el último diferencial | No se usa; convendría si la base creciera y el completo diario tardara demasiado |
| Registro de transacciones | Permite volver a un momento exacto y perder muy poco | Exige modelo de recuperación completo, resguardos frecuentes y restaurar toda la cadena en orden | No se usa; sería el primer agregado en producción con ventas reales |
| Copia de archivos (en frío) | No necesita sentencias de SQL | Exige detener el servicio y no verifica el contenido | Descartada |

## Política de resguardo

Tabla: Política de resguardo

| Aspecto | Decisión |
|---|---|
| Qué | La base completa (`BACKUP DATABASE … WITH CHECKSUM, COPY_ONLY`): usuarios, eventos, compras, pagos (solo token y últimos 4 dígitos, RN-30), entradas, auditoría y parámetros. Junto a cada `.bak`, un registro `.filas.txt` con las filas de cada tabla. Los tickets PDF no se resguardan: se vuelven a generar desde la base |
| Cuándo | A diario al cierre de las ventas, y antes de aplicar un script de `BaseDatos/` o de cambiar de versión |
| Dónde | `C:\EventAura-Resguardos` en el servidor de base de datos y, una vez por semana, copia a un disco externo u otro equipo |
| Retención | Los 7 resguardos más nuevos de cada base; las copias externas, 4 semanas |
| Verificación | `RESTORE VERIFYONLY … WITH CHECKSUM` al terminar cada uno; una vez por semana se restaura de verdad en una base aparte y se comparan las filas tabla por tabla |
| Quién | El Administrador de la plataforma. Cada resguardo y cada verificación quedan en Auditoría |
| Restauración | Con la aplicación cerrada en todos los puestos y con un resguardo previo de la base como está |

Es un resguardo completo: no hay diferenciales ni copias del registro de transacciones, así que se puede perder lo cargado desde el último resguardo.

## Instructivo de resguardo

1. Preparar la carpeta, una sola vez: `tools\Resguardo.ps1 -Accion Preparar`.
2. Resguardar: `-Accion Respaldar -Base BddEventAura -Produccion`. Informa el archivo, las tablas, las filas y la verificación.
3. Verificar (semanal): `-Accion Verificar -Base BddEventAura -Produccion -Archivo <archivo>.bak`. Si una tabla no coincide, la nombra y termina con código 1: ese archivo no sirve.

## Instructivo de restauración

1. Restaurar: cerrar EventAura, resguardar la base actual y correr `-Accion Restaurar … -Archivo <archivo>.bak -Reemplazar`. Sin `-Reemplazar` no pisa una base existente.
2. Comprobar: abrir la aplicación, entrar como Administrador y revisar el registro de auditoría.

El script solo trabaja con bases terminadas en `_Pruebas`, salvo que se indique `-Demostracion` o `-Produccion`: un error de tipeo no respalda ni reemplaza la base equivocada.

## Errores previstos

Tabla: Errores de resguardo y restauración

| Situación | Respuesta |
|---|---|
| La carpeta de resguardos no existe | No se crea sola: se avisa que hay que prepararla (RES-01) |
| Falta el archivo o su registro de filas | No se intenta restaurar (RES-02) |
| El `.bak` está dañado | «El archivo de resguardo está dañado o incompleto: no sirve para restaurar.», queda en Auditoría y no deja una copia a medias (RES-03) |
| Las filas restauradas no coinciden | Se informa la tabla y la diferencia |

## Cómo se probó

Tabla: Casos de prueba del resguardo

| Caso | Qué comprueba |
|---|---|
| CP-503 | El Administrador hace un resguardo verificado y queda en Auditoría; un cliente no puede (RN-34) |
| CP-504 | Restaurado en otra base, no está el cliente creado después del resguardo; sin `-Reemplazar` no pisa |
| CP-505 | Un `.bak` dañado se rechaza sin dejar copia a medias |
| CP-506 | La retención conserva los más nuevos y no toca los de otra base |
| CP-507 | El script informa la tabla que no coincide y sale con código 1 |
| CP-513 | El script rechaza bases que no son de prueba sin el modificador |
| CP-515 | Carpeta inexistente: mensaje claro y nada creado |
