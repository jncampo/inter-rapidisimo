--liquibase formatted sql

-- =====================================================================
-- 002 · Estructura del modelo v2.
-- Ver "Decisiones del modelo.md" (DM-01 a DM-08) y el diagrama ER.
--
-- Orden (falla F1, dependencia circular con Usuario):
--   * Las columnas de auditoría se crean aquí SIN llaves foráneas.
--   * El changeset 003 inserta el usuario "sistema" y los datos iniciales.
--   * El changeset 005 agrega las llaves foráneas de auditoría y los NOT NULL pendientes.
--
-- Las tablas que cambian de llave primaria (Envio, ParametroNegocio,
-- RangoValorDeclarado) se respaldan en tablas *_v1 con SELECT INTO
-- (copia datos sin restricciones) y se crean de nuevo. El changeset 004
-- migra los datos desde los respaldos. Los respaldos se eliminan aparte (006).
-- =====================================================================

--changeset nicolas.campo:002-01-respaldo-tablas-v1
--comment: Respalda las tablas que se reconstruyen y las elimina. Los datos se migran en 003 y 004.
SELECT * INTO dbo.Envio_v1 FROM dbo.Envio;
SELECT * INTO dbo.ParametroNegocio_v1 FROM dbo.ParametroNegocio;
SELECT * INTO dbo.RangoValorDeclarado_v1 FROM dbo.RangoValorDeclarado;
DROP TABLE dbo.Envio;
DROP TABLE dbo.ParametroNegocio;
DROP TABLE dbo.RangoValorDeclarado;
--rollback DROP TABLE dbo.Envio_v1;
--rollback DROP TABLE dbo.ParametroNegocio_v1;
--rollback DROP TABLE dbo.RangoValorDeclarado_v1;
--rollback -- Nota: este rollback NO recrea las tablas v1 originales; para volver al esquema 001 restaure un respaldo de la base.

--changeset nicolas.campo:002-02-rol
--comment: Catálogo de roles de usuario (DM-08).
CREATE TABLE dbo.Rol
(
    Codigo              VARCHAR (20)   NOT NULL,
    Nombre              NVARCHAR (50)  NOT NULL,
    Descripcion         NVARCHAR (200) NULL,
    UsuarioCreacion     INT            NOT NULL,
    FechaCreacion       DATETIME2 (0)  NOT NULL CONSTRAINT DF_Rol_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT            NULL,
    FechaModificacion   DATETIME2 (0)  NULL,
    Habilitado          BIT            NOT NULL CONSTRAINT DF_Rol_Habilitado DEFAULT (1),
    Version             ROWVERSION     NOT NULL,
    CONSTRAINT PK_Rol PRIMARY KEY CLUSTERED (Codigo)
);
--rollback DROP TABLE dbo.Rol;

--changeset nicolas.campo:002-03-usuario-v2
--comment: Usuario: Activo pasa a Habilitado, rol como llave foránea, auditoría, contraseña opcional para el usuario sistema (F2).
EXEC sp_rename 'dbo.Usuario.Activo', 'Habilitado', 'COLUMN';
EXEC sp_rename 'dbo.DF_Usuario_Activo', 'DF_Usuario_Habilitado', 'OBJECT';
ALTER TABLE dbo.Usuario ALTER COLUMN PasswordHash NVARCHAR (256) NULL;
ALTER TABLE dbo.Usuario ADD
    RolCodigo           VARCHAR (20)  NULL,
    UsuarioCreacion     INT           NULL,
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Version             ROWVERSION    NOT NULL;
--rollback ALTER TABLE dbo.Usuario DROP COLUMN RolCodigo, UsuarioCreacion, UsuarioModificacion, FechaModificacion, Version;
--rollback EXEC sp_rename 'dbo.DF_Usuario_Habilitado', 'DF_Usuario_Activo', 'OBJECT';
--rollback EXEC sp_rename 'dbo.Usuario.Habilitado', 'Activo', 'COLUMN';

--changeset nicolas.campo:002-04-tipo-documento-v2
--comment: TipoDocumento: auditoría y borrado lógico.
ALTER TABLE dbo.TipoDocumento ADD
    UsuarioCreacion     INT           NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_TipoDocumento_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Habilitado          BIT           NOT NULL CONSTRAINT DF_TipoDocumento_Habilitado DEFAULT (1),
    Version             ROWVERSION    NOT NULL;
