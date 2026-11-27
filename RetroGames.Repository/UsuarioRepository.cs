using MySqlConnector;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public class UsuarioRepository : RepositoryBase, IUsuarioRepository
{
    public UsuarioRepository(RepositoryConfig config) : base(config) { }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT co_seq_usuario, co_perfil, no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro
            FROM tb_usuario
            WHERE ds_email = @email;");
        AdicionarParametro(comando, "@email", email);

        using var leitor = await comando.ExecuteReaderAsync();
        if (!await leitor.ReadAsync())
            return null;

        return MapearUsuario(leitor);
    }

    public async Task<bool> ExisteAdministradorAsync()
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            SELECT COUNT(1)
            FROM tb_usuario
            WHERE co_perfil = @idPerfil;");
        AdicionarParametro(comando, "@idPerfil", PerfilIds.Administrador);

        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt64(resultado) > 0;
    }

    public async Task<int> InserirAsync(Usuario usuario)
    {
        using var conexao = await AbrirConexaoAsync();
        using var comando = CriarComando(conexao, @"
            INSERT INTO tb_usuario (co_perfil, no_usuario, ds_email, ds_senha_hash, st_ativo)
            VALUES (@idPerfil, @nome, @email, @senhaHash, @ativo);
            SELECT LAST_INSERT_ID();");
        AdicionarParametro(comando, "@idPerfil", usuario.IdPerfil);
        AdicionarParametro(comando, "@nome", usuario.Nome);
        AdicionarParametro(comando, "@email", usuario.Email);
        AdicionarParametro(comando, "@senhaHash", usuario.SenhaHash);
        AdicionarParametro(comando, "@ativo", usuario.Ativo);

        try
        {
            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new RegistroDuplicadoException("Já existe um usuário cadastrado com este e-mail.", ex);
        }
    }

    private static Usuario MapearUsuario(MySqlDataReader leitor)
    {
        return new Usuario
        {
            Id = leitor.GetInt32("co_seq_usuario"),
            IdPerfil = leitor.GetInt32("co_perfil"),
            Nome = leitor.GetString("no_usuario"),
            Email = leitor.GetString("ds_email"),
            SenhaHash = leitor.GetString("ds_senha_hash"),
            Ativo = leitor.GetBoolean("st_ativo"),
            DataCadastro = leitor.GetDateTime("dt_cadastro")
        };
    }
}
