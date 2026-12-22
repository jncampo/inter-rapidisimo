--liquibase formatted sql

-- =====================================================================
-- 006 · Eliminación de los respaldos *_v1 del esquema 001.
-- NO está incluido en el changelog maestro: agréguelo solo cuando haya
-- verificado que la migración (004) quedó bien y ya no necesite los respaldos.
-- =====================================================================

--changeset nicolas.campo:006-01-eliminar-respaldos-v1
--comment: Elimina Envio_v1, ParametroNegocio_v1 y RangoValorDeclarado_v1.
DROP TABLE dbo.Envio_v1;
DROP TABLE dbo.ParametroNegocio_v1;
DROP TABLE dbo.RangoValorDeclarado_v1;
--rollback -- Los respaldos eliminados no se pueden recuperar con Liquibase.
--rollback SELECT 1;
