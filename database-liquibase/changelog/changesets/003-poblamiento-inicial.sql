--liquibase formatted sql

-- =====================================================================
-- 003 · Poblamiento de datos iniciales (fuente única: Liquibase).
-- El inicializador del backend (InicializadorBaseDatos) deja de sembrar datos.
--
-- Reglas:
--   * Idempotente: cada bloque inserta solo lo que falta (por su llave), así
--     no duplica lo que el backend ya había sembrado en la base de desarrollo.
--   * Todo lo que se crea queda con UsuarioCreacion = usuario "sistema".
--   * Parámetros y rangos: si había valores en las tablas *_v1 (respaldo del
--     esquema 001) se conservan; solo se usan los valores por defecto cuando
--     no existían.
--   * Va en un solo lote (splitStatements:false) para compartir @sistema.
-- =====================================================================

--changeset nicolas.campo:003-01-poblamiento-inicial splitStatements:false
--comment: Usuario sistema, roles, catálogos, ciudades, parámetros con vigencia, tabla de recargos y usuario de prueba.
SET NOCOUNT ON;

DECLARE @sistema INT;
DECLARE @vigenciaInicial DATE = '2026-01-01';

-- ---------------------------------------------------------------------
-- 1. Usuario de sistema (F1, F2): autor de los datos iniciales.
--    Sin contraseña: no puede iniciar sesión. Se audita a sí mismo.
--    (La columna Rol del esquema 001 aún existe; se elimina en 005.)
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE NombreUsuario = N'sistema')
    INSERT INTO dbo.Usuario (NombreUsuario, PasswordHash, NombreCompleto, Rol, Habilitado)
    VALUES (N'sistema', NULL, N'Usuario de sistema', N'ADMIN', 1);

SELECT @sistema = Id FROM dbo.Usuario WHERE NombreUsuario = N'sistema';

UPDATE dbo.Usuario SET UsuarioCreacion = @sistema WHERE UsuarioCreacion IS NULL;

-- ---------------------------------------------------------------------
-- 2. Roles (DM-08) y asignación a los usuarios existentes.
-- ---------------------------------------------------------------------
INSERT INTO dbo.Rol (Codigo, Nombre, Descripcion, UsuarioCreacion)
SELECT v.Codigo, v.Nombre, v.Descripcion, @sistema
FROM (VALUES
        ('ADMIN',       N'Administrador', N'Gestiona usuarios, tarifas y parámetros'),
        ('OPERADOR',    N'Operador',      N'Registra envíos y emite facturas'),
        ('COORDINADOR', N'Coordinador',   N'Consulta reportes y anula envíos y facturas')
     ) AS v (Codigo, Nombre, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Rol r WHERE r.Codigo = v.Codigo);

-- El rol en texto del esquema 001 ("Operador") pasa a su código; si no coincide con ninguno, OPERADOR.
UPDATE u
SET    RolCodigo = COALESCE(r.Codigo, 'OPERADOR')
FROM   dbo.Usuario u
LEFT JOIN dbo.Rol r ON r.Codigo = UPPER(LTRIM(RTRIM(u.Rol)))
WHERE  u.RolCodigo IS NULL;

-- ---------------------------------------------------------------------
-- 3. Tipos de documento (existentes: se completa la auditoría).
-- ---------------------------------------------------------------------
UPDATE dbo.TipoDocumento SET UsuarioCreacion = @sistema WHERE UsuarioCreacion IS NULL;

INSERT INTO dbo.TipoDocumento (Codigo, Nombre, UsuarioCreacion)
SELECT v.Codigo, v.Nombre, @sistema
FROM (VALUES
        ('CC',  N'Cédula de ciudadanía'),
        ('CE',  N'Cédula de extranjería'),
        ('NIT', N'NIT'),
        ('PA',  N'Pasaporte')
     ) AS v (Codigo, Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoDocumento t WHERE t.Codigo = v.Codigo);

-- ---------------------------------------------------------------------
-- 4. Tipos de tercero y combinaciones válidas con el tipo de documento.
-- ---------------------------------------------------------------------
INSERT INTO dbo.TipoTercero (Codigo, Nombre, UsuarioCreacion)
SELECT v.Codigo, v.Nombre, @sistema
FROM (VALUES ('P', N'Persona'), ('E', N'Empresa')) AS v (Codigo, Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoTercero t WHERE t.Codigo = v.Codigo);

INSERT INTO dbo.TipoDocumentoTipoTercero (TipoDocumento, TipoTercero, UsuarioCreacion)
SELECT v.TipoDocumento, v.TipoTercero, @sistema
FROM (VALUES ('CC', 'P'), ('CE', 'P'), ('PA', 'P'), ('NIT', 'P'), ('NIT', 'E')) AS v (TipoDocumento, TipoTercero)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoDocumentoTipoTercero x
                  WHERE x.TipoDocumento = v.TipoDocumento AND x.TipoTercero = v.TipoTercero);

-- ---------------------------------------------------------------------
-- 5. Tipos de participante del envío (DM-08).
-- ---------------------------------------------------------------------
INSERT INTO dbo.TipoParticipante (Codigo, Nombre, UsuarioCreacion)
SELECT v.Codigo, v.Nombre, @sistema
FROM (VALUES ('R', N'Remitente'), ('D', N'Destinatario')) AS v (Codigo, Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoParticipante t WHERE t.Codigo = v.Codigo);

-- ---------------------------------------------------------------------
-- 6. Ciudades: capitales de departamento y Bogotá D.C. (código DANE del municipio).
-- ---------------------------------------------------------------------
UPDATE dbo.Ciudad SET UsuarioCreacion = @sistema WHERE UsuarioCreacion IS NULL;

INSERT INTO dbo.Ciudad (CodigoDane, Nombre, Departamento, UsuarioCreacion)
SELECT v.CodigoDane, v.Nombre, v.Departamento, @sistema
FROM (VALUES
        ('91001', N'Leticia', N'Amazonas'),
        ('05001', N'Medellín', N'Antioquia'),
        ('81001', N'Arauca', N'Arauca'),
        ('08001', N'Barranquilla', N'Atlántico'),
        ('11001', N'Bogotá D.C.', N'Bogotá D.C.'),
        ('13001', N'Cartagena de Indias', N'Bolívar'),
        ('15001', N'Tunja', N'Boyacá'),
        ('17001', N'Manizales', N'Caldas'),
        ('18001', N'Florencia', N'Caquetá'),
        ('85001', N'Yopal', N'Casanare'),
        ('19001', N'Popayán', N'Cauca'),
        ('20001', N'Valledupar', N'Cesar'),
        ('27001', N'Quibdó', N'Chocó'),
        ('23001', N'Montería', N'Córdoba'),
        ('94001', N'Inírida', N'Guainía'),
        ('95001', N'San José del Guaviare', N'Guaviare'),
        ('41001', N'Neiva', N'Huila'),
        ('44001', N'Riohacha', N'La Guajira'),
        ('47001', N'Santa Marta', N'Magdalena'),
        ('50001', N'Villavicencio', N'Meta'),
        ('52001', N'Pasto', N'Nariño'),
        ('54001', N'Cúcuta', N'Norte de Santander'),
        ('86001', N'Mocoa', N'Putumayo'),
        ('63001', N'Armenia', N'Quindío'),
        ('66001', N'Pereira', N'Risaralda'),
        ('88001', N'San Andrés', N'San Andrés, Providencia y Santa Catalina'),
        ('68001', N'Bucaramanga', N'Santander'),
        ('70001', N'Sincelejo', N'Sucre'),
        ('73001', N'Ibagué', N'Tolima'),
        ('76001', N'Cali', N'Valle del Cauca'),
        ('97001', N'Mitú', N'Vaupés'),
        ('99001', N'Puerto Carreño', N'Vichada')
     ) AS v (CodigoDane, Nombre, Departamento)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Ciudad c WHERE c.CodigoDane = v.CodigoDane);

-- ---------------------------------------------------------------------
-- 7. Tipos de parámetro (los mismos códigos que CodigosParametro del backend).
-- ---------------------------------------------------------------------
INSERT INTO dbo.TipoParametro (Codigo, Nombre, Descripcion, Unidad, UsuarioCreacion)
SELECT v.Codigo, v.Nombre, v.Descripcion, v.Unidad, @sistema
FROM (VALUES
        ('TARIFA_BASE',          N'Tarifa base',              N'Tarifa base fija hasta el peso base',        'PESOS'),
        ('PESO_BASE_KG',         N'Peso base',                N'Peso cubierto por la tarifa base',           'KG'),
        ('VALOR_KG_ADICIONAL',   N'Valor por kg adicional',   N'Valor por cada kilogramo adicional',         'PESOS'),
        ('TOPE_VALOR_DECLARADO', N'Tope de valor declarado',  N'Valor declarado máximo permitido',           'PESOS'),
        ('VOLUMEN_MAXIMO_M3',    N'Volumen máximo',           N'Límite volumétrico por paquete',             'M3'),
        ('PORCENTAJE_IVA',       N'IVA',                      N'Tasa de IVA aplicada al subtotal',           'PORCENTAJE')
     ) AS v (Codigo, Nombre, Descripcion, Unidad)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TipoParametro t WHERE t.Codigo = v.Codigo);

-- ---------------------------------------------------------------------
-- 8. Parámetros con vigencia: primera versión desde @vigenciaInicial, abierta (VigenciaHasta nula).
--    Primero los valores que ya existían en el esquema 001; luego los valores por defecto que falten.
-- ---------------------------------------------------------------------
IF OBJECT_ID(N'dbo.ParametroNegocio_v1', N'U') IS NOT NULL
    EXEC sp_executesql N'
        INSERT INTO dbo.ParametroNegocio (Codigo, Valor, VigenciaDesde, VigenciaHasta, UsuarioCreacion)
        SELECT p.Codigo, p.Valor, @vigencia, NULL, @usuario
        FROM dbo.ParametroNegocio_v1 p
        WHERE EXISTS (SELECT 1 FROM dbo.TipoParametro t WHERE t.Codigo = p.Codigo)
          AND NOT EXISTS (SELECT 1 FROM dbo.ParametroNegocio n WHERE n.Codigo = p.Codigo);',
        N'@vigencia DATE, @usuario INT', @vigencia = @vigenciaInicial, @usuario = @sistema;

INSERT INTO dbo.ParametroNegocio (Codigo, Valor, VigenciaDesde, VigenciaHasta, UsuarioCreacion)
SELECT v.Codigo, v.Valor, @vigenciaInicial, NULL, @sistema
FROM (VALUES
        ('TARIFA_BASE',          45000.0000),
        ('PESO_BASE_KG',             5.0000),
        ('VALOR_KG_ADICIONAL',    2000.0000),
        ('TOPE_VALOR_DECLARADO', 1500000.0000),
        ('VOLUMEN_MAXIMO_M3',        1.2000),
        ('PORCENTAJE_IVA',          19.0000)
     ) AS v (Codigo, Valor)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ParametroNegocio n WHERE n.Codigo = v.Codigo);

-- ---------------------------------------------------------------------
-- 9. Tabla de recargos por valor declarado: cabecera vigente desde @vigenciaInicial y sus rangos (desde, hasta].
--    Si el esquema 001 tenía rangos, se conservan; si no, se usan los valores por defecto.
-- ---------------------------------------------------------------------
DECLARE @tablaRecargo INT;

IF NOT EXISTS (SELECT 1 FROM dbo.TablaRecargo)
    INSERT INTO dbo.TablaRecargo (Descripcion, VigenciaDesde, VigenciaHasta, UsuarioCreacion)
    VALUES (N'Tabla de recargos inicial', @vigenciaInicial, NULL, @sistema);

SELECT @tablaRecargo = Id FROM dbo.TablaRecargo WHERE VigenciaDesde = @vigenciaInicial;

IF NOT EXISTS (SELECT 1 FROM dbo.RangoValorDeclarado WHERE TablaRecargoId = @tablaRecargo)
   AND OBJECT_ID(N'dbo.RangoValorDeclarado_v1', N'U') IS NOT NULL
    EXEC sp_executesql N'
        INSERT INTO dbo.RangoValorDeclarado (TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden, UsuarioCreacion)
        SELECT @tabla, r.ValorDesde, r.ValorHasta, r.Porcentaje, r.Orden, @usuario
        FROM dbo.RangoValorDeclarado_v1 r;',
        N'@tabla INT, @usuario INT', @tabla = @tablaRecargo, @usuario = @sistema;

IF NOT EXISTS (SELECT 1 FROM dbo.RangoValorDeclarado WHERE TablaRecargoId = @tablaRecargo)
    INSERT INTO dbo.RangoValorDeclarado (TablaRecargoId, ValorDesde, ValorHasta, Porcentaje, Orden, UsuarioCreacion)
    SELECT @tablaRecargo, v.ValorDesde, v.ValorHasta, v.Porcentaje, v.Orden, @sistema
    FROM (VALUES
            (      0.00,  100000.00, 1.0000, 1),
            ( 100000.00,  500000.00, 1.5000, 2),
            ( 500000.00,  750000.00, 2.5000, 3),
            ( 750000.00, 1000000.00, 3.0000, 4),
            (1000000.00, 1500000.00, 4.0000, 5)
         ) AS v (ValorDesde, ValorHasta, Porcentaje, Orden);

-- ---------------------------------------------------------------------
-- 10. Usuario de prueba de la prueba técnica (README): operador / Inter2026*.
--     Se guarda solo el hash PBKDF2-SHA256 (mismo formato que HashContrasenaPbkdf2).
-- ---------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE NombreUsuario = N'operador')
    INSERT INTO dbo.Usuario (NombreUsuario, PasswordHash, NombreCompleto, Rol, RolCodigo, Habilitado, UsuarioCreacion)
    VALUES (N'operador',
            N'PBKDF2$SHA256$100000$CBJAZ2a/O1fkVeXSu6qfpQ==$QBv8VC/vNCslc4xPIP1ARRrvAb1k/ejMg3xNZxPq2l8=',
            N'Operador Logístico de Prueba', N'Operador', 'OPERADOR', 1, @sistema);
--rollback -- Los datos iniciales no se eliminan automáticamente: los usan los envíos y facturas.
--rollback -- Para revertir, haga rollback de los changesets 002 (elimina las tablas) o restaure un respaldo.
--rollback SELECT 1;
