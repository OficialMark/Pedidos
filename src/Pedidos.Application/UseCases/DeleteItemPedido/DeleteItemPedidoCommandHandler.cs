using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Application.UseCases.DeleteItemPedido;

public sealed class DeleteItemPedidoCommandHandler : IRequestHandler<DeleteItemPedidoCommand>
{
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly ILogger<DeleteItemPedidoCommandHandler> _logger;

    public DeleteItemPedidoCommandHandler(
        IItemPedidoRepository itemPedidoRepository,
        ILogger<DeleteItemPedidoCommandHandler> logger)
    {
        _itemPedidoRepository = itemPedidoRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteItemPedidoCommand request, CancellationToken cancellationToken)
    {
        var item = await _itemPedidoRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (item is null)
        {
            throw new NotFoundException($"Item {request.ItemId} nao encontrado.");
        }

        if (item.PedidoId.HasValue)
        {
            _logger.LogWarning("Tentativa de exclusao invalida do item {ItemId} associado ao pedido {PedidoId}.", item.Id, item.PedidoId.Value);
            throw new DomainException("Item associado a pedido nao pode ser removido.");
        }

        _itemPedidoRepository.Remove(item);
        await _itemPedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} removido.", item.Id);
    }
}
