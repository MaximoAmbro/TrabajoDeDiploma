/* ═══════════════════════════════════════════════════════════════════════════
   EventAura — 01-esquema.sql
   Crea el esquema completo. Ejecutar ANTES de 02-semilla.sql.

   Parte A: tablas preexistentes (Usuario, Cliente, Propietario, Locales, Eventos,
            Sectores, Entradas) con la estructura de la base actual. Se crean solo
            si no existen, así el script sirve tanto para una base vacía como para
            la base de desarrollo ya poblada.
   Parte B: DDL de docs/03-esquema-datos.md, sin cambios de nombres.
   ═══════════════════════════════════════════════════════════════════════════ */

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;   -- requerido por el índice filtrado UX_Suscripcion_Activa
GO

-- ═══════════════ Parte A: tablas preexistentes ═══════════════
IF OBJECT_ID('dbo.Usuario', 'U') IS NULL
CREATE TABLE Usuario (
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100) NULL,
    Apellido    VARCHAR(100) NULL,
    Mail        VARCHAR(150) NULL,
    Contraseña  VARCHAR(100) NULL,
    TipoUsuario VARCHAR(20)  NULL CONSTRAINT CK_Usuario_TipoUsuario
        CHECK (TipoUsuario IN ('Cliente','Organizador','Administrador')) -- RN-05
);

IF OBJECT_ID('dbo.Cliente', 'U') IS NULL
CREATE TABLE Cliente (
    ID INT PRIMARY KEY,
    FOREIGN KEY (ID) REFERENCES Usuario(ID)
);

IF OBJECT_ID('dbo.Propietario', 'U') IS NULL
CREATE TABLE Propietario (
    ID INT PRIMARY KEY,
    PrimerEventoAprobado BIT NOT NULL CONSTRAINT DF_Propietario_PrimerEventoAprobado DEFAULT (0),
    FOREIGN KEY (ID) REFERENCES Usuario(ID)
);

IF OBJECT_ID('dbo.Administrador', 'U') IS NULL
CREATE TABLE Administrador (
    ID INT NOT NULL CONSTRAINT PK_Administrador PRIMARY KEY,
    CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (ID) REFERENCES Usuario(ID)
);

IF OBJECT_ID('dbo.Locales', 'U') IS NULL
CREATE TABLE Locales (
    ID            INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        VARCHAR(100) NULL,
    Direccion     VARCHAR(100) NULL,
    Capacidad     INT          NULL,
    PropietarioID INT          NULL,
    CONSTRAINT FK_Locales_Propietario FOREIGN KEY (PropietarioID) REFERENCES Usuario(ID)
);

IF OBJECT_ID('dbo.Eventos', 'U') IS NULL
CREATE TABLE Eventos (
    ID      INT IDENTITY(1,1) PRIMARY KEY,
    Nombre  VARCHAR(100) NULL,
    Fecha   DATETIME     NULL,
    LocalID INT          NULL,
    FOREIGN KEY (LocalID) REFERENCES Locales(ID)
);

IF OBJECT_ID('dbo.Sectores', 'U') IS NULL
CREATE TABLE Sectores (
    ID        INT IDENTITY(1,1) PRIMARY KEY,
    EventoID  INT           NULL,
    Nombre    VARCHAR(50)   NULL,
    Precio    DECIMAL(12,2) NULL,
    Capacidad INT           NULL,
    FOREIGN KEY (EventoID) REFERENCES Eventos(ID)
);

IF OBJECT_ID('dbo.Entradas', 'U') IS NULL
CREATE TABLE Entradas (
    ID              INT IDENTITY(1,1) PRIMARY KEY,
    ID_Evento       INT      NULL,
    ID_Usuario      INT      NULL,
    Precio          INT      NULL,
    CantidadVendida INT      NOT NULL,
    FechaVenta      DATETIME NULL,
    FOREIGN KEY (ID_Evento) REFERENCES Eventos(ID)
);
GO

-- ═══════════════ Parte B: docs/03-esquema-datos.md ═══════════════

