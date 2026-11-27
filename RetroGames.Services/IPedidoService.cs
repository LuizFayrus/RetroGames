namespace RetroGames.Services;

public interface IPedidoService
{
    Task<PedidoDetalheServiceModel> FinalizarAsync(IEnumerable<ItemPedidoSolicitadoServiceModel> itens);
    Task<IEnumerable<PedidoDetalheServiceModel>> ListarMeusAsync();
}
