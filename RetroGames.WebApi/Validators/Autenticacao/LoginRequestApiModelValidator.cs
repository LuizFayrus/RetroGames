using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Autenticacao;

public class LoginRequestApiModelValidator : AbstractValidator<LoginRequestApiModel>
{
    public LoginRequestApiModelValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(request => request.Senha)
            .NotEmpty()
            .MaximumLength(256);
    }
}
