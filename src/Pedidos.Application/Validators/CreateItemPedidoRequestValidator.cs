using FluentValidation;
using Pedidos.Application.DTOs.Requests;

namespace Pedidos.Application.Validators;

public sealed class CreateItemPedidoRequestValidator : AbstractValidator<CreateItemPedidoRequest>
{
    private const int ProdutoNomeMaxLength = 120;

    public CreateItemPedidoRequestValidator()
    {
        RuleFor(x => x.ProdutoNome)
            .NotEmpty().WithMessage("ProdutoNome é obrigatório.")
            .MaximumLength(ProdutoNomeMaxLength).WithMessage($"ProdutoNome deve ter no máximo {ProdutoNomeMaxLength} caracteres.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");

        RuleFor(x => x.PrecoUnitario)
            .GreaterThan(0).WithMessage("PrecoUnitario deve ser maior que zero.");
    }
}