-- ═══════════════ Existentes: columnas nuevas ═══════════════
ALTER TABLE Usuario  ADD Nivel VARCHAR(8) NOT NULL DEFAULT 'Bronce';
ALTER TABLE Usuario  ADD FechaUltimaEvaluacion DATE NULL;
ALTER TABLE Usuario  ADD IntentosFallidos INT NOT NULL DEFAULT 0;
ALTER TABLE Usuario  ADD BloqueadoHasta DATETIME NULL;
ALTER TABLE Usuario  ADD CorreoVerificado BIT NOT NULL CONSTRAINT DF_Usuario_CorreoVerificado DEFAULT (1);

ALTER TABLE Eventos  ADD Categoria VARCHAR(20) NULL;   -- Concierto|Deportivo|Teatro|Cultural
ALTER TABLE Eventos  ADD Estado VARCHAR(12) NOT NULL DEFAULT 'Publicado';
ALTER TABLE Eventos  ADD FinPreventa DATETIME NULL;    -- RN-39; NULL = sin preventa
ALTER TABLE Eventos  ADD ImagenPortada VARBINARY(MAX) NULL;
ALTER TABLE Eventos  ADD MotivoRechazo NVARCHAR(500) NULL; -- RN-54: fundamento de rechazo del primer evento
ALTER TABLE Eventos  ADD Descripcion NVARCHAR(400) NULL;   -- texto breve para la ficha (17-descripcion-eventos.sql)

ALTER TABLE Sectores ADD CantidadReservada INT NOT NULL DEFAULT 0;  -- RN-08 + RN-15
ALTER TABLE Sectores ADD CupoLiberadoEl DATETIME NULL;  -- RN-35: ?ltima liberaci?n efectiva, sin historia inventada

ALTER TABLE Entradas ADD ID_Compra INT NULL;
ALTER TABLE Entradas ADD ID_Sector INT NULL;           -- RN-08: sin esto no hay cupo por sector
ALTER TABLE Entradas ADD Estado VARCHAR(12) NOT NULL DEFAULT 'Confirmada';
ALTER TABLE Entradas ADD CodigoQR VARCHAR(64) NULL;    -- RN-18
ALTER TABLE Entradas ADD FechaIngreso DATETIME NULL;  -- RN-18: no cambia el estado de venta

-- Los importes van en decimal (ver CLAUDE.md). Entradas.Precio era INT.
ALTER TABLE Entradas ALTER COLUMN Precio DECIMAL(12,2) NOT NULL;
GO

-- ═══════════════ Obligatoriedad de las claves foráneas ═══════════════
-- Ningún estado nulo de estas columnas es válido en el dominio. La base de desarrollo no
-- tiene filas con NULL en ninguna de las seis, así que no hace falta sanear antes.
ALTER TABLE Locales  ALTER COLUMN PropietarioID INT NOT NULL;
ALTER TABLE Eventos  ALTER COLUMN LocalID       INT NOT NULL;
ALTER TABLE Sectores ALTER COLUMN EventoID      INT NOT NULL;
ALTER TABLE Entradas ALTER COLUMN ID_Evento     INT NOT NULL;
ALTER TABLE Entradas ALTER COLUMN ID_Usuario    INT NOT NULL;
ALTER TABLE Entradas ALTER COLUMN FechaVenta    DATETIME NOT NULL;

-- RN-38 compara contra Locales.Capacidad: si es NULL se lee como 0 y el local no admite
-- ningun sector. Un local sin capacidad declarada no es un estado valido del dominio.
ALTER TABLE Locales  ALTER COLUMN Capacidad     INT NOT NULL;
ALTER TABLE Locales  ADD CONSTRAINT CK_Locales_Capacidad CHECK (Capacidad > 0);
GO

-- Faltaba: la entrada debe apuntar a un usuario existente.
ALTER TABLE Entradas ADD CONSTRAINT FK_Entradas_Usuario
      FOREIGN KEY (ID_Usuario) REFERENCES Usuario(ID);
GO

-- Constraints sobre las columnas nuevas: van en otro lote porque SQL Server no resuelve
-- en el mismo lote una columna agregada por ALTER TABLE.
ALTER TABLE Entradas WITH CHECK ADD CONSTRAINT CK_Entradas_Estado
    CHECK (Estado IN ('Pendiente','Confirmada','Reembolsada','Vencida'));

