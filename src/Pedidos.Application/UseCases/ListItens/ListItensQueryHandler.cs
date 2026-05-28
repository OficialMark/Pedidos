using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;

namespace Pedidos.Application.UseCases.ListItens;

public sealed class ListItensQueryHandler : IRequestHandler<ListItensQuery, IReadOnlyCollection<ItemPedidoResponseDto>>
{
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ListItensQueryHandler> _logger;

    public ListItensQueryHandler(
        IItemPedidoRepository itemPedidoRepository,
        IMapper mapper,
        ILogger<ListItensQueryHandler> logger)
    {
        _itemPedidoRepository = itemPedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<ItemPedidoResponseDto>> Handle(ListItensQuery request, CancellationToken cancellationToken)
    {
        var itens = await _itemPedidoRepository.ListAllAsync(cancellationToken);
        _logger.LogInformation("Listando todos os itens. Quantidade encontrada: {QuantidadeItens}.", itens.Count);
        return _mapper.Map<IReadOnlyCollection<ItemPedidoResponseDto>>(itens);
    }
}
