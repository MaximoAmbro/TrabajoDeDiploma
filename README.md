# Pegale una leidita al readme antes que le meti un instructivo a como hacer las pruebas y eso

# EventAura

Plataforma de venta de entradas para espectáculos de Rosario, con armado personalizado de
paquetes (entrada + hospedaje + traslado + merchandising + experiencia VIP).
Trabajo de Campo I — Universidad Abierta Interamericana.

**Para ver la demostración, ejecutá `tools\IniciarDemostracion.ps1`** desde la raíz
(`powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1`). Arma la base de demostración,
compila si hace falta, abre la aplicación apuntada a esa base e imprime las cuentas.
**Las cuentas que creaste en otra base no existen en la demostración; usá las cuentas de la tabla.**

**Para probar la aplicación en 10 minutos, por perfil:** [docs/GUIA-PRUEBA-MAXIMO.md](docs/GUIA-PRUEBA-MAXIMO.md).
> **Se presenta con `muestra-10`; respaldo: `muestra-9`.**
>
> **Para presentar el 15/12 se usa `muestra-10` (código `d97b1bf`: el de `muestra-9` más T-239, T-229 y T-240; 572/572 ×2 del autor y ×2 de la B3 en clon limpio).** Si algo falla, `muestra-9` (código `0ff68df`, 570/570).

**Versión vigente:** `muestra-10` (código `d97b1bf`), la que se usa en la demostración. Verificación independiente:
[docs/verificaciones/b3/LEEME.md](docs/verificaciones/b3/LEEME.md); defectos conocidos con su prioridad:
[docs/TICKETS.md](docs/TICKETS.md). Plan B con capturas de esta versión: `docs/capturas/final/`.

## Abrir la aplicación desde cero

Comprobado el 27/11/2026 sobre un clon limpio de la rama `JC` (`ed23ac0`), en Windows 11 con
Visual Studio 2022 Community y SQL Server 2022 Express. Detalle de la comprobación:
`docs/VERIFICACION-MUESTRA-1-2026-11-27.md`, sección 7.

### Requisitos

- **Windows 10 u 11.**
- **Visual Studio 2022** con la carga de trabajo «Desarrollo de escritorio de .NET».
- **SQL Server 2017 o posterior** (Express alcanza), con autenticación de Windows y permiso para
  crear bases. Para ejecutar los scripts sirve SQL Server Management Studio o `sqlcmd`.
- **Runtime de WebView2.** Viene con Windows 11 y con Edge en Windows 10. Si falta, la aplicación
  abre igual y usa sus pantallas en Windows Forms (ver «Sin WebView2» abajo).

### 1. Clonar en una ruta corta

Cloná en una carpeta de ruta corta, por ejemplo `C:\EventAura`. **Con una ruta larga la
compilación falla:** los paquetes NuGet tienen archivos de nombre largo y Windows no admite rutas
de más de 260 caracteres. Pasó en la comprobación, con el clon dentro de la carpeta temporal del
usuario.

### 2. Crear la base y cargar la semilla

1. Creá una base vacía llamada `BddEventAura`.
2. **Con esa base seleccionada** (no `master`: `01-esquema.sql` no elige base), ejecutá en orden:
   1. `BaseDatos/01-esquema.sql`
   2. `BaseDatos/02-semilla.sql`

   Con `sqlcmd`, desde la raíz del repositorio (cambiá `.\SQLEXPRESS` por tu instancia):
   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -b -Q "CREATE DATABASE BddEventAura"
   sqlcmd -S .\SQLEXPRESS -E -b -d BddEventAura -i BaseDatos\01-esquema.sql
   sqlcmd -S .\SQLEXPRESS -E -b -d BddEventAura -i BaseDatos\02-semilla.sql
   ```
   Si `sqlcmd` responde «Timed out waiting for pipe '\\.\pipe\SQLLocal\SQLEXPRESS'», es el
   `sqlcmd` nuevo (el de `C:\Program Files\SqlCmd`), que no se conecta por memoria compartida.
   Pasó en la comprobación. Usá la canalización con nombre en lugar de `.\SQLEXPRESS`:
   `-S 'np:\\.\pipe\MSSQL$SQLEXPRESS\sql\query'` (entre comillas simples en PowerShell), o
   ejecutá los scripts desde SQL Server Management Studio.
3. **No hace falta ningún script del 03 al 16.** `01-esquema.sql` ya trae el esquema completo; los
   del 04 al 16 son para actualizar una base vieja, y el 03 es una carga grande para medir
   reportes.

**Para la demostración** hay una base aparte con más datos: 58 eventos de cartelera en ocho categorías
y seis ciudades (52 futuros en el catálogo), cada uno con descripción y portada, unos 110 clientes y unas
1.700 entradas vendidas. Su nombre tiene que terminar en `_Demostracion`, y después de `01` y `02` se
corre `BaseDatos/semilla-demostracion.sql`. Las portadas son fotos de licencia libre:
autor, enlace y licencia de cada una en `docs/CREDITOS-IMAGENES.md`.

**Para ver la demostración, ejecutá `tools\IniciarDemostracion.ps1`.** Es el único camino. En la raíz del
repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```

