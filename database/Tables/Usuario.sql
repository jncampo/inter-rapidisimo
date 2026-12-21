CREATE TABLE [dbo].[Usuario]
(
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [NombreUsuario]  NVARCHAR (50)  NOT NULL,
    [PasswordHash]   NVARCHAR (256) NOT NULL,
    [NombreCompleto] NVARCHAR (150) NOT NULL,
    [Rol]            NVARCHAR (30)  NOT NULL,
    [Activo]         BIT            NOT NULL CONSTRAINT [DF_Usuario_Activo] DEFAULT (1),
    [FechaCreacion]  DATETIME2 (0)  NOT NULL CONSTRAINT [DF_Usuario_FechaCreacion] DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT [PK_Usuario] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Usuario_NombreUsuario] UNIQUE ([NombreUsuario])
);
