using Moq;
using RetroGames.Model;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class PedidoServiceTests
{
    [Fact]
    public async Task Finalizar_ComItensValidos_CalculaPrecoDoBancoEAtualizaEstoque()
    {
        var (servico, _, repositorioJogo, repositorioPedido, repositorioItem, repositorioSituacao) =
            CriarServico(autenticado: true);
        var jogo = new Jogo { Id = 7, Nome = "Jogo", Preco = 49.90m, Estoque = 5, Ativo = true };
        repositorioJogo.Setup(repo => repo.BuscarPorIdAsync(7)).ReturnsAsync(jogo);
        repositorioJogo.Setup(repo => repo.DebitarEstoqueAsync(7, 2)).ReturnsAsync(1);
        repositorioPedido.Setup(repo => repo.InserirAsync(It.IsAny<Pedido>()))
            .Callback<Pedido>(pedido =>
            {
                Assert.Equal(99.80m, pedido.Total);
                Assert.Equal(SituacaoPedidoIds.Pendente, pedido.IdSituacaoPedido);
                Assert.Equal(DateTimeKind.Utc, pedido.DataPedido.Kind);
            })
            .ReturnsAsync(33);
        repositorioItem.Setup(repo => repo.InserirAsync(It.IsAny<ItemPedido>()))
            .Returns(Task.CompletedTask);
        repositorioSituacao
            .Setup(repo => repo.BuscarPorIdAsync(SituacaoPedidoIds.Pendente))
            .ReturnsAsync(new SituacaoPedido { Id = SituacaoPedidoIds.Pendente, Descricao = "Pendente" });
        repositorioItem.Setup(repo => repo.ListarPorPedidoAsync(33))
            .ReturnsAsync([new ItemPedido { IdPedido = 33, IdJogo = 7, Quantidade = 2, PrecoUnitario = 49.90m }]);

        var resultado = await servico.FinalizarAsync([new ItemPedidoSolicitadoServiceModel
        {
            IdJogo = 7,
            Quantidade = 2
        }]);

        Assert.Equal(99.80m, resultado.Pedido.Total);
        Assert.Equal("Pendente", resultado.Situacao);
        Assert.Equal(49.90m, resultado.Itens[0].PrecoUnitario);
        repositorioItem.Verify(repo => repo.InserirAsync(It.Is<ItemPedido>(item =>
            item.IdPedido == 33 && item.IdJogo == 7 && item.Quantidade == 2 && item.PrecoUnitario == 49.90m)), Times.Once);
        repositorioJogo.Verify(repo => repo.DebitarEstoqueAsync(7, 2), Times.Once);
    }

    [Fact]
    public async Task Finalizar_ComQuantidadeInvalida_NaoAcessaRepositorio()
    {
        var (servico, repositorios, _, _, _, _) = CriarServico(autenticado: true);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            servico.FinalizarAsync([new ItemPedidoSolicitadoServiceModel { IdJogo = 7, Quantidade = 11 }]));

        Assert.Equal(BusinessErrors.PEDIDO_INVALIDO, erro.Erro);
        repositorios.VerifyGet(repo => repo.Jogo, Times.Never);
    }

    [Fact]
    public async Task Finalizar_ComEstoqueInsuficiente_NaoCriaPedido()
    {
        var (servico, _, repositorioJogo, repositorioPedido, _, _) = CriarServico(autenticado: true);
        repositorioJogo.Setup(repo => repo.BuscarPorIdAsync(7))
            .ReturnsAsync(new Jogo { Id = 7, Estoque = 1, Ativo = true });

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            servico.FinalizarAsync([new ItemPedidoSolicitadoServiceModel { IdJogo = 7, Quantidade = 2 }]));

        Assert.Equal(BusinessErrors.ESTOQUE_INSUFICIENTE, erro.Erro);
        repositorioPedido.Verify(repo => repo.InserirAsync(It.IsAny<Pedido>()), Times.Never);
    }

    [Fact]
    public async Task Finalizar_SemUsuarioAutenticado_RejeitaPedido()
    {
        var (servico, repositorios, _, _, _, _) = CriarServico(autenticado: false);

        var erro = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            servico.FinalizarAsync([new ItemPedidoSolicitadoServiceModel { IdJogo = 7, Quantidade = 1 }]));

        Assert.Equal(BusinessErrors.NAO_AUTENTICADO, erro.Erro);
        repositorios.VerifyGet(repo => repo.Jogo, Times.Never);
    }

    private static (
        PedidoService Servico,
        Mock<IRepositorySet> Repositorios,
        Mock<IJogoRepository> RepositorioJogo,
        Mock<IPedidoRepository> RepositorioPedido,
        Mock<IItemPedidoRepository> RepositorioItem,
        Mock<ISituacaoPedidoRepository> RepositorioSituacao) CriarServico(bool autenticado)
    {
        var repositorioJogo = new Mock<IJogoRepository>();
        var repositorioPedido = new Mock<IPedidoRepository>();
        var repositorioItem = new Mock<IItemPedidoRepository>();
        var repositorioSituacao = new Mock<ISituacaoPedidoRepository>();
        var repositorios = new Mock<IRepositorySet>();
        repositorios.SetupGet(repo => repo.Jogo).Returns(repositorioJogo.Object);
        repositorios.SetupGet(repo => repo.Pedido).Returns(repositorioPedido.Object);
        repositorios.SetupGet(repo => repo.ItemPedido).Returns(repositorioItem.Object);
        repositorios.SetupGet(repo => repo.SituacaoPedido).Returns(repositorioSituacao.Object);
        var usuarioAtual = new Mock<IUsuarioAtualService>();
        usuarioAtual.SetupGet(usuario => usuario.EstaAutenticado).Returns(autenticado);
        usuarioAtual.SetupGet(usuario => usuario.IdUsuario).Returns(autenticado ? 19 : null);

        return (
            new PedidoService(repositorios.Object, usuarioAtual.Object),
            repositorios,
            repositorioJogo,
            repositorioPedido,
            repositorioItem,
            repositorioSituacao);
    }
}
