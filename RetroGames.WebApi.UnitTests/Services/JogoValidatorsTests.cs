using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;
using Xunit;

namespace RetroGames.WebApi.UnitTests.Services;

public class JogoValidatorsTests
{
    [Fact]
    public void InserirJogo_DadosValidos_PassaNaValidacao()
    {
        var request = new InserirJogoRequestApiModel
        {
            Nome = "Chrono Trigger",
            AnoLancamento = 1995,
            Preco = 299.90m,
            Estoque = 3,
            IdPlataforma = 1,
            IdCondicaoJogo = 1,
            IdsGeneros = new List<int> { 1 },
        };

        var resultado = new InserirJogoRequestValidator().Validate(request);

        Assert.True(resultado.IsValid);
    }

    [Theory]
    [InlineData(1969, 10, 1)]
    [InlineData(2101, 10, 1)]
    [InlineData(1995, -1, 1)]
    [InlineData(1995, 10, -1)]
    public void InserirJogo_RN06Invalida_FalhaNaValidacao(
        int ano, decimal preco, int estoque)
    {
        var request = new InserirJogoRequestApiModel
        {
            Nome = "Chrono Trigger",
            AnoLancamento = ano,
            Preco = preco,
            Estoque = estoque,
            IdPlataforma = 1,
            IdCondicaoJogo = 1,
            IdsGeneros = new List<int> { 1 },
        };

        var resultado = new InserirJogoRequestValidator().Validate(request);

        Assert.False(resultado.IsValid);
    }

}
