using MySqlConnector;
using RetroGames.Model;

namespace RetroGames.Repository;

public class JogoRepository : RepositoryBase, IJogoRepository
{
    public JogoRepository(RepositoryConfig config) : base(config) { }

    public async Task<IEnumerable<Jogo>> ListarAsync()
    {
        var jogos = new List<Jogo>();
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_seq_jogo, co_plataforma, co_condicao_jogo, no_jogo, ds_jogo, nu_ano_lancamento,
                   vl_preco, qt_estoque, st_ativo
            FROM tb_jogo
            ORDER BY no_jogo;");
        
        using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            jogos.Add(new Jogo
            {
                Id = leitor.GetInt32("co_seq_jogo"),
                Nome = leitor.GetString("no_jogo"),
                Descricao = leitor.IsDBNull(leitor.GetOrdinal("ds_jogo")) ? null : leitor.GetString("ds_jogo"),
                AnoLancamento = leitor.IsDBNull(leitor.GetOrdinal("nu_ano_lancamento")) ? null : leitor.GetInt32("nu_ano_lancamento"),
                PlataformaId = leitor.GetInt32("co_plataforma"),
                IdCondicaoJogo = leitor.GetInt32("co_condicao_jogo"),
                Preco = leitor.GetDecimal("vl_preco"),
                Estoque = leitor.GetInt32("qt_estoque"),
                Ativo = leitor.GetBoolean("st_ativo")
            });
        }
        return jogos;
    }

    public async Task<Jogo?> BuscarPorIdAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_seq_jogo, co_plataforma, co_condicao_jogo, no_jogo, ds_jogo, nu_ano_lancamento,
                   vl_preco, qt_estoque, st_ativo
            FROM tb_jogo
            WHERE co_seq_jogo = @id;");
        AdicionarParametro(comando, "@id", id);

        using var leitor = await comando.ExecuteReaderAsync();
        if (await leitor.ReadAsync())
        {
            return new Jogo
            {
                Id = leitor.GetInt32("co_seq_jogo"),
                Nome = leitor.GetString("no_jogo"),
                Descricao = leitor.IsDBNull(leitor.GetOrdinal("ds_jogo")) ? null : leitor.GetString("ds_jogo"),
                AnoLancamento = leitor.IsDBNull(leitor.GetOrdinal("nu_ano_lancamento")) ? null : leitor.GetInt32("nu_ano_lancamento"),
                PlataformaId = leitor.GetInt32("co_plataforma"),
                IdCondicaoJogo = leitor.GetInt32("co_condicao_jogo"),
                Preco = leitor.GetDecimal("vl_preco"),
                Estoque = leitor.GetInt32("qt_estoque"),
                Ativo = leitor.GetBoolean("st_ativo")
            };
        }
        return null;
    }

    public async Task<bool> ExisteComNomeNaPlataformaAsync(string nome, int plataformaId, int? idIgnorar = null)
    {
        using var conexao = await AbrirConexaoAsync();
        var sql = "SELECT COUNT(1) FROM tb_jogo WHERE no_jogo = @nome AND co_plataforma = @plataformaId";
        if (idIgnorar.HasValue)
        {
            sql += " AND co_seq_jogo <> @idIgnorar";
        }

        using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", nome);
        AdicionarParametro(comando, "@plataformaId", plataformaId);
        if (idIgnorar.HasValue)
        {
            AdicionarParametro(comando, "@idIgnorar", idIgnorar.Value);
        }

        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt64(resultado) > 0;
    }

    public async Task<int> InserirAsync(Jogo jogo)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            INSERT INTO tb_jogo
                (co_plataforma, co_condicao_jogo, no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque, st_ativo)
            VALUES
                (@plataformaId, @condicaoJogoId, @nome, @descricao, @anoLancamento, @preco, @estoque, @ativo);
            SELECT LAST_INSERT_ID();");
        
        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@anoLancamento", jogo.AnoLancamento);
        AdicionarParametro(comando, "@plataformaId", jogo.PlataformaId);
        AdicionarParametro(comando, "@condicaoJogoId", jogo.IdCondicaoJogo);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);

        var idGerado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(idGerado);
    }

    public async Task AlterarAsync(Jogo jogo)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            UPDATE tb_jogo 
            SET co_plataforma = @plataformaId,
                co_condicao_jogo = @condicaoJogoId,
                no_jogo = @nome,
                ds_jogo = @descricao,
                nu_ano_lancamento = @anoLancamento,
                vl_preco = @preco,
                qt_estoque = @estoque,
                st_ativo = @ativo
            WHERE co_seq_jogo = @id;");
        
        AdicionarParametro(comando, "@id", jogo.Id);
        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@anoLancamento", jogo.AnoLancamento);
        AdicionarParametro(comando, "@plataformaId", jogo.PlataformaId);
        AdicionarParametro(comando, "@condicaoJogoId", jogo.IdCondicaoJogo);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task DesativarAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, "UPDATE tb_jogo SET st_ativo = FALSE WHERE co_seq_jogo = @id;");
        AdicionarParametro(comando, "@id", id);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task<int> DebitarEstoqueAsync(int id, int quantidade)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            UPDATE tb_jogo
            SET qt_estoque = qt_estoque - @quantidade
            WHERE co_seq_jogo = @id
              AND st_ativo = TRUE
              AND qt_estoque >= @quantidade;");
        AdicionarParametro(comando, "@id", id);
        AdicionarParametro(comando, "@quantidade", quantidade);

        return await ExecutarGravacaoAsync(comando);
    }
}