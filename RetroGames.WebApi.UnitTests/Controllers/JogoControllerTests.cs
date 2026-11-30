using Microsoft.AspNetCore.Mvc;
using Moq;
using RetroGames.Model.Consultas;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Controllers;
using Xunit;

namespace RetroGames.WebApi.UnitTests.Controllers;

public class JogoControllerTests
{
    private readonly Mock<IJogoService> _service = new();

    [Fact]
    public async Task Listar_DelegaFiltroAoServiceERetornaOk()
    {
        _service.Setup(s => s.ListarAsync(It.IsAny<JogoFiltro>()))
            .ReturnsAsync(new ResultadoPaginado<JogoDetalheServiceModel> { Total = 0 });
        var controller = new JogoController(_service.Object);

        var resultado = await controller.Listar(new ListarJogoRequestApiModel());
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var envelope =
            Assert.IsType<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>(ok.Value);

        Assert.Equal(ResponseCodes.SUCESSO, envelope.ResponseCode);
        Assert.Equal(0, Assert.IsType<PaginaResponseApiModel<ListarJogoResponseApiModel>>(envelope.Data).TotalItens);
    }

    [Fact]
    public async Task Inserir_ModeloNulo_RetornaBadRequestComCodigoModelNull()
    {
        var controller = new JogoController(_service.Object);

        var resultado = await controller.Inserir(null);
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel>(badRequest.Value);

        Assert.Equal(ResponseCodes.MODEL_NULL.Code, envelope.ResponseCode);
        _service.Verify(s => s.InserirAsync(
            It.IsAny<Jogo>(), It.IsAny<IReadOnlyList<int>>()), Times.Never);
    }
}
