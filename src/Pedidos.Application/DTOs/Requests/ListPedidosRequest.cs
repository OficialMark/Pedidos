namespace Pedidos.Application.DTOs.Requests;

public sealed class ListPedidosRequest
{
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