UPDATE Entradas SET CantidadVendida = 1
WHERE CantidadVendida IS NULL OR CantidadVendida <> 1;
DECLARE @EntradasCorregidas INT = @@ROWCOUNT;
PRINT CONCAT('CantidadVendida corregidas antes de restringir: ', @EntradasCorregidas);
ALTER TABLE Entradas ALTER COLUMN CantidadVendida INT NOT NULL;
ALTER TABLE Entradas WITH CHECK ADD CONSTRAINT CK_Entradas_CantidadVendida
    CHECK (CantidadVendida = 1);

ALTER TABLE Entradas ADD CONSTRAINT FK_Entradas_Sectores
      FOREIGN KEY (ID_Sector) REFERENCES Sectores(ID);

CREATE UNIQUE INDEX UX_Entradas_CodigoQR                -- RN-18: único e irrepetible
    ON Entradas (CodigoQR) WHERE CodigoQR IS NOT NULL;

-- RN-01: la unicidad del correo es una restriccion estructural, no solo de codigo.
ALTER TABLE Usuario ADD CONSTRAINT UQ_Usuario_Mail UNIQUE (Mail);

-- Estados de un evento (docs/03-esquema-datos.md).
ALTER TABLE Eventos ADD CONSTRAINT CK_Eventos_Estado
      CHECK (Estado IN ('Borrador','EnRevision','Publicado','Suspendido'));
GO

-- ═══════════════ Operación de compra ═══════════════
CREATE TABLE Compras (
    ID                INT IDENTITY(1,1) PRIMARY KEY,
    ID_Usuario        INT           NOT NULL,
    FechaCompra       DATETIME      NOT NULL,
    Estado            VARCHAR(12)   NOT NULL,   -- Pendiente|Confirmada|Reembolsada|Vencida
    NivelAplicado     VARCHAR(8)    NOT NULL,   -- congelado, RN-22
    DescuentoAplicado DECIMAL(4,3)  NOT NULL,   -- congelado, RN-16
    BaseEntradas      DECIMAL(12,2) NOT NULL,
    MontoDescuento    DECIMAL(12,2) NOT NULL,
    MontoServicios    DECIMAL(12,2) NOT NULL,
    CargoServicio     DECIMAL(12,2) NOT NULL,
    MontoSeguro       DECIMAL(12,2) NOT NULL DEFAULT 0,   -- RN-28
    ConSeguro         BIT           NOT NULL DEFAULT 0,   -- RN-28: con RN-37 la prima puede ser 0
    TotalPagado       DECIMAL(12,2) NOT NULL,     -- lo que pagó el cliente; no cambia
    MontoReembolsado  DECIMAL(12,2) NOT NULL DEFAULT 0,   -- RN-29; neto = TotalPagado - MontoReembolsado
    ReservaVence      DATETIME      NULL,       -- RN-15; NULL = sin cupo reservado
    CONSTRAINT FK_Compras_Usuario FOREIGN KEY (ID_Usuario) REFERENCES Usuario(ID),
    CONSTRAINT CK_Compras_Estado
        CHECK (Estado IN ('Pendiente','Confirmada','Reembolsada','Vencida'))
);

ALTER TABLE Entradas ADD CONSTRAINT FK_Entradas_Compras
      FOREIGN KEY (ID_Compra) REFERENCES Compras(ID);

CREATE INDEX IX_Compras_Usuario_Fecha
    ON Compras (ID_Usuario, FechaCompra) INCLUDE (Estado);   -- RN-19

-- RN-30 + RN-31: un intento de pago por fila; un cliente puede reintentar la misma compra.
-- De la tarjeta solo se guardan los últimos 4 dígitos y el token, nunca el número completo.
CREATE TABLE Pagos (
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    ID_Compra   INT          NOT NULL,
    FechaPago   DATETIME     NOT NULL,
    Estado      VARCHAR(10)  NOT NULL,   -- Aprobado|Rechazado
    Ultimos4    CHAR(4)      NOT NULL,
    Token       VARCHAR(64)  NOT NULL,
    Motivo      VARCHAR(80)  NULL,       -- solo en los rechazados
    CONSTRAINT FK_Pagos_Compras FOREIGN KEY (ID_Compra) REFERENCES Compras(ID),
    CONSTRAINT CK_Pagos_Estado CHECK (Estado IN ('Aprobado','Rechazado')),
    CONSTRAINT CK_Pagos_Ultimos4 CHECK (Ultimos4 LIKE '[0-9][0-9][0-9][0-9]')
);
CREATE INDEX IX_Pagos_Compra ON Pagos (ID_Compra);
GO

