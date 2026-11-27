using RetroGames.Model;

namespace RetroGames.Services;

public class PedidoDetalheServiceModel
{
    public Pedido Pedido { get; set; } = null!;
    public string Situacao { get; set; } = string.Empty;
    public List<PedidoItemServiceModel> Itens { get; set; } = [];
}
