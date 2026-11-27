using Moq;
using RetroGames.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

public class GeneroServiceTests
{
    [Fact]
    public async Task Listar_Sempre_RetornaGenerosDoRepositorio()
    {
        // Arrange
        var generos = new[] { new Genero { Id = 1, Nome = "RPG" } };
        var repositorioGeneros = new Mock<IGeneroRepository>();
        repositorioGeneros.Setup(repositorio => repositorio.ListarAsync())
            .ReturnsAsync(generos);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.SetupGet(repositorio => repositorio.Genero).Returns(repositorioGeneros.Object);
        var servico = new GeneroService(repositorio.Object);

        // Act
        var resultado = await servico.ListarAsync();

        // Assert
        Assert.Same(generos, resultado);
        repositorioGeneros.Verify(servico => servico.ListarAsync(), Times.Once);
    }
}
