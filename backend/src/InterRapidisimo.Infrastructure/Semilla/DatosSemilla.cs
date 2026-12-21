using InterRapidisimo.Domain.Envios;
using InterRapidisimo.Infrastructure.Persistencia.Registros;
using InterRapidisimo.Infrastructure.Persistencia.Repositorios;

namespace InterRapidisimo.Infrastructure.Semilla;

/// <summary>Valores iniciales. Solo se insertan si la clave no existe (nunca se sobrescriben).</summary>
internal static class DatosSemilla
{
    public static IReadOnlyList<ParametroNegocioRegistro> Parametros { get; } =
    [
        new() { Codigo = CodigosParametro.TarifaBase, Valor = 45_000m, Descripcion = "Tarifa base fija hasta el peso base (COP)" },
        new() { Codigo = CodigosParametro.PesoBaseKg, Valor = 5m, Descripcion = "Peso cubierto por la tarifa base (kg)" },
        new() { Codigo = CodigosParametro.ValorKgAdicional, Valor = 2_000m, Descripcion = "Valor por cada kg adicional (COP)" },
        new() { Codigo = CodigosParametro.TopeValorDeclarado, Valor = 1_500_000m, Descripcion = "Tope máximo de valor declarado (COP)" },
        new() { Codigo = CodigosParametro.VolumenMaximoM3, Valor = 1.2m, Descripcion = "Límite volumétrico por paquete (m³)" },
        new() { Codigo = CodigosParametro.PorcentajeIva, Valor = 19m, Descripcion = "Tasa de IVA (%)" },
    ];

    public static IReadOnlyList<RangoValorDeclaradoRegistro> Rangos { get; } =
    [
        new() { Codigo = "RVD_01", ValorDesde = 0m, ValorHasta = 100_000m, Porcentaje = 1.0m, Orden = 1 },
        new() { Codigo = "RVD_02", ValorDesde = 100_000m, ValorHasta = 500_000m, Porcentaje = 1.5m, Orden = 2 },
        new() { Codigo = "RVD_03", ValorDesde = 500_000m, ValorHasta = 750_000m, Porcentaje = 2.5m, Orden = 3 },
        new() { Codigo = "RVD_04", ValorDesde = 750_000m, ValorHasta = 1_000_000m, Porcentaje = 3.0m, Orden = 4 },
        new() { Codigo = "RVD_05", ValorDesde = 1_000_000m, ValorHasta = 1_500_000m, Porcentaje = 4.0m, Orden = 5 },
    ];

    public static IEnumerable<TipoDocumentoRegistro> TiposDocumento =>
        TipoDocumento.Todos.Select(t => new TipoDocumentoRegistro { Codigo = t.Codigo, Nombre = t.Nombre });

    /// <summary>Capitales de departamento de Colombia y Bogotá D.C. (código DANE del municipio).</summary>
    public static IReadOnlyList<CiudadRegistro> Ciudades { get; } =
    [
        C("91001", "Leticia", "Amazonas"),
        C("05001", "Medellín", "Antioquia"),
        C("81001", "Arauca", "Arauca"),
        C("08001", "Barranquilla", "Atlántico"),
        C("11001", "Bogotá D.C.", "Bogotá D.C."),
        C("13001", "Cartagena de Indias", "Bolívar"),
        C("15001", "Tunja", "Boyacá"),
        C("17001", "Manizales", "Caldas"),
        C("18001", "Florencia", "Caquetá"),
        C("85001", "Yopal", "Casanare"),
        C("19001", "Popayán", "Cauca"),
        C("20001", "Valledupar", "Cesar"),
        C("27001", "Quibdó", "Chocó"),
        C("23001", "Montería", "Córdoba"),
        C("94001", "Inírida", "Guainía"),
        C("95001", "San José del Guaviare", "Guaviare"),
        C("41001", "Neiva", "Huila"),
        C("44001", "Riohacha", "La Guajira"),
        C("47001", "Santa Marta", "Magdalena"),
        C("50001", "Villavicencio", "Meta"),
        C("52001", "Pasto", "Nariño"),
        C("54001", "Cúcuta", "Norte de Santander"),
        C("86001", "Mocoa", "Putumayo"),
        C("63001", "Armenia", "Quindío"),
        C("66001", "Pereira", "Risaralda"),
        C("88001", "San Andrés", "San Andrés, Providencia y Santa Catalina"),
        C("68001", "Bucaramanga", "Santander"),
        C("70001", "Sincelejo", "Sucre"),
        C("73001", "Ibagué", "Tolima"),
        C("76001", "Cali", "Valle del Cauca"),
        C("97001", "Mitú", "Vaupés"),
        C("99001", "Puerto Carreño", "Vichada"),
    ];

    private static CiudadRegistro C(string dane, string nombre, string departamento) =>
        new() { CodigoDane = dane, Nombre = nombre, Departamento = departamento, Activa = true };
}
