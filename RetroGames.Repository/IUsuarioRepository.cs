using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<bool> ExisteAdministradorAsync();
    Task InserirAsync(Usuario usuario);
}
