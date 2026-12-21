-- Parámetros tarifarios modificables en caliente (tarifa base, peso base, valor kg adicional,
-- tope de valor declarado, límite volumétrico, tasa de IVA).
CREATE TABLE [dbo].[ParametroNegocio]
(
    [Codigo]             VARCHAR (50)    NOT NULL,
    [Valor]              DECIMAL (18, 4) NOT NULL,
    [Descripcion]        NVARCHAR (200)  NOT NULL,
    [FechaActualizacion] DATETIME2 (0)   NOT NULL CONSTRAINT [DF_ParametroNegocio_Fecha] DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_ParametroNegocio] PRIMARY KEY CLUSTERED ([Codigo]),
    CONSTRAINT [CK_ParametroNegocio_Valor] CHECK ([Valor] >= 0)
);
