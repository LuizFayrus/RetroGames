namespace RetroGames.Model.Constantes;

public static class PerfilNomes
{
    public const string Administrador = "Administrador";
    public const string Cliente = "Cliente";

    public static string Obter(int idPerfil)
    {
        return idPerfil switch
        {
            PerfilIds.Administrador => Administrador,
            PerfilIds.Cliente => Cliente,
            _ => throw new InvalidOperationException("O usuário possui um perfil não reconhecido.")
        };
    }
}
