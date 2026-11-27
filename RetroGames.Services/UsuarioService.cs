using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IRepositorySet _repositorio;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(
        IRepositorySet repositorio,
        IPasswordHasher<Usuario> passwordHasher,
        ILogger<UsuarioService> logger)
    {
        _repositorio = repositorio;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var usuario = await _repositorio.Usuario.BuscarPorEmailAsync(email.Trim());
        if (usuario is null || !usuario.Ativo)
            return null;

        try
        {
            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
            return resultado == PasswordVerificationResult.Failed ? null : usuario;
        }
        catch (FormatException exception)
        {
            _logger.LogWarning(exception, "Um usuário possui um hash de senha inválido.");
            return null;
        }
    }

    public async Task<Usuario> CadastrarClienteAsync(string nome, string email, string senha)
    {
        var emailNormalizado = email.Trim();
        var usuarioExistente = await _repositorio.Usuario.BuscarPorEmailAsync(emailNormalizado);
        if (usuarioExistente is not null)
            throw new BusinessRuleException(BusinessErrors.EMAIL_JA_CADASTRADO);

        var cliente = new Usuario
        {
            IdPerfil = PerfilIds.Cliente,
            Nome = nome.Trim(),
            Email = emailNormalizado,
            Ativo = true
        };
        cliente.SenhaHash = _passwordHasher.HashPassword(cliente, senha);

        try
        {
            cliente.Id = await _repositorio.Usuario.InserirAsync(cliente);
            return cliente;
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(BusinessErrors.EMAIL_JA_CADASTRADO);
        }
    }

    public async Task GarantirAdministradorInicialAsync(string? email, string? senha)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            throw new InvalidOperationException(
                "Configure AdminInicial__Email e AdminInicial__Senha no arquivo .env antes de iniciar a API.");
        }

        if (email.Trim().Length > 150 || senha.Length > 256)
            throw new InvalidOperationException("O e-mail ou a senha do administrador inicial excede o limite permitido.");

        if (await _repositorio.Usuario.ExisteAdministradorAsync())
            return;

        var emailNormalizado = email.Trim();
        if (await _repositorio.Usuario.BuscarPorEmailAsync(emailNormalizado) is not null)
        {
            throw new InvalidOperationException(
                "O e-mail configurado para o administrador inicial já pertence a outro perfil.");
        }

        var administrador = new Usuario
        {
            IdPerfil = PerfilIds.Administrador,
            Nome = "Administrador",
            Email = emailNormalizado,
            Ativo = true
        };
        administrador.SenhaHash = _passwordHasher.HashPassword(administrador, senha);

        try
        {
            await _repositorio.Usuario.InserirAsync(administrador);
        }
        catch (RegistroDuplicadoException exception)
        {
            if (await _repositorio.Usuario.ExisteAdministradorAsync())
                return;

            throw new InvalidOperationException(
                "Não foi possível criar o administrador inicial porque o e-mail já está cadastrado.",
                exception);
        }
    }
}
