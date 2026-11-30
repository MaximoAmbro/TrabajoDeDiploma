# Vistas web locales (arquitectura)

**Notas.** Verificado en `Visual/Web/PanelWeb.cs` y `PanelWebMotor.cs` de `f066baa`, y releído en `f73472b`; si el código final cambia el host
o el filtro, hay que volver a leerlos. Los tiempos salen de `docs/verificaciones/carga-webview2-20261130.md`.
Reemplaza a los textos 1 y 2 de `docs/CIERRE-DOCUMENTO.md`, sección 4, que nombran la dirección `eventaura.local`:
**ya no existe**. Las alternativas descartadas son el razonamiento de Claude Code, no una decisión documentada en su
momento: JC las confirma o las quita.

## Texto para el documento

### Vistas web locales

La capa de presentación está construida con Windows Forms. Dentro de ella, [[DATO: cantidad de pantallas con vista
web en el código congelado]] pantallas muestran su contenido como una página web local, alojada en un control
WebView2: el componente de Microsoft que incorpora el motor de Microsoft Edge en una aplicación de escritorio. Son
trece páginas HTML, con sus estilos y su código JavaScript, que se instalan con la aplicación en la carpeta `Web`. No
hay un servidor, y las páginas no necesitan conexión a Internet.

**Por qué se eligió.** El armado del paquete es el diferencial del sistema: varias elecciones que cambian un mismo
total, y un esquema de sectores. Con los controles estándar de Windows Forms, resolver esa pantalla, y que todas
compartieran tipografía, espaciado, estados y movimiento, exigía dibujar los controles uno por uno. Los estilos web lo
expresan en un solo lugar. Se consideraron tres alternativas [[DATO: JC confirma]]:

| Alternativa | Por qué no |
|---|---|
| Mantener Windows Forms con controles dibujados a mano | Cada componente repite el dibujo, los estados y la accesibilidad |
| Reescribir la presentación en WPF | Obliga a rehacer las veinticinco pantallas y sus pruebas |
| Convertir el sistema en una aplicación web | Cambia la arquitectura: agrega un servidor, sesiones y despliegue |

WebView2 permite cambiar una pantalla por vez, sin tocar las otras capas.

**Por qué no cambian las capas.** La página no conoce al negocio ni a los datos. El formulario obtiene la información
de los gestores y se la entrega como un objeto JSON. La página la dibuja y devuelve mensajes simples, por ejemplo «se
eligió el evento 12», que atiende el formulario en C#. No se expone ningún objeto de la aplicación al código de la
página. La capa de presentación sigue sin abrir conexiones y sin contener SQL, y las reglas se verifican en la capa de
negocio, también cuando la página ya las mostró.

**Host virtual.** Las páginas se sirven con la dirección `https://appassets.example/`, que WebView2 asocia a la
carpeta local. El dominio `.example` está reservado para documentación y pruebas (RFC 2606), de modo que
no puede pertenecer a un sitio real. La primera versión usaba un nombre terminado en `.local`, reservado para la resolución
por multidifusión (RFC 6762), y cada vista tardaba unos dos segundos en abrirse. Un banco de pruebas independiente
mostró que la navegación bajaba de 2039 a unos 70 milisegundos con solo cambiar ese nombre. En la aplicación, las vistas
medidas pasaron de 2110–2580 a 133–588 milisegundos.

**Restricciones.** El control:
- solo navega a la página que se le pidió, y cancela cualquier otra navegación;
- rechaza toda petición fuera de la dirección local;
- no abre ventanas, no descarga archivos y no concede permisos;
- tiene apagadas las herramientas de desarrollo, el menú contextual y los atajos del navegador.

**Respaldo en Windows Forms.** Cada vista conserva su versión en Windows Forms. Si falta el componente WebView2 o sus
bibliotecas, o si la página no se puede dibujar, la pantalla usa esa versión. La clase que contiene los tipos de
WebView2 se carga por reflexión: si falta una biblioteca, la falla queda contenida y no llega al usuario como un error.
Se comprobó de dos maneras: un caso automático que quita físicamente las bibliotecas (CP-359), y la ejecución de
catorce pantallas en una copia del programa sin ellas, el 26/11/2026.

**Ciclo de vida.** Las vistas comparten un entorno de WebView2 y reutilizan el control, en lugar de crear uno por
pantalla. La medición lo justifica: sin liberar los controles, la segunda vuelta por catorce vistas pasa de 18 a 32
procesos y de 495 a 870 MB; con un control reutilizado quedan 5 procesos y unos 200 MB.

**Límite conocido.** [[DATO: JC decide si se declara. Sin WebView2, el aspecto es el de las pantallas originales, y el
respaldo no se verificó a 144 DPI (T-02)]].

### Para la bibliografía

Con el formato de las entradas de Microsoft que ya están:

> Microsoft. (2026). Introducción a Microsoft Edge WebView2. Microsoft Learn.
> https://learn.microsoft.com/microsoft-edge/webview2/
>
> Microsoft. (2026). Using local content in WebView2 apps. Microsoft Learn.
> https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/working-with-local-content
>
> Microsoft. (2026). CoreWebView2.SetVirtualHostNameToFolderMapping Method. Microsoft Learn.
> https://learn.microsoft.com/en-us/dotnet/api/microsoft.web.webview2.core.corewebview2.setvirtualhostnametofoldermapping
>
> Eastlake, D. y Panitz, A. (1999). Reserved Top Level DNS Names (RFC 2606). IETF.
> https://www.rfc-editor.org/rfc/rfc2606
>
> Cheshire, S. y Krochmal, M. (2013). Multicast DNS (RFC 6762). IETF. https://www.rfc-editor.org/rfc/rfc6762

[[DATO: fecha de consulta de cada enlace, si la cátedra la pide]]. Los enlaces segundo y tercero se ubicaron con una búsqueda el
30/11; los otros tres son las direcciones oficiales conocidas y conviene abrirlos antes de pegarlos.
