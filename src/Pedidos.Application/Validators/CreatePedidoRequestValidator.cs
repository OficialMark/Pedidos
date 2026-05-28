using FluentValidation;
using Pedidos.Application.DTOs.Requests;

namespace Pedidos.Application.Validators;

public sealed class CreatePedidoRequestValidator : AbstractValidator<CreatePedidoRequest>
{
    private const int ClienteNomeMaxLength = 120;

    public CreatePedidoRequestValidator()
    {
        RuleFor(x => x.ClienteNome)
            .NotEmpty().WithMessage("ClienteNome é obrigatório.")
            .MaximumLength(ClienteNomeMaxLength).WithMessage($"ClienteNome deve ter no máximo {ClienteNomeMaxLength} caracteres.");

        RuleFor(x => x.Itens)
            .NotNull().WithMessage("Itens é obrigatório.")
            .Must(itens => itens is not null && itens.Count > 0).WithMessage("Itens não pode ser vazio.");

        RuleForEach(x => x.Itens)
            .SetValidator(new CreateItemPedidoRequestValidator());
    }
}
