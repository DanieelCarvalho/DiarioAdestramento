using DiarioAdestramento.Enums;

namespace DiarioAdestramento.DTOs;

public class LocalUpdateRequestDTO
{

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Obs { get; set; }

    public TipoDoLocal? TipoDoLocal { get; set; }
}
