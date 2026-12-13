# B3: instalación limpia como la hará Máximo, desde `muestra-7` (13/12/2026, 18:55 a 19:15)

**Veredicto: se reproduce.** Con solo la guía y el README del tag, la demostración abre, el guion completo da las
cifras escritas y el tramo opcional también. Hay un problema de **documentación (P2, T-226)**: la guía y el README
que trae `muestra-7` dicen que se presenta `muestra-6` y mandan a clonar `muestra-6`.

## Qué se hizo

Clon nuevo desde GitHub en una ruta corta (`git clone -b muestra-7 …`; `git describe --tags` = `muestra-7`, `c7b5a89`).
No se usó nada que no esté en la guía o el README; la PC tenía Visual Studio 2022, SQL Server 2022 Express
(`.\SQLEXPRESS`, autenticación de Windows) y el runtime de WebView2.

| Paso | Resultado |
|---|---|
| `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1` (sin `-Servidor`) | Encontró `.\SQLEXPRESS`, rearmó la base, descargó los paquetes, compiló y abrió en «· Demostración». 2 eventos con ingreso abierto, 8 `EA-HOY`, TOTAL 60, 52 futuros |
| Guion, Cliente | Filtro, `Brisa`, Campo, 2 entradas + Hospedaje + Traslado = **$ 111.625** (SQL: compra 661 Confirmada, base 50.000, descuento 2.500, servicios 57.000, cargo 7.125). Segunda vuelta: frena en 4, con «ya tenés 2» y «Llegaste al máximo de 4» |
| Guion, Organizador | `EA-HOY-1-02`: válido y después «ya ingresó»; `EA-HOY-1-04` en Cumbia: «corresponde a otro evento». Brisa Norte con 2 vendidas |
| Guion, Administrador | Aprobar «Ciclo de cantautoras del río»; Auditoría con «Estado: En revisión → Estado: Publicado» (SQL igual); RPT-01, «El reporte se guardó en tu carpeta de documentos» |
| Tramo opcional | Filtro `plata`: 4 filas = 4 en SQL. `Resguardo.ps1 -Accion Preparar` sin elevar; Respaldar `-Demostracion`: 20 tablas, 4553 filas (SQL: 20 y 4553); Verificar correcta y la copia `_Verificacion` no queda (SQL: 0); sin `-Demostracion` se niega con salida 1 |
| `-CorreoReal` sin contraseña real | La prueba de conexión con una contraseña falsa responde «Gmail rechazó la cuenta o la contraseña de aplicación (no es la contraseña común de Gmail).» y pregunta si seguir en simulado. No se envió ningún correo |

## Hallazgos

- **T-226 (P2, documentación).** El tag se crea antes del commit que actualiza la guía, así que la guía que trae
  `muestra-7` dice «Para la demostración del 15/12 se usa `muestra-6`», «`muestra-7` no se creó», clona
  `-b muestra-6` y presenta «Qué es `muestra-6`… 546 de 546». El tramo opcional dice «solo con `JC-mejoras`».
  Quien siga el texto clona `muestra-6` y presenta la versión sin T-220/T-221. (Lo mismo pasaba con `muestra-6`.)
  **Arreglo:** en `JC-final`, escribir la guía y el README **ya** con `muestra-8` *antes* de pedir la verificación,
  para que el tag contenga la guía correcta. Si `muestra-8` no se crea, la línea correcta para `muestra-7` es la de
  `JC-mejoras` (`67c1374`).
- **T-227 (P3, interfaz).** Iniciar sesión: el orden de tabulación es Mail → «¿La olvidaste?» → Contraseña. Quien
  escribe el correo, Tab, la contraseña y Enter termina en «Recuperar contraseña». La guía dice «escribí la cuenta de
  Paula; Enter» sin decir cómo pasar a la contraseña.
- **T-228 (P3, guía).** La primera compilación imprime en amarillo `warning NU1903/NU1902` (vulnerabilidad conocida
  de `System.Security.Cryptography.Pkcs` 8.0.1). No afecta a la demostración, pero la guía no lo menciona.
- **Lo que la guía no dice y hace falta en una PC nueva:** requisitos (Git, Visual Studio 2022 o Build Tools con
  «Desarrollo de escritorio de .NET», que trae .NET Framework 4.8; SQL Server Express con autenticación de Windows;
  WebView2) y que la primera vez necesita internet para descargar los paquetes. Están en el README, no en la guía.

## Texto propuesto para la guía de `JC-final`

Encabezado y paso 1:

```markdown
# Guía para probar EventAura (`muestra-8`)
> **Para presentar el 15/12 se usa `muestra-8`.** Si `muestra-8` no existe en GitHub, usá `muestra-7`.

**Antes de empezar (una sola vez):** Git; Visual Studio 2022 (o Build Tools) con «Desarrollo de escritorio de .NET»,
que trae .NET Framework 4.8; SQL Server Express con autenticación de Windows; WebView2 (viene con Windows 11 y con
Edge). La primera compilación necesita internet para bajar los paquetes y muestra dos advertencias amarillas
`NU1903`/`NU1902` sobre un paquete de criptografía: son esperables, no frenan nada.

git clone -b muestra-8 https://github.com/MaximoAmbro/TrabajoDeDiploma.git C:\EventAura
git describe --tags             # tiene que decir muestra-8
```

Recorrido, fila 0:00: «**Iniciar sesión**, escribí `plata@eventaura.com`, **hacé clic en Contraseña** (con Tab pasa
antes por «¿La olvidaste?»), `Cliente123`, Enter».

Tramo opcional: reemplazar «solo con `JC-mejoras`» por «desde `muestra-7`».
