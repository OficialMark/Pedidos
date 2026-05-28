using Pedidos.Domain.Enums;

namespace Pedidos.Application.DTOs.Responses;

public sealed class PedidoResponseDto
{
    public Guid Id { get; init; }
    public string ClienteNome { get; init; } = string.Empty;
    public DateTime DataCriacao { get; init; }
    public PedidoStatus Status { get; init; }
    public decimal ValorTotal { get; init; }
    public IReadOnlyCollection<ItemPedidoResponseDto> Itens { get; init; } = [];
}
