using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogoController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    [HttpGet]
    public async Task<ActionResult<RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>>> Listar(
        [FromQuery] ListarJogoRequestApiModel request)
    {
        var jogos = await _jogoService.ListarAsync(
            generoId: request.IdGenero,
            plataformaId: request.IdPlataforma,
            nome: request.Busca);

        var pagina = jogos.ParaPagina(request.Pagina, request.TamanhoPagina);

        var response = new RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>
        {
            Data = pagina,
            ResponseCode = ResponseCodes.SUCESSO
        };

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> ListarPorId(int id)
    {
        var detalhe = await _jogoService.BuscarPorIdAsync(id);

        var response = new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
        {
            Data = detalhe.ParaDetalhe(),
            ResponseCode = ResponseCodes.SUCESSO
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Inserir(
        InserirJogoRequestApiModel request)
    {
        var criado = await _jogoService.InserirAsync(request.ParaModel(), request.IdsGeneros);
        var resposta = new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = criado.ParaDetalhe()
        };

        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Jogo.Id }, resposta);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>>> Alterar(
        int id,
        AlterarJogoRequestApiModel request)
    {
        var alterado = await _jogoService.AlterarAsync(request.ParaModel(id), request.IdsGeneros);
        var resposta = new RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = alterado.ParaDetalhe()
        };

        return Ok(resposta);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RetroGamesResponseApiModel<object>>> Excluir(int id)
    {
        await _jogoService.DesativarAsync(id);

        return Ok(new RetroGamesResponseApiModel<object>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = null
        });
    }
}