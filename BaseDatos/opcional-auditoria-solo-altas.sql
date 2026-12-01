/* SEG-22, RN-45: la auditoría solo admite altas.
   01-esquema.sql ya lo trae: este archivo es para una base que ya existía. Se puede correr más de una vez.
   No lleva número porque VerificadorEsquema (Datos) todavía no lo comprueba, y CP-197 exige las dos cosas juntas.
   Límite: un sysadmin o db_owner puede quitar el disparador o usar TRUNCATE. Para eso está opcional-rol-minimo.sql. */
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF OBJECT_ID('dbo.Auditoria','U') IS NULL
BEGIN
    ;THROW 51170, 'Falta la tabla Auditoria: corré primero 08-seguridad-cuenta-auditoria.sql.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.TR_Auditoria_SoloAltas ON dbo.Auditoria INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    THROW 51171, 'La auditoría no se puede modificar ni borrar.', 1;
END;
GO