--rollback ALTER TABLE dbo.TipoDocumento DROP CONSTRAINT DF_TipoDocumento_FechaCreacion, DF_TipoDocumento_Habilitado;
--rollback ALTER TABLE dbo.TipoDocumento DROP COLUMN UsuarioCreacion, FechaCreacion, UsuarioModificacion, FechaModificacion, Habilitado, Version;

--changeset nicolas.campo:002-05-ciudad-v2
--comment: Ciudad: Activa pasa a Habilitado, auditoría.
EXEC sp_rename 'dbo.Ciudad.Activa', 'Habilitado', 'COLUMN';
EXEC sp_rename 'dbo.DF_Ciudad_Activa', 'DF_Ciudad_Habilitado', 'OBJECT';
ALTER TABLE dbo.Ciudad ADD
    UsuarioCreacion     INT           NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_Ciudad_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Version             ROWVERSION    NOT NULL;
--rollback ALTER TABLE dbo.Ciudad DROP CONSTRAINT DF_Ciudad_FechaCreacion;
--rollback ALTER TABLE dbo.Ciudad DROP COLUMN UsuarioCreacion, FechaCreacion, UsuarioModificacion, FechaModificacion, Version;
--rollback EXEC sp_rename 'dbo.DF_Ciudad_Habilitado', 'DF_Ciudad_Activa', 'OBJECT';
--rollback EXEC sp_rename 'dbo.Ciudad.Habilitado', 'Activa', 'COLUMN';

--changeset nicolas.campo:002-06-tipo-tercero
--comment: Catálogo de tipos de tercero: P persona, E empresa.
CREATE TABLE dbo.TipoTercero
(
    Codigo              CHAR (1)      NOT NULL,
    Nombre              NVARCHAR (30) NOT NULL,
    UsuarioCreacion     INT           NOT NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_TipoTercero_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Habilitado          BIT           NOT NULL CONSTRAINT DF_TipoTercero_Habilitado DEFAULT (1),
    Version             ROWVERSION    NOT NULL,
    CONSTRAINT PK_TipoTercero PRIMARY KEY CLUSTERED (Codigo)
);
--rollback DROP TABLE dbo.TipoTercero;

--changeset nicolas.campo:002-07-tipo-documento-tipo-tercero
--comment: Combinaciones válidas de tipo de documento y tipo de tercero.
CREATE TABLE dbo.TipoDocumentoTipoTercero
(
    TipoDocumento       VARCHAR (5)   NOT NULL,
    TipoTercero         CHAR (1)      NOT NULL,
    UsuarioCreacion     INT           NOT NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_TipoDocumentoTipoTercero_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Habilitado          BIT           NOT NULL CONSTRAINT DF_TipoDocumentoTipoTercero_Habilitado DEFAULT (1),
    Version             ROWVERSION    NOT NULL,
    CONSTRAINT PK_TipoDocumentoTipoTercero PRIMARY KEY CLUSTERED (TipoDocumento, TipoTercero),
    CONSTRAINT FK_TipoDocumentoTipoTercero_TipoDocumento FOREIGN KEY (TipoDocumento) REFERENCES dbo.TipoDocumento (Codigo),
    CONSTRAINT FK_TipoDocumentoTipoTercero_TipoTercero   FOREIGN KEY (TipoTercero)   REFERENCES dbo.TipoTercero (Codigo)
);
--rollback DROP TABLE dbo.TipoDocumentoTipoTercero;

