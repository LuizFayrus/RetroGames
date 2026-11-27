using RetroGames.Model;

namespace RetroGames.Repository;

public interface IPedidoRepository
{
    Task<int> InserirAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> ListarPorUsuarioAsync(int idUsuario);
}
