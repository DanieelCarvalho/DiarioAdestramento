using DiarioAdestramento.Enums;
using System.ComponentModel.DataAnnotations;

namespace DiarioAdestramento.Dtos;

public class CriarSessaoTreinoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O campo CachorroId é inválido.")]
    public required int CachorroId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "O campo LocalId é inválido.")]
    public required int LocalId { get; set; }

    public required DateTime Data { get; set; }
    public required TimeSpan HoraInicio { get; set; }
    public required TimeSpan HoraFim { get; set; }

    [Required(ErrorMessage = "O campo OqueFoiTreinado é obrigatório.")]
    [MaxLength(200)]
    public required string OqueFoiTreinado { get; set; }

    [MaxLength(200)]
    public string? RecompensasUtilizadas { get; set; }

    /// <summary>Tempo de resposta do cão: 0 = Excelente, 1 = Bom, 2 = Regular, 3 = Ruim.</summary>
    public required TempoResposta TempoResposta { get; set; }

    [MaxLength(1000)]
    public string? Observacoes { get; set; }
}