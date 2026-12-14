# Anexo F — Patrones de diseño

Se documentan solo los patrones que existen en el código. Cada uno tiene cuatro partes: tipo, problema que resuelve acá, dónde se aplica (clases y archivos) y motivo, con la evidencia del código.

## Singleton (creacional)

**Tipo.** GoF, creacional.

**Problema.** Los gestores guardan estado compartido (la sesión, los parámetros cargados) y los repositorios comparten la configuración de conexión. Si cada pantalla creara su propio gestor, la sesión iniciada en una no existiría en otra.

**Dónde se aplica.** 38 clases tienen constructor privado y propiedad estática `Instance`: los 20 gestores y servicios de `Repo/` (por ejemplo `GestorCompras`, `GestorSesion`, `PasarelaSimulada`, `GeneradorQR`) y `Conexion` con los 17 repositorios de `Datos/`.

**Motivo.** Es el estilo que pide la cátedra para gestores y repositorios, y es el que ya usaba el proyecto original.

**Evidencia.** `Repo/GestorCompras.cs`:

```
public static GestorCompras Instance { get { if (_instance == null) _instance = new GestorCompras(); return _instance; } }
private GestorCompras() { }
```

Uso: `GestorCompras.Instance.Iniciar(p, c)` en `FrmCompraCliente`. Limitación conocida: la inicialización no es segura entre hilos; no es un problema hoy porque la aplicación usa un solo hilo de interfaz y la batería no corre en paralelo.

![Singleton y Repository en la compra](../../../diagramas/clases-8a-patron-singleton-repository.png)

## Strategy (comportamiento)

**Tipo.** GoF, comportamiento.

**Problema.** El mismo reporte se exporta a PDF, y mañana a Excel; el mismo código de verificación sale por correo real o por una bandeja simulada. Sin el patrón, los reportes y los flujos de cuenta tendrían un `if` por cada formato o canal.

**Dónde se aplica.**

Tabla: Estrategias existentes

| Estrategia | Interfaz | Variantes | Quién elige |
|---|---|---|---|
| Exportación de reportes | `IExportador` (`Repo/IExportador.cs`) | `ExportadorPDF` (`Visual/ExportadorPDF.cs`) | `frmReportes` la pasa a `GestorReportes.Exportar(r, new ExportadorPDF(), ruta)` |
| Envío de códigos | `IEnviadorCodigos` (`Repo/IEnviadorCodigos.cs`) | `EnviadorSimulado` y `EnviadorSmtp` (`Visual/EnviadorSmtp.cs`) | `SeleccionEnviadorCodigos.Actual`, fijado en `Program.cs` según el modo del lanzador |
| Verificación de identidad del organizador | `IVerificadorIdentidad` | `VerificadorIdentidadSimulado` y `VerificadorIdentidadExterno` | `SeleccionVerificadorIdentidad.Actual` |


**Motivo.** Cambiar el formato o el canal sin tocar los gestores que los usan. El envío de códigos se puede configurar en modo real (SMTP, con una cuenta dedicada) o simulado (bandeja en archivos, sin internet); la demostración puede usar cualquiera de los dos. El SMS siempre es simulado.

**Evidencia.** `GestorReportes.Exportar` llama `exp.Exportar(r, datos, ruta)` sin conocer la clase concreta; `ExportadorPDF` vive en `Visual` porque iText solo se referencia ahí y Negocio no depende de una librería de presentación.

**Código del patrón.** La interfaz (`Repo/IExportador.cs`) y el contexto (`Repo/GestorReportes.cs`):

```
public interface IExportador
{
    string Exportar(Reporte r, DataTable datos, string ruta);
}

public string Exportar(Reporte r, IExportador exp, string ruta)
{
    if (exp == null) throw new ArgumentNullException(nameof(exp));
    DataTable datos = Ejecutar(r);
    return exp.Exportar(r, datos, ruta);
}
```

![Strategy de exportación de reportes](../../../diagramas/clases-8b-patron-strategy.png)

![Strategy de envío de códigos](../../../diagramas/clases-8d-patron-strategy-cuenta.png)

## Repository (de acceso a datos; no es un patrón GoF)

Los 17 repositorios de `Datos/` encapsulan el SQL de cada entidad y heredan de `RepositorioBase` (apertura de conexión, parámetros y lecturas tipadas). Los gestores no ven una conexión.

## Jerarquía de reportes

`Reporte` es una clase abstracta con cinco derivadas (`ReporteVentasPorEvento`, `ReporteRankingPaquetes`, `ReporteUsuariosPorNivel`, `ReporteAdopcionBeneficios`, `ReporteDemandaInsatisfecha`): cada una declara sus encabezados y su consulta. Es polimorfismo por herencia, no un patrón GoF adicional.

![Jerarquía de reportes](../../../diagramas/clases-8c-jerarquia-reportes.png)

@@incluir comun/decorator.md :: ## Decorator :: :: 0

## Candidato descartado: PanelWeb

Los Requerimientos del Proyecto 2023 piden al menos tres patrones GoF, uno de cada tipo, y el código tiene los tres: Singleton, Strategy y Decorator. Hubo además un candidato que **no se declara como patrón**:

`PanelWeb` envuelve a `PanelWebMotor` (el control WebView2), expone los mismos métodos principales (`Cargar`, `Actualizar`, `CapturarAsync`), lo crea recién al cargar y vuelve al formulario original si falla. Se parece a un Proxy virtual o a una Fachada, pero no cumple el patrón con rigor: no hay una interfaz común declarada entre los dos, la clase envuelta es una sola y `PanelWeb` llega al motor por reflexión (`Type.GetType`, `GetMethod().Invoke`). Declararlo como patrón sería afirmar más de lo que el código muestra.

Los anexos de cada materia piden detallar un patrón implementado; se detallan los tres.

Hubo una versión anterior del documento (Parcial 2 del 27/10) que declaraba un Composite de permisos y un Strategy de fidelización sobre clases que no existen en el código. Esta versión no los repite: la hoja de seguimiento registra la corrección.
