-- Consecutivo de remesa (guía). La primera venta recibe 1000001.
-- NO CACHE: evita saltos en la numeración si el motor se reinicia.
CREATE SEQUENCE [dbo].[SeqNumeroRemesa]
    AS BIGINT
    START WITH 1000001
    INCREMENT BY 1
    NO CACHE;
