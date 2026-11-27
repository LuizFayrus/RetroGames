using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Jogo;

public class AlterarJogoRequestValidator : AbstractValidator<AlterarJogoRequestApiModel>
{
    public AlterarJogoRequestValidator()
    {
        RuleFor(request => request.Nome)
            .Cascade(CascadeMode.Stop)
            .Must(nome => !string.IsNullOrWhiteSpace(nome)).WithMessage("Informe o nome.")
            .MaximumLength(150).WithMessage("O nome deve ter no máximo 150 caracteres.");
        RuleFor(request => request.Descricao)
            .MaximumLength(1000).WithMessage("A descrição deve ter no máximo 1000 caracteres.");
        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
        RuleFor(request => request.Preco)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .Must(preco => decimal.Round(preco, 2) == preco)
            .WithMessage("O preço deve ter no máximo duas casas decimais.");
        RuleFor(request => request.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
        RuleFor(request => request.IdPlataforma)
            .GreaterThan(0).WithMessage("Informe uma plataforma válida.");
        RuleFor(request => request.IdCondicaoJogo)
            .GreaterThan(0).WithMessage("Informe uma condição válida.");
        RuleFor(request => request.IdsGeneros)
            .Cascade(CascadeMode.Stop)
            .Must(ids => ids is { Count: > 0 })
            .WithMessage("Informe ao menos um gênero.")
            .Must(ids => ids!.All(id => id > 0))
            .WithMessage("Os ids dos gêneros devem ser positivos.");
    }
}
