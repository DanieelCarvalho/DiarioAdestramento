using DiarioAdestramento.Models;

namespace DiarioAdestramento.DTOs.Mappings;

public static  class CachorroDTOMappingExtensions
{
    public static CachorroResponseDTO ToCachorroResponseDTO(this Cachorro cachorro)
    {
       

        return new CachorroResponseDTO
        {
            Id = cachorro.Id,
            Idade = cachorro.Idade,
            Nome = cachorro.Nome,
            Raca = cachorro.Raca,

            
        };
    }

    
    public static Cachorro ToCachorro(this CachorroCreatedDTO cachorroCreatedDTO)
    {
     
        return new Cachorro
        {
            Id = cachorroCreatedDTO.Id,
            Idade = cachorroCreatedDTO.Idade,
            Nome = cachorroCreatedDTO.Nome,
            Raca = cachorroCreatedDTO.Raca,
           
            
        };
    }

    public static IEnumerable<CachorroResponseDTO> ToCachorroResponseDTOList(this IEnumerable<Cachorro> cachorros)
        => cachorros.Select(c => c.ToCachorroResponseDTO()).ToList();

}
