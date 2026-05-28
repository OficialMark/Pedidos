using FluentValidation;
using Pedidos.Application.DTOs.Requests;
using Pedidos.Domain.Enums;

namespace Pedidos.Application.Validators;

public sealed class ListPedidosRequestValidator : AbstractValidator<ListPedidosRequest>
{
    public ListPedidosRequestValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page deve ser maior que zero.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize deve ser maior que zero.")
            .LessThanOrEqualTo(100).WithMessage("PageSize deve ser menor ou igual a 100.");

        RuleFor(x => x.Status)
            .Must(SerStatusValido)
            .WithMessage("Status deve ser um dos valores: Novo, Pago, Cancelado.");
    }

    private static bool SerStatusValido(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return true;
        }

        return Enum.TryParse<PedidoStatus>(status, true, out _);
    }
}
