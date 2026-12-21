-- Venta de envío (remesa). Guarda la liquidación calculada por el dominio y los
-- porcentajes aplicados, para que la factura se pueda reimprimir aunque luego cambien los parámetros.
CREATE TABLE [dbo].[Envio]
(
    [Id]                              BIGINT          IDENTITY (1, 1) NOT NULL,
    [NumeroRemesa]                    BIGINT          NOT NULL
        CONSTRAINT [DF_Envio_NumeroRemesa] DEFAULT (NEXT VALUE FOR [dbo].[SeqNumeroRemesa]),

    -- Remitente (titular de la factura)
    [RemitenteTipoDocumento]          VARCHAR (5)     NOT NULL,
    [RemitenteNumeroDocumento]        VARCHAR (20)    NOT NULL,
    [RemitentePrimerNombre]           NVARCHAR (50)   NOT NULL,
    [RemitenteSegundoNombre]          NVARCHAR (50)   NULL,
    [RemitentePrimerApellido]         NVARCHAR (50)   NOT NULL,
    [RemitenteSegundoApellido]        NVARCHAR (50)   NULL,
    [RemitenteCiudadDane]             CHAR (5)        NOT NULL,
    [RemitenteDireccion]              NVARCHAR (150)  NOT NULL,
    [RemitenteTelefono]               VARCHAR (15)    NOT NULL,

    -- Destinatario
    [DestinatarioTipoDocumento]       VARCHAR (5)     NOT NULL,
    [DestinatarioNumeroDocumento]     VARCHAR (20)    NOT NULL,
    [DestinatarioPrimerNombre]        NVARCHAR (50)   NOT NULL,
    [DestinatarioSegundoNombre]       NVARCHAR (50)   NULL,
    [DestinatarioPrimerApellido]      NVARCHAR (50)   NOT NULL,
    [DestinatarioSegundoApellido]     NVARCHAR (50)   NULL,
    [DestinatarioCiudadDane]          CHAR (5)        NOT NULL,
    [DestinatarioDireccion]           NVARCHAR (150)  NOT NULL,
    [DestinatarioTelefono]            VARCHAR (15)    NOT NULL,

    -- Paquete
    [LargoM]                          DECIMAL (9, 3)  NOT NULL,
    [AnchoM]                          DECIMAL (9, 3)  NOT NULL,
    [AltoM]                           DECIMAL (9, 3)  NOT NULL,
    [VolumenM3]                       DECIMAL (12, 6) NOT NULL,
    [PesoKg]                          DECIMAL (9, 3)  NOT NULL,
    [ValorDeclarado]                  DECIMAL (18, 2) NOT NULL,

    -- Liquidación
    [ValorBruto]                      DECIMAL (18, 2) NOT NULL,
    [PorcentajeRecargo]               DECIMAL (9, 4)  NOT NULL,
    [CargoValorDeclarado]             DECIMAL (18, 2) NOT NULL,
    [Subtotal]                        DECIMAL (18, 2) NOT NULL,
    [PorcentajeIva]                   DECIMAL (9, 4)  NOT NULL,
    [ValorIva]                        DECIMAL (18, 2) NOT NULL,
    [Total]                           DECIMAL (18, 2) NOT NULL,

    [UsuarioId]                       INT             NOT NULL,
    [FechaCreacion]                   DATETIME2 (0)   NOT NULL CONSTRAINT [DF_Envio_FechaCreacion] DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT [PK_Envio] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Envio_NumeroRemesa] UNIQUE ([NumeroRemesa]),
    CONSTRAINT [FK_Envio_RemitenteTipoDocumento]    FOREIGN KEY ([RemitenteTipoDocumento])    REFERENCES [dbo].[TipoDocumento] ([Codigo]),
    CONSTRAINT [FK_Envio_DestinatarioTipoDocumento] FOREIGN KEY ([DestinatarioTipoDocumento]) REFERENCES [dbo].[TipoDocumento] ([Codigo]),
    CONSTRAINT [FK_Envio_RemitenteCiudad]           FOREIGN KEY ([RemitenteCiudadDane])       REFERENCES [dbo].[Ciudad] ([CodigoDane]),
    CONSTRAINT [FK_Envio_DestinatarioCiudad]        FOREIGN KEY ([DestinatarioCiudadDane])    REFERENCES [dbo].[Ciudad] ([CodigoDane]),
    CONSTRAINT [FK_Envio_Usuario]                   FOREIGN KEY ([UsuarioId])                 REFERENCES [dbo].[Usuario] ([Id]),
    CONSTRAINT [CK_Envio_Dimensiones]   CHECK ([LargoM] > 0 AND [AnchoM] > 0 AND [AltoM] > 0),
    CONSTRAINT [CK_Envio_Peso]          CHECK ([PesoKg] > 0),
    CONSTRAINT [CK_Envio_ValorDeclarado] CHECK ([ValorDeclarado] > 0)
);
GO

CREATE NONCLUSTERED INDEX [IX_Envio_FechaCreacion]
    ON [dbo].[Envio] ([FechaCreacion] DESC)
    INCLUDE ([NumeroRemesa]);