--changeset nicolas.campo:002-08-tercero
--comment: Remitentes, destinatarios y titulares de factura (persona o empresa). Clave única sin filtro (DM-03).
CREATE TABLE dbo.Tercero
(
    Id                  BIGINT         IDENTITY (1, 1) NOT NULL,
    TipoTercero         CHAR (1)       NOT NULL,
    TipoDocumento       VARCHAR (5)    NOT NULL,
    NumeroDocumento     VARCHAR (20)   NOT NULL,
    DigitoVerificacion  TINYINT        NULL,
    PrimerNombre        NVARCHAR (50)  NULL,
    SegundoNombre       NVARCHAR (50)  NULL,
    PrimerApellido      NVARCHAR (50)  NULL,
    SegundoApellido     NVARCHAR (50)  NULL,
    RazonSocial         NVARCHAR (200) NULL,
    Telefono            VARCHAR (15)   NULL,
    UsuarioCreacion     INT            NOT NULL,
    FechaCreacion       DATETIME2 (0)  NOT NULL CONSTRAINT DF_Tercero_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT            NULL,
    FechaModificacion   DATETIME2 (0)  NULL,
    Habilitado          BIT            NOT NULL CONSTRAINT DF_Tercero_Habilitado DEFAULT (1),
    Version             ROWVERSION     NOT NULL,
    CONSTRAINT PK_Tercero PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Tercero_Documento UNIQUE (TipoDocumento, NumeroDocumento),
    CONSTRAINT FK_Tercero_TipoDocumentoTipoTercero FOREIGN KEY (TipoDocumento, TipoTercero)
        REFERENCES dbo.TipoDocumentoTipoTercero (TipoDocumento, TipoTercero),
    CONSTRAINT CK_Tercero_Nombres CHECK (
           (TipoTercero = 'P' AND PrimerNombre IS NOT NULL AND PrimerApellido IS NOT NULL AND RazonSocial IS NULL)
        OR (TipoTercero = 'E' AND RazonSocial IS NOT NULL AND PrimerNombre IS NULL AND SegundoNombre IS NULL
                              AND PrimerApellido IS NULL AND SegundoApellido IS NULL)),
    CONSTRAINT CK_Tercero_DigitoVerificacion CHECK (
           (TipoDocumento = 'NIT' AND DigitoVerificacion IS NOT NULL AND DigitoVerificacion <= 9)
        OR (TipoDocumento <> 'NIT' AND DigitoVerificacion IS NULL))
);
--rollback DROP TABLE dbo.Tercero;

--changeset nicolas.campo:002-09-tipo-participante
--comment: Catálogo de tipos de participante del envío: R remitente, D destinatario (DM-08).
CREATE TABLE dbo.TipoParticipante
(
    Codigo              CHAR (1)      NOT NULL,
    Nombre              NVARCHAR (30) NOT NULL,
    UsuarioCreacion     INT           NOT NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_TipoParticipante_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT           NULL,
    FechaModificacion   DATETIME2 (0) NULL,
    Habilitado          BIT           NOT NULL CONSTRAINT DF_TipoParticipante_Habilitado DEFAULT (1),
    Version             ROWVERSION    NOT NULL,
    CONSTRAINT PK_TipoParticipante PRIMARY KEY CLUSTERED (Codigo)
);
--rollback DROP TABLE dbo.TipoParticipante;

--changeset nicolas.campo:002-10-tipo-parametro
--comment: Catálogo de parámetros de negocio (DM, opción C).
CREATE TABLE dbo.TipoParametro
(
    Codigo              VARCHAR (50)   NOT NULL,
    Nombre              NVARCHAR (100) NOT NULL,
    Descripcion         NVARCHAR (200) NULL,
    Unidad              VARCHAR (20)   NOT NULL,
    UsuarioCreacion     INT            NOT NULL,
    FechaCreacion       DATETIME2 (0)  NOT NULL CONSTRAINT DF_TipoParametro_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT            NULL,
    FechaModificacion   DATETIME2 (0)  NULL,
    Habilitado          BIT            NOT NULL CONSTRAINT DF_TipoParametro_Habilitado DEFAULT (1),
    Version             ROWVERSION     NOT NULL,
    CONSTRAINT PK_TipoParametro PRIMARY KEY CLUSTERED (Codigo),
    CONSTRAINT CK_TipoParametro_Unidad CHECK (Unidad IN ('PORCENTAJE', 'PESOS', 'KG', 'M3'))
);
--rollback DROP TABLE dbo.TipoParametro;

--changeset nicolas.campo:002-11-parametro-negocio-v2
--comment: Parámetros con vigencia (fechas incluidas; VigenciaHasta nula = última versión).
CREATE TABLE dbo.ParametroNegocio
(
    Id                  INT             IDENTITY (1, 1) NOT NULL,
    Codigo              VARCHAR (50)    NOT NULL,
    Valor               DECIMAL (18, 4) NOT NULL,
    VigenciaDesde       DATE            NOT NULL,
    VigenciaHasta       DATE            NULL,
    UsuarioCreacion     INT             NOT NULL,
    FechaCreacion       DATETIME2 (0)   NOT NULL CONSTRAINT DF_ParametroNegocio_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT             NULL,
    FechaModificacion   DATETIME2 (0)   NULL,
    Habilitado          BIT             NOT NULL CONSTRAINT DF_ParametroNegocio_Habilitado DEFAULT (1),
    Version             ROWVERSION      NOT NULL,
    CONSTRAINT PK_ParametroNegocio PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_ParametroNegocio_Codigo_Vigencia UNIQUE (Codigo, VigenciaDesde),
    CONSTRAINT FK_ParametroNegocio_TipoParametro FOREIGN KEY (Codigo) REFERENCES dbo.TipoParametro (Codigo),
    CONSTRAINT CK_ParametroNegocio_Valor CHECK (Valor >= 0),
    CONSTRAINT CK_ParametroNegocio_Vigencia CHECK (VigenciaHasta IS NULL OR VigenciaHasta >= VigenciaDesde)
);
--rollback DROP TABLE dbo.ParametroNegocio;

