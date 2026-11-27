using RetroGames.Model;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(this Genero genero)
    {
        return new ListarGeneroResponseApiModel
        {
            Id = genero.Id,
            Nome = genero.Nome
        };
    }

    public static List<ListarGeneroResponseApiModel> ParaResponse(this IEnumerable<Genero> generos)
    {
        return generos.Select(g => g.ParaResponse()).ToList();
    }
}