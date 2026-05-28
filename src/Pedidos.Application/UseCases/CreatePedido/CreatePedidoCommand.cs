using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.CreatePedido;

public sealed record CreatePedidoCommand : IRequest<PedidoResponseDto>
{
    public string ClienteNome { get; init; } = string.Empty;
    public List<CreatePedidoItemCommand> Itens { get; init; } = [];
}

public sealed record CreatePedidoItemCommand
{
    public string ProdutoNome { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
}
