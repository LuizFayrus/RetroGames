using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Filters;
using RetroGames.WebApi.Middlewares;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("A connection string 'ConnectionStrings:Default' não foi encontrada. Verifique o arquivo .env.");
}

builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers(options => options.Filters.Add<FluentValidationFilter>());
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var request = context.HttpContext.Request;
        if (context.ModelState.Any(campo => campo.Key.StartsWith('$')))
        {
            return new BadRequestObjectResult(
                RespostaValidacaoApiModelFactory.CriarErroSemCampos(
                    ResponseCodes.MODEL_STATE_INVALIDO,
                    ResponseCodes.MENSAGEM_MODEL_STATE_INVALIDO));
        }

        var corpoAusente =
            (HttpMethods.IsPost(request.Method) || HttpMethods.IsPut(request.Method)) &&
            (request.ContentLength is 0 ||
             context.ModelState.TryGetValue("request", out var errosRequest) &&
             errosRequest.Errors.Any(erro =>
                 erro.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase)));

        if (corpoAusente)
        {
            return new BadRequestObjectResult(
                RespostaValidacaoApiModelFactory.CriarErroSemCampos(
                    ResponseCodes.MODEL_NULL,
                    ResponseCodes.MENSAGEM_MODEL_NULL));
        }

        var erros = context.ModelState
            .SelectMany(campo => campo.Value?.Errors.Select(erro =>
                (campo.Key, string.IsNullOrWhiteSpace(erro.ErrorMessage)
                    ? erro.Exception?.Message ?? "Valor inválido."
                    : erro.ErrorMessage)) ?? []);

        return new BadRequestObjectResult(RespostaValidacaoApiModelFactory.Criar(erros));
    };
});
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.MapControllers();

app.Run();