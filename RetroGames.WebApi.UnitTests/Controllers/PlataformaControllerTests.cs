using Microsoft.AspNetCore.Mvc;
using Moq;
using RetroGames.Model.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Controllers;
using Xunit;

namespace RetroGames.WebApi.UnitTests.Controllers;

public class PlataformaControllerTests
{
    private readonly Mock<IPlataformaService> _service = new();

    [Fact]
    public async Task Listar_DelegaAoServiceERetornaOkComEnvelope()
    {
        _service.Setup(s => s.ListarAsync()).ReturnsAsync(new List<Plataforma>
        {
            new() { Id = 1, Nome = "SNES", Fabricante = "Nintendo", AnoLancamento = 1990 },
        });
        var controller = new PlataformaController(_service.Object);

        var resultado = await controller.Listar();
        var ok = Assert.IsType<OkObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>>(ok.Value);

        Assert.Equal(ResponseCodes.SUCESSO, envelope.ResponseCode);
        Assert.Single(Assert.IsType<List<ListarPlataformaResponseApiModel>>(envelope.Data));
    }

    [Fact]
    public async Task Inserir_ModeloNulo_RetornaBadRequestComCodigoModelNull()
    {
        var controller = new PlataformaController(_service.Object);

        var resultado = await controller.Inserir(null);
        var badRequest = Assert.IsType<BadRequestObjectResult>(resultado.Result);
        var envelope = Assert.IsType<RetroGamesResponseApiModel>(badRequest.Value);

        Assert.Equal(ResponseCodes.MODEL_NULL.Code, envelope.ResponseCode);
        _service.Verify(s => s.InserirAsync(It.IsAny<Plataforma>()), Times.Never);
    }
}
