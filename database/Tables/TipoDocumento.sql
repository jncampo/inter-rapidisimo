CREATE TABLE [dbo].[TipoDocumento]
(
    [Codigo] VARCHAR (5)   NOT NULL,
    [Nombre] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_TipoDocumento] PRIMARY KEY CLUSTERED ([Codigo])
);
