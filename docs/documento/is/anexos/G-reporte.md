# Anexo G — Reporte

## Reporte implementado: RPT-01, ventas por evento

El sistema tiene cinco reportes de gestión (RF-11). Se documenta a fondo RPT-01, que responde cuánto vendió cada evento.

Tabla: Catálogo de reportes

| Cód. | Reporte | Período aplicado a | Filtros |
|---|---|---|---|
| RPT-01 | Ventas por evento | Fecha del evento | Categoría |
| RPT-02 | Ranking de paquetes | Fecha del evento | Evento |
| RPT-03 | Usuarios por nivel de fidelidad | Ventana móvil de 12 meses hasta una fecha de corte | Fecha de corte |
| RPT-04 | Adopción de seguros y suscripciones | Fecha de compra; inicio de la suscripción | — |
| RPT-05 | Demanda insatisfecha | Fecha del evento | Evento agotado |


**Perfiles.** El Administrador ve los reportes globales; el Organizador, los de sus propios locales (RN-34, RN-49).

**Indicadores de RPT-01.**

Tabla: Indicadores de RPT-01

| Indicador | Fórmula | Unidad |
|---|---|---|
| Entradas vendidas | Σ entradas `Confirmada` | unidades |
| Ingreso bruto por entradas | Σ precio × cantidad, entradas `Confirmada` | $ |
| Ticket promedio | Ingreso bruto ÷ entradas vendidas | $ |
| % de ocupación | Entradas vendidas ÷ capacidad total × 100 | % |


Un divisor 0 da 0 % (o «—» en el ticket promedio): un evento sin ventas aparece con 0 entradas y no desaparece.

**Diseño.** `Reporte` es abstracta; `ReporteVentasPorEvento` declara sus `Encabezados`, la consulta (`Obtener`) y la `Lectura`, un párrafo calculado a partir de los datos. `GestorReportes.Exportar(reporte, IExportador, ruta)` obtiene los datos y los entrega al exportador. `ExportadorPDF` (iText) arma el PDF; un exportador a Excel sería otra clase que implemente `IExportador`, sin tocar ningún reporte (anexo F).

**PDF de salida.**

Tabla: Zonas del PDF

| Zona | Contenido |
|---|---|
| Encabezado | «EventAura», título, código y período |
| Filtros | Filtros aplicados y quién lo pidió |
| Tabla | Encabezado repetido en cada página, números a la derecha, fila de totales en negrita |
| Lectura | Párrafo calculado a partir de los datos |
| Pie | Fecha y hora de emisión, «Página N de M», nombre del archivo y QR de verificación |


El nombre es `EVAU_RPT01_AAAAMMDD-inicio_AAAAMMDD-fin.pdf`, en la carpeta de documentos del usuario. El detalle completo de los cinco reportes está en `docs/05-reportes.md`.

![Pantalla de reportes del Organizador con RPT-01](../../../capturas/final/reportes.png)

La figura muestra la pantalla desde la que se exporta, con las barras por evento, por categoría y por fecha de evento (`Visual/Web/datos.js`). El PDF exportado lleva la tabla y la lectura, sin gráficos, y se abre durante la demostración.
