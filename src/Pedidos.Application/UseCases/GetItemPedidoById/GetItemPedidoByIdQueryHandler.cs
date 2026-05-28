using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;

namespace Pedidos.Application.UseCases.GetItemPedidoById;

public sealed class GetItemPedidoByIdQueryHandler : IRequestHandler<GetItemPedidoByIdQuery, ItemPedidoResponseDto>
{
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetItemPedidoByIdQueryHandler> _logger;

    public GetItemPedidoByIdQueryHandler(
        IItemPedidoRepository itemPedidoRepository,
        IMapper mapper,
        ILogger<GetItemPedidoByIdQueryHandler> logger)
    {
        _itemPedidoRepository = itemPedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ItemPedidoResponseDto> Handle(GetItemPedidoByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _itemPedidoRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (item is null)
        {
            _logger.LogWarning("Item {ItemId} nao encontrado.", request.ItemId);
            throw new NotFoundException($"Item {request.ItemId} nao encontrado.");
        }

        return _mapper.Map<ItemPedidoResponseDto>(item);
    }
}