-- ═══════════════ Servicios complementarios ═══════════════
CREATE TABLE Servicios (
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(60)   NOT NULL,
    Tipo        VARCHAR(20)   NOT NULL,   -- Hospedaje|Traslado|Merchandising|VIP
    Precio      DECIMAL(12,2) NOT NULL,
    Activo      BIT           NOT NULL DEFAULT 1
);

CREATE TABLE ServiciosEvento (            -- RN-14: qué ofrece cada evento
    ID_Evento   INT NOT NULL,
    ID_Servicio INT NOT NULL,
    PRIMARY KEY (ID_Evento, ID_Servicio),
    FOREIGN KEY (ID_Evento)   REFERENCES Eventos(ID),
    FOREIGN KEY (ID_Servicio) REFERENCES Servicios(ID)
);

CREATE TABLE CompraServicios (            -- servicios de una compra concreta
    ID           INT IDENTITY(1,1) PRIMARY KEY,
    ID_Compra    INT           NOT NULL,
    ID_Servicio  INT           NOT NULL,
    Cantidad     INT           NOT NULL DEFAULT 1,
    PrecioUnit   DECIMAL(12,2) NOT NULL,   -- congelado, RN-16
    FOREIGN KEY (ID_Compra)   REFERENCES Compras(ID),
    FOREIGN KEY (ID_Servicio) REFERENCES Servicios(ID)
);
GO

-- ═══════════════ Seguro, suscripciones y lista de espera ═══════════════
CREATE TABLE Seguros (                    -- RN-28, RN-29
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    ID_Entrada  INT           NOT NULL,
    Precio      DECIMAL(12,2) NOT NULL,
    VenceEl     DATETIME      NOT NULL,   -- 48 h antes del evento
    FOREIGN KEY (ID_Entrada) REFERENCES Entradas(ID)
);

CREATE UNIQUE INDEX UX_Seguros_ID_Entrada ON Seguros (ID_Entrada); -- RN-28: una póliza por entrada

CREATE TABLE Suscripciones (              -- RN-25, RN-26, RN-37
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    ID_Usuario  INT           NOT NULL,
    [Plan]      VARCHAR(10)   NOT NULL,   -- Mensual|Anual
    FechaInicio DATE          NOT NULL,
    FechaFin    DATE          NOT NULL,
    Precio      DECIMAL(12,2) NOT NULL,
    Activa      BIT           NOT NULL DEFAULT 1,
    FOREIGN KEY (ID_Usuario) REFERENCES Usuario(ID)
);
CREATE UNIQUE INDEX UX_Suscripcion_Activa                  -- RN-25
    ON Suscripciones (ID_Usuario) WHERE Activa = 1;

CREATE TABLE ListaEspera (                -- RN-35, RN-36
    ID           INT IDENTITY(1,1) PRIMARY KEY,
    ID_Evento    INT      NOT NULL,
    ID_Usuario   INT      NOT NULL,
    FechaAlta    DATETIME NOT NULL,
    ConSuscripcion BIT    NOT NULL DEFAULT 0,   -- RN-35: congelado al inscribirse
    CONSTRAINT UX_ListaEspera UNIQUE (ID_Evento, ID_Usuario),   -- RN-36
    FOREIGN KEY (ID_Evento)  REFERENCES Eventos(ID),
    FOREIGN KEY (ID_Usuario) REFERENCES Usuario(ID)
);
GO

-- ═══════════════ Parámetros del sistema ═══════════════
CREATE TABLE Parametros (
    Clave       VARCHAR(40)  PRIMARY KEY,
    Valor       VARCHAR(40)  NOT NULL,
    Descripcion VARCHAR(160) NULL,
    Regla       VARCHAR(10)  NULL
);
GO

