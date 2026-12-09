# Windows al 150 % (144 DPI): procedimiento para JC

Lo hace JC, con la escala real. Los agentes no cambian la escala de Windows. Son unos 40 minutos, contando los dos
cierres de sesión. Hasta que se haga, los 144 DPI figuran como **no verificado** (T-02 y renglón 12 del congelamiento).

**Revisado el 08/12/2026 contra `muestra-5`.** A 100 %, en un clon del tag: `CapturarReforma.ps1` termina en 0; la
línea con `-Respaldo` falla (T-188): **esa no se corre** hasta que se arregle. `VerificarEscala.ps1` se rehízo el 09/12
(T-189) y a 100 % termina en 0. Las capturas 51 y 52 (paso 4) y el paso a mano cubren lo que medían.

**Revisado el 02/12/2026** contra los scripts de `abb785d`. Este procedimiento corrige un error de la versión anterior:
`tools\Pantallas\Tomar.ps1` abre el ejecutable de `%TEMP%\eaclon`, que es un clon del 27/11. Sin el paso 0.4, las dos capturas
del documento salen de un código viejo.

## 0. Antes, con Windows al 100 %

1. **Nadie más usa el escritorio.** No tiene que haber `.escritorio.lock` en la raíz del repositorio, ni `Visual.exe`,
   `testhost.exe` o `vstest.console.exe` abiertos. Para comprobarlo:

   ```powershell
   Get-Process Visual, testhost, vstest.console -ErrorAction SilentlyContinue   # no tiene que mostrar nada
   ```

2. **Elegí el commit:** `muestra-5`.
   Guardá lo que tengas abierto.
3. **Clon limpio, en una ruta corta.** Con una ruta larga, la compilación falla.

   ```powershell
   $commit = 'muestra-5'
   git clone https://github.com/MaximoAmbro/TrabajoDeDiploma.git C:\EA\p150
   cd C:\EA\p150
   git checkout $commit
   git rev-parse --short HEAD # anotalo
   powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
   ```

   `Proyecto.ps1` compila, apunta las pruebas a `.\SQLEXPRESS` y a `BddEventAura_Pruebas`, y corre la batería. Tiene que
   decir que pasaron todas. Si alguna falla, pará: el problema no es de escala. Si un commit todavía no está en GitHub,
   cloná tu carpeta local (`git clone <tu carpeta del repositorio> C:\EA\p150`).
4. **Que las capturas salgan de ese clon.** Corré esto en cada terminal que abras desde acá en adelante:

   ```powershell
   $env:EA_CLON = 'C:\EA\p150'
   ```

5. Anotá la ruta de tu repositorio de trabajo, para copiar las capturas al final: `$repo = '<tu carpeta del repositorio>'`.

## 1. Pasar a 150 %

1. Configuración → Sistema → Pantalla → Escala → **150 %**, en el monitor principal. La resolución queda en 1920 × 1080.
2. **Cerrá sesión en Windows y volvé a entrar.** Una aplicación toma la escala que había al iniciar la sesión. Si te
   salteás este paso, mide 96 DPI estirado y la prueba no vale.
3. En una terminal **nueva**, comprobá que el último número sea **144**:

   ```powershell
   Add-Type 'using System.Runtime.InteropServices; public class D { [DllImport("user32.dll")] public static extern uint GetDpiForSystem(); [DllImport("user32.dll")] public static extern bool SetProcessDPIAware(); }'
   [void][D]::SetProcessDPIAware(); [D]::GetDpiForSystem()
   ```

   Si dice 96, falta el cierre de sesión del paso 1.2. **No sigas.**

## 2. Las pruebas a 144 DPI

Desde `C:\EA\p150`. Con `$env:EA_CLON` puesto, y **sin tocar el teclado ni el mouse mientras corren**:

```powershell
cd C:\EA\p150; $env:EA_CLON = 'C:\EA\p150'
powershell -ExecutionPolicy Bypass -File Pruebas\CapturarReforma.ps1 -Escala 150;            "1: $LASTEXITCODE"
powershell -ExecutionPolicy Bypass -File tools\CapturasInstructivo\VerificarEscala.ps1 -Nombre 150; "3: $LASTEXITCODE"
```

- Las dos tienen que terminar en **0**. Anotá los códigos. `CapturarReforma.ps1` se niega a seguir si Windows no informa
  144 DPI. `VerificarEscala.ps1` abre la aplicación como Paula y arma el paquete máximo sola: **no toques nada** mientras
  corre (un minuto).
- **No corras** `CapturarReforma.ps1 -Escala 150 -Respaldo` (T-188): hoy falla también a 100 %, por causas que no son de
  escala.
- Las imágenes quedan en `C:\EA\p150\TestResults\Capturas-Reforma\150` y en `C:\EA\p150\docs\capturas\escalado`
  (`escala-150.txt` dice qué se comprobó).
- **Mirá cada imagen.** El código de salida no ve si algo está cortado. Revisá que no falte nada abajo ni a la derecha, que
  los botones de abajo estén a la vista y que no haya textos encimados ni barras de desplazamiento de más. Anotá el nombre
  de la imagen que esté mal.

## 3. A mano, unos 10 minutos

Abrí `C:\EA\p150\Visual\bin\Debug\Visual.exe` con doble clic. Su configuración apunta a `BddEventAura_Pruebas`, que
quedó armada en el paso 0.3.

| Qué | Qué mirar |
|---|---|
| Acceso: escribí el mail sin hacer clic antes (T-144) | El texto aparece en «Mail» |
| Cliente: catálogo, ficha, armador con el paquete máximo y Pago | El total y «Continuar al pago» se ven sin desplazar la ventana maximizada |
| Organizador: Control de ingreso | El título y el campo, enteros |
| Administrador: inicio y Reportes globales | Gráfico, tabla y botones enteros |
| **JC-R12** (`docs/PRUEBAS-PENDIENTES.md`): lo mismo sin WebView2 | Queda pendiente hasta que se arregle T-188 |

## 4. Las dos capturas del documento (51 y 52)

```powershell
cd C:\EA\p150; $env:EA_CLON = 'C:\EA\p150'
powershell -ExecutionPolicy Bypass -File tools\RearmarDemostracion.ps1 -Base BddEventAura_Capturas_Demostracion
powershell -ExecutionPolicy Bypass -File tools\Pantallas\Tomar.ps1 -Escala 150 -Base BddEventAura_Capturas_Demostracion
```

- `RearmarDemostracion.ps1` borra y crea **solo** bases cuyo nombre termina en `_Demostracion`. No toca `BddEventAura`.
- El script abre la aplicación como Paula y se detiene en cada captura. Armá el paquete máximo: 2 entradas por sector, los
  cuatro servicios y el seguro. **Maximizá la ventana** y apretá Enter en la terminal. A 150 % quedan unos 690 píxeles
  útiles de alto, y la ventana de 1200 × 760 del resto de las capturas no entra.
- Las dos imágenes quedan en `C:\EA\p150\docs\capturas\final`. Copialas al repositorio:

  ```powershell
  Copy-Item C:\EA\p150\docs\capturas\final\*150* (Join-Path $repo 'docs\capturas\final')
  ```

## 5. Volver a 100 %. No te lo saltees

1. Configuración → Pantalla → Escala → **100 %**.
2. Cerrá sesión y volvé a entrar. El comando del paso 1.3 tiene que decir **96**.
3. Abrí la aplicación una vez y comprobá que «Mi cuenta» se vea como siempre.
4. **Los agentes no corren nada hasta este punto.** Si Windows queda al 150 %, la batería de Codex o de Claude Code falla
   por motivos de escala.

## 6. Qué anotar

Agregalo al final de `docs/DECISIONES-PARA-JC-2026-11-30.md`, o pasáselo a Claude Code:

```text
150 %: commit ______  fecha ______
DPI informado en 1.3: ____   en 5.2: ____
Códigos de salida del paso 2:  1 = __   3 = __
Imágenes con problemas (nombre y qué se ve):
A mano (paso 3): bien / mal, y qué:
Capturas 51 y 52 copiadas: sí / no
```

Con eso, Claude Code pasa a «sí» el renglón 12 o abre un ticket por cada problema. **Si algo falla a 150 %, no es
bloqueante para `muestra-5`:** se declara en el documento como limitación, salvo que deje una pantalla sin poder usarse.

## Si algo sale mal

| Qué pasa | Qué hacer |
|---|---|
| El paso 1.3 dice 96 | Cerrá sesión en Windows. Reiniciar la terminal no alcanza |
| `CapturarReforma.ps1` dice que no es 144 | Lo mismo |
| No compila en el paso 0.3 | Revisá que la ruta sea `C:\EA\p150`, que es corta, y que tengas Visual Studio 2022 con .NET 4.8 |
| `Tomar.ps1` abre una versión vieja | Falta `$env:EA_CLON` en esa terminal (paso 0.4) |
| Una ventana tapa la aplicación durante el paso 2 | El script puede capturar la ventana equivocada. Cerrala y repetí ese script |
| Querés cortar a la mitad | Pasá directo al paso 5. Lo hecho hasta ahí sirve igual |
