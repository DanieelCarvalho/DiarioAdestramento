using DiarioAdestramento.DTOs;
using DiarioAdestramento.DTOs.Mappings;
using DiarioAdestramento.Exceptions;
using DiarioAdestramento.Pagination;
using DiarioAdestramento.Repositories.Interfaces;
using DiarioAdestramento.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DiarioAdestramento.Services;

public class LocalService : ILocalService
{
    private readonly ILocalRepository _repository;

    public LocalService(ILocalRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LocalResponseDTO>> GetTodosDoAdestradorAsync(string adestradorId)
    {
        var locais = await _repository.GetTodosDoAdestradorAsync(adestradorId);
        return locais.ToLocalResponseDTOList();

    }
    public async Task<(IEnumerable<LocalResponseDTO> items, PaginationMetadata metadata)> GetPaginateLocaisAsync(
           LocalParameters parameters, string adestradorId)
    {
        var locais = await _repository.GetLocaisAsync(parameters, adestradorId);

        var locaisDTO = locais.ToLocalResponseDTOList();

        var metadata = new PaginationMetadata
        {
            TotalCount = locais.TotalCount,
            PageSize = locais.PageSize,
            CurrentPage = locais.CurrentPage,
            TotalPages = locais.TotalPages,
            HasNext = locais.HasNext,
            HasPrevious = locais.HasPrevious
        };

        return(locaisDTO, metadata);

    }
  

    public async Task<LocalResponseDTO> CreatedLocalAsync(LocalCreatedDTO localCreated, 
                                                          string adestradorId)
    {
        var local = localCreated.ToLocal();
        local.Id = 0;
        local.AdestradorId = adestradorId;
        await _repository.AddAsync(local);
        return local.ToLocalCreatedDTO();
    }

    public async Task<LocalResponseDTO> UpdateLocalAsync(LocalUpdateRequestDTO localDTO, 
                                                         string adestradorId)
    {
        var local = await _repository.GetPorIdEAdestradorAsync(localDTO.Id, adestradorId)
                    ?? throw new NaoEncontradoException("Local não encontrado.");

        local.Nome = localDTO.Name;
        local.Latitude = localDTO.Latitude;
        local.Longitude = localDTO.Longitude;
        local.TipoDoLocal = localDTO.TipoDoLocal;
        local.Obs = localDTO.Obs;

        var atualizado = await _repository.UpdateAsync(local);
        return atualizado.ToLocalResponseDTO();

    }
    public async Task<LocalResponseDTO> DeleteLocalAsync(int id, string adestradorId)
    {
        var local = await _repository.GetPorIdEAdestradorAsync(id, adestradorId)
                    ?? throw new NaoEncontradoException("Local não encontrado.");

        try
        {
            var localExcluido = await _repository.DeleteAsync(local);
            return localExcluido.ToLocalResponseDTO();
        }
        catch (DbUpdateException excecao)
            when (excecao.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new ConflitoException(
                "Não é possível excluir: o local é usado em sessões de treino.",
                [new DetalheErro("id", "possui_sessoes")]);
        }
    }

    public async Task<LocalResponseDTO> GetPorIdEAdestradorAsync(int id, string adestradorId)
    {
       var local = await _repository.GetPorIdEAdestradorAsync(id, adestradorId) 
                   ?? throw new NaoEncontradoException("Local não encontrado.") ;

        return local.ToLocalResponseDTO();
    }
}