--changeset nicolas.campo:002-12-tabla-recargo
--comment: Cabecera con vigencia de la tabla de recargos por valor declarado.
CREATE TABLE dbo.TablaRecargo
(
    Id                  INT            IDENTITY (1, 1) NOT NULL,
    Descripcion         NVARCHAR (200) NOT NULL,
    VigenciaDesde       DATE           NOT NULL,
    VigenciaHasta       DATE           NULL,
    UsuarioCreacion     INT            NOT NULL,
    FechaCreacion       DATETIME2 (0)  NOT NULL CONSTRAINT DF_TablaRecargo_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT            NULL,
    FechaModificacion   DATETIME2 (0)  NULL,
    Habilitado          BIT            NOT NULL CONSTRAINT DF_TablaRecargo_Habilitado DEFAULT (1),
    Version             ROWVERSION     NOT NULL,
    CONSTRAINT PK_TablaRecargo PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_TablaRecargo_VigenciaDesde UNIQUE (VigenciaDesde),
    CONSTRAINT CK_TablaRecargo_Vigencia CHECK (VigenciaHasta IS NULL OR VigenciaHasta >= VigenciaDesde)
);
--rollback DROP TABLE dbo.TablaRecargo;

--changeset nicolas.campo:002-13-rango-valor-declarado-v2
--comment: Rangos (desde, hasta] de cada tabla de recargos.
CREATE TABLE dbo.RangoValorDeclarado
(
    Id                  INT             IDENTITY (1, 1) NOT NULL,
    TablaRecargoId      INT             NOT NULL,
    ValorDesde          DECIMAL (18, 2) NOT NULL,
    ValorHasta          DECIMAL (18, 2) NOT NULL,
    Porcentaje          DECIMAL (9, 4)  NOT NULL,
    Orden               INT             NOT NULL,
    UsuarioCreacion     INT             NOT NULL,
    FechaCreacion       DATETIME2 (0)   NOT NULL CONSTRAINT DF_RangoValorDeclarado_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT             NULL,
    FechaModificacion   DATETIME2 (0)   NULL,
    Habilitado          BIT             NOT NULL CONSTRAINT DF_RangoValorDeclarado_Habilitado DEFAULT (1),
    Version             ROWVERSION      NOT NULL,
    CONSTRAINT PK_RangoValorDeclarado PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_RangoValorDeclarado_Tabla_Orden UNIQUE (TablaRecargoId, Orden),
    CONSTRAINT FK_RangoValorDeclarado_TablaRecargo FOREIGN KEY (TablaRecargoId) REFERENCES dbo.TablaRecargo (Id),
    CONSTRAINT CK_RangoValorDeclarado_Rango CHECK (ValorHasta > ValorDesde),
    CONSTRAINT CK_RangoValorDeclarado_Porcentaje CHECK (Porcentaje >= 0 AND Porcentaje <= 100)
);
--rollback DROP TABLE dbo.RangoValorDeclarado;

