# Anexo D — Reporte

## Reporte implementado: RPT-02, ranking de paquetes

La entrega de Ingeniería de Software documenta RPT-01 (ventas por evento). Esta documenta **RPT-02**, que responde qué combinaciones de paquete elige realmente el cliente: es el reporte que mide el diferencial del sistema.

**Perfiles.** El Administrador ve el ranking global; el Organizador, el de sus propios locales (RN-34, RN-49).

**Cómo se arma la combinación.** No hay un catálogo de paquetes: el paquete vive en memoria y lo comprado queda en `CompraServicios`. Cada compra confirmada se clasifica por el conjunto de tipos de servicio que tiene (`Servicios.Tipo`) y el nombre se arma con los tipos presentes («Solo entrada», «Entrada + Hospedaje», etc.).

Tabla: Columnas e indicadores de RPT-02

| Columna | Contenido o fórmula | Unidad |
|---|---|---|
| Paquete | Combinación de tipos de servicio | texto |
| Composición | Servicios del catálogo que aparecen en esa combinación | texto |
| Unidades | Entradas de las compras con esa combinación | unidades |
| Ingreso total | Entradas más servicios, sin cargo por servicio ni seguro | $ |
| Participación | Unidades de la combinación ÷ unidades totales × 100 | % |

**Filtros.** Período por fecha del evento y, opcionalmente, un evento. La diferencia con el ingreso de RPT-01 es exactamente el importe de los servicios complementarios.

**Diseño.** `Reporte` es abstracta y declara `Encabezados`, `Obtener` y `Lectura`; `ReporteRankingPaquetes` las implementa, con la consulta en `RepositorioReportes.RankingPaquetes`. `GestorReportes.Exportar(reporte, IExportador, ruta)` obtiene los datos y los entrega al exportador, que arma el PDF con encabezado, filtros, tabla con totales y un párrafo de lectura calculado.

**Verificación.** CP-87 (filtros) y CP-88 (cinco combinaciones con sus porcentajes y el filtro por evento).

**Límite.** RPT-02 se muestra como tabla con su párrafo de lectura: los gráficos de barras existen solo en la vista en pantalla de RPT-01, y ningún PDF exportado los incluye.
