using Moq;
using RetroGames.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class CondicaoJogoServiceTests
{
    [Fact]
    public async Task Listar_Sempre_RetornaCondicoesDoRepositorio()
    {
        // Arrange
        var condicoes = new[] { new CondicaoJogo { Id = 1, Descricao = "Novo" } };
        var repositorioCondicoes = new Mock<ICondicaoJogoRepository>();
        repositorioCondicoes.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync(condicoes);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.SetupGet(repositorio => repositorio.CondicaoJogo).Returns(repositorioCondicoes.Object);
        var servico = new CondicaoJogoService(repositorio.Object);

        // Act
        var resultado = await servico.ListarAsync();

        // Assert
        Assert.Same(condicoes, resultado);
        repositorioCondicoes.Verify(servico => servico.ListarAsync(), Times.Once);
    }
}
