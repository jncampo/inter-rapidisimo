--liquibase formatted sql

-- =====================================================================
-- 004 · Migración de los envíos del esquema 001 (Envio_v1) al modelo v2.
--
-- Por cada envío existente:
--   * Remitente y destinatario -> Tercero (uno por documento; si el mismo
--     documento aparece con datos distintos, gana el envío más reciente).
--   * Envio (mismo Id y mismo número de remesa) + 2 filas en EnvioParticipante.
--   * Factura (numerada por orden de Id) con el remitente como titular,
--     la tabla de recargos inicial y las versiones de parámetros vigentes.
--
-- Supuestos (esquema 001):
--   * El NIT se guardaba con el dígito de verificación al final, sin guion
--     (9 o 10 dígitos). Se separa: número = todos menos el último; DV = el último.
--   * Un NIT se migra como empresa (E) y sus nombres forman la razón social.
--   * FechaAdmision y FechaEmision = FechaCreacion original (UTC).
--   * Usuario que registró = UsuarioId original.
--
-- Si Envio_v1 está vacía, el changeset no inserta nada.
-- Va en un solo lote (splitStatements:false).
-- =====================================================================

--changeset nicolas.campo:004-01-migracion-envios splitStatements:false
--comment: Migra Envio_v1 a Tercero, Envio, EnvioParticipante, Factura y FacturaParametro.
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.Envio_v1', N'U') IS NOT NULL
BEGIN
    EXEC sp_executesql N'
    ;WITH Participantes AS (
        SELECT e.Id AS EnvioId, e.RemitenteTipoDocumento AS TipoDocumento, e.RemitenteNumeroDocumento AS Numero,
               e.RemitentePrimerNombre AS PrimerNombre, NULLIF(LTRIM(RTRIM(e.RemitenteSegundoNombre)), N'''') AS SegundoNombre,
               e.RemitentePrimerApellido AS PrimerApellido, NULLIF(LTRIM(RTRIM(e.RemitenteSegundoApellido)), N'''') AS SegundoApellido,
               e.RemitenteTelefono AS Telefono, e.UsuarioId
        FROM dbo.Envio_v1 e
        UNION ALL
        SELECT e.Id, e.DestinatarioTipoDocumento, e.DestinatarioNumeroDocumento,
               e.DestinatarioPrimerNombre, NULLIF(LTRIM(RTRIM(e.DestinatarioSegundoNombre)), N''''),
               e.DestinatarioPrimerApellido, NULLIF(LTRIM(RTRIM(e.DestinatarioSegundoApellido)), N''''),
               e.DestinatarioTelefono, e.UsuarioId
        FROM dbo.Envio_v1 e
    ),
    Normalizados AS (
        SELECT p.*,
               d.NumeroDocumento, d.DigitoVerificacion,
               ROW_NUMBER() OVER (PARTITION BY p.TipoDocumento, d.NumeroDocumento ORDER BY p.EnvioId DESC) AS Orden
        FROM Participantes p
        CROSS APPLY (SELECT
            CASE WHEN p.TipoDocumento = ''NIT'' THEN LEFT(p.Numero, LEN(p.Numero) - 1) ELSE p.Numero END AS NumeroDocumento,
            CASE WHEN p.TipoDocumento = ''NIT'' THEN CAST(RIGHT(p.Numero, 1) AS TINYINT) END AS DigitoVerificacion
        ) d
    )
    INSERT INTO dbo.Tercero (TipoTercero, TipoDocumento, NumeroDocumento, DigitoVerificacion,
                             PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, RazonSocial,
                             Telefono, UsuarioCreacion)
    SELECT CASE WHEN n.TipoDocumento = ''NIT'' THEN ''E'' ELSE ''P'' END,
           n.TipoDocumento, n.NumeroDocumento, n.DigitoVerificacion,
           CASE WHEN n.TipoDocumento = ''NIT'' THEN NULL ELSE n.PrimerNombre END,
           CASE WHEN n.TipoDocumento = ''NIT'' THEN NULL ELSE n.SegundoNombre END,
           CASE WHEN n.TipoDocumento = ''NIT'' THEN NULL ELSE n.PrimerApellido END,
           CASE WHEN n.TipoDocumento = ''NIT'' THEN NULL ELSE n.SegundoApellido END,
           CASE WHEN n.TipoDocumento = ''NIT''
                THEN CONCAT_WS(N'' '', n.PrimerNombre, n.SegundoNombre, n.PrimerApellido, n.SegundoApellido) END,
           n.Telefono, n.UsuarioId
    FROM Normalizados n
    WHERE n.Orden = 1
      AND NOT EXISTS (SELECT 1 FROM dbo.Tercero t
                      WHERE t.TipoDocumento = n.TipoDocumento AND t.NumeroDocumento = n.NumeroDocumento);

    -- Envíos: se conserva el Id y el número de remesa.
    SET IDENTITY_INSERT dbo.Envio ON;
    INSERT INTO dbo.Envio (Id, NumeroRemesa, FechaAdmision, LargoM, AnchoM, AltoM, VolumenM3, PesoKg, ValorDeclarado,
                           Anulado, UsuarioCreacion, FechaCreacion)
    SELECT e.Id, e.NumeroRemesa, e.FechaCreacion, e.LargoM, e.AnchoM, e.AltoM, e.VolumenM3, e.PesoKg, e.ValorDeclarado,
           0, e.UsuarioId, e.FechaCreacion
    FROM dbo.Envio_v1 e
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Envio x WHERE x.Id = e.Id);
    SET IDENTITY_INSERT dbo.Envio OFF;

    -- Participantes: remitente (R) y destinatario (D), con copia de los datos del envío original.
    ;WITH Origen AS (
        SELECT e.Id AS EnvioId, ''R'' AS TipoParticipante,
               e.RemitenteTipoDocumento AS TipoDocumento, e.RemitenteNumeroDocumento AS Numero,
               CONCAT_WS(N'' '', e.RemitentePrimerNombre, NULLIF(LTRIM(RTRIM(e.RemitenteSegundoNombre)), N''''),
                                e.RemitentePrimerApellido, NULLIF(LTRIM(RTRIM(e.RemitenteSegundoApellido)), N'''')) AS NombreCompleto,
               e.RemitenteTelefono AS Telefono, e.RemitenteCiudadDane AS CiudadDane, e.RemitenteDireccion AS Direccion,
               e.UsuarioId, e.FechaCreacion
        FROM dbo.Envio_v1 e
        UNION ALL
        SELECT e.Id, ''D'',
               e.DestinatarioTipoDocumento, e.DestinatarioNumeroDocumento,
               CONCAT_WS(N'' '', e.DestinatarioPrimerNombre, NULLIF(LTRIM(RTRIM(e.DestinatarioSegundoNombre)), N''''),
                                e.DestinatarioPrimerApellido, NULLIF(LTRIM(RTRIM(e.DestinatarioSegundoApellido)), N'''')),
               e.DestinatarioTelefono, e.DestinatarioCiudadDane, e.DestinatarioDireccion,
               e.UsuarioId, e.FechaCreacion
        FROM dbo.Envio_v1 e
    )
    INSERT INTO dbo.EnvioParticipante (EnvioId, TipoParticipante, TerceroId, TipoDocumento, NumeroDocumento,
                                       DigitoVerificacion, NombreCompleto, Telefono, CiudadDane, Direccion,
                                       UsuarioCreacion, FechaCreacion)
    SELECT o.EnvioId, o.TipoParticipante, t.Id, o.TipoDocumento, d.NumeroDocumento, d.DigitoVerificacion,
           o.NombreCompleto, o.Telefono, o.CiudadDane, o.Direccion, o.UsuarioId, o.FechaCreacion
    FROM Origen o
    CROSS APPLY (SELECT
        CASE WHEN o.TipoDocumento = ''NIT'' THEN LEFT(o.Numero, LEN(o.Numero) - 1) ELSE o.Numero END AS NumeroDocumento,
        CASE WHEN o.TipoDocumento = ''NIT'' THEN CAST(RIGHT(o.Numero, 1) AS TINYINT) END AS DigitoVerificacion
    ) d
    JOIN dbo.Tercero t ON t.TipoDocumento = o.TipoDocumento AND t.NumeroDocumento = d.NumeroDocumento
    WHERE NOT EXISTS (SELECT 1 FROM dbo.EnvioParticipante x
                      WHERE x.EnvioId = o.EnvioId AND x.TipoParticipante = o.TipoParticipante);

    -- Facturas: una por envío, numeradas en orden de Id; titular = remitente.
    DECLARE @tablaRecargo INT = (SELECT TOP (1) Id FROM dbo.TablaRecargo ORDER BY VigenciaDesde);

    INSERT INTO dbo.Factura (NumeroFactura, EnvioId, TitularTerceroId, TablaRecargoId,
                             TitularTipoDocumento, TitularNumeroDocumento, TitularDigitoVerificacion, TitularNombreCompleto,
                             ValorBruto, PorcentajeRecargo, CargoValorDeclarado, Subtotal, PorcentajeIva, ValorIva, Total,
                             FechaEmision, Anulada, UsuarioCreacion, FechaCreacion)
    SELECT NEXT VALUE FOR dbo.SeqNumeroFactura OVER (ORDER BY e.Id),
           e.Id, r.TerceroId, @tablaRecargo,
           r.TipoDocumento, r.NumeroDocumento, r.DigitoVerificacion, r.NombreCompleto,
           e.ValorBruto, e.PorcentajeRecargo, e.CargoValorDeclarado, e.Subtotal, e.PorcentajeIva, e.ValorIva, e.Total,
           e.FechaCreacion, 0, e.UsuarioId, e.FechaCreacion
    FROM dbo.Envio_v1 e
    JOIN dbo.EnvioParticipante r ON r.EnvioId = e.Id AND r.TipoParticipante = ''R''
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Factura f WHERE f.EnvioId = e.Id);

    -- Versiones de parámetros con que quedan registradas las facturas migradas (DM-01).
    INSERT INTO dbo.FacturaParametro (FacturaId, ParametroNegocioId, UsuarioCreacion, FechaCreacion)
    SELECT f.Id, p.Id, f.UsuarioCreacion, f.FechaCreacion
    FROM dbo.Factura f
    JOIN dbo.ParametroNegocio p
      ON CAST(f.FechaEmision AS DATE) >= p.VigenciaDesde
     AND (p.VigenciaHasta IS NULL OR CAST(f.FechaEmision AS DATE) <= p.VigenciaHasta)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.FacturaParametro x
                      WHERE x.FacturaId = f.Id AND x.ParametroNegocioId = p.Id);
    ';
END;
--rollback -- Elimina solo lo migrado desde Envio_v1 (no los registros creados después).
--rollback DELETE fp FROM dbo.FacturaParametro fp JOIN dbo.Factura f ON f.Id = fp.FacturaId WHERE f.EnvioId IN (SELECT Id FROM dbo.Envio_v1);
--rollback DELETE FROM dbo.Factura WHERE EnvioId IN (SELECT Id FROM dbo.Envio_v1);
--rollback DELETE FROM dbo.EnvioParticipante WHERE EnvioId IN (SELECT Id FROM dbo.Envio_v1);
--rollback DELETE FROM dbo.Envio WHERE Id IN (SELECT Id FROM dbo.Envio_v1);
--rollback DELETE t FROM dbo.Tercero t WHERE NOT EXISTS (SELECT 1 FROM dbo.EnvioParticipante p WHERE p.TerceroId = t.Id) AND NOT EXISTS (SELECT 1 FROM dbo.Factura f WHERE f.TitularTerceroId = t.Id);
