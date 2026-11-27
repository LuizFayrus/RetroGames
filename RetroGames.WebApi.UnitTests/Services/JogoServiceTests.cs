using Moq;
using RetroGames.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class JogoServiceTests
{
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IJogoRepository> _jogos = new();
    private readonly Mock<IPlataformaRepository> _plataformas = new();
    private readonly Mock<ICondicaoJogoRepository> _condicoes = new();
    private readonly Mock<IGeneroRepository> _generos = new();
    private readonly Mock<IJogoGeneroRepository> _jogoGeneros = new();
    private readonly Mock<IUsuarioAtualService> _usuarioAtual = new();
    private readonly JogoService _servico;

    public JogoServiceTests()
    {
        _repositorio.SetupGet(repositorio => repositorio.Jogo).Returns(_jogos.Object);
        _repositorio.SetupGet(repositorio => repositorio.Plataforma).Returns(_plataformas.Object);
        _repositorio.SetupGet(repositorio => repositorio.CondicaoJogo).Returns(_condicoes.Object);
        _repositorio.SetupGet(repositorio => repositorio.Genero).Returns(_generos.Object);
        _repositorio.SetupGet(repositorio => repositorio.JogoGenero).Returns(_jogoGeneros.Object);
        _usuarioAtual.SetupGet(usuario => usuario.EhAdministrador).Returns(true);
        _servico = new JogoService(_repositorio.Object, _usuarioAtual.Object);
    }

    [Fact]
    public async Task Inserir_PlataformaInexistente_LancaErroSemGravarJogo()
    {
        // Arrange
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(10))
            .ReturnsAsync((Plataforma?)null);
        var jogo = CriarJogo(plataformaId: 10);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(jogo, [1]));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
        _jogos.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_CondicaoInexistente_LancaErroSemGravarJogo()
    {
        // Arrange
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(10))
            .ReturnsAsync(new Plataforma { Id = 10, Nome = "SNES" });
        _condicoes.Setup(repositorio => repositorio.BuscarPorIdAsync(20))
            .ReturnsAsync((CondicaoJogo?)null);
        var jogo = CriarJogo(plataformaId: 10, condicaoId: 20);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(jogo, [1]));

        // Assert
        Assert.Equal(BusinessErrors.CONDICAO_NAO_ENCONTRADA, excecao.Erro);
        _jogos.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_GeneroInexistente_LancaErroSemGravarJogo()
    {
        // Arrange
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(10))
            .ReturnsAsync(new Plataforma { Id = 10, Nome = "SNES" });
        _condicoes.Setup(repositorio => repositorio.BuscarPorIdAsync(20))
            .ReturnsAsync(new CondicaoJogo { Id = 20, Descricao = "Novo" });
        _jogos.Setup(repositorio => repositorio.ExisteComNomeNaPlataformaAsync("Jogo", 10, null))
            .ReturnsAsync(false);
        _generos.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Genero { Id = 1, Nome = "Ação" }]);
        var jogo = CriarJogo(plataformaId: 10, condicaoId: 20);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(jogo, [99]));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
        _jogos.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Listar_FiltraPorGenero_RetornaSomenteJogosVinculados()
    {
        // Arrange
        PrepararListagem(
            [CriarJogo(id: 1), CriarJogo(id: 2), CriarJogo(id: 3)],
            [new JogoGenero { IdJogo = 1, IdGenero = 5 }, new JogoGenero { IdJogo = 3, IdGenero = 5 }]);

        // Act
        var resultado = (await _servico.ListarAsync(generoId: 5)).ToList();

        // Assert
        Assert.Equal([1, 3], resultado.Select(detalhe => detalhe.Jogo.Id));
        _jogoGeneros.Verify(repositorio => repositorio.ListarTodosAsync(), Times.Once);
    }

    [Fact]
    public async Task Listar_SemGenero_NaoConsultaVinculosNemRestringeJogos()
    {
        // Arrange
        PrepararListagem([CriarJogo(id: 1), CriarJogo(id: 2)]);

        // Act
        var resultado = (await _servico.ListarAsync()).ToList();

        // Assert
        Assert.Equal([1, 2], resultado.Select(detalhe => detalhe.Jogo.Id));
        _jogoGeneros.Verify(repositorio => repositorio.ListarTodosAsync(), Times.Never);
        _jogos.Verify(repositorio => repositorio.ListarAsync(), Times.Once);
    }

    [Fact]
    public async Task Listar_JogosAtivos_MontaPlataformaCondicaoEGeneros()
    {
        // Arrange
        PrepararListagem(
            [CriarJogo(id: 4, plataformaId: 10, condicaoId: 20)],
            [new JogoGenero { IdJogo = 4, IdGenero = 30 }]);
        _plataformas.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Plataforma { Id = 10, Nome = "Super Nintendo" }]);
        _condicoes.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new CondicaoJogo { Id = 20, Descricao = "Usado" }]);
        _generos.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([new Genero { Id = 30, Nome = "Plataforma" }]);
        _jogoGeneros.Setup(repositorio => repositorio.ListarPorJogosAsync(
                It.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 4 }))))
            .ReturnsAsync([new JogoGenero { IdJogo = 4, IdGenero = 30 }]);

        // Act
        var detalhe = Assert.Single(await _servico.ListarAsync());

        // Assert
        Assert.Equal("Super Nintendo", detalhe.NomePlataforma);
        Assert.Equal("Usado", detalhe.DescricaoCondicao);
        Assert.Equal("Plataforma", Assert.Single(detalhe.Generos).Nome);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaJogoNaoEncontrado()
    {
        // Arrange
        _jogos.Setup(repositorio => repositorio.BuscarPorIdAsync(99))
            .ReturnsAsync((Jogo?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Desativar_IdInexistente_LancaJogoNaoEncontradoSemDesativar()
    {
        // Arrange
        _jogos.Setup(repositorio => repositorio.BuscarPorIdAsync(99))
            .ReturnsAsync((Jogo?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.DesativarAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
        _jogos.Verify(repositorio => repositorio.DesativarAsync(99), Times.Never);
    }

    [Fact]
    public async Task Listar_IncluirInativosComoAdministrador_RetornaAtivosEInativos()
    {
        // Arrange
        PrepararListagem([CriarJogo(id: 1), CriarJogo(id: 2, ativo: false)]);

        // Act
        var resultado = (await _servico.ListarAsync(incluirInativos: true)).ToList();

        // Assert
        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public async Task Listar_IncluirInativosComoVisitante_RetornaSomenteAtivos()
    {
        // Arrange
        _usuarioAtual.SetupGet(usuario => usuario.EhAdministrador).Returns(false);
        PrepararListagem([CriarJogo(id: 1), CriarJogo(id: 2, ativo: false)]);

        // Act
        var resultado = (await _servico.ListarAsync(incluirInativos: true)).ToList();

        // Assert
        Assert.Equal([1], resultado.Select(detalhe => detalhe.Jogo.Id));
    }

    private static Jogo CriarJogo(
        int id = 1,
        int plataformaId = 10,
        int condicaoId = 20,
        bool ativo = true)
    {
        return new Jogo
        {
            Id = id,
            Nome = "Jogo",
            PlataformaId = plataformaId,
            IdCondicaoJogo = condicaoId,
            Ativo = ativo
        };
    }

    private void PrepararListagem(IEnumerable<Jogo> jogos, IEnumerable<JogoGenero>? vinculos = null)
    {
        _jogos.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync(jogos);
        _plataformas.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([]);
        _condicoes.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([]);
        _generos.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync([]);
        _jogoGeneros.Setup(repositorio => repositorio.ListarTodosAsync())
            .ReturnsAsync(vinculos ?? []);
        _jogoGeneros.Setup(repositorio => repositorio.ListarPorJogosAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync([]);
    }
}
