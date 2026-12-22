--liquibase formatted sql

-- =====================================================================
-- 005 · Restricciones, índices y triggers del modelo v2.
-- Se aplican después del poblamiento (003) y la migración (004) para que
-- las llaves foráneas de auditoría validen datos que ya existen (falla F1).
-- =====================================================================

--changeset nicolas.campo:005-01-usuario-rol
--comment: El rol pasa a ser obligatorio y llave foránea; se elimina la columna Rol en texto del esquema 001.
ALTER TABLE dbo.Usuario ALTER COLUMN RolCodigo VARCHAR (20) NOT NULL;
ALTER TABLE dbo.Usuario ADD CONSTRAINT FK_Usuario_Rol FOREIGN KEY (RolCodigo) REFERENCES dbo.Rol (Codigo);
ALTER TABLE dbo.Usuario DROP COLUMN Rol;
--rollback ALTER TABLE dbo.Usuario ADD Rol NVARCHAR (30) NULL;
--rollback UPDATE u SET Rol = r.Nombre FROM dbo.Usuario u JOIN dbo.Rol r ON r.Codigo = u.RolCodigo;
--rollback ALTER TABLE dbo.Usuario DROP CONSTRAINT FK_Usuario_Rol;
--rollback ALTER TABLE dbo.Usuario ALTER COLUMN RolCodigo VARCHAR (20) NULL;

--changeset nicolas.campo:005-02-auditoria-not-null
--comment: UsuarioCreacion obligatorio en las tablas del esquema 001, ya completado por el poblamiento.
ALTER TABLE dbo.Usuario       ALTER COLUMN UsuarioCreacion INT NOT NULL;
ALTER TABLE dbo.TipoDocumento ALTER COLUMN UsuarioCreacion INT NOT NULL;
ALTER TABLE dbo.Ciudad        ALTER COLUMN UsuarioCreacion INT NOT NULL;
--rollback ALTER TABLE dbo.Usuario       ALTER COLUMN UsuarioCreacion INT NULL;
--rollback ALTER TABLE dbo.TipoDocumento ALTER COLUMN UsuarioCreacion INT NULL;
--rollback ALTER TABLE dbo.Ciudad        ALTER COLUMN UsuarioCreacion INT NULL;

