using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;
using Xunit;

namespace RetroGames.WebApi.UnitTests.Services;

public class PlataformaValidatorsTests
{
    [Fact]
    public void InserirPlataforma_DadosValidos_PassaNaValidacao()
    {
        var request = new InserirPlataformaRequestApiModel
        {
            Nome = "Super Nintendo",
            Fabricante = "Nintendo",
            AnoLancamento = 1990,
        };

        var resultado = new InserirPlataformaRequestValidator().Validate(request);

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public void InserirPlataforma_DadosInvalidos_FalhaNaValidacao()
    {
        var request = new InserirPlataformaRequestApiModel
        {
            Nome = "",
            Fabricante = "",
            AnoLancamento = 1969,
        };

        var resultado = new InserirPlataformaRequestValidator().Validate(request);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.PropertyName == "Nome");
        Assert.Contains(resultado.Errors, e => e.PropertyName == "Fabricante");
        Assert.Contains(resultado.Errors, e => e.PropertyName == "AnoLancamento");
    }
}
