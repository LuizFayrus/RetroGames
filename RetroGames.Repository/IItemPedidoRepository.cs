using RetroGames.Model;

namespace RetroGames.Repository;

public interface IItemPedidoRepository
{
    Task InserirAsync(ItemPedido item);
    Task<IEnumerable<ItemPedido>> ListarPorPedidoAsync(int idPedido);
}
