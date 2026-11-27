using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Filters;

public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var erros = new List<(string Campo, string Mensagem)>();

        foreach (var argumento in context.ActionArguments.Values)
        {
            if (argumento is null)
            {
                context.Result = new BadRequestObjectResult(
                    RespostaValidacaoApiModelFactory.CriarErroSemCampos(
                        ResponseCodes.MODEL_NULL,
                        ResponseCodes.MENSAGEM_MODEL_NULL));
                return;
            }

            var tipoValidator = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            if (context.HttpContext.RequestServices.GetService(tipoValidator) is not IValidator validator)
                continue;

            var contextoValidacao = new ValidationContext<object>(argumento);
            var resultado = await validator.ValidateAsync(contextoValidacao, context.HttpContext.RequestAborted);
            erros.AddRange(resultado.Errors.Select(erro => (erro.PropertyName, erro.ErrorMessage)));
        }

        if (erros.Count > 0)
        {
            context.Result = new BadRequestObjectResult(RespostaValidacaoApiModelFactory.Criar(erros));
            return;
        }

        await next();
    }
}
