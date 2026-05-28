using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.UpdateItemPedido;

public sealed record UpdateItemPedidoCommand(
    Guid ItemId,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario) : IRequest<ItemPedidoResponseDto>;
