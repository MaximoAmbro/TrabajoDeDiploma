/* Comprobación de la base de demostración. Solo lee: no cambia nada.
   La corre tools/RearmarDemostracion.ps1 al final; también se puede abrir en SSMS sobre una base
   que termine en _Demostracion. Devuelve tres resultados:
   1. eventos por categoría y por estado de venta;
   2. totales (cartelera, catálogo, agotados, pocas entradas, portadas, compras, clientes por nivel);
   3. problemas: una fila por dato roto. **Tiene que salir vacío.**
   Estados de venta: los mismos criterios que la tarjeta del catálogo (Visual/Componentes/TarjetaEvento.cs):
   agotado = ningún sector con lugar; pocas entradas = todos los sectores con lugar tienen como mucho
   el 10 % de su capacidad (mínimo 1). */
SET NOCOUNT ON;
DECLARE @ahora DATETIME = GETDATE();
DECLARE @horasDespues INT = ISNULL((SELECT CAST(Valor AS INT) FROM Parametros WHERE Clave = 'INGRESO_HORAS_DESPUES'), 12);

DECLARE @cupo TABLE (Evento INT, Capacidad INT, Quedan INT);
INSERT @cupo
SELECT x.EventoID, x.Capacidad,
       x.Capacidad - (SELECT COUNT(*) FROM Entradas en WHERE en.ID_Sector = x.ID AND en.Estado IN ('Pendiente', 'Confirmada'))
FROM Sectores x;

DECLARE @estado TABLE (ID INT PRIMARY KEY, Categoria VARCHAR(20), EstadoVenta VARCHAR(20));
INSERT @estado
SELECT e.ID, ISNULL(e.Categoria, '(sin categoría)'),
       CASE WHEN e.Estado = 'EnRevision' THEN 'En revisión'
            WHEN e.Estado = 'Borrador' THEN 'Borrador'
            WHEN e.Estado = 'Suspendido' THEN 'Suspendido'
            WHEN e.Fecha < DATEADD(HOUR, -@horasDespues, @ahora) THEN 'Ya pasó'
            WHEN e.Fecha <= @ahora THEN 'En curso'
            WHEN NOT EXISTS (SELECT 1 FROM @cupo c WHERE c.Evento = e.ID AND c.Quedan > 0) THEN 'Agotado'
            WHEN NOT EXISTS (SELECT 1 FROM @cupo c WHERE c.Evento = e.ID AND c.Quedan > 0
                             AND c.Quedan > IIF(c.Capacidad / 10 > 1, c.Capacidad / 10, 1)) THEN 'Pocas entradas'
            ELSE 'Disponible' END
FROM Eventos e;

-- 1. Eventos por categoría y estado de venta.
SELECT Categoria, Disponible, [Pocas entradas], Agotado, Suspendido, [En curso], [Ya pasó], [En revisión], Total
FROM (
SELECT Categoria,
       SUM(IIF(EstadoVenta = 'Disponible', 1, 0))     AS Disponible,
       SUM(IIF(EstadoVenta = 'Pocas entradas', 1, 0)) AS [Pocas entradas],
       SUM(IIF(EstadoVenta = 'Agotado', 1, 0))        AS Agotado,
       SUM(IIF(EstadoVenta = 'Suspendido', 1, 0))     AS Suspendido,
       SUM(IIF(EstadoVenta = 'En curso', 1, 0))       AS [En curso],
       SUM(IIF(EstadoVenta = 'Ya pasó', 1, 0))        AS [Ya pasó],
       SUM(IIF(EstadoVenta = 'En revisión', 1, 0))    AS [En revisión],
       COUNT(*) AS Total
FROM @estado GROUP BY Categoria
UNION ALL
SELECT 'TOTAL', SUM(IIF(EstadoVenta = 'Disponible', 1, 0)), SUM(IIF(EstadoVenta = 'Pocas entradas', 1, 0)),
       SUM(IIF(EstadoVenta = 'Agotado', 1, 0)), SUM(IIF(EstadoVenta = 'Suspendido', 1, 0)),
       SUM(IIF(EstadoVenta = 'En curso', 1, 0)), SUM(IIF(EstadoVenta = 'Ya pasó', 1, 0)),
       SUM(IIF(EstadoVenta = 'En revisión', 1, 0)), COUNT(*)
FROM @estado) t
ORDER BY IIF(Categoria = 'TOTAL', 1, 0), Categoria;

