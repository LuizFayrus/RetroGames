using RetroGames.Model;

namespace RetroGames.Repository;

public class ItemPedidoRepository : RepositoryBase, IItemPedidoRepository
{
    public ItemPedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task InserirAsync(ItemPedido item)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            INSERT INTO tb_item_pedido (qt_item, vl_unitario, co_pedido, co_jogo)
            VALUES (@quantidade, @precoUnitario, @idPedido, @idJogo);");
        AdicionarParametro(comando, "@quantidade", item.Quantidade);
        AdicionarParametro(comando, "@precoUnitario", item.PrecoUnitario);
        AdicionarParametro(comando, "@idPedido", item.IdPedido);
        AdicionarParametro(comando, "@idJogo", item.IdJogo);

        await ExecutarGravacaoAsync(comando);
    }

    public async Task<IEnumerable<ItemPedido>> ListarPorPedidoAsync(int idPedido)
    {
        var itens = new List<ItemPedido>();
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_seq_item_pedido, qt_item, vl_unitario, co_pedido, co_jogo
            FROM tb_item_pedido
            WHERE co_pedido = @idPedido
            ORDER BY co_seq_item_pedido;");
        AdicionarParametro(comando, "@idPedido", idPedido);

        using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            itens.Add(new ItemPedido
            {
                Id = leitor.GetInt32("co_seq_item_pedido"),
                Quantidade = leitor.GetInt32("qt_item"),
                PrecoUnitario = leitor.GetDecimal("vl_unitario"),
                IdPedido = leitor.GetInt32("co_pedido"),
                IdJogo = leitor.GetInt32("co_jogo")
            });
        }

        return itens;
    }
}
