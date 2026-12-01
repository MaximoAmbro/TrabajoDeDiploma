# Medir el tiempo de carga de las pantallas

Scripts de Claude Code para medir cuánto tarda cada vista en pintarse y si pasa por un fotograma
negro. Los resultados del 27/11 están en `docs/verificaciones/carga-2026-11-27/`.

## Qué hace falta

- Un clon limpio en `%TEMP%\eaclon`, compilado con el commit que se quiere medir. `Abrir.ps1`
  copia el ejecutable de ahí cada vez y anota el hash.
- Una base `_Demostracion` en `.\SQLEXPRESS`, armada con la semilla de T-56 para que control de
  ingreso y revisión tengan datos.
- **No usar el escritorio mientras miden.** Capturan la pantalla.

## Cómo se corren

```powershell
. .\Fotogramas.ps1
$cli = .\MedirCliente.ps1 -Base BddEventAura_T56_Demostracion -Salida C:\temp\carga -Vueltas 3
$org = .\MedirRol.ps1 -Mail organizador@eventaura.com -Clave Cliente123 -Prefijo org -Salida C:\temp\carga `
       -Items ([ordered]@{ 'Mis locales'=187; 'Control de ingreso'=299; 'Listas de espera'=339; 'Reportes'=411 })
```

## Qué miden

**Captura:** la pantalla entera cada unos 30 ms, desde el clic hasta 4 o 4,5 s después.

**Análisis:** se hace dentro del rectángulo de la ventana que queda al frente, sin la barra de
título.

**Columnas:**

| Columna | Qué es |
|---|---|
| Final (ms) | Desde el clic hasta el último cambio de más del 1 % de la ventana |
| Negro máx (%) | La mayor proporción de la ventana con píxeles casi negros (RGB < 30) |
| Con negro (ms) | Cuánto dura un negro de más del 10 % de la ventana |
| Tramos | Cada salto de más del 2 % entre dos fotogramas seguidos |

De cada tramo se guarda un fotograma.

**Limitación:** las coordenadas del menú son las de 1200 × 760 a 96 DPI. A 144 DPI hay que
medirlas de nuevo.

**Procesos:** `Abrir.ps1` anota en `pids-<base>.txt` el PID y la hora de inicio de cada `Visual.exe` que
lanza, y solo cierra esos. Para cerrar al terminar: `. .\Procesos.ps1; Cerrar-Propios <base>`.

## Guarda del escritorio

`Uia.ps1` carga `Guarda.ps1`. Todo clic, tecla y captura pasa por ahí: si al frente no hay un `Visual.exe`, si el punto
del clic es de otro programa, o si alguien usó el mouse o el teclado desde el último envío, lanza «ESCRITORIO:» y no
envía nada. El primer envío exige 180 segundos sin actividad (`EA_INACTIVO` lo cambia). No simula Alt ni le saca el
frente a un programa a pantalla completa. Antes de confiar en ella, comprobá que `[Guarda]` existe: el 01/12 falló al
crearse, el script siguió con el código viejo y un clic de prueba cayó en otra aplicación. Por eso se carga con
`$ErrorActionPreference = 'Stop'` y ya no queda otra función que haga clic.
