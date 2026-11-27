using RetroGames.Model;

namespace RetroGames.Repository;

public class PedidoRepository : RepositoryBase, IPedidoRepository
{
    public PedidoRepository(RepositoryConfig config) : base(config) { }

    public async Task<int> InserirAsync(Pedido pedido)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            INSERT INTO tb_pedido (dt_pedido, vl_total, co_usuario, co_situacao_pedido)
            VALUES (@dataPedido, @total, @idUsuario, @idSituacaoPedido);
            SELECT LAST_INSERT_ID();");
        AdicionarParametro(comando, "@dataPedido", pedido.DataPedido);
        AdicionarParametro(comando, "@total", pedido.Total);
        AdicionarParametro(comando, "@idUsuario", pedido.IdUsuario);
        AdicionarParametro(comando, "@idSituacaoPedido", pedido.IdSituacaoPedido);

        return Convert.ToInt32(await comando.ExecuteScalarAsync());
    }

    public async Task<IEnumerable<Pedido>> ListarPorUsuarioAsync(int idUsuario)
    {
        var pedidos = new List<Pedido>();
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_seq_pedido, dt_pedido, vl_total, co_usuario, co_situacao_pedido
            FROM tb_pedido
            WHERE co_usuario = @idUsuario
            ORDER BY dt_pedido DESC, co_seq_pedido DESC;");
        AdicionarParametro(comando, "@idUsuario", idUsuario);

        using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            pedidos.Add(new Pedido
            {
                Id = leitor.GetInt32("co_seq_pedido"),
                DataPedido = DateTime.SpecifyKind(leitor.GetDateTime("dt_pedido"), DateTimeKind.Utc),
                Total = leitor.GetDecimal("vl_total"),
                IdUsuario = leitor.GetInt32("co_usuario"),
                IdSituacaoPedido = leitor.GetInt32("co_situacao_pedido")
            });
        }

        return pedidos;
    }
}
