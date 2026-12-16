using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DiarioAdestramento.DTOs;

public class CachorroCreatedDTO
{
    //[JsonIgnore]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do cachorro é obrigatório.")]
    [MinLength(2, ErrorMessage = "O nome do cachorro deve ter pelo menos 2 caracteres.")]
    [MaxLength(50, ErrorMessage = "O nome do cachorro não pode ter mais de 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A idade do cachorro é obrigatória. Caso não saiba diga uma idade aproximada.")]
    [Range(0, 30, ErrorMessage = "A idade do cachorro deve estar entre 1 e 30 anos")]
    public int Idade { get; set; }

    private string _raca = "Sem Raça Definida";

    public string Raca
    {
        get => _raca;
        set => _raca = string.IsNullOrWhiteSpace(value) ? "Sem Raça Definida" : value;
    }

}
