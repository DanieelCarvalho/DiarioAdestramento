using DiarioAdestramento.Enums;
using System.ComponentModel.DataAnnotations;

namespace DiarioAdestramento.DTOs;

public class LocalCreatedDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Latitude deve estar entre -90 e 90.")]
    public required double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude deve estar entre -180 e 180.")]
    public required double Longitude { get; set; }

    /// <summary>Indica se o local de treino é aberto ou fechado. 0 = Aberto, 1 = Fechado.</summary>
    [Required(ErrorMessage = "O campo TipoDoLocal é obrigatório.")]
    public TipoDoLocal? TipoDoLocal { get; set; }

    [MaxLength(500)]
    public string? Obs { get; set; }
}