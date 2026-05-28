using MediatR;
using Pedidos.Application.DTOs.Responses;

namespace Pedidos.Application.UseCases.ListItens;

public sealed record ListItensQuery : IRequest<IReadOnlyCollection<ItemPedidoResponseDto>>;
