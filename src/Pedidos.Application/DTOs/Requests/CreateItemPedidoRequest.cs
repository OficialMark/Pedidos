namespace Pedidos.Application.DTOs.Requests;

public sealed class CreateItemPedidoRequest
{
    public string ProdutoNome { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}
