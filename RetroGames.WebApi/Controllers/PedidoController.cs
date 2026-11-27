using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Model.Constantes;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Authorize(Roles = PerfilNomes.Cliente)]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpPost]
    public async Task<ActionResult<RetroGamesResponseApiModel<MeusPedidosResponseApiModel>>> Finalizar(
        FinalizarPedidoRequestApiModel request)
    {
        var itens = request.Itens.Select(item => new ItemPedidoSolicitadoServiceModel
        {
            IdJogo = item.IdJogo,
            Quantidade = item.Quantidade
        });
        var pedido = await _pedidoService.FinalizarAsync(itens);

        return StatusCode(StatusCodes.Status201Created, new RetroGamesResponseApiModel<MeusPedidosResponseApiModel>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = ParaResponse(pedido)
        });
    }

    [HttpGet("meus")]
    public async Task<ActionResult<RetroGamesResponseApiModel<List<MeusPedidosResponseApiModel>>>> Meus()
    {
        var pedidos = await _pedidoService.ListarMeusAsync();
        return Ok(new RetroGamesResponseApiModel<List<MeusPedidosResponseApiModel>>
        {
            ResponseCode = ResponseCodes.SUCESSO,
            Data = pedidos.Select(ParaResponse).ToList()
        });
    }

    private static MeusPedidosResponseApiModel ParaResponse(PedidoDetalheServiceModel pedido)
    {
        return new MeusPedidosResponseApiModel
        {
            Id = pedido.Pedido.Id,
            DataPedido = DateTime.SpecifyKind(pedido.Pedido.DataPedido, DateTimeKind.Utc),
            Total = pedido.Pedido.Total,
            Situacao = pedido.Situacao,
            Itens = pedido.Itens.Select(item => new ItemPedidoResponseApiModel
            {
                IdJogo = item.IdJogo,
                NomeJogo = item.NomeJogo,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            }).ToList()
        };
    }
}
