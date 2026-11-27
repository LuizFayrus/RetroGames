using System.Transactions;
using RetroGames.Model;
using RetroGames.Model.Constantes;
using RetroGames.Repository;

namespace RetroGames.Services;

public class PedidoService : IPedidoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IUsuarioAtualService _usuarioAtual;

    public PedidoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual)
    {
        _repositorio = repositorio;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<PedidoDetalheServiceModel> FinalizarAsync(
        IEnumerable<ItemPedidoSolicitadoServiceModel> itensSolicitados)
    {
        var idUsuario = _usuarioAtual.IdUsuario;
        if (!_usuarioAtual.EstaAutenticado || !idUsuario.HasValue)
            throw new BusinessRuleException(BusinessErrors.NAO_AUTENTICADO);

        var itens = itensSolicitados.ToList();
        if (itens.Count == 0 ||
            itens.Any(item => item.IdJogo <= 0 || item.Quantidade is < 1 or > 10) ||
            itens.Select(item => item.IdJogo).Distinct().Count() != itens.Count)
        {
            throw new BusinessRuleException(BusinessErrors.PEDIDO_INVALIDO);
        }

        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        Pedido pedido;
        using (var transacao = new TransactionScope(
                   TransactionScopeOption.Required,
                   transactionOptions,
                   TransactionScopeAsyncFlowOption.Enabled))
        {
            var jogosEItens = new List<(Jogo Jogo, ItemPedidoSolicitadoServiceModel Item)>();
            foreach (var item in itens)
            {
                var jogo = await _repositorio.Jogo.BuscarPorIdAsync(item.IdJogo);
                if (jogo is null || !jogo.Ativo)
                    throw new BusinessRuleException(BusinessErrors.JOGO_INDISPONIVEL);

                if (jogo.Estoque < item.Quantidade)
                    throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);

                jogosEItens.Add((jogo, item));
            }

            pedido = new Pedido
            {
                DataPedido = DateTime.UtcNow,
                IdUsuario = idUsuario.Value,
                IdSituacaoPedido = SituacaoPedidoIds.Pendente,
                Total = jogosEItens.Sum(item => item.Jogo.Preco * item.Item.Quantidade)
            };
            pedido.Id = await _repositorio.Pedido.InserirAsync(pedido);

            foreach (var (jogo, item) in jogosEItens)
            {
                await _repositorio.ItemPedido.InserirAsync(new ItemPedido
                {
                    IdJogo = jogo.Id,
                    IdPedido = pedido.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = jogo.Preco
                });

                var linhasAlteradas = await _repositorio.Jogo.DebitarEstoqueAsync(jogo.Id, item.Quantidade);
                if (linhasAlteradas != 1)
                    throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE);
            }

            transacao.Complete();
        }

        return await MontarDetalheAsync(pedido);
    }

    public async Task<IEnumerable<PedidoDetalheServiceModel>> ListarMeusAsync()
    {
        var idUsuario = _usuarioAtual.IdUsuario;
        if (!_usuarioAtual.EstaAutenticado || !idUsuario.HasValue)
            throw new BusinessRuleException(BusinessErrors.NAO_AUTENTICADO);

        var pedidos = await _repositorio.Pedido.ListarPorUsuarioAsync(idUsuario.Value);
        var detalhes = new List<PedidoDetalheServiceModel>();
        foreach (var pedido in pedidos)
            detalhes.Add(await MontarDetalheAsync(pedido));

        return detalhes;
    }

    private async Task<PedidoDetalheServiceModel> MontarDetalheAsync(Pedido pedido)
    {
        var situacao = await _repositorio.SituacaoPedido.BuscarPorIdAsync(pedido.IdSituacaoPedido);
        if (situacao is null)
            throw new InvalidOperationException("A situação do pedido não foi encontrada.");

        var itens = await _repositorio.ItemPedido.ListarPorPedidoAsync(pedido.Id);
        var itensDetalhados = new List<PedidoItemServiceModel>();
        foreach (var item in itens)
        {
            var jogo = await _repositorio.Jogo.BuscarPorIdAsync(item.IdJogo);
            if (jogo is null)
                throw new InvalidOperationException("Um jogo do pedido não foi encontrado.");

            itensDetalhados.Add(new PedidoItemServiceModel
            {
                IdJogo = item.IdJogo,
                NomeJogo = jogo.Nome,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            });
        }

        return new PedidoDetalheServiceModel
        {
            Pedido = pedido,
            Situacao = situacao.Descricao,
            Itens = itensDetalhados
        };
    }
}
