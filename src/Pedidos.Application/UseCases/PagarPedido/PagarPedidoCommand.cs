using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.PagarPedido;

public sealed record PagarPedidoCommand(Guid PedidoId) : IRequest<PedidoResponseDto>;
