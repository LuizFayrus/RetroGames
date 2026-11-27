using MySqlConnector;
using RetroGames.Model;

namespace RetroGames.Repository;

public class PlataformaRepository : RepositoryBase, IPlataformaRepository
{
    public PlataformaRepository(RepositoryConfig config) : base(config) { }

    public async Task<IEnumerable<Plataforma>> ListarAsync()
    {
        var plataformas = new List<Plataforma>();
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "SELECT co_seq_plataforma, no_plataforma FROM tb_plataforma ORDER BY no_plataforma;");
        
        using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            plataformas.Add(new Plataforma
            {
                Id = leitor.GetInt32("co_seq_plataforma"),
                Nome = leitor.GetString("no_plataforma")
            });
        }
        return plataformas;
    }

    public async Task<Plataforma?> BuscarPorIdAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "SELECT co_seq_plataforma, no_plataforma FROM tb_plataforma WHERE co_seq_plataforma = @id;");
        AdicionarParametro(comando, "@id", id);

        using var leitor = await comando.ExecuteReaderAsync();
        if (await leitor.ReadAsync())
        {
            return new Plataforma
            {
                Id = leitor.GetInt32("co_seq_plataforma"),
                Nome = leitor.GetString("no_plataforma")
            };
        }
        return null;
    }

    public async Task<bool> ExisteComNomeAsync(string nome, int? idIgnorar = null)
    {
        using var conexao = await AbrirConexaoAsync();
        var sql = "SELECT COUNT(1) FROM tb_plataforma WHERE no_plataforma = @nome";
        if (idIgnorar.HasValue)
        {
            sql += " AND co_seq_plataforma <> @idIgnorar";
        }

        using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", nome);
        if (idIgnorar.HasValue)
        {
            AdicionarParametro(comando, "@idIgnorar", idIgnorar.Value);
        }

        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt64(resultado) > 0;
    }

    public async Task<bool> PossuiJogosAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "SELECT COUNT(1) FROM tb_jogo WHERE co_plataforma = @id;");
        AdicionarParametro(comando, "@id", id);

        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt64(resultado) > 0;
    }

    public async Task<int> InserirAsync(Plataforma plataforma)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "INSERT INTO tb_plataforma (no_plataforma) VALUES (@nome); SELECT LAST_INSERT_ID();");
        
        AdicionarParametro(comando, "@nome", plataforma.Nome);

        var idGerado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(idGerado);
    }

    public async Task AlterarAsync(Plataforma plataforma)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "UPDATE tb_plataforma SET no_plataforma = @nome WHERE co_seq_plataforma = @id;");
        
        AdicionarParametro(comando, "@id", plataforma.Id);
        AdicionarParametro(comando, "@nome", plataforma.Nome);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task ExcluirAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "DELETE FROM tb_plataforma WHERE co_seq_plataforma = @id;");
        AdicionarParametro(comando, "@id", id);

        await ExecutarGravacaoAsync(comando);
    }
}