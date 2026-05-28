using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.CreateItemPedido;

public sealed record CreateItemPedidoCommand(
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario) : IRequest<ItemPedidoResponseDto>;
