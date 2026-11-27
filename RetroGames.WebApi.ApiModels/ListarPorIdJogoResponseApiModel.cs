namespace RetroGames.WebApi.ApiModels;

public class ListarPorIdJogoResponseApiModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int? Ano { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public bool Ativo { get; set; }
    public int IdPlataforma { get; set; }
    public string Plataforma { get; set; } = string.Empty;
    public int IdCondicao { get; set; }
    public string Condicao { get; set; } = string.Empty;
    public List<GeneroItemApiModel> Generos { get; set; } = [];
}

public class GeneroItemApiModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}