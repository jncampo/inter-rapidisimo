--liquibase formatted sql

-- =====================================================================
-- 001 · Línea base: esquema entregado en la prueba técnica (v1).
-- Equivale al proyecto SQL `database/`. Para una base que YA tiene estas
-- tablas (InterRapidisimoDb_Dev publicada con el .dacpac) se marca como
-- aplicado con `liquibase changelog-sync` en vez de ejecutarlo.
-- =====================================================================

--changeset nicolas.campo:001-01-secuencia-remesa
--comment: Consecutivo de remesa; la primera venta recibe 1000001. NO CACHE evita saltos al reiniciar el motor.
CREATE SEQUENCE dbo.SeqNumeroRemesa AS BIGINT START WITH 1000001 INCREMENT BY 1 NO CACHE;
--rollback DROP SEQUENCE dbo.SeqNumeroRemesa;

--changeset nicolas.campo:001-02-usuario
CREATE TABLE dbo.Usuario
(
    Id             INT            IDENTITY (1, 1) NOT NULL,
    NombreUsuario  NVARCHAR (50)  NOT NULL,
    PasswordHash   NVARCHAR (256) NOT NULL,
    NombreCompleto NVARCHAR (150) NOT NULL,
    Rol            NVARCHAR (30)  NOT NULL,
    Activo         BIT            NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT (1),
    FechaCreacion  DATETIME2 (0)  NOT NULL CONSTRAINT DF_Usuario_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Usuario PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Usuario_NombreUsuario UNIQUE (NombreUsuario)
);
--rollback DROP TABLE dbo.Usuario;

--changeset nicolas.campo:001-03-parametro-negocio
CREATE TABLE dbo.ParametroNegocio
(
    Codigo             VARCHAR (50)    NOT NULL,
    Valor              DECIMAL (18, 4) NOT NULL,
    Descripcion        NVARCHAR (200)  NOT NULL,
    FechaActualizacion DATETIME2 (0)   NOT NULL CONSTRAINT DF_ParametroNegocio_Fecha DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_ParametroNegocio PRIMARY KEY CLUSTERED (Codigo),
    CONSTRAINT CK_ParametroNegocio_Valor CHECK (Valor >= 0)
);
--rollback DROP TABLE dbo.ParametroNegocio;

--changeset nicolas.campo:001-04-rango-valor-declarado
CREATE TABLE dbo.RangoValorDeclarado
(
    Codigo     VARCHAR (30)    NOT NULL,
    ValorDesde DECIMAL (18, 2) NOT NULL,
    ValorHasta DECIMAL (18, 2) NOT NULL,
    Porcentaje DECIMAL (9, 4)  NOT NULL,
    Orden      INT             NOT NULL,
    CONSTRAINT PK_RangoValorDeclarado PRIMARY KEY CLUSTERED (Codigo),
    CONSTRAINT CK_RangoValorDeclarado_Rango CHECK (ValorHasta > ValorDesde),
    CONSTRAINT CK_RangoValorDeclarado_Porcentaje CHECK (Porcentaje >= 0 AND Porcentaje <= 100)
);
--rollback DROP TABLE dbo.RangoValorDeclarado;

--changeset nicolas.campo:001-05-tipo-documento
CREATE TABLE dbo.TipoDocumento
(
    Codigo VARCHAR (5)   NOT NULL,
    Nombre NVARCHAR (50) NOT NULL,
    CONSTRAINT PK_TipoDocumento PRIMARY KEY CLUSTERED (Codigo)
);
--rollback DROP TABLE dbo.TipoDocumento;

--changeset nicolas.campo:001-06-ciudad
CREATE TABLE dbo.Ciudad
(
    CodigoDane   CHAR (5)       NOT NULL,
    Nombre       NVARCHAR (100) NOT NULL,
    Departamento NVARCHAR (100) NOT NULL,
    Activa       BIT            NOT NULL CONSTRAINT DF_Ciudad_Activa DEFAULT (1),
    CONSTRAINT PK_Ciudad PRIMARY KEY CLUSTERED (CodigoDane)
);
--rollback DROP TABLE dbo.Ciudad;