--changeset nicolas.campo:002-14-envio-v2
--comment: Envío (movimiento): solo datos físicos y de admisión; se anula, no se deshabilita (DM-07).
CREATE TABLE dbo.Envio
(
    Id                  BIGINT          IDENTITY (1, 1) NOT NULL,
    NumeroRemesa        BIGINT          NOT NULL CONSTRAINT DF_Envio_NumeroRemesa DEFAULT (NEXT VALUE FOR dbo.SeqNumeroRemesa),
    FechaAdmision       DATETIME2 (0)   NOT NULL,
    LargoM              DECIMAL (9, 3)  NOT NULL,
    AnchoM              DECIMAL (9, 3)  NOT NULL,
    AltoM               DECIMAL (9, 3)  NOT NULL,
    VolumenM3           DECIMAL (12, 6) NOT NULL,
    PesoKg              DECIMAL (9, 3)  NOT NULL,
    ValorDeclarado      DECIMAL (18, 2) NOT NULL,
    Anulado             BIT             NOT NULL CONSTRAINT DF_Envio_Anulado DEFAULT (0),
    FechaAnulacion      DATETIME2 (0)   NULL,
    MotivoAnulacion     NVARCHAR (500)  NULL,
    UsuarioCreacion     INT             NOT NULL,
    FechaCreacion       DATETIME2 (0)   NOT NULL CONSTRAINT DF_Envio_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion INT             NULL,
    FechaModificacion   DATETIME2 (0)   NULL,
    Version             ROWVERSION      NOT NULL,
    CONSTRAINT PK_Envio PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Envio_NumeroRemesa UNIQUE (NumeroRemesa),
    CONSTRAINT CK_Envio_Dimensiones    CHECK (LargoM > 0 AND AnchoM > 0 AND AltoM > 0 AND VolumenM3 > 0),
    CONSTRAINT CK_Envio_Peso           CHECK (PesoKg > 0),
    CONSTRAINT CK_Envio_ValorDeclarado CHECK (ValorDeclarado > 0),
    CONSTRAINT CK_Envio_Anulacion CHECK (
           (Anulado = 0 AND FechaAnulacion IS NULL AND MotivoAnulacion IS NULL)
        OR (Anulado = 1 AND FechaAnulacion IS NOT NULL AND MotivoAnulacion IS NOT NULL))
);
--rollback DROP TABLE dbo.Envio;

--changeset nicolas.campo:002-15-envio-participante
--comment: Remitente y destinatario de cada envío, con copia de sus datos al momento del envío (detalle, DM-07).
CREATE TABLE dbo.EnvioParticipante
(
    Id                 BIGINT         IDENTITY (1, 1) NOT NULL,
    EnvioId            BIGINT         NOT NULL,
    TipoParticipante   CHAR (1)       NOT NULL,
    TerceroId          BIGINT         NOT NULL,
    TipoDocumento      VARCHAR (5)    NOT NULL,
    NumeroDocumento    VARCHAR (20)   NOT NULL,
    DigitoVerificacion TINYINT        NULL,
    NombreCompleto     NVARCHAR (200) NOT NULL,
    Telefono           VARCHAR (15)   NOT NULL,
    CiudadDane         CHAR (5)       NOT NULL,
    Direccion          NVARCHAR (150) NOT NULL,
    UsuarioCreacion    INT            NOT NULL,
    FechaCreacion      DATETIME2 (0)  NOT NULL CONSTRAINT DF_EnvioParticipante_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_EnvioParticipante PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_EnvioParticipante_Envio_Tipo UNIQUE (EnvioId, TipoParticipante),
    CONSTRAINT FK_EnvioParticipante_Envio            FOREIGN KEY (EnvioId)          REFERENCES dbo.Envio (Id),
    CONSTRAINT FK_EnvioParticipante_TipoParticipante FOREIGN KEY (TipoParticipante) REFERENCES dbo.TipoParticipante (Codigo),
    CONSTRAINT FK_EnvioParticipante_Tercero          FOREIGN KEY (TerceroId)        REFERENCES dbo.Tercero (Id),
    CONSTRAINT FK_EnvioParticipante_Ciudad           FOREIGN KEY (CiudadDane)       REFERENCES dbo.Ciudad (CodigoDane),
    CONSTRAINT CK_EnvioParticipante_DigitoVerificacion CHECK (
           (TipoDocumento = 'NIT' AND DigitoVerificacion IS NOT NULL AND DigitoVerificacion <= 9)
        OR (TipoDocumento <> 'NIT' AND DigitoVerificacion IS NULL))
);
--rollback DROP TABLE dbo.EnvioParticipante;

--changeset nicolas.campo:002-16-secuencia-factura
--comment: Consecutivo de factura, independiente del de remesa. NO CACHE evita saltos al reiniciar el motor.
CREATE SEQUENCE dbo.SeqNumeroFactura AS BIGINT START WITH 1 INCREMENT BY 1 NO CACHE;
--rollback DROP SEQUENCE dbo.SeqNumeroFactura;

