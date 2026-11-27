using RetroGames.Model;

namespace RetroGames.Repository;

public interface ISituacaoPedidoRepository
{
    Task<SituacaoPedido?> BuscarPorIdAsync(int id);
}
