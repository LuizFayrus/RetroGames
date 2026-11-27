using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Constantes;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public AutenticacaoController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [AllowAnonymous]
    [HttpGet("csrf")]
    public ActionResult<RetroGamesResponseApiModel<string>> TokenCsrf([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new RetroGamesResponseApiModel<string>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = tokens.RequestToken
        });
    }

    [AllowAnonymous]
    [HttpPost("cadastrar")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>> Cadastrar(
        CadastrarClienteRequestApiModel request)
    {
        var usuario = await _usuarioService.CadastrarClienteAsync(request.Nome, request.Email, request.Senha);
        var perfil = PerfilNomes.Obter(usuario.IdPerfil);
        var identidade = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, perfil)
        ],
        CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade));

        return StatusCode(StatusCodes.Status201Created, CriarResposta(usuario.Id, usuario.Nome, usuario.Email, perfil));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>>> Login(
        LoginRequestApiModel request)
    {
        var usuario = await _usuarioService.AutenticarAsync(request.Email, request.Senha);
        if (usuario is null)
        {
            return Unauthorized(new RetroGamesResponseApiModel<object>
            {
                ResponseCode = ResponseCodes.CREDENCIAIS_INVALIDAS,
                ErrorMessage = ResponseCodes.MENSAGEM_CREDENCIAIS_INVALIDAS
            });
        }

        var perfil = PerfilNomes.Obter(usuario.IdPerfil);
        var identidade = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, perfil)
        ],
        CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade));

        return Ok(CriarResposta(usuario.Id, usuario.Nome, usuario.Email, perfil));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<RetroGamesResponseApiModel<object>>> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new RetroGamesResponseApiModel<object>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = null
        });
    }

    [Authorize]
    [HttpGet("eu")]
    public ActionResult<RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>> Eu()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var idUsuario))
            throw new InvalidOperationException("A sessão autenticada não contém um identificador de usuário válido.");

        var nome = User.FindFirstValue(ClaimTypes.Name);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var perfil = User.FindFirstValue(ClaimTypes.Role);
        if (nome is null || email is null || perfil is null)
            throw new InvalidOperationException("A sessão autenticada não contém os dados de usuário esperados.");

        return Ok(CriarResposta(idUsuario, nome, email, perfil));
    }

    private static RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel> CriarResposta(
        int id,
        string nome,
        string email,
        string perfil)
    {
        return new RetroGamesResponseApiModel<UsuarioAutenticadoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = new UsuarioAutenticadoResponseApiModel
            {
                Id = id,
                Nome = nome,
                Email = email,
                Perfil = perfil
            }
        };
    }
}
