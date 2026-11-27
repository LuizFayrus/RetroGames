using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Filters;

public class ValidarAntiforgeryFilter : IAsyncAuthorizationFilter
{
    private readonly IAntiforgery _antiforgery;

    public ValidarAntiforgeryFilter(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var metodo = context.HttpContext.Request.Method;
        if (HttpMethods.IsGet(metodo) ||
            HttpMethods.IsHead(metodo) ||
            HttpMethods.IsOptions(metodo) ||
            HttpMethods.IsTrace(metodo))
        {
            return;
        }

        try
        {
            await _antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            context.Result = new BadRequestObjectResult(new RetroGamesResponseApiModel<object>
            {
                ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO,
                ErrorMessage = "A validação de segurança da requisição falhou. Atualize a página e tente novamente."
            });
        }
    }
}