-- 2. Totales.
SELECT Dato, Valor FROM (VALUES
 (1, 'Eventos de cartelera (publicados o suspendidos)', (SELECT COUNT(*) FROM Eventos WHERE Estado IN ('Publicado', 'Suspendido'))),
 (2, 'Eventos futuros en el catálogo', (SELECT COUNT(*) FROM Eventos WHERE Estado = 'Publicado' AND Fecha > @ahora)),
 (2.5, 'Eventos del catálogo en los próximos 7 días', (SELECT COUNT(*) FROM Eventos WHERE Estado = 'Publicado' AND Fecha > @ahora AND Fecha < DATEADD(DAY, 7, @ahora))),
 (3, 'Categorías en cartelera', (SELECT COUNT(DISTINCT Categoria) FROM Eventos WHERE Estado IN ('Publicado', 'Suspendido'))),
 (4, 'Ciudades con eventos', (SELECT COUNT(DISTINCT LTRIM(RIGHT(l.Direccion, CHARINDEX(',', REVERSE(l.Direccion)) - 1)))
                              FROM Locales l JOIN Eventos e ON e.LocalID = l.ID WHERE CHARINDEX(',', l.Direccion) > 0)),
 (5, 'Organizadores con eventos futuros', (SELECT COUNT(DISTINCT l.PropietarioID) FROM Eventos e JOIN Locales l ON l.ID = e.LocalID
                                           WHERE e.Estado = 'Publicado' AND e.Fecha > @ahora)),
 (6, 'Eventos con portada', (SELECT COUNT(*) FROM Eventos WHERE ImagenPortada IS NOT NULL)),
 (7, 'Eventos sin portada', (SELECT COUNT(*) FROM Eventos WHERE ImagenPortada IS NULL)),
 (8, 'Compras confirmadas', (SELECT COUNT(*) FROM Compras WHERE Estado = 'Confirmada')),
 (9, 'Entradas vendidas', (SELECT COUNT(*) FROM Entradas WHERE Estado IN ('Pendiente', 'Confirmada'))),
 (10, 'Clientes Bronce', (SELECT COUNT(*) FROM Usuario WHERE TipoUsuario = 'Cliente' AND Nivel = 'Bronce')),
 (11, 'Clientes Plata', (SELECT COUNT(*) FROM Usuario WHERE TipoUsuario = 'Cliente' AND Nivel = 'Plata')),
 (12, 'Clientes Oro', (SELECT COUNT(*) FROM Usuario WHERE TipoUsuario = 'Cliente' AND Nivel = 'Oro')),
 (13, 'Compras confirmadas de oro@ en 12 meses', (SELECT COUNT(*) FROM Compras c JOIN Usuario u ON u.ID = c.ID_Usuario
                                                 WHERE u.Mail = 'oro@eventaura.com' AND c.Estado = 'Confirmada'
                                                   AND c.FechaCompra >= DATEADD(MONTH, -12, @ahora))),
 (14, 'Precio mínimo de un sector en cartelera', (SELECT CAST(MIN(x.Precio) AS INT) FROM Sectores x JOIN Eventos e ON e.ID = x.EventoID
                                                 WHERE e.Estado IN ('Publicado', 'Suspendido'))),
 (15, 'Precio máximo de un sector en cartelera', (SELECT CAST(MAX(x.Precio) AS INT) FROM Sectores x JOIN Eventos e ON e.ID = x.EventoID
                                                 WHERE e.Estado IN ('Publicado', 'Suspendido')))
) AS t(Orden, Dato, Valor) ORDER BY Orden;

-- 3. Problemas. Tiene que salir vacío.
DECLARE @problemas TABLE (Tabla VARCHAR(20), ID INT, Problema NVARCHAR(200));
-- Texto roto: «?» en lugar de una letra, carácter de reemplazo (U+FFFD) o UTF-8 leído como
-- Latin-1 («Ã», «Â»). Se compara en binario: con la intercalación de la base, U+FFFD no pesa y
-- coincidiría con todo.
WITH textos AS (
    SELECT 'Eventos' AS Tabla, ID, CAST(Nombre AS NVARCHAR(MAX)) + N' | ' + ISNULL(Descripcion, N'') AS Texto FROM Eventos
    UNION ALL SELECT 'Locales', ID, CAST(Nombre + ' | ' + Direccion AS NVARCHAR(MAX)) FROM Locales
    UNION ALL SELECT 'Sectores', ID, CAST(Nombre AS NVARCHAR(MAX)) FROM Sectores
    UNION ALL SELECT 'Usuario', ID, CAST(Nombre + ' ' + Apellido AS NVARCHAR(MAX)) FROM Usuario)
INSERT @problemas
SELECT Tabla, ID, N'Texto roto: ' + LEFT(Texto, 150) FROM textos
WHERE Texto COLLATE Latin1_General_100_BIN2 LIKE N'%[?' + NCHAR(65533) + N'ÃÂ]%'
-- Nulos y vacíos.
UNION ALL SELECT 'Eventos', ID, N'Falta nombre, fecha, categoría, local o descripción' FROM Eventos
WHERE NULLIF(LTRIM(Nombre), '') IS NULL OR Fecha IS NULL OR Categoria IS NULL OR LocalID IS NULL
   OR NULLIF(LTRIM(Descripcion), N'') IS NULL
UNION ALL SELECT 'Locales', ID, N'Falta nombre o dirección, o la dirección no termina en «, Ciudad»' FROM Locales
WHERE NULLIF(LTRIM(Nombre), '') IS NULL OR NULLIF(LTRIM(Direccion), '') IS NULL OR CHARINDEX(',', Direccion) = 0
UNION ALL SELECT 'Sectores', ID, N'Precio o capacidad fuera de rango' FROM Sectores
WHERE Precio IS NULL OR Precio <= 0 OR Capacidad IS NULL OR Capacidad < 0
-- Fechas absurdas: más de un año hacia atrás o hacia adelante.
UNION ALL SELECT 'Eventos', ID, N'Fecha absurda: ' + CONVERT(NVARCHAR(16), Fecha, 120) FROM Eventos
WHERE Fecha < DATEADD(YEAR, -1, @ahora) OR Fecha > DATEADD(YEAR, 1, @ahora)
UNION ALL SELECT 'Compras', ID, N'Compra en el futuro o de hace más de un año' FROM Compras
WHERE FechaCompra > @ahora OR FechaCompra < DATEADD(YEAR, -1, @ahora)
-- Coherencia de cupo, capacidad, publicación y portada.
UNION ALL SELECT 'Sectores', x.ID, N'Más entradas vendidas que capacidad' FROM Sectores x
WHERE x.Capacidad < (SELECT COUNT(*) FROM Entradas en WHERE en.ID_Sector = x.ID AND en.Estado IN ('Pendiente', 'Confirmada'))
UNION ALL SELECT 'Eventos', e.ID, N'Los sectores superan la capacidad del local (RN-38)' FROM Eventos e JOIN Locales l ON l.ID = e.LocalID
WHERE (SELECT SUM(x.Capacidad) FROM Sectores x WHERE x.EventoID = e.ID) > l.Capacidad
UNION ALL SELECT 'Eventos', e.ID, N'Publicado sin sectores con capacidad' FROM Eventos e
WHERE e.Estado = 'Publicado' AND NOT EXISTS (SELECT 1 FROM Sectores x WHERE x.EventoID = e.ID AND x.Capacidad > 0)
UNION ALL SELECT 'Eventos', e.ID, N'Un sector posterior no es más barato que el anterior' FROM Eventos e
WHERE EXISTS (SELECT 1 FROM Sectores a JOIN Sectores b ON b.EventoID = a.EventoID AND b.ID > a.ID
              WHERE a.EventoID = e.ID AND b.Precio >= a.Precio)
UNION ALL SELECT 'Eventos', ID, N'Portada de más de 512 KB o que no es JPEG' FROM Eventos
WHERE ImagenPortada IS NOT NULL AND (DATALENGTH(ImagenPortada) > 524288 OR SUBSTRING(ImagenPortada, 1, 3) <> 0xFFD8FF)
UNION ALL SELECT 'Entradas', ID, N'Entrada sin sector o de un sector de otro evento' FROM Entradas en
WHERE en.ID_Sector IS NULL OR NOT EXISTS (SELECT 1 FROM Sectores x WHERE x.ID = en.ID_Sector AND x.EventoID = en.ID_Evento);

SELECT Tabla, ID, Problema FROM @problemas ORDER BY Tabla, ID;
