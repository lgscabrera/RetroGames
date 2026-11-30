using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidoController(IPedidoService pedidoService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<PedidoResponseApiModel>>> Inserir(
        [FromBody] FinalizarPedidoRequestApiModel? request)
    {
        if (request is null)
        {
            return BadRequest(new RetroGamesResponseApiModel
            {
                ResponseCode = ResponseCodes.MODEL_NULL.Code,
                ErrorMessage = ResponseCodes.MODEL_NULL.DefaultMessage,
            });
        }

        var entradas = request.Itens.Select(item => new PedidoItemEntradaServiceModel
        {
            IdJogo = item.IdJogo,
            Quantidade = item.Quantidade,
        }).ToList();

        var pedido = await pedidoService.FinalizarAsync(entradas);
        return StatusCode(StatusCodes.Status201Created,
            new RetroGamesResponseApiModel<PedidoResponseApiModel>(ParaResponse(pedido)));
    }

    [HttpGet("meus")]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<PedidoResponseApiModel>>>> Meus()
    {
        var pedidos = await pedidoService.ListarMeusAsync();
        return Ok(new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>(
            pedidos.Select(ParaResponse).ToList()));
    }

    [HttpGet("todos")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<PedidoResponseApiModel>>>> Todos()
    {
        var pedidos = await pedidoService.ListarTodosAsync();
        return Ok(new RetroGamesResponseApiModel<List<PedidoResponseApiModel>>(
            pedidos.Select(ParaResponse).ToList()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<PedidoResponseApiModel>>> BuscarPorId(int id)
    {
        var pedido = await pedidoService.BuscarPorIdAsync(id);
        return Ok(new RetroGamesResponseApiModel<PedidoResponseApiModel>(ParaResponse(pedido)));
    }

    private static PedidoResponseApiModel ParaResponse(PedidoDetalheServiceModel pedido) => new()
    {
        Id = pedido.Id,
        Data = pedido.Data,
        Total = pedido.Total,
        Situacao = pedido.Situacao,
        NomeUsuario = pedido.NomeUsuario,
        EmailUsuario = pedido.EmailUsuario,
        Itens = pedido.Itens.Select(item => new ItemPedidoResponseApiModel
        {
            IdJogo = item.IdJogo,
            NomeJogo = item.NomeJogo,
            Quantidade = item.Quantidade,
            PrecoUnitario = item.PrecoUnitario,
        }).ToList(),
    };
}
