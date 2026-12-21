using InterRapidisimo.Domain.Comun;
using InterRapidisimo.Domain.Envios;

namespace InterRapidisimo.Domain.Tests;

public class PersonaTests
{
    private static Persona Crear(
        string tipo = "CC", string numero = "1020304050", string primerNombre = "María",
        string? segundoNombre = null, string primerApellido = "Peña", string? segundoApellido = "De la Hoz",
        string ciudad = "11001", string direccion = "Cra 7 # 45-10", string telefono = "3001234567") =>
        Persona.Crear("remitente", tipo, numero, primerNombre, segundoNombre, primerApellido, segundoApellido, ciudad, direccion, telefono);

    [Fact]
    public void Crear_ConDatosValidos_ArmaNombreCompleto()
    {
        var persona = Crear();
        Assert.Equal("María Peña De la Hoz", persona.NombreCompleto);
    }

    [Theory]
    [InlineData("Juan2")]
    [InlineData("Ana!")]
    [InlineData("José_")]
    public void Crear_NombreConNumerosOSimbolos_EsDatoInvalido(string nombre)
    {
        var ex = Assert.Throws<DatoInvalidoException>(() => Crear(primerNombre: nombre));
        Assert.Equal("remitente.primerNombre", ex.Campo);
    }

    [Fact]
    public void Crear_SinPrimerApellido_EsDatoInvalido()
    {
        var ex = Assert.Throws<DatoInvalidoException>(() => Crear(primerApellido: " "));
        Assert.Equal("remitente.primerApellido", ex.Campo);
    }

    [Theory]
    [InlineData("300 123")]
    [InlineData("30012A")]
    [InlineData("123")]
    public void Crear_TelefonoInvalido_EsDatoInvalido(string telefono)
    {
        Assert.Throws<DatoInvalidoException>(() => Crear(telefono: telefono));
    }

    [Theory]
    [InlineData("CC", "ABC123")]
    [InlineData("NIT", "12345")]
    [InlineData("XX", "123456")]
    public void Crear_DocumentoNoCoincideConSuTipo_EsDatoInvalido(string tipo, string numero)
    {
        Assert.Throws<DatoInvalidoException>(() => Crear(tipo: tipo, numero: numero));
    }

    [Fact]
    public void Crear_PasaporteAlfanumerico_EsValido()
    {
        var persona = Crear(tipo: "PA", numero: "AB12345");
        Assert.Equal("PA", persona.TipoDocumento.Codigo);
    }
}
