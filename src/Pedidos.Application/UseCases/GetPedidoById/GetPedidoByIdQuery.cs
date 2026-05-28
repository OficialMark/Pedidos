using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.GetPedidoById;

public sealed record GetPedidoByIdQuery(Guid PedidoId) : IRequest<PedidoResponseDto>;
