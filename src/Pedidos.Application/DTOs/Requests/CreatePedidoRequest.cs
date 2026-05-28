namespace Pedidos.Application.DTOs.Requests;

public sealed class CreatePedidoRequest
{
    public string ClienteNome { get; set; } = string.Empty;
    public List<CreateItemPedidoRequest> Itens { get; set; } = [];
}
