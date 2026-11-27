using RetroGames.Model;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

public static class JogoMapper
{
    public static ListarJogoResponseApiModel ParaItemLista(this JogoDetalheServiceModel detalhe)
    {
        return new ListarJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            Ano = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            Plataforma = detalhe.NomePlataforma,
            Condicao = detalhe.DescricaoCondicao,
            Generos = detalhe.Generos.Select(g => g.Nome).ToList()
        };
    }

    public static ListarPorIdJogoResponseApiModel ParaDetalhe(this JogoDetalheServiceModel detalhe)
    {
        return new ListarPorIdJogoResponseApiModel
        {
            Id = detalhe.Jogo.Id,
            Nome = detalhe.Jogo.Nome,
            Descricao = detalhe.Jogo.Descricao,
            Ano = detalhe.Jogo.AnoLancamento,
            Preco = detalhe.Jogo.Preco,
            Estoque = detalhe.Jogo.Estoque,
            Ativo = detalhe.Jogo.Ativo,
            IdPlataforma = detalhe.Jogo.PlataformaId,
            Plataforma = detalhe.NomePlataforma,
            IdCondicao = detalhe.Jogo.IdCondicaoJogo,
            Condicao = detalhe.DescricaoCondicao,
            Generos = detalhe.Generos.Select(g => new GeneroItemApiModel
            {
                Id = g.Id,
                Nome = g.Nome
            }).ToList()
        };
    }

    public static Jogo ParaModel(this InserirJogoRequestApiModel request)
    {
        return new Jogo
        {
            Nome = request.Nome,
            Descricao = string.IsNullOrWhiteSpace(request.Descricao) ? null : request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            PlataformaId = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo
        };
    }

    public static Jogo ParaModel(this AlterarJogoRequestApiModel request, int id)
    {
        return new Jogo
        {
            Id = id,
            Nome = request.Nome,
            Descricao = string.IsNullOrWhiteSpace(request.Descricao) ? null : request.Descricao,
            AnoLancamento = request.AnoLancamento,
            Preco = request.Preco,
            Estoque = request.Estoque,
            Ativo = request.Ativo,
            PlataformaId = request.IdPlataforma,
            IdCondicaoJogo = request.IdCondicaoJogo
        };
    }

    public static PaginaResponseApiModel<ListarJogoResponseApiModel> ParaPagina(
        this IEnumerable<JogoDetalheServiceModel> todos,
        int pagina,
        int tamanhoPagina)
    {
        var paginaAtual = pagina < 1 ? 1 : pagina;
        var tamanho = tamanhoPagina < 1 ? 12 : tamanhoPagina;

        var listaCompleta = todos.ToList();
        var totalItens = listaCompleta.Count;
        var totalPaginas = totalItens == 0 ? 0 : (int)Math.Ceiling(totalItens / (double)tamanho);

        var deslocamento = Math.Min((long)(paginaAtual - 1) * tamanho, listaCompleta.Count);
        var itensPagina = listaCompleta
            .Skip((int)deslocamento)
            .Take(tamanho)
            .Select(j => j.ParaItemLista())
            .ToList();

        return new PaginaResponseApiModel<ListarJogoResponseApiModel>
        {
            Itens = itensPagina,
            Pagina = paginaAtual,
            TamanhoPagina = tamanho,
            TotalItens = totalItens,
            TotalPaginas = totalPaginas
        };
    }
}