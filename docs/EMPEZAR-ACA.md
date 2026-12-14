# Empezar acá (Máximo)

Una página para arrancar. El detalle está en los documentos del punto 4.

## 1. Qué versión usar

- **La que dice la primera línea de `README.md` del tag más nuevo.** Es **`muestra-10`** (la B3 la verificó y etiquetó el 14/12; respaldo `muestra-9`).
  Los arreglos de la rama `JC-ajustes` (T-239 Mis entradas, T-229 Tab en Iniciar sesión, T-240 relieve de los
  botones) solo valen si la verificación independiente (B3) los etiqueta con un tag nuevo; si no hay tag nuevo, usá
  `muestra-9`.
- **Respaldo si algo falla:** el tag anterior. Para `muestra-10`, el respaldo es `muestra-9` (código anterior, 570/570).

```powershell
git clone -b muestra-10 https://github.com/MaximoAmbro/TrabajoDeDiploma.git C:\EventAura
cd C:\EventAura
git describe --tags        # tiene que decir el tag que clonaste
```

Carpeta corta (`C:\EventAura`): con una ruta larga no compila. «detached HEAD» es normal.

## 2. Requisitos (una sola vez)

Windows 10 u 11; Visual Studio 2022 o Build Tools con «Desarrollo de escritorio de .NET» (.NET Framework 4.8);
SQL Server Express con autenticación de Windows; WebView2 (viene con Windows 11 y Edge); internet la primera vez,
para bajar los paquetes. Las advertencias amarillas `NU1903`/`NU1902` son esperables.

## 3. Armar la demostración

**No abras la solución en Visual Studio mientras tanto:** la orden compila sola; no hace falta Visual Studio y así no
se mezclan dos compilaciones sobre la misma carpeta.

- **Correo simulado** (sin internet; el código de una cuenta nueva queda en `%LOCALAPPDATA%\EventAura\BandejaSimulada`):
  `powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1 -Servidor '<tu instancia>'`
- **Correo real** (el código llega al correo de quien crea la cuenta): agregá
  `-CorreoReal -Remitente '<cuenta de Gmail de EventAura>'`. La orden pide la **contraseña de aplicación**, que JC te
  pasa en privado: se escribe oculta, no se guarda en ningún archivo y hay que volver a escribirla cada vez.
- **Cuándo usar cada uno:** real, si hay internet y querés mostrar el correo llegando; simulado, en cualquier otro
  caso o si el real falla (la pantalla dice «No pudimos enviar el correo…»: cerrá y abrí con `-Simulado`).
- Tiene que decir «Problemas: ninguno» y 52 eventos, y la barra de título terminar en «· Demostración». Hacelo **el
  mismo día**: el control de ingreso cierra 12 horas después de que empieza cada evento.

Cuentas: `plata@eventaura.com` / `Cliente123`, `organizador@eventaura.com` / `Cliente123`,
`admin@eventaura.com` / `Admin1234`. Tarjeta de prueba: `4111 1111 1111 1111`, `12/29`, `123`.

**Probar el QR:** no hace falta un lector. Con `organizador@eventaura.com`, **Control de ingreso**, elegí **Peña de
los viernes** y **escribí el código** `EA-HOY-1-02` en el campo y Enter: «Ingreso válido». El mismo código otra vez:
«La entrada ya ingresó». El código de una entrada comprada se ve en **Mis entradas**, **Ver QR**.

## 4. Orden de lectura

1. `docs/GUION-PRESENTACION.md`: qué mostrar, qué decir, qué no tocar y el plan B.
2. `docs/GUIA-PRUEBA-MAXIMO.md`: el recorrido de 10 minutos para probarla en tu PC.
3. `docs/LO-DESTACADO-EVENTAURA.md`: qué destacar y preguntas del profesor, cada una con su archivo y caso de prueba.
4. `docs/LISTA-FINAL-PARA-MAXIMO.md` (en la rama `JC-docs`): los datos que faltan completar en el documento.

## 5. Si algo falla

No depures delante del jurado: pasá a las capturas de `docs/capturas/final/` (plan B, sección 5 del guion). Si la
versión no arranca en tu PC, cloná el tag de respaldo (punto 1) en otra carpeta y repetí el punto 3. El error queda en
`%LOCALAPPDATA%\EventAura\errores.log`.

## 6. Ensayo: tres vueltas

1. **Vuelta 1, con el guion abierto:** el recorrido completo de la sección 3 del guion, sin cronómetro. Anotá dónde dudaste.
2. **Vuelta 2, cronometrada:** repetí el punto 3 (base limpia) y hacé todo diciendo las frases en voz alta. Apuntá a 10 minutos.
3. **Vuelta 3, el día de la defensa, en la PC con la que presentás:** base limpia, correo en el modo que vas a usar,
   plan B abierto y minimizado. Al terminar, repetí el punto 3 para dejar la base sin la compra del ensayo.