Con otra instancia, agregá `-Servidor '<tu instancia>'`. Si no lo indicás, prueba `.\SQLEXPRESS`, la
instancia del `Visual.exe.config` compilado y `(localdb)\MSSQLLocalDB`, en ese orden. La orden:

1. comprueba que SQL Server responde;
2. rearma `BddEventAura_Demostracion` con fechas relativas a hoy, carga las portadas y corre la
   comprobación por SQL, que tiene que decir «Problemas: ninguno»;
3. compila si hace falta;
4. copia el ejecutable a `%LOCALAPPDATA%\EventAura\Demostracion` y apunta **solo esa copia** a la base
   de demostración;
5. abre la aplicación e imprime las cuentas de prueba y qué mirar con cada una.

Solo borra una base cuyo nombre termine en `_Demostracion`. No toca tu base de trabajo,
`BddEventAura_Pruebas`, `Visual\bin\Debug` ni los `App.config`. Tarda alrededor de un minuto, más la
primera compilación. Corrala el mismo día de la demostración: el control de ingreso cierra 12 horas
después de que empiezan los dos eventos de hoy. Con `-SinRearmar`, abre la misma base sin borrar lo
que hiciste en ella.

> **Las cuentas que creaste en otra base no existen en la demostración; usá las cuentas de la tabla
> que imprime la orden.** La barra de título dice a qué base está conectada: tiene que terminar en
> «· Demostración». Si dice «· Trabajo», o si con tu cuenta ves dos eventos y no 52, estás en tu base de
> trabajo y no en la de demostración.

El detalle de la base está en `Pruebas/GUION-DEMOSTRACION.md`, «Armar la base de demostración».

### 3. Compilar

