using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using RetroGames.Services;
using RetroGames.WebApi.Middlewares;
using Xunit;

namespace RetroGames.WebApi.UnitTests.Services;

public class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData(116, 400)]
    [InlineData(103, 404)]
    [InlineData(101, 409)]
    public async Task Tratar_BusinessRuleException_UsaStatusECodigoDoCatalogo(
        int codigoIgnorado, int statusEsperado)
    {
        var erro = codigoIgnorado switch
        {
            116 => BusinessErrors.JOGO_PRECO_INVALIDO,
            103 => BusinessErrors.JOGO_NAO_ENCONTRADO,
            _ => BusinessErrors.PLATAFORMA_NOME_DUPLICADO,
        };
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();

        var manipulador = new GlobalExceptionHandler(
            Mock.Of<ILogger<GlobalExceptionHandler>>());

        var tratado = await manipulador.TryHandleAsync(
            contexto,
            new BusinessRuleException(erro),
            CancellationToken.None);

        Assert.True(tratado);
        Assert.Equal(statusEsperado, contexto.Response.StatusCode);
    }

    [Fact]
    public async Task Tratar_ErroInesperado_DevolveErroGenericoSemDetalhes()
    {
        var contexto = new DefaultHttpContext();
        contexto.Response.Body = new MemoryStream();
        var manipulador = new GlobalExceptionHandler(
            Mock.Of<ILogger<GlobalExceptionHandler>>());

        var tratado = await manipulador.TryHandleAsync(
            contexto,
            new InvalidOperationException("detalhe interno"),
            CancellationToken.None);

        Assert.True(tratado);
        Assert.Equal(StatusCodes.Status500InternalServerError, contexto.Response.StatusCode);

        contexto.Response.Body.Position = 0;
        var texto = await new StreamReader(contexto.Response.Body)
            .ReadToEndAsync(TestContext.Current.CancellationToken);
        Assert.Contains("\"responseCode\":1", texto);
        Assert.DoesNotContain("detalhe interno", texto);
    }
}
