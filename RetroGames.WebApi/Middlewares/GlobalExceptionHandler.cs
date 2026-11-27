using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is BusinessRuleException businessException)
        {
            httpContext.Response.StatusCode = (int)businessException.Erro.Status;

            var respostaNegocio = new RetroGamesResponseApiModel<object>
            {
                Data = null,
                ResponseCode = businessException.Erro.Codigo,
                ErrorMessage = businessException.Erro.Mensagem
            };

            await httpContext.Response.WriteAsJsonAsync(respostaNegocio, cancellationToken);
            return true;
        }

        _logger.LogError(exception, "Erro interno inesperado ao processar a requisição.");

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var respostaErro = new RetroGamesResponseApiModel<object>
        {
            Data = null,
            ResponseCode = ResponseCodes.ERRO,
            ErrorMessage = "Ocorreu um erro interno inesperado. Tente novamente mais tarde."
        };

        await httpContext.Response.WriteAsJsonAsync(respostaErro, cancellationToken);
        return true;
    }
}