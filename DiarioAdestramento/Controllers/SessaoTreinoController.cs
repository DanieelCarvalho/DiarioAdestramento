using System.Security.Claims;
using DiarioAdestramento.Dtos;
using DiarioAdestramento.DTOs;
using DiarioAdestramento.Pagination;
using DiarioAdestramento.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DiarioAdestramento.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class SessaoTreinoController : ControllerBase
{
    private readonly ISessaoTreinoService _sessaoTreinoService;

    public SessaoTreinoController(ISessaoTreinoService sessaoTreinoService)
    {
        _sessaoTreinoService = sessaoTreinoService;
    }

    private string AdestradorId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SessaoTreinoResponseDTO>>> GetAll([FromQuery] SessoesParameters parametros)
    {
        var (itens, metadata) = await _sessaoTreinoService.GetAllSessoesAsync(parametros, AdestradorId);
        Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(metadata));
        return Ok(itens);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SessaoTreinoResponseDTO>> GetById(int id)
    {
        

        var sessao = await _sessaoTreinoService.GetSessaoByIdAsync(id, AdestradorId);
     
        return Ok(sessao);
    }

    [HttpGet("/api/cachorro/{cachorroId:int}/sessoes")]
    public async Task<ActionResult<CachorroComSessoesResponseDTO>> GetByCachorroId(
        int cachorroId, [FromQuery] SessoesParameters parametros)
    {
        var (cachorro, metadata) = 
            await _sessaoTreinoService.GetSessoesByCachorroIdAsync(cachorroId, parametros, AdestradorId);

        Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(metadata));
        return Ok(cachorro);
    }

    [HttpPost]
    public async Task<ActionResult<SessaoTreinoResponseDTO>> Create(CriarSessaoTreinoDto dto)
    {
       
        var sessao = await _sessaoTreinoService.CreateSessaoAsync(dto, AdestradorId);
        return CreatedAtAction(nameof(GetById), new { id = sessao.Id }, sessao);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<SessaoTreinoResponseDTO>> Update(int id, UpdateSessaoTreinoDTO dto)
    {
        var sessaoAtualizada = await _sessaoTreinoService.UpdateSessaoAsync(id, dto, AdestradorId);
        
        return Ok(sessaoAtualizada);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<SessaoTreinoResponseDTO>> Delete(int id)
    {
        var sessaoExcluida = 
            await _sessaoTreinoService.DeleteSessaoAsync(id, AdestradorId);

        return Ok(sessaoExcluida);
    }
}