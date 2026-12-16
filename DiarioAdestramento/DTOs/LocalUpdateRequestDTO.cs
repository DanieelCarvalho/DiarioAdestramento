using System.ComponentModel.DataAnnotations;
using DiarioAdestramento.Enums;

namespace DiarioAdestramento.DTOs;

public class LocalUpdateRequestDTO
{

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [Range(-90, 90, ErrorMessage = "Latitude deve estar entre -90 e 90.")]
    public required double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude deve estar entre -180 e 180.")]
    public required double Longitude { get; set; }
    public string? Obs { get; set; }

    public TipoDoLocal? TipoDoLocal { get; set; }
}
