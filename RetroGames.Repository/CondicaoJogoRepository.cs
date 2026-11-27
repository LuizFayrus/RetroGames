using MySqlConnector;
using RetroGames.Model;

namespace RetroGames.Repository;

public class CondicaoJogoRepository : RepositoryBase, ICondicaoJogoRepository
{
    public CondicaoJogoRepository(RepositoryConfig config) : base(config) { }

    public async Task<IEnumerable<CondicaoJogo>> ListarAsync()
    {
        var lista = new List<CondicaoJogo>();
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "SELECT co_condicao_jogo, ds_condicao_jogo FROM tb_condicao_jogo ORDER BY co_condicao_jogo;");
        
        using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            lista.Add(new CondicaoJogo
            {
                Id = leitor.GetInt32("co_condicao_jogo"),
                Descricao = leitor.GetString("ds_condicao_jogo")
            });
        }
        return lista;
    }

    public async Task<CondicaoJogo?> BuscarPorIdAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "SELECT co_condicao_jogo, ds_condicao_jogo FROM tb_condicao_jogo WHERE co_condicao_jogo = @id;");
        AdicionarParametro(comando, "@id", id);

        using var leitor = await comando.ExecuteReaderAsync();
        if (await leitor.ReadAsync())
        {
            return new CondicaoJogo
            {
                Id = leitor.GetInt32("co_condicao_jogo"),
                Descricao = leitor.GetString("ds_condicao_jogo")
            };
        }
        return null;
    }

    public async Task<bool> ExisteComNomeAsync(string nome, int? idIgnorar = null)
    {
        using var conexao = await AbrirConexaoAsync();
        var sql = "SELECT COUNT(1) FROM tb_condicao_jogo WHERE ds_condicao_jogo = @nome";
        if (idIgnorar.HasValue) sql += " AND co_condicao_jogo <> @idIgnorar";

        using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", nome);
        if (idIgnorar.HasValue) AdicionarParametro(comando, "@idIgnorar", idIgnorar.Value);

        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt64(resultado) > 0;
    }

    public async Task<int> InserirAsync(CondicaoJogo condicao)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "INSERT INTO tb_condicao_jogo (ds_condicao_jogo) VALUES (@descricao); SELECT LAST_INSERT_ID();");
        
        AdicionarParametro(comando, "@descricao", condicao.Descricao);

        var idGerado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(idGerado);
    }

    public async Task AlterarAsync(CondicaoJogo condicao)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "UPDATE tb_condicao_jogo SET ds_condicao_jogo = @descricao WHERE co_condicao_jogo = @id;");
        
        AdicionarParametro(comando, "@id", condicao.Id);
        AdicionarParametro(comando, "@descricao", condicao.Descricao);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task ExcluirAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "DELETE FROM tb_condicao_jogo WHERE co_condicao_jogo = @id;");
        AdicionarParametro(comando, "@id", id);

        await ExecutarGravacaoAsync(comando);
    }
}