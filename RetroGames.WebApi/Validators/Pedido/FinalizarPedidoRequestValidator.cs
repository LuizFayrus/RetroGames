using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators.Pedido;

public class FinalizarPedidoRequestValidator : AbstractValidator<FinalizarPedidoRequestApiModel>
{
    public FinalizarPedidoRequestValidator()
    {
        RuleFor(request => request.Itens)
            .NotEmpty().WithMessage("O pedido deve conter ao menos um item.");

        RuleForEach(request => request.Itens).ChildRules(item =>
        {
            item.RuleFor(dados => dados.IdJogo)
                .GreaterThan(0).WithMessage("Informe um jogo válido.");
            item.RuleFor(dados => dados.Quantidade)
                .InclusiveBetween(1, 10).WithMessage("A quantidade deve estar entre 1 e 10.");
        });

        RuleFor(request => request.Itens)
            .Must(itens => itens is null ||
                itens.Select(item => item.IdJogo).Distinct().Count() == itens.Count)
            .WithMessage("Cada jogo deve aparecer uma única vez no pedido.");
    }
}
