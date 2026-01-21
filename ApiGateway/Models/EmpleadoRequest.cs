namespace ApiGateway.Models;

public record EmpleadoRequest
{
    public string Cedula { get; init; } = string.Empty;
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
}
