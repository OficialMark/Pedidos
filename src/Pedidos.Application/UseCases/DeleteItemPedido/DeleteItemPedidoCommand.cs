using MediatR;

namespace Pedidos.Application.UseCases.DeleteItemPedido;

public sealed record DeleteItemPedidoCommand(Guid ItemId) : IRequest;
