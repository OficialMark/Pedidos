namespace Pedidos.Application.DTOs.Responses;

public sealed class ItemPedidoResponseDto
{
    public Guid Id { get; init; }
    public Guid? PedidoId { get; init; }
    public string ProdutoNome { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
}