Abrí `SistemaEntradas.sln` en Visual Studio y elegí **Compilar → Compilar solución**: Visual
Studio restaura solo los paquetes NuGet. Desde una terminal PowerShell, en la raíz:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' SistemaEntradas.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Debug -v:minimal -nologo
```

**`-p:RestorePackagesConfig=true` es necesario.** El proyecto `Visual` declara sus paquetes en
`packages.config`, y `-restore` solo no los descarga: en un clon limpio la compilación falla con
«Este proyecto hace referencia a los paquetes NuGet que faltan en este equipo»
(`Microsoft.Data.SqlClient.SNI.targets`). Con otra edición de Visual Studio, cambiá `Community` en
la ruta.

### 4. Apuntar la aplicación a tu servidor

La cadena de conexión del repositorio apunta a la instancia de Máximo
(`<INSTANCIA>`). **Si tu instancia es otra**, después de compilar abrí
`Visual\bin\Debug\Visual.exe.config` con el Bloc de notas y, en `connectionString`, cambiá
`Data Source=` por tu instancia (por ejemplo `.\SQLEXPRESS`). No edites `Visual/App.config`:
guarda la configuración de cada máquina y no se publica (ver `CLAUDE.md`).

### 5. Abrir

Abrí **`Visual\bin\Debug\Visual.exe`** con doble clic. Aparece «Bienvenido a EventAura» y, desde
ahí, el acceso. Cuentas de la semilla:

| Perfil | Mail | Contraseña |
|---|---|---|
| Administrador | `admin@eventaura.com` | `Admin1234` |
| Organizador | `organizador@eventaura.com` | `Cliente123` |
| Clientes | `plata@`, `oro@` y `bronce@eventaura.com` | `Cliente123` |

**La demostración se corre desde el ejecutable compilado, nunca desde Visual Studio** (ni con F5 ni
con «Iniciar sin depurar»). Una vez, en medio de una prueba, la aplicación lanzada desde Visual
Studio se cerró sin dejar ningún registro, y fuera del depurador no se pudo reproducir (ticket
T-38, `docs/TICKETS.md`). La aplicación igual registra cada cierre en
`%LOCALAPPDATA%\EventAura\errores.log`.

Si al abrir dice que la base está desactualizada, el aviso nombra el script que falta: ejecutalo en
esa base y volvé a abrir.

### Sin WebView2

Si el equipo no tiene el runtime de WebView2, la aplicación abre igual. Va directo al acceso en
Windows Forms, que avisa «La vista web no está disponible. Podés iniciar sesión con este
formulario.», y cada pantalla web usa su versión de respaldo. El catálogo, por ejemplo, muestra
tarjetas y una tabla. Comprobado el 27/11 haciendo que la aplicación no encuentre el runtime
(`docs/VERIFICACION-MUESTRA-1-2026-11-27.md`). El runtime se instala gratis desde Microsoft: buscá
«WebView2 Runtime Evergreen».

## Cómo correr las pruebas

El proyecto `Pruebas/` (MSTest, .NET Framework 4.8) suma **572 ejecuciones** de 368 métodos (14/12/2026, código `d97b1bf`, el de `muestra-10`: 572/572 en dos corridas seguidas del autor y dos de la B3). El
detalle de cada caso está en [docs/04-casos-prueba.md](docs/04-casos-prueba.md).

Son **pruebas de integración contra SQL Server**, no unitarias: usan los mismos gestores y la
misma base que la aplicación. Por eso necesitan un servidor disponible.

### Requisitos

- **Visual Studio 2022** con la carga de trabajo «Desarrollo de escritorio de .NET», que
  instala MSBuild y las herramientas de prueba (`vstest.console.exe`).
- **SQL Server** accesible con autenticación de Windows y permiso para crear y borrar bases.

### 1. A qué servidor apuntan

**`tools\Proyecto.ps1 -Accion Probar` usa siempre un servidor local**, `.\SQLEXPRESS`, aunque
`Pruebas/App.config` nombre otro. Si tu instancia tiene otro nombre, indicala con la variable de
entorno `EVENTAURA_SQL`, en la misma terminal:

```powershell
$env:EVENTAURA_SQL = '.\MIINSTANCIA'
```

El script cambia `Pruebas\bin\Debug\net48\Pruebas.dll.config`, la copia que queda junto al binario
después de compilar. No toca `Pruebas/App.config`. Los demás scripts de `tools/` que abren la
aplicación usan la misma regla (`tools/ServidorSql.ps1`).

**Cuidado con `vstest` directo.** El `Pruebas/App.config` del repositorio nombra la instancia de
Máximo. Quien compile y llame a `vstest` sin pasar por `Proyecto.ps1` corre contra esa instancia:
en ese caso, cambiá antes el `Data Source` de `Pruebas.dll.config`.

**No cambies el `Initial Catalog`.** La base de pruebas se borra y se crea de nuevo en cada
corrida, así que el nombre tiene que terminar en `_Pruebas`. Si no termina así, las pruebas
se niegan a arrancar y no tocan ninguna base. Así la base de desarrollo (`BddEventAura`)
queda a salvo.

No hace falta crear la base a mano: la primera corrida la crea.

### 2. Correrlas

**Desde VS Code:** `Ctrl+Shift+P` → «Tasks: Run Task» → **Probar**. La tarea compila la
solución con el MSBuild de Visual Studio y después corre las pruebas.

**Desde una terminal PowerShell**, en la raíz del repositorio:

```powershell
powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
```

Compila, apunta las pruebas al servidor local y las corre. Encuentra solo MSBuild y `vstest`.

Para correr una sola prueba, **después** de una corrida de `Proyecto.ps1` (que ya apuntó la
configuración), llamá a `vstest` con un filtro:

```powershell
$vstest = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products '*' -requires Microsoft.VisualStudio.PackageGroup.TestTools.Core -find '**\TestPlatform\vstest.console.exe' | Select-Object -First 1
& $vstest .\Pruebas\bin\Debug\net48\Pruebas.dll /Tests:CP07
```

> **`dotnet test` no sirve.** No puede compilar los `.resx` del proyecto `Visual`, que es
> WinForms sobre .NET Framework, y `Pruebas` depende de él. Usá MSBuild y `vstest`.

### 3. Qué esperar

Una corrida completa informa **546 pruebas superadas** y tarda unos 8 minutos. Muchas abren las
pantallas reales: **no uses el teclado ni el mouse mientras corren**, y dejá la sesión de
Windows abierta y sin bloquear. Las capturas que guardan van a `TestResults/`.

### Qué hace cada corrida con la base

1. Borra `BddEventAura_Pruebas` si existe y la crea de nuevo.
2. Le aplica [BaseDatos/01-esquema.sql](BaseDatos/01-esquema.sql) y
   [BaseDatos/02-semilla.sql](BaseDatos/02-semilla.sql).
3. Corre las pruebas de a una, nunca en paralelo, porque comparten la base. Cada prueba
   crea sus propios datos, marcados como de prueba (mails `test…@pruebas.eventaura.com`), y
   los borra al terminar. No modifica los datos de la semilla.

La base queda creada al final, para poder revisarla si algo falló. La próxima corrida la
vuelve a borrar.

### Si algo falla

| Síntoma | Causa probable |
|---|---|
| «Las pruebas se niegan a correr: el App.config de Pruebas apunta a …» | El `Initial Catalog` no termina en `_Pruebas` |
| Error de conexión o «servidor no encontrado» | `EVENTAURA_SQL` (o `.\SQLEXPRESS`, si no está) no coincide con tu instancia, o el servicio de SQL Server está detenido |
| Error de permisos al crear la base | Tu usuario de Windows no puede crear bases en ese servidor |
| No encuentra `MSBuild.exe` | Otra edición de Visual Studio: ajustá la ruta |
| `$vstest` queda vacío | Falta instalar las herramientas de prueba de Visual Studio |

### Pruebas manuales

Las pruebas manuales que faltan correr están en
[docs/PRUEBAS-PENDIENTES.md](docs/PRUEBAS-PENDIENTES.md), con qué probar y qué resultado
esperar.
