using MediatR;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Domain.Enums;

namespace Pedidos.Application.UseCases.ListPedidos;

public sealed record ListPedidosQuery(PedidoStatus? Status, int Page = 1, int PageSize = 10) : IRequest<PagedResultDto<PedidoResponseDto>>;
