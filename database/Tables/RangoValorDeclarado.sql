-- Tramos del recargo por valor declarado. El rango es (ValorDesde, ValorHasta].
CREATE TABLE [dbo].[RangoValorDeclarado]
(
    [Codigo]     VARCHAR (30)    NOT NULL,
    [ValorDesde] DECIMAL (18, 2) NOT NULL,
    [ValorHasta] DECIMAL (18, 2) NOT NULL,
    [Porcentaje] DECIMAL (9, 4)  NOT NULL,
    [Orden]      INT             NOT NULL,
    CONSTRAINT [PK_RangoValorDeclarado] PRIMARY KEY CLUSTERED ([Codigo]),
    CONSTRAINT [CK_RangoValorDeclarado_Rango] CHECK ([ValorHasta] > [ValorDesde]),
    CONSTRAINT [CK_RangoValorDeclarado_Porcentaje] CHECK ([Porcentaje] >= 0 AND [Porcentaje] <= 100)
);
