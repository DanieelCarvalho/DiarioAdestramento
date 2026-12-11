using DiarioAdestramento.Dtos;
using DiarioAdestramento.Models;

namespace DiarioAdestramento.DTOs.Mappings;

public static class SessaoTreinoDTOMappingExtensions
{
    public static SessaoTreinoResponseDTO ToSessaoTreinoResponseDTO(this SessaoTreino sessao)
    {
        return new SessaoTreinoResponseDTO
        {
            Id = sessao.Id,
            Data = sessao.Data,
            CachorroId = sessao.CachorroId,
            LocalId = sessao.LocalId,
            NomeCachorro = sessao.Cachorro?.Nome,
            NomeLocal = sessao.Local?.Nome,
            HoraInicio = sessao.HoraInicio,
            HoraFim = sessao.HoraFim,
            OqueFoiTreinado = sessao.OqueFoiTreinado,
            RecomepensasUtilizadas = sessao.RecomepensasUtilizadas,
            TempoResposta = sessao.TempoResposta,
            Obs = sessao.Obs,
            RegistroClima = sessao.RegistroClima is null ? null : new RegistroClimaResumoDTO
            {
                TemperaturaCelsius = sessao.RegistroClima.TemperaturaCelsius,
                CondicaoTempo = sessao.RegistroClima.CondicaoTempo,
                Precipitacao = sessao.RegistroClima.Precipitacao,
                VelocidadeDeVento = sessao.RegistroClima.VelocidadeDeVento
            },

        };
    }

    public static SessaoTreino ToSessaoTreino(this CriarSessaoTreinoDto dto)
    {
        
        return new SessaoTreino
        {
            CachorroId = dto.CachorroId,
            LocalId = dto.LocalId,
            Data = dto.Data,
            HoraInicio = dto.HoraInicio,
            HoraFim = dto.HoraFim,
            OqueFoiTreinado = dto.OqueFoiTreinado,
            RecomepensasUtilizadas = dto.RecompensasUtilizadas,
            TempoResposta = dto.TempoResposta,
            Obs = dto.Observacoes
        };
    }

    public static IEnumerable<SessaoTreinoResponseDTO> ToSessaoTreinoResponseDTOList(
        this IEnumerable<SessaoTreino> sessoes)
        => sessoes.Select(s => s.ToSessaoTreinoResponseDTO()).ToList();

   
    
}