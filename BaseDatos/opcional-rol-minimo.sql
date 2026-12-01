/* SEG-23: permisos mínimos para la cuenta que usa EventAura. Opcional y de instalación: no lo necesita la demostración.
   Correlo en la base de EventAura con una cuenta administradora. Se puede correr más de una vez. No crea cuentas:
   después, agregá al rol el usuario de Windows de cada puesto, que no tiene que ser db_owner ni sysadmin:
       CREATE USER [DOMINIO\usuario] FOR LOGIN [DOMINIO\usuario];
       ALTER ROLE eventaura_app ADD MEMBER [DOMINIO\usuario];
   Da lo que usa Datos/: leer todo y escribir por tabla. Auditoria y Pagos, solo altas. Parametros, solo lectura. */
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF DATABASE_PRINCIPAL_ID('eventaura_app') IS NULL EXEC('CREATE ROLE eventaura_app');
GRANT SELECT ON SCHEMA::dbo TO eventaura_app;
GRANT INSERT ON dbo.Administrador TO eventaura_app;
GRANT INSERT, DELETE ON dbo.Cliente TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.Propietario TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.Usuario TO eventaura_app;
GRANT INSERT ON dbo.CompraServicios TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.Compras TO eventaura_app;
GRANT INSERT, UPDATE, DELETE ON dbo.Entradas TO eventaura_app;
GRANT INSERT, UPDATE, DELETE ON dbo.Eventos TO eventaura_app;
GRANT INSERT, UPDATE, DELETE ON dbo.Sectores TO eventaura_app;
GRANT DELETE ON dbo.ServiciosEvento TO eventaura_app;
GRANT INSERT, DELETE ON dbo.ListaEspera TO eventaura_app;
GRANT INSERT ON dbo.Locales TO eventaura_app;
GRANT INSERT ON dbo.Seguros TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.Suscripciones TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.CodigosCorreo TO eventaura_app;
GRANT INSERT, UPDATE ON dbo.SolicitudesOrganizador TO eventaura_app;
GRANT INSERT ON dbo.Pagos TO eventaura_app;
GRANT INSERT ON dbo.Auditoria TO eventaura_app;
DENY UPDATE, DELETE ON dbo.Auditoria TO eventaura_app;
DENY UPDATE, DELETE ON dbo.Pagos TO eventaura_app;
DENY INSERT, UPDATE, DELETE ON dbo.Parametros TO eventaura_app;
COMMIT TRANSACTION;
GO
