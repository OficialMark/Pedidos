using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;

namespace Pedidos.Application.UseCases.ListPedidos;

public sealed class ListPedidosQueryHandler : IRequestHandler<ListPedidosQuery, PagedResultDto<PedidoResponseDto>>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ListPedidosQueryHandler> _logger;

    public ListPedidosQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<ListPedidosQueryHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResultDto<PedidoResponseDto>> Handle(ListPedidosQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Listando pedidos com filtro status={Status}, page={Page}, pageSize={PageSize}.",
            request.Status?.ToString() ?? "Todos",
            request.Page,
            request.PageSize);

        var pedidos = await _pedidoRepository.ListAsync(request.Status, request.Page, request.PageSize, cancellationToken);
        var totalItems = await _pedidoRepository.CountAsync(request.Status, cancellationToken);
        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)request.PageSize);

        return new PagedResultDto<PedidoResponseDto>
        {
            Items = _mapper.Map<IReadOnlyCollection<PedidoResponseDto>>(pedidos),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }
}
