using Microsoft.AspNetCore.Authorization;
using RetroGames.WebApi.Configuration;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;
using RetroGames.Model.Model;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeneroController(IGeneroService generoService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>>> Listar()
    {
        var generos = await generoService.ListarAsync();
        return Ok(new RetroGamesResponseApiModel<List<ListarGeneroResponseApiModel>>(
            generos.Select(g => g.ParaResponse()).ToList()));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> BuscarPorId(int id)
    {
        var genero = await generoService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(genero.ParaResponse()));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarGeneroResponseApiModel>>> Inserir(
        [FromBody] InserirGeneroRequestApiModel? request)
    {
        if (request is null)
        {
            return BadRequest(new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.MODEL_NULL.Code,
                ErrorMessage = ResponseCodes.MODEL_NULL.DefaultMessage,
            });
        }

        var criado = await generoService.InserirAsync(new Genero { Nome = request.Nome });
        return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id },
            new RetroGamesResponseApiModel<ListarGeneroResponseApiModel>(criado.ParaResponse()));
    }

    [Authorize(Policy = Politicas.Administrador)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel>> Excluir(int id)
    {
        await generoService.ExcluirAsync(id);
        return Ok(new RetroGamesResponseApiModel());
    }
}
