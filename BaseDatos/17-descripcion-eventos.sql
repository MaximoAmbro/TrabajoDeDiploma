/* Descripción breve del evento, para la ficha y el catálogo. Opcional: NULL = sin descripción.
   La carga la semilla de demostración. Mostrarla en la interfaz es T-150 (Codex). */
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Eventos','Descripcion') IS NULL
    ALTER TABLE dbo.Eventos ADD Descripcion NVARCHAR(400) NULL;

COMMIT TRANSACTION;
PRINT 'Descripción de los eventos disponible.';
