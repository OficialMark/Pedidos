using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.UseCases.CreateItemPedido;

public sealed class CreateItemPedidoCommandHandler : IRequestHandler<CreateItemPedidoCommand, ItemPedidoResponseDto>
{
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateItemPedidoCommandHandler> _logger;

    public CreateItemPedidoCommandHandler(
        IItemPedidoRepository itemPedidoRepository,
        IMapper mapper,
        ILogger<CreateItemPedidoCommandHandler> logger)
    {
        _itemPedidoRepository = itemPedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ItemPedidoResponseDto> Handle(CreateItemPedidoCommand request, CancellationToken cancellationToken)
    {
        var item = new ItemPedido(request.ProdutoNome, request.Quantidade, request.PrecoUnitario);

        await _itemPedidoRepository.AddAsync(item, cancellationToken);
        await _itemPedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} criado sem associacao a pedido.", item.Id);

        return _mapper.Map<ItemPedidoResponseDto>(item);
    }
}