--changeset nicolas.campo:005-03-auditoria-llaves-foraneas
--comment: Llaves foráneas de auditoría hacia Usuario (WITH CHECK: validan los datos ya cargados).
ALTER TABLE dbo.Rol ADD CONSTRAINT FK_Rol_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Rol ADD CONSTRAINT FK_Rol_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Usuario ADD CONSTRAINT FK_Usuario_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Usuario ADD CONSTRAINT FK_Usuario_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoDocumento ADD CONSTRAINT FK_TipoDocumento_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoDocumento ADD CONSTRAINT FK_TipoDocumento_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Ciudad ADD CONSTRAINT FK_Ciudad_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Ciudad ADD CONSTRAINT FK_Ciudad_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoTercero ADD CONSTRAINT FK_TipoTercero_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoTercero ADD CONSTRAINT FK_TipoTercero_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoDocumentoTipoTercero ADD CONSTRAINT FK_TipoDocumentoTipoTercero_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoDocumentoTipoTercero ADD CONSTRAINT FK_TipoDocumentoTipoTercero_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Tercero ADD CONSTRAINT FK_Tercero_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Tercero ADD CONSTRAINT FK_Tercero_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoParticipante ADD CONSTRAINT FK_TipoParticipante_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoParticipante ADD CONSTRAINT FK_TipoParticipante_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoParametro ADD CONSTRAINT FK_TipoParametro_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TipoParametro ADD CONSTRAINT FK_TipoParametro_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.ParametroNegocio ADD CONSTRAINT FK_ParametroNegocio_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.ParametroNegocio ADD CONSTRAINT FK_ParametroNegocio_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TablaRecargo ADD CONSTRAINT FK_TablaRecargo_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.TablaRecargo ADD CONSTRAINT FK_TablaRecargo_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.RangoValorDeclarado ADD CONSTRAINT FK_RangoValorDeclarado_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.RangoValorDeclarado ADD CONSTRAINT FK_RangoValorDeclarado_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Envio ADD CONSTRAINT FK_Envio_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Envio ADD CONSTRAINT FK_Envio_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Factura ADD CONSTRAINT FK_Factura_UsuarioCreacion     FOREIGN KEY (UsuarioCreacion)     REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.Factura ADD CONSTRAINT FK_Factura_UsuarioModificacion FOREIGN KEY (UsuarioModificacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.EnvioParticipante ADD CONSTRAINT FK_EnvioParticipante_UsuarioCreacion FOREIGN KEY (UsuarioCreacion) REFERENCES dbo.Usuario (Id);
ALTER TABLE dbo.FacturaParametro ADD CONSTRAINT FK_FacturaParametro_UsuarioCreacion FOREIGN KEY (UsuarioCreacion) REFERENCES dbo.Usuario (Id);
--rollback ALTER TABLE dbo.Rol DROP CONSTRAINT FK_Rol_UsuarioCreacion, FK_Rol_UsuarioModificacion;
--rollback ALTER TABLE dbo.Usuario DROP CONSTRAINT FK_Usuario_UsuarioCreacion, FK_Usuario_UsuarioModificacion;
--rollback ALTER TABLE dbo.TipoDocumento DROP CONSTRAINT FK_TipoDocumento_UsuarioCreacion, FK_TipoDocumento_UsuarioModificacion;
--rollback ALTER TABLE dbo.Ciudad DROP CONSTRAINT FK_Ciudad_UsuarioCreacion, FK_Ciudad_UsuarioModificacion;
--rollback ALTER TABLE dbo.TipoTercero DROP CONSTRAINT FK_TipoTercero_UsuarioCreacion, FK_TipoTercero_UsuarioModificacion;
--rollback ALTER TABLE dbo.TipoDocumentoTipoTercero DROP CONSTRAINT FK_TipoDocumentoTipoTercero_UsuarioCreacion, FK_TipoDocumentoTipoTercero_UsuarioModificacion;
--rollback ALTER TABLE dbo.Tercero DROP CONSTRAINT FK_Tercero_UsuarioCreacion, FK_Tercero_UsuarioModificacion;
--rollback ALTER TABLE dbo.TipoParticipante DROP CONSTRAINT FK_TipoParticipante_UsuarioCreacion, FK_TipoParticipante_UsuarioModificacion;
--rollback ALTER TABLE dbo.TipoParametro DROP CONSTRAINT FK_TipoParametro_UsuarioCreacion, FK_TipoParametro_UsuarioModificacion;
--rollback ALTER TABLE dbo.ParametroNegocio DROP CONSTRAINT FK_ParametroNegocio_UsuarioCreacion, FK_ParametroNegocio_UsuarioModificacion;
--rollback ALTER TABLE dbo.TablaRecargo DROP CONSTRAINT FK_TablaRecargo_UsuarioCreacion, FK_TablaRecargo_UsuarioModificacion;
--rollback ALTER TABLE dbo.RangoValorDeclarado DROP CONSTRAINT FK_RangoValorDeclarado_UsuarioCreacion, FK_RangoValorDeclarado_UsuarioModificacion;
--rollback ALTER TABLE dbo.Envio DROP CONSTRAINT FK_Envio_UsuarioCreacion, FK_Envio_UsuarioModificacion;
--rollback ALTER TABLE dbo.Factura DROP CONSTRAINT FK_Factura_UsuarioCreacion, FK_Factura_UsuarioModificacion;
--rollback ALTER TABLE dbo.EnvioParticipante DROP CONSTRAINT FK_EnvioParticipante_UsuarioCreacion;
--rollback ALTER TABLE dbo.FacturaParametro DROP CONSTRAINT FK_FacturaParametro_UsuarioCreacion;

--changeset nicolas.campo:005-04-indices-unicos-filtrados
--comment: Una sola versión abierta por parámetro y por tabla de recargos; una sola factura activa por envío.
CREATE UNIQUE NONCLUSTERED INDEX UX_ParametroNegocio_Ultima
    ON dbo.ParametroNegocio (Codigo) WHERE VigenciaHasta IS NULL AND Habilitado = 1;
CREATE UNIQUE NONCLUSTERED INDEX UX_TablaRecargo_Ultima
    ON dbo.TablaRecargo (VigenciaHasta) WHERE VigenciaHasta IS NULL AND Habilitado = 1;
CREATE UNIQUE NONCLUSTERED INDEX UX_Factura_Envio_Activa
    ON dbo.Factura (EnvioId) WHERE Anulada = 0;
--rollback DROP INDEX UX_ParametroNegocio_Ultima ON dbo.ParametroNegocio;
--rollback DROP INDEX UX_TablaRecargo_Ultima ON dbo.TablaRecargo;
--rollback DROP INDEX UX_Factura_Envio_Activa ON dbo.Factura;

--changeset nicolas.campo:005-05-indices-llaves-foraneas
--comment: Índices de DM-04 y de la fecha de admisión para los reportes.
CREATE NONCLUSTERED INDEX IX_TipoDocumentoTipoTercero_TipoTercero ON dbo.TipoDocumentoTipoTercero (TipoTercero);
CREATE NONCLUSTERED INDEX IX_Tercero_TipoDocumento_TipoTercero ON dbo.Tercero (TipoDocumento, TipoTercero);
CREATE NONCLUSTERED INDEX IX_EnvioParticipante_TerceroId ON dbo.EnvioParticipante (TerceroId) INCLUDE (EnvioId, TipoParticipante);
CREATE NONCLUSTERED INDEX IX_EnvioParticipante_TipoParticipante_CiudadDane ON dbo.EnvioParticipante (TipoParticipante, CiudadDane) INCLUDE (EnvioId);
CREATE NONCLUSTERED INDEX IX_Envio_UsuarioCreacion ON dbo.Envio (UsuarioCreacion, FechaAdmision);
CREATE NONCLUSTERED INDEX IX_Envio_FechaAdmision ON dbo.Envio (FechaAdmision DESC) INCLUDE (NumeroRemesa);
CREATE NONCLUSTERED INDEX IX_Factura_EnvioId ON dbo.Factura (EnvioId) INCLUDE (Anulada);
CREATE NONCLUSTERED INDEX IX_Factura_TitularTerceroId ON dbo.Factura (TitularTerceroId, FechaEmision);
CREATE NONCLUSTERED INDEX IX_Factura_TablaRecargoId ON dbo.Factura (TablaRecargoId);
CREATE NONCLUSTERED INDEX IX_FacturaParametro_ParametroNegocioId ON dbo.FacturaParametro (ParametroNegocioId);
--rollback DROP INDEX IX_TipoDocumentoTipoTercero_TipoTercero ON dbo.TipoDocumentoTipoTercero;
--rollback DROP INDEX IX_Tercero_TipoDocumento_TipoTercero ON dbo.Tercero;
--rollback DROP INDEX IX_EnvioParticipante_TerceroId ON dbo.EnvioParticipante;
--rollback DROP INDEX IX_EnvioParticipante_TipoParticipante_CiudadDane ON dbo.EnvioParticipante;
--rollback DROP INDEX IX_Envio_UsuarioCreacion ON dbo.Envio;
--rollback DROP INDEX IX_Envio_FechaAdmision ON dbo.Envio;
--rollback DROP INDEX IX_Factura_EnvioId ON dbo.Factura;
--rollback DROP INDEX IX_Factura_TitularTerceroId ON dbo.Factura;
--rollback DROP INDEX IX_Factura_TablaRecargoId ON dbo.Factura;
--rollback DROP INDEX IX_FacturaParametro_ParametroNegocioId ON dbo.FacturaParametro;

--changeset nicolas.campo:005-06-trigger-parametro-usado splitStatements:false
--comment: DM-01 (R2): una versión de parámetro usada en una factura no se modifica ni se elimina.
CREATE OR ALTER TRIGGER dbo.TR_ParametroNegocio_ProtegerVersionUsada
ON dbo.ParametroNegocio
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM deleted d
        LEFT JOIN inserted i ON i.Id = d.Id
        WHERE (i.Id IS NULL
               OR i.Valor <> d.Valor
               OR i.Codigo <> d.Codigo
               OR i.VigenciaDesde <> d.VigenciaDesde)
          AND EXISTS (SELECT 1 FROM dbo.FacturaParametro fp WHERE fp.ParametroNegocioId = d.Id)
    )
        THROW 50010, N'La versión del parámetro ya fue usada en una factura y no se puede modificar ni eliminar. Programe una nueva versión.', 1;
