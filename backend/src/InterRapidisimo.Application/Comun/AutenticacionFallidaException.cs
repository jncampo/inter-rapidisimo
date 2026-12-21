namespace InterRapidisimo.Application.Comun;

/// <summary>Credenciales inválidas o usuario inactivo (HTTP 401). El mensaje es genérico a propósito.</summary>
public sealed class AutenticacionFallidaException() : Exception("Usuario o contraseña incorrectos.");
