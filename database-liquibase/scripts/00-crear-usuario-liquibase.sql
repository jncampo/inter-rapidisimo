/*
    00 · Crea el login y el usuario con el que Liquibase se conecta.

    - Se ejecuta UNA vez por servidor/base, ANTES de cualquier comando de Liquibase
      (no puede ser un changeset: Liquibase necesita este usuario para conectarse).
    - Lo ejecuta un administrador con autenticación de Windows (sqlcmd -E).
    - Es idempotente: si el login, el usuario o el rol ya existen, no hace nada.
    - La contraseña NO está escrita aquí: llega como variable de sqlcmd $(ClaveLiquibase).

    Uso recomendado: ..\crear-usuario-liquibase.ps1 (pide la contraseña de forma oculta).
    Uso directo:
      sqlcmd -S localhost -E -b -i 00-crear-usuario-liquibase.sql ^
             -v UsuarioLiquibase=inter_liquibase BaseDatos=InterRapidisimoDb_Dev ClaveLiquibase="<clave>"
    Nota: la clave no debe contener comillas simples (').
*/
:on error exit
SET NOCOUNT ON;

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'$(UsuarioLiquibase)')
BEGIN
    CREATE LOGIN [$(UsuarioLiquibase)]
        WITH PASSWORD = N'$(ClaveLiquibase)',
             CHECK_POLICY = ON,
             DEFAULT_DATABASE = [$(BaseDatos)];
    PRINT N'Login $(UsuarioLiquibase) creado.';
END
ELSE
    PRINT N'Login $(UsuarioLiquibase) ya existe (sin cambios).';
GO

USE [$(BaseDatos)];
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'$(UsuarioLiquibase)')
BEGIN
    CREATE USER [$(UsuarioLiquibase)] FOR LOGIN [$(UsuarioLiquibase)];
    PRINT N'Usuario $(UsuarioLiquibase) creado en $(BaseDatos).';
END
ELSE
    PRINT N'Usuario $(UsuarioLiquibase) ya existe en $(BaseDatos) (sin cambios).';

-- db_owner: Liquibase crea/modifica objetos y sus tablas de control (DATABASECHANGELOG).
IF IS_ROLEMEMBER(N'db_owner', N'$(UsuarioLiquibase)') = 0
BEGIN
    ALTER ROLE db_owner ADD MEMBER [$(UsuarioLiquibase)];
    PRINT N'$(UsuarioLiquibase) agregado al rol db_owner.';
END
ELSE
    PRINT N'$(UsuarioLiquibase) ya pertenece a db_owner (sin cambios).';
GO