END;
--rollback DROP TRIGGER dbo.TR_ParametroNegocio_ProtegerVersionUsada;

--changeset nicolas.campo:005-07-trigger-tabla-recargo-usada splitStatements:false
--comment: Punto B: una tabla de recargos usada en una factura no cambia su fecha de inicio ni se elimina.
CREATE OR ALTER TRIGGER dbo.TR_TablaRecargo_ProtegerUsada
ON dbo.TablaRecargo
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM deleted d
        LEFT JOIN inserted i ON i.Id = d.Id
        WHERE (i.Id IS NULL OR i.VigenciaDesde <> d.VigenciaDesde)
          AND EXISTS (SELECT 1 FROM dbo.Factura f WHERE f.TablaRecargoId = d.Id)
    )
        THROW 50011, N'La tabla de recargos ya fue usada en una factura: no se puede cambiar su fecha de inicio ni eliminar. Programe una nueva tabla.', 1;
END;
--rollback DROP TRIGGER dbo.TR_TablaRecargo_ProtegerUsada;

--changeset nicolas.campo:005-08-trigger-rangos-usados splitStatements:false
--comment: Punto B: los rangos de una tabla de recargos usada en una factura no se agregan, modifican ni eliminan.
CREATE OR ALTER TRIGGER dbo.TR_RangoValorDeclarado_ProtegerTablaUsada
ON dbo.RangoValorDeclarado
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM (SELECT TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden FROM inserted
              EXCEPT
              SELECT TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden FROM deleted) AS cambio
        WHERE EXISTS (SELECT 1 FROM dbo.Factura f WHERE f.TablaRecargoId = cambio.TablaRecargoId)
    )
    OR EXISTS (
        SELECT 1
        FROM (SELECT TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden FROM deleted
              EXCEPT
              SELECT TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden FROM inserted) AS cambio
        WHERE EXISTS (SELECT 1 FROM dbo.Factura f WHERE f.TablaRecargoId = cambio.TablaRecargoId)
    )
        THROW 50012, N'Los rangos de una tabla de recargos usada en una factura no se pueden modificar. Programe una nueva tabla.', 1;
END;
--rollback DROP TRIGGER dbo.TR_RangoValorDeclarado_ProtegerTablaUsada;
