using System.Text.RegularExpressions;
using InterRapidisimo.Domain.Comun;

namespace InterRapidisimo.Domain.Envios;

/// <summary>Tipo de documento de identidad con su regla de formato.</summary>
public sealed class TipoDocumento
{
    public static readonly TipoDocumento CedulaCiudadania = new("CC", "Cédula de ciudadanía", @"^[0-9]{6,10}$", "solo números, entre 6 y 10 dígitos");
    public static readonly TipoDocumento CedulaExtranjeria = new("CE", "Cédula de extranjería", @"^[A-Za-z0-9]{6,12}$", "alfanumérico, entre 6 y 12 caracteres");
    public static readonly TipoDocumento Nit = new("NIT", "NIT", @"^[0-9]{9,10}$", "solo números, 9 o 10 dígitos (incluyendo el dígito de verificación, sin guion)");
    public static readonly TipoDocumento Pasaporte = new("PA", "Pasaporte", @"^[A-Za-z0-9]{5,12}$", "alfanumérico, entre 5 y 12 caracteres");

    public static IReadOnlyList<TipoDocumento> Todos { get; } = [CedulaCiudadania, CedulaExtranjeria, Nit, Pasaporte];

    private readonly Regex _formato;

    private TipoDocumento(string codigo, string nombre, string patron, string descripcionFormato)
    {
        Codigo = codigo;
        Nombre = nombre;
        DescripcionFormato = descripcionFormato;
        _formato = new Regex(patron, RegexOptions.Compiled | RegexOptions.CultureInvariant);
    }

    public string Codigo { get; }
    public string Nombre { get; }
    public string DescripcionFormato { get; }

    public bool EsNumeroValido(string numero) => _formato.IsMatch(numero);

    public static TipoDocumento Desde(string? codigo, string campo) =>
        Todos.FirstOrDefault(t => string.Equals(t.Codigo, codigo?.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new DatoInvalidoException(campo, "El tipo de documento debe ser CC, CE, NIT o PA (Pasaporte).");

    public override string ToString() => Codigo;
}
