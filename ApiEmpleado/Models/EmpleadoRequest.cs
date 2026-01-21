using System.ComponentModel.DataAnnotations;

namespace ApiEmpleado.Models;

public record EmpleadoRequest
{
    [Required]
    public string Cedula { get; init; } = string.Empty;

    [Required]
    public string Nombres { get; init; } = string.Empty;

    [Required]
    public string Apellidos { get; init; } = string.Empty;
}