--changeset nicolas.campo:002-17-factura
--comment: Factura (movimiento) con titular congelado, liquidación y anulación (DM-01, DM-07).
CREATE TABLE dbo.Factura
(
    Id                        BIGINT          IDENTITY (1, 1) NOT NULL,
    NumeroFactura             BIGINT          NOT NULL CONSTRAINT DF_Factura_NumeroFactura DEFAULT (NEXT VALUE FOR dbo.SeqNumeroFactura),
    EnvioId                   BIGINT          NOT NULL,
    TitularTerceroId          BIGINT          NOT NULL,
    TablaRecargoId            INT             NOT NULL,
    TitularTipoDocumento      VARCHAR (5)     NOT NULL,
    TitularNumeroDocumento    VARCHAR (20)    NOT NULL,
    TitularDigitoVerificacion TINYINT         NULL,
    TitularNombreCompleto     NVARCHAR (200)  NOT NULL,
    ValorBruto                DECIMAL (18, 2) NOT NULL,
    PorcentajeRecargo         DECIMAL (9, 4)  NOT NULL,
    CargoValorDeclarado       DECIMAL (18, 2) NOT NULL,
    Subtotal                  DECIMAL (18, 2) NOT NULL,
    PorcentajeIva             DECIMAL (9, 4)  NOT NULL,
    ValorIva                  DECIMAL (18, 2) NOT NULL,
    Total                     DECIMAL (18, 2) NOT NULL,
    FechaEmision              DATETIME2 (0)   NOT NULL,
    Anulada                   BIT             NOT NULL CONSTRAINT DF_Factura_Anulada DEFAULT (0),
    FechaAnulacion            DATETIME2 (0)   NULL,
    MotivoAnulacion           NVARCHAR (500)  NULL,
    UsuarioCreacion           INT             NOT NULL,
    FechaCreacion             DATETIME2 (0)   NOT NULL CONSTRAINT DF_Factura_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UsuarioModificacion       INT             NULL,
    FechaModificacion         DATETIME2 (0)   NULL,
    Version                   ROWVERSION      NOT NULL,
    CONSTRAINT PK_Factura PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Factura_NumeroFactura UNIQUE (NumeroFactura),
    CONSTRAINT FK_Factura_Envio        FOREIGN KEY (EnvioId)          REFERENCES dbo.Envio (Id),
    CONSTRAINT FK_Factura_Titular      FOREIGN KEY (TitularTerceroId) REFERENCES dbo.Tercero (Id),
    CONSTRAINT FK_Factura_TablaRecargo FOREIGN KEY (TablaRecargoId)   REFERENCES dbo.TablaRecargo (Id),
    CONSTRAINT CK_Factura_Valores CHECK (ValorBruto >= 0 AND CargoValorDeclarado >= 0 AND Subtotal >= 0 AND ValorIva >= 0 AND Total >= 0),
    CONSTRAINT CK_Factura_Porcentajes CHECK (PorcentajeRecargo BETWEEN 0 AND 100 AND PorcentajeIva BETWEEN 0 AND 100),
    CONSTRAINT CK_Factura_Anulacion CHECK (
           (Anulada = 0 AND FechaAnulacion IS NULL AND MotivoAnulacion IS NULL)
        OR (Anulada = 1 AND FechaAnulacion IS NOT NULL AND MotivoAnulacion IS NOT NULL)),
    CONSTRAINT CK_Factura_DigitoVerificacion CHECK (
           (TitularTipoDocumento = 'NIT' AND TitularDigitoVerificacion IS NOT NULL AND TitularDigitoVerificacion <= 9)
        OR (TitularTipoDocumento <> 'NIT' AND TitularDigitoVerificacion IS NULL))
);
--rollback DROP TABLE dbo.Factura;

--changeset nicolas.campo:002-18-factura-parametro
--comment: Versión exacta de cada parámetro con que se liquidó la factura (detalle, DM-01).
CREATE TABLE dbo.FacturaParametro
(
    FacturaId          BIGINT        NOT NULL,
    ParametroNegocioId INT           NOT NULL,
    UsuarioCreacion    INT           NOT NULL,
    FechaCreacion      DATETIME2 (0) NOT NULL CONSTRAINT DF_FacturaParametro_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_FacturaParametro PRIMARY KEY CLUSTERED (FacturaId, ParametroNegocioId),
    CONSTRAINT FK_FacturaParametro_Factura          FOREIGN KEY (FacturaId)          REFERENCES dbo.Factura (Id),
    CONSTRAINT FK_FacturaParametro_ParametroNegocio FOREIGN KEY (ParametroNegocioId) REFERENCES dbo.ParametroNegocio (Id)
);
--rollback DROP TABLE dbo.FacturaParametro;
