using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;

namespace Pedidos.Application.UseCases.UpdateItemPedido;

public sealed class UpdateItemPedidoCommandHandler : IRequestHandler<UpdateItemPedidoCommand, ItemPedidoResponseDto>
{
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateItemPedidoCommandHandler> _logger;

    public UpdateItemPedidoCommandHandler(
        IItemPedidoRepository itemPedidoRepository,
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<UpdateItemPedidoCommandHandler> logger)
    {
        _itemPedidoRepository = itemPedidoRepository;
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ItemPedidoResponseDto> Handle(UpdateItemPedidoCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemPedidoRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (item is null)
        {
            throw new NotFoundException($"Item {request.ItemId} nao encontrado.");
        }

        item.Atualizar(request.ProdutoNome, request.Quantidade, request.PrecoUnitario);
        _itemPedidoRepository.Update(item);

        if (item.PedidoId.HasValue)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(item.PedidoId.Value, cancellationToken);
            if (pedido is not null)
            {
                pedido.RecalcularValorTotal();
                _pedidoRepository.Update(pedido);
                _logger.LogInformation("Item {ItemId} atualizado e pedido {PedidoId} recalculado.", item.Id, pedido.Id);
            }
        }
        else
        {
            _logger.LogInformation("Item {ItemId} atualizado sem pedido associado.", item.Id);
        }

        await _itemPedidoRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ItemPedidoResponseDto>(item);
    }
}
