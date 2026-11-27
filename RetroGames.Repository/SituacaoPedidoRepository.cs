using RetroGames.Model;

namespace RetroGames.Repository;

public class SituacaoPedidoRepository : RepositoryBase, ISituacaoPedidoRepository
{
    public SituacaoPedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task<SituacaoPedido?> BuscarPorIdAsync(int id)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_situacao_pedido, ds_situacao_pedido
            FROM tb_situacao_pedido
            WHERE co_situacao_pedido = @id;");
        AdicionarParametro(comando, "@id", id);

        using var leitor = await comando.ExecuteReaderAsync();
        if (!await leitor.ReadAsync())
            return null;

        return new SituacaoPedido
        {
            Id = leitor.GetInt32("co_situacao_pedido"),
            Descricao = leitor.GetString("ds_situacao_pedido")
        };
    }
}
