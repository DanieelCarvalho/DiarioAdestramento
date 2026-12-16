using DiarioAdestramento.Dtos;
using DiarioAdestramento.DTOs;
using DiarioAdestramento.DTOs.Mappings;
using DiarioAdestramento.Enums;
using DiarioAdestramento.Exceptions;
using DiarioAdestramento.Models;
using DiarioAdestramento.Pagination;
using DiarioAdestramento.Repositories.Interfaces;
using DiarioAdestramento.Services.Interfaces;

namespace DiarioAdestramento.Services;

public class SessaoTreinoService : ISessaoTreinoService
{
    private readonly ISessaoTreinoRepository _sessaoTreinoRepository;
    private readonly ICachorroRepository _cachorroRepository;
    private readonly ILocalRepository _localRepository;
    private readonly IClimaService _climaService;

    public SessaoTreinoService(
        ISessaoTreinoRepository sessaoTreinoRepository,
        ICachorroRepository cachorroRepository,
        ILocalRepository localRepository,
        IClimaService climaService)
    {
        _sessaoTreinoRepository = sessaoTreinoRepository;
        _cachorroRepository = cachorroRepository;
        _localRepository = localRepository;
        _climaService = climaService;
    }

    public async Task<(IEnumerable<SessaoTreinoResponseDTO> items, PaginationMetadata metadata)> GetAllSessoesAsync(
        SessoesParameters parametros, string adestradorId)
    {
        var sessoes = await _sessaoTreinoRepository.GetAllComDetalhesAsync(parametros, adestradorId);
        var sessoesDTO = sessoes.ToSessaoTreinoResponseDTOList();

        var metadata = new PaginationMetadata
        {
            TotalCount = sessoes.TotalCount,
            PageSize = sessoes.PageSize,
            CurrentPage = sessoes.CurrentPage,
            TotalPages = sessoes.TotalPages,
            HasNext = sessoes.HasNext,
            HasPrevious = sessoes.HasPrevious
        };

        return (sessoesDTO, metadata);
    }

    public async Task<SessaoTreinoResponseDTO> GetSessaoByIdAsync(int id, string adestradorId)
    {
        var sessao = await _sessaoTreinoRepository.GetComDetalhesAsync(id, adestradorId) 
                     ?? throw new NaoEncontradoException("Sessão não encontrada."); 
        
        return sessao.ToSessaoTreinoResponseDTO();
    }

    public async Task<(CachorroComSessoesResponseDTO cachorro, PaginationMetadata metadata)> GetSessoesByCachorroIdAsync(
        int cachorroId, SessoesParameters parametros, string adestradorId)
    {
        var cachorro = await _cachorroRepository.GetAsync(c => c.Id == cachorroId && c.AdestradorId == adestradorId)  
                       ?? throw new NaoEncontradoException("Cachorro não encontrado.");
       
        var sessoesPaginadas = await _sessaoTreinoRepository.GetPorCachorroAsync(
            cachorroId, adestradorId, parametros.PageNumber, parametros.PageSize);

        var metadata = new PaginationMetadata
        {
            TotalCount = sessoesPaginadas.TotalCount,
            PageSize = sessoesPaginadas.PageSize,
            CurrentPage = sessoesPaginadas.CurrentPage,
            TotalPages = sessoesPaginadas.TotalPages,
            HasNext = sessoesPaginadas.HasNext,
            HasPrevious = sessoesPaginadas.HasPrevious
        };

        var cachorroDTO = cachorro.ToCachorroComSessoesResponseDTO(sessoesPaginadas);
        return (cachorroDTO, metadata);
    }

    public async Task<SessaoTreinoResponseDTO> CreateSessaoAsync(CriarSessaoTreinoDto dto, string adestradorId)
    {
        var duracao = dto.HoraFim - dto.HoraInicio; 
        if (duracao.TotalMinutes <= 0 || duracao.TotalMinutes > 60) 
            throw new ValidacaoException( "A sessão de treino deve ter entre 1 e 60 minutos.",
                [new DetalheErro("hora_fim", "duracao_deve_ser_entre_1_e_60_minutos")]);
        
        if (dto.Data.Date > DateTime.UtcNow.Date || dto.Data.Year < 2000)
            throw new ValidacaoException("Dados inválidos",
                [new DetalheErro("data", "data_invalida")]);

        var cachorro = await _cachorroRepository.GetAsync(c => c.Id == dto.CachorroId && c.AdestradorId == adestradorId) ??
                       throw new ValidacaoException("Cachorro informado não existe.",
                           [new DetalheErro("cachorro_id", "não_encontrado")]);
     

        var local = await _localRepository.GetAsync(l => l.Id == dto.LocalId && l.AdestradorId == adestradorId) ??
                    throw new ValidacaoException("Local informado não existe.",
                        [new DetalheErro("local_id", "não_encontrado")]);

        var sessao = dto.ToSessaoTreino();

        // Clima no meio do treino: representa melhor a sessão inteira (até 60 min)
        var momentoClima = sessao.Data.Date + sessao.HoraInicio + duracao / 2;
        var clima = await _climaService.ObterClimaHistoricoAsync(
            local.Latitude, local.Longitude, momentoClima);

        if (clima is not null)
        {
            sessao.RegistroClima = new RegistroClima
            {
                TemperaturaCelsius = clima.TemperaturaCelsius,
                CondicaoTempo = clima.CondicaoTempo,
                Precipitacao = clima.Precipitacao,
                VelocidadeDeVento = clima.VelocidadeVento
            };
        }

        await _sessaoTreinoRepository.AddAsync(sessao);

        return (sessao.ToSessaoTreinoResponseDTO());
    }

    public async Task<SessaoTreinoResponseDTO> UpdateSessaoAsync(int id, UpdateSessaoTreinoDTO dto, string adestradorId)
    {
        var sessao = await _sessaoTreinoRepository.GetAsync(s => s.Id == id && s.Cachorro!.AdestradorId == adestradorId) ??
                     throw new NaoEncontradoException("Sessão não encontrada");

        sessao.OqueFoiTreinado = dto.OqueFoiTreinado;
        sessao.RecomepensasUtilizadas = dto.RecompensasUtilizadas;
        sessao.TempoResposta = dto.TempoResposta;
        sessao.Obs = dto.Observacoes;

        var sessaoAtualizada = await _sessaoTreinoRepository.UpdateAsync(sessao);
        return sessaoAtualizada.ToSessaoTreinoResponseDTO();
    }

    public async Task<SessaoTreinoResponseDTO> DeleteSessaoAsync(int id, string adestradorId)
    {
        var sessao = await _sessaoTreinoRepository.GetAsync(s => s.Id == id && s.Cachorro!.AdestradorId == adestradorId) ??
                     throw new NaoEncontradoException("Sessão não encontrada.");
      

        var sessaoExcluida = await _sessaoTreinoRepository.DeleteAsync(sessao);
        return sessaoExcluida.ToSessaoTreinoResponseDTO();
    }
}