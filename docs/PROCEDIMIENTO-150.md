# Windows al 150 %: pruebas a 144 DPI y las dos capturas que faltan

Lo hace JC, con la escala real. Claude Code no cambia la escala de Windows. Son unos 25 minutos. Hasta que se haga, los
144 DPI figuran como **no verificado** (T-02, renglón 12 del congelamiento).

## Antes

1. Codex y Claude Code parados: sin `.escritorio.lock`, sin `Visual.exe` y sin pruebas corriendo.
2. El código es el congelado: `git status` limpio en `Visual/`, `Repo/`, `Datos/` y `Pruebas/`, y anotás `git rev-parse --short HEAD`.
3. Guardá lo abierto. En **Windows al 100 %**, compilá y corré la batería: deja los binarios y apunta las pruebas a tu servidor.

   ```powershell
   powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
   ```

## 1. Pasar a 150 %

1. Configuración → Sistema → Pantalla → Escala → **150 %**, en el monitor principal.
2. **Cerrá sesión en Windows y volvé a entrar.** Visual.exe toma la escala con la que se inició la sesión.
   Sin esto mide 96 DPI estirado, y la prueba no vale.
3. Comprobá, en una terminal nueva, que diga **144**:

   ```powershell
   Add-Type -AssemblyName System.Drawing; [Drawing.Graphics]::FromHwnd([IntPtr]::Zero).DpiX
   Add-Type 'using System.Runtime.InteropServices; public class D { [DllImport("user32.dll")] public static extern uint GetDpiForSystem(); [DllImport("user32.dll")] public static extern bool SetProcessDPIAware(); }'
   [void][D]::SetProcessDPIAware(); [D]::GetDpiForSystem()
   ```

   Vale el segundo número: el primero puede decir 96 porque PowerShell no conoce la escala.

## 2. Los casos a 144 DPI

No toques el teclado ni el mouse mientras corren.

```powershell
# Las pantallas, con la vista web (CP-357)
powershell -ExecutionPolicy Bypass -File Pruebas\CapturarReforma.ps1 -Escala 150
# Las mismas, sin las bibliotecas de WebView2: el respaldo en Windows Forms
powershell -ExecutionPolicy Bypass -File Pruebas\CapturarReforma.ps1 -Escala 150 -Respaldo
# La compra con el paquete máximo
powershell -ExecutionPolicy Bypass -File tools\CapturasInstructivo\VerificarEscala.ps1 -Nombre 150
```

- **Pasa** si los tres terminan con código 0 (`$LASTEXITCODE`). El primero se niega a seguir si Windows no informa 144.
- Las imágenes quedan en `TestResults\Capturas-Reforma\150` y `150-Respaldo`, y en `docs\capturas\escalado`.
- **Mirá las imágenes:** nada cortado, los botones de abajo a la vista y ningún texto encimado. El código de salida no ve todo eso.

## 3. A mano

- **JC-R12** (`docs/PRUEBAS-PENDIENTES.md`): catálogo, compra, reportes e inicio del Administrador sin WebView2.
- Con la vista web: armar un paquete y llegar al Pago. El total y «Continuar al pago» se ven sin desplazar la ventana.

## 4. Las dos capturas del documento (51 y 52)

```powershell
tools\RearmarDemostracion.ps1 -Base BddEventAura_Capturas_Demostracion
powershell -ExecutionPolicy Bypass -File tools\Pantallas\Tomar.ps1 -Escala 150 -Base BddEventAura_Capturas_Demostracion
```

El script abre la aplicación como Paula y se detiene en cada captura. Armás el paquete máximo (2 entradas por sector, los cuatro
servicios y el seguro), **maximizás la ventana** y apretás Enter en la terminal. Con 1080 px de alto, al 150 % quedan unos 690
píxeles útiles: la ventana de 1200 × 760 del resto de las capturas no entra.

## 5. Volver a 100 %

1. Configuración → Pantalla → Escala → **100 %**.
2. Cerrá sesión y volvé a entrar. El paso 1.3 tiene que decir **96**.
3. Abrí la aplicación una vez y mirá que «Mi cuenta» se vea como siempre.
4. Anotá en `docs/DECISIONES-PARA-JC-2026-11-30.md` el commit, los tres códigos de salida y lo que viste. Con eso, Claude Code pasa a
   «sí» el renglón 12, o abre el ticket de lo que haya fallado.
