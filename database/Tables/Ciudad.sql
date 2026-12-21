-- Catálogo de ciudades capitales de Colombia (código DANE del municipio).
CREATE TABLE [dbo].[Ciudad]
(
    [CodigoDane]   CHAR (5)       NOT NULL,
    [Nombre]       NVARCHAR (100) NOT NULL,
    [Departamento] NVARCHAR (100) NOT NULL,
    [Activa]       BIT            NOT NULL CONSTRAINT [DF_Ciudad_Activa] DEFAULT (1),
    CONSTRAINT [PK_Ciudad] PRIMARY KEY CLUSTERED ([CodigoDane])
);
