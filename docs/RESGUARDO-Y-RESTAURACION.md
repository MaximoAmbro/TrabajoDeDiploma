# Resguardo y restauración de la base de EventAura

Anexo de Trabajo de Diploma (T-219). Lo implementan `Negocio.GestorResguardo` (solo el Administrador) y el
script `tools\Resguardo.ps1`. Lo prueban CP-503 a CP-507 sobre la base de pruebas de cada corrida.

## 1. Política de resguardo

| Aspecto | Decisión |
|---|---|
| **Qué** | La base completa (`BACKUP DATABASE … WITH CHECKSUM, COPY_ONLY`): usuarios, eventos, sectores, compras, pagos (solo token y últimos 4 dígitos, RN-30), entradas, auditoría y parámetros. Junto a cada `.bak`, un registro `<archivo>.filas.txt` con las filas de cada tabla en ese momento. Los tickets PDF no se resguardan: se pueden volver a generar desde la base. |
| **Cuándo** | Un resguardo diario al cierre de la jornada de ventas, y uno extra **antes** de aplicar un script de `BaseDatos/` o de cambiar de versión. |
| **Dónde** | En la carpeta `C:\EventAura-Resguardos` del servidor de base de datos (la prepara el script con permiso para el servicio de SQL Server) y, una vez por semana, una copia de la carpeta en un disco externo o en otro equipo. Una copia que vive solo en el mismo disco no protege de una rotura del disco. |
| **Retención** | Quedan los **7 resguardos más nuevos** de cada base (una semana de diarios). La retención la aplica cada resguardo nuevo y solo borra archivos de esa base con el nombre que el sistema les da. Las copias semanales externas se guardan **4 semanas**. |
| **Verificación** | Cada resguardo pasa `RESTORE VERIFYONLY … WITH CHECKSUM` al terminar. Una vez por semana se **restaura de verdad** en una base aparte (`<Base>_Verificacion`) y se comparan las filas tabla por tabla con su registro. La copia se borra al terminar. |
| **Quién** | El Administrador de la plataforma. Cada resguardo y cada verificación quedan en Auditoría con el nombre del archivo y las filas. |
| **Restauración** | Solo con la aplicación cerrada en todos los puestos. Antes, un resguardo de la base como está (por si hay que volver atrás). |


**Guarda del script.** Por defecto `tools\Resguardo.ps1` solo trabaja con bases terminadas en `_Pruebas` y rechaza
cualquier otra antes de conectarse. Para la base de demostración (`BddEventAura_Demostracion`) hay que agregar
`-Demostracion`; para la base real de la aplicación, `-Produccion`. Así, un error de tipeo no respalda ni reemplaza la
base equivocada. Lo prueba CP-513.

## 2. Instructivo paso a paso

Todo se corre desde la carpeta del repositorio, en PowerShell. `-Servidor` es la instancia de SQL Server
(por omisión `.\SQLEXPRESS`); `-Base`, la base de la aplicación.

### 2.1 Preparar la carpeta (una sola vez)

```powershell
powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Preparar
```
Crea `C:\EventAura-Resguardos` y le da permiso de modificación a la cuenta del servicio de SQL Server (sin
ese permiso, SQL Server no puede escribir el `.bak`). Imprime «Carpeta lista».

### 2.2 Hacer un resguardo

```powershell
powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Respaldar -Base BddEventAura -Produccion
```
Resultado esperado: `Resguardo: C:\EventAura-Resguardos\BddEventAura_aaaaMMdd_HHmmss_fff.bak (N tablas, M filas). Verificado con CHECKSUM.`
Si había más de 7, imprime también `Retención: borrado …` por cada uno que se fue.

### 2.3 Verificar un resguardo (semanal)

```powershell
powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Verificar -Base BddEventAura -Produccion -Archivo C:\EventAura-Resguardos\<archivo>.bak
```
Resultado esperado: `Verificación: correcta (N tablas, M filas iguales al resguardo).` Si alguna tabla no
coincide, lista cuál y cuántas filas faltan o sobran, dice `CON DIFERENCIAS` y termina con código 1: ese
archivo no sirve; hay que usar el anterior y avisar.

### 2.4 Restaurar

1. Cerrá EventAura en todos los puestos.
2. Hacé un resguardo de la base como está (paso 2.2).
3. Restaurá el archivo elegido:
   ```powershell
   powershell -ExecutionPolicy Bypass -File tools\Resguardo.ps1 -Accion Restaurar -Base BddEventAura -Produccion -Archivo C:\EventAura-Resguardos\<archivo>.bak -Reemplazar
   ```
   Sin `-Reemplazar`, el script se niega a pisar una base que existe. Desconecta a quien quede conectado,
   restaura con `CHECKSUM`, deja la base multiusuario y compara las filas con el registro.
4. Resultado esperado: `Restauración en BddEventAura : correcta (…)`. Abrí la aplicación y entrá como
   Administrador: en **Registro de auditoría** se ven los movimientos hasta el momento del resguardo.

Para probar una restauración sin tocar la base real, usá otro nombre en `-Base` (por ejemplo
`BddEventAura_Prueba_Restauracion`): el script la crea.

## 3. Cómo se probó

| Caso | Qué comprueba |
|---|---|
| CP-503 | El Administrador hace un resguardo verificado; el registro de filas coincide con SQL; queda en Auditoría. Un cliente no puede (RN-34) y no se escribe nada. |
| CP-504 | Después del resguardo se crea un cliente. La verificación restaura una copia con las filas del resguardo; el script restaura en otra base: SQL muestra que el cliente nuevo no está en la restaurada y sí en la original. Sin `-Reemplazar` no pisa una base existente. |
| CP-505 | Un `.bak` dañado se rechaza con «El archivo de resguardo está dañado o incompleto: no sirve para restaurar.», queda en Auditoría y no deja copia a medias. |
| CP-506 | Con retención 2, de cuatro resguardos quedan los dos más nuevos con su registro; los archivos de otra base no se tocan. |
| CP-507 | El script respalda y verifica; si el registro no coincide con la base restaurada, informa la tabla y termina con código 1. |

Cada caso falla si se quita su parte (guarda de Administrador, retención, comparación con el registro,
aviso de archivo dañado, comparación del script): `docs/verificaciones/t219/rojo-sin-arreglo.log`.
Todo corre sobre la base de pruebas de la corrida; nunca sobre la instancia de otra persona.
