namespace ReventaBoliche.Api.Controllers;

/// <summary>Genera códigos únicos de entrada. Se usa al emitir y al transferir.</summary>
public static class CodigoEntrada
{
    public static string Nuevo() => "ENT-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
}
