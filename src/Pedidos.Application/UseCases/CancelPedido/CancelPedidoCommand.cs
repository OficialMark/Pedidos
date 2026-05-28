using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.CancelPedido;

public sealed record CancelPedidoCommand(Guid PedidoId) : IRequest<PedidoResponseDto>;
