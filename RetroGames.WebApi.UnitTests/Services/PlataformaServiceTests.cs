using Moq;
using RetroGames.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class PlataformaServiceTests
{
    private readonly Mock<IPlataformaRepository> _plataformas = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly PlataformaService _servico;

    public PlataformaServiceTests()
    {
        _repositorio.SetupGet(repositorio => repositorio.Plataforma).Returns(_plataformas.Object);
        _servico = new PlataformaService(_repositorio.Object);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrada()
    {
        // Arrange
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(99))
            .ReturnsAsync((Plataforma?)null);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeJaCadastrado_LancaDuplicadoSemGravar()
    {
        // Arrange
        var plataforma = new Plataforma { Nome = "Mega Drive" };
        _plataformas.Setup(repositorio => repositorio.ExisteComNomeAsync("Mega Drive", null))
            .ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(plataforma));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
        _plataformas.Verify(repositorio => repositorio.InserirAsync(It.IsAny<Plataforma>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_RepositoryInformaDuplicidade_LancaErroDeNegocio()
    {
        // Arrange
        var plataforma = new Plataforma { Nome = "Mega Drive" };
        _plataformas.Setup(repositorio => repositorio.ExisteComNomeAsync("Mega Drive", null))
            .ReturnsAsync(false);
        _plataformas.Setup(repositorio => repositorio.InserirAsync(plataforma))
            .ThrowsAsync(new RegistroDuplicadoException("Duplicado."));

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.InserirAsync(plataforma));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeLivre_RetornaIdGerado()
    {
        // Arrange
        var plataforma = new Plataforma { Nome = "  Mega Drive  " };
        _plataformas.Setup(repositorio => repositorio.ExisteComNomeAsync("Mega Drive", null))
            .ReturnsAsync(false);
        _plataformas.Setup(repositorio => repositorio.InserirAsync(plataforma))
            .ReturnsAsync(42);

        // Act
        var resultado = await _servico.InserirAsync(plataforma);

        // Assert
        Assert.Equal(42, resultado.Id);
        Assert.Equal("Mega Drive", resultado.Nome);
        _plataformas.Verify(repositorio => repositorio.InserirAsync(plataforma), Times.Once);
    }

    [Fact]
    public async Task Alterar_MantemProprioNome_GravaAlteracao()
    {
        // Arrange
        var plataforma = new Plataforma { Id = 7, Nome = "Mega Drive" };
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(7))
            .ReturnsAsync(plataforma);
        _plataformas.Setup(repositorio => repositorio.ExisteComNomeAsync("Mega Drive", 7))
            .ReturnsAsync(false);
        _plataformas.Setup(repositorio => repositorio.AlterarAsync(plataforma))
            .Returns(Task.CompletedTask);

        // Act
        var resultado = await _servico.AlterarAsync(plataforma);

        // Assert
        Assert.Same(plataforma, resultado);
        _plataformas.Verify(repositorio => repositorio.ExisteComNomeAsync("Mega Drive", 7), Times.Once);
        _plataformas.Verify(repositorio => repositorio.AlterarAsync(plataforma), Times.Once);
    }

    [Fact]
    public async Task Excluir_PlataformaComJogos_LancaErroSemExcluir()
    {
        // Arrange
        _plataformas.Setup(repositorio => repositorio.BuscarPorIdAsync(7))
            .ReturnsAsync(new Plataforma { Id = 7, Nome = "Mega Drive" });
        _plataformas.Setup(repositorio => repositorio.PossuiJogosAsync(7))
            .ReturnsAsync(true);

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _servico.ExcluirAsync(7));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_POSSUI_JOGOS, excecao.Erro);
        _plataformas.Verify(repositorio => repositorio.ExcluirAsync(7), Times.Never);
    }
}
