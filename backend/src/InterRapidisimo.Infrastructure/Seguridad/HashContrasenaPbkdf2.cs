using System.Security.Cryptography;
using InterRapidisimo.Application.Puertos;

namespace InterRapidisimo.Infrastructure.Seguridad;

/// <summary>
/// Hash de contraseñas con PBKDF2-HMAC-SHA256 (sal aleatoria por usuario, 100.000 iteraciones).
/// Formato almacenado: PBKDF2$SHA256${iteraciones}${sal base64}${hash base64}.
/// </summary>
internal sealed class HashContrasenaPbkdf2 : IHashContrasena
{
    private const int Iteraciones = 100_000;
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;
    private const string Prefijo = "PBKDF2$SHA256";

    public string Generar(string contrasena)
    {
        var sal = RandomNumberGenerator.GetBytes(TamanoSal);
        var hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
        return $"{Prefijo}${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string contrasena, string hashAlmacenado)
    {
        var partes = hashAlmacenado.Split('$');
        if (partes.Length != 5 || $"{partes[0]}${partes[1]}" != Prefijo || !int.TryParse(partes[2], out var iteraciones))
            return false;

        try
        {
            var sal = Convert.FromBase64String(partes[3]);
            var esperado = Convert.FromBase64String(partes[4]);
            var calculado = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado); // evita ataques de tiempo
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
