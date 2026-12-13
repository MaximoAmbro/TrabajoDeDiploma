/* T-218 — Auditoría (anexo de Trabajo de Diploma): cada modificación guarda el valor anterior y el
   nuevo. Idempotente: se puede correr las veces que haga falta. No bloquea el inicio: con una base
   sin estas columnas, la aplicación sigue registrando sin los valores. Los registros viejos quedan
   con NULL (no había forma de saber qué valor tenían). */
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Auditoria','ValorAnterior') IS NULL
    ALTER TABLE dbo.Auditoria ADD ValorAnterior NVARCHAR(400) NULL;
IF COL_LENGTH('dbo.Auditoria','ValorNuevo') IS NULL
    ALTER TABLE dbo.Auditoria ADD ValorNuevo NVARCHAR(400) NULL;

COMMIT TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Auditoria') AND name = 'IX_Auditoria_UsuarioMail')
    CREATE INDEX IX_Auditoria_UsuarioMail ON dbo.Auditoria(UsuarioMail, Fecha DESC);
PRINT 'Auditoría con valor anterior y nuevo disponible.';
