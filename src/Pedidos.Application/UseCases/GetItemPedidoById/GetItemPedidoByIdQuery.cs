using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.GetItemPedidoById;

public sealed record GetItemPedidoByIdQuery(Guid ItemId) : IRequest<ItemPedidoResponseDto>;