--changeset nicolas.campo:001-07-envio
--comment: Venta (remesa). Guarda la liquidación y los porcentajes aplicados para reimprimir la factura tal como se emitió.
CREATE TABLE dbo.Envio
(
    Id                          BIGINT          IDENTITY (1, 1) NOT NULL,
    NumeroRemesa                BIGINT          NOT NULL CONSTRAINT DF_Envio_NumeroRemesa DEFAULT (NEXT VALUE FOR dbo.SeqNumeroRemesa),

    RemitenteTipoDocumento      VARCHAR (5)     NOT NULL,
    RemitenteNumeroDocumento    VARCHAR (20)    NOT NULL,
    RemitentePrimerNombre       NVARCHAR (50)   NOT NULL,
    RemitenteSegundoNombre      NVARCHAR (50)   NULL,
    RemitentePrimerApellido     NVARCHAR (50)   NOT NULL,
    RemitenteSegundoApellido    NVARCHAR (50)   NULL,
    RemitenteCiudadDane         CHAR (5)        NOT NULL,
    RemitenteDireccion          NVARCHAR (150)  NOT NULL,
    RemitenteTelefono           VARCHAR (15)    NOT NULL,

    DestinatarioTipoDocumento   VARCHAR (5)     NOT NULL,
    DestinatarioNumeroDocumento VARCHAR (20)    NOT NULL,
    DestinatarioPrimerNombre    NVARCHAR (50)   NOT NULL,
    DestinatarioSegundoNombre   NVARCHAR (50)   NULL,
    DestinatarioPrimerApellido  NVARCHAR (50)   NOT NULL,
    DestinatarioSegundoApellido NVARCHAR (50)   NULL,
    DestinatarioCiudadDane      CHAR (5)        NOT NULL,
    DestinatarioDireccion       NVARCHAR (150)  NOT NULL,
    DestinatarioTelefono        VARCHAR (15)    NOT NULL,

    LargoM                      DECIMAL (9, 3)  NOT NULL,
    AnchoM                      DECIMAL (9, 3)  NOT NULL,
    AltoM                       DECIMAL (9, 3)  NOT NULL,
    VolumenM3                   DECIMAL (12, 6) NOT NULL,
    PesoKg                      DECIMAL (9, 3)  NOT NULL,
    ValorDeclarado              DECIMAL (18, 2) NOT NULL,

    ValorBruto                  DECIMAL (18, 2) NOT NULL,
    PorcentajeRecargo           DECIMAL (9, 4)  NOT NULL,
    CargoValorDeclarado         DECIMAL (18, 2) NOT NULL,
    Subtotal                    DECIMAL (18, 2) NOT NULL,
    PorcentajeIva               DECIMAL (9, 4)  NOT NULL,
    ValorIva                    DECIMAL (18, 2) NOT NULL,
    Total                       DECIMAL (18, 2) NOT NULL,

    UsuarioId                   INT             NOT NULL,
    FechaCreacion               DATETIME2 (0)   NOT NULL CONSTRAINT DF_Envio_FechaCreacion DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Envio PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Envio_NumeroRemesa UNIQUE (NumeroRemesa),
    CONSTRAINT FK_Envio_RemitenteTipoDocumento    FOREIGN KEY (RemitenteTipoDocumento)    REFERENCES dbo.TipoDocumento (Codigo),
    CONSTRAINT FK_Envio_DestinatarioTipoDocumento FOREIGN KEY (DestinatarioTipoDocumento) REFERENCES dbo.TipoDocumento (Codigo),
    CONSTRAINT FK_Envio_RemitenteCiudad           FOREIGN KEY (RemitenteCiudadDane)       REFERENCES dbo.Ciudad (CodigoDane),
    CONSTRAINT FK_Envio_DestinatarioCiudad        FOREIGN KEY (DestinatarioCiudadDane)    REFERENCES dbo.Ciudad (CodigoDane),
    CONSTRAINT FK_Envio_Usuario                   FOREIGN KEY (UsuarioId)                 REFERENCES dbo.Usuario (Id),
    CONSTRAINT CK_Envio_Dimensiones    CHECK (LargoM > 0 AND AnchoM > 0 AND AltoM > 0),
    CONSTRAINT CK_Envio_Peso           CHECK (PesoKg > 0),
    CONSTRAINT CK_Envio_ValorDeclarado CHECK (ValorDeclarado > 0)
);
--rollback DROP TABLE dbo.Envio;

--changeset nicolas.campo:001-08-indice-envio-fecha
CREATE NONCLUSTERED INDEX IX_Envio_FechaCreacion ON dbo.Envio (FechaCreacion DESC) INCLUDE (NumeroRemesa);
--rollback DROP INDEX IX_Envio_FechaCreacion ON dbo.Envio;
