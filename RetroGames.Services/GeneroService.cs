using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public interface IGeneroService
{
    Task<List<Genero>> ListarAsync();
    Task<Genero> BuscarPorIdAsync(int id);
    Task<Genero> InserirAsync(Genero genero);
    Task ExcluirAsync(int id);
}

public class GeneroService(IRepositorySet repositorio) : IGeneroService
{
    public Task<List<Genero>> ListarAsync()
        => repositorio.Genero.ListarAsync();

    public async Task<Genero> BuscarPorIdAsync(int id)
        => await repositorio.Genero.BuscarPorIdAsync(id)
            ?? throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);

    public async Task<Genero> InserirAsync(Genero genero)
    {
        genero.Nome = genero.Nome.Trim();
        if (await repositorio.Genero.ExisteComNomeAsync(genero.Nome))
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);

        try
        {
            genero.Id = await repositorio.Genero.InserirAsync(genero);
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NOME_DUPLICADO);
        }
        return genero;
    }

    public async Task ExcluirAsync(int id)
    {
        await BuscarPorIdAsync(id);
        if (await repositorio.JogoGenero.PossuiJogosPorGeneroAsync(id))
            throw new BusinessRuleException(BusinessErrors.GENERO_POSSUI_JOGOS);

        await repositorio.Genero.ExcluirAsync(id);
    }
}