-- ═══════════════ Verificación de correo y auditoría ═══════════════
CREATE TABLE CodigosCorreo (
    ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UsuarioID INT NOT NULL,
    Proposito VARCHAR(16) NOT NULL,
    Sal VARBINARY(16) NOT NULL,
    CodigoHash VARBINARY(32) NOT NULL,
    Destinatario VARCHAR(180) NULL,
    CreadoEl DATETIME2(0) NOT NULL CONSTRAINT DF_CodigosCorreo_Creado DEFAULT SYSUTCDATETIME(),
    VenceEl DATETIME2(0) NOT NULL,
    Usado BIT NOT NULL CONSTRAINT DF_CodigosCorreo_Usado DEFAULT (0),
    Intentos INT NOT NULL CONSTRAINT DF_CodigosCorreo_Intentos DEFAULT (0),
    CONSTRAINT CK_CodigosCorreo_Proposito CHECK (Proposito IN ('Verificacion','Recuperacion','TelefonoOrg')),
    CONSTRAINT FK_CodigosCorreo_Usuario FOREIGN KEY (UsuarioID) REFERENCES Usuario(ID) ON DELETE CASCADE
);
CREATE INDEX IX_CodigosCorreo_Usuario_Proposito ON CodigosCorreo(UsuarioID, Proposito, VenceEl DESC);

CREATE TABLE Auditoria (
    ID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UsuarioID INT NULL,
    UsuarioMail VARCHAR(150) NULL,
    Accion VARCHAR(80) NOT NULL,
    Entidad VARCHAR(80) NULL,
    EntidadID INT NULL,
    Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Auditoria_Fecha DEFAULT SYSUTCDATETIME(),
    Resultado VARCHAR(200) NOT NULL,
    ValorAnterior NVARCHAR(400) NULL,   -- 18-auditoria-valores.sql
    ValorNuevo NVARCHAR(400) NULL
);
CREATE INDEX IX_Auditoria_Fecha_Accion ON Auditoria(Fecha DESC, Accion);
CREATE INDEX IX_Auditoria_UsuarioMail ON Auditoria(UsuarioMail, Fecha DESC);
GO
-- RN-45: la auditoría solo admite altas. Ni la aplicación ni la cuenta de conexión la editan o la borran.
CREATE TRIGGER dbo.TR_Auditoria_SoloAltas ON dbo.Auditoria INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    THROW 51171, 'La auditoría no se puede modificar ni borrar.', 1;
END;
GO

IF OBJECT_ID('dbo.SolicitudesOrganizador','U') IS NULL
CREATE TABLE dbo.SolicitudesOrganizador (
    ID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SolicitudesOrganizador PRIMARY KEY,
    UsuarioID INT NOT NULL,
    Responsable NVARCHAR(160) NOT NULL,
    CUIT CHAR(11) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    TelefonoVerificado BIT NOT NULL,
    NombreLocal NVARCHAR(100) NOT NULL,
    Direccion NVARCHAR(160) NOT NULL,
    Capacidad INT NOT NULL,
    Documentacion VARBINARY(MAX) NOT NULL,
    NombreArchivo NVARCHAR(180) NOT NULL,
    CBUAlias VARCHAR(30) NOT NULL,
    Estado VARCHAR(12) NOT NULL CONSTRAINT DF_SolicitudesOrganizador_Estado DEFAULT('Pendiente'),
    MotivoRevision NVARCHAR(500) NULL,
    RevisadaPor INT NULL,
    RevisadaEl DATETIME2 NULL,
    CreadaEl DATETIME2 NOT NULL CONSTRAINT DF_SolicitudesOrganizador_CreadaEl DEFAULT(SYSUTCDATETIME()),
    CONSTRAINT FK_SolicitudesOrganizador_Usuario FOREIGN KEY (UsuarioID) REFERENCES dbo.Usuario(ID),
    CONSTRAINT FK_SolicitudesOrganizador_Revisor FOREIGN KEY (RevisadaPor) REFERENCES dbo.Usuario(ID),
    CONSTRAINT CK_SolicitudesOrganizador_Capacidad CHECK (Capacidad > 0),
    CONSTRAINT CK_SolicitudesOrganizador_Estado CHECK (Estado IN ('Pendiente','Aprobada','Rechazada')),
    CONSTRAINT CK_SolicitudesOrganizador_TelefonoVerificado CHECK (TelefonoVerificado=1)
);
CREATE UNIQUE INDEX UX_SolicitudesOrganizador_Pendiente
    ON dbo.SolicitudesOrganizador(UsuarioID) WHERE Estado='Pendiente';
GO
