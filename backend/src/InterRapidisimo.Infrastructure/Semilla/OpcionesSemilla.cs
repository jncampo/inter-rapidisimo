namespace InterRapidisimo.Infrastructure.Semilla;

/// <summary>Usuario de prueba que se provisiona automáticamente (sección "Semilla:UsuarioPrueba").</summary>
public sealed class OpcionesSemilla
{
    public const string Seccion = "Semilla:UsuarioPrueba";

    public string NombreUsuario { get; set; } = "operador";
    public string Contrasena { get; set; } = "Inter2026*";
    public string NombreCompleto { get; set; } = "Operador Logístico de Prueba";
    public string Rol { get; set; } = "Operador";
}
