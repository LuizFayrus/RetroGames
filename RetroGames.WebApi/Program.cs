using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Services;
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
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "retrogames.sessao";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return contexto.Response.WriteAsJsonAsync(new RetroGamesResponseApiModel<object>
            {
                ResponseCode = ResponseCodes.NAO_AUTENTICADO,
                ErrorMessage = ResponseCodes.MENSAGEM_NAO_AUTENTICADO
            });
        };
        options.Events.OnRedirectToAccessDenied = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return contexto.Response.WriteAsJsonAsync(new RetroGamesResponseApiModel<object>
            {
                ResponseCode = ResponseCodes.ACESSO_NEGADO,
                ErrorMessage = ResponseCodes.MENSAGEM_ACESSO_NEGADO
            });
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PoliticasAutorizacao.Administrador, politica =>
        politica.RequireRole(PerfilNomes.Administrador));
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "retrogames.csrf";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationFilter>();
    options.Filters.AddService<ValidarAntiforgeryFilter>();
});
builder.Services.AddScoped<ValidarAntiforgeryFilter>();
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

await using (var escopo = app.Services.CreateAsyncScope())
{
    var usuarioService = escopo.ServiceProvider.GetRequiredService<IUsuarioService>();
    await usuarioService.GarantirAdministradorInicialAsync(
        builder.Configuration["AdminInicial:Email"],
        builder.Configuration["AdminInicial:Senha"]);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "RetroGames API v1");
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();