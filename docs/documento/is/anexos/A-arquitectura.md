# Anexo A — Arquitectura

## Capas y reglas de dependencia

EventAura es una aplicación de escritorio de cuatro capas. Cada capa solo conoce a la siguiente, y la regla se verifica en el código: `Negocio` no referencia `System.Windows.Forms` y no hay texto SQL fuera de `Datos`.

![Arquitectura de cuatro capas](../../../diagramas/arquitectura-capas.png)

Tabla: Capas del sistema

| Capa | Proyecto (carpeta) | Responsabilidad | Regla de dependencia |
|---|---|---|---|
| Visual | `Visual` (`Visual/`), .NET Framework 4.8 | Formularios WinForms y 17 vistas web alojadas en WebView2 | Solo habla con Negocio; nunca abre una conexión ni escribe SQL |
| Negocio | `Repositorio` (`Repo/`), namespace `Negocio`, netstandard2.0 | 18 gestores con las reglas de negocio; devuelve resultados o lanza excepciones de dominio | No muestra mensajes ni referencia WinForms |
| Datos | `Datos`, netstandard2.0 | 17 repositorios y `Conexion`; único lugar con `SqlCommand` y texto SQL, siempre con parámetros | Solo lo llama Negocio |
| Entidades | `Entidades` (`Entidade/`), netstandard2.0 | Objetos simples y enumeraciones; sin lógica | No referencia a nadie |


La base es SQL Server. Los importes son `decimal`; los valores numéricos de las reglas no están en el código sino en la tabla `Parametros`.

## Vistas web alojadas (WebView2)

Las pantallas del cliente y del organizador son páginas HTML locales (17 archivos en `Visual/Web/`) que se muestran dentro de un formulario con `PanelWeb`, que crea y maneja `PanelWebMotor` (control WebView2). Los datos viajan de Negocio a la página como un modelo y los eventos de la página (por ejemplo «continuar») vuelven al formulario; la lógica de negocio no está en la página. Las páginas se cargan con una política de contenido restrictiva (`default-src 'none'`): sin navegación externa, descargas ni permisos, y los datos se insertan como texto.

**Respaldo.** Si el motor web no está disponible, `PanelWeb` avisa («Vista web no disponible») y muestra el formulario Windows Forms original de esa pantalla. Es una decisión de diseño para que la defensa no dependa de un componente externo (riesgo R-02, anexo D).

## Despliegue

La aplicación corre en una sola PC con acceso directo a SQL Server (cuenta de Windows). Los dos `App.config` guardan la cadena de conexión de cada máquina y no se publican. El lanzador de la demostración (`tools/IniciarDemostracion.ps1`) arma una base de demostración y abre la aplicación con correo real o simulado (anexo B, aclaración A-2).

## Decisiones de arquitectura

Tabla: Decisiones de arquitectura

| Decisión | Motivo | Consecuencia |
|---|---|---|
| Cuatro capas con dependencia en un solo sentido | Poder probar las reglas sin interfaz | La batería ejecuta Negocio y Datos contra una base propia |
| Un gestor Singleton por área | Estado compartido de sesión y de caché de parámetros | 38 clases con `Instance` (anexo F) |
| Vistas web con respaldo WinForms | Aspecto moderno sin perder la pantalla original | Dos implementaciones de cada pantalla migrada |
| Reglas numéricas en `Parametros` | Cambiar una regla sin recompilar | Un parámetro, el tope de 5 códigos por hora, sigue fijo en el código (T-141) |

