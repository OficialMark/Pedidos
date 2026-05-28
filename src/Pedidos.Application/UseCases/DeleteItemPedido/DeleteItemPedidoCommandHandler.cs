using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Application.UseCases.DeleteItemPedido;

public sealed class DeleteItemPedidoCommandHandler : IRequestHandler<DeleteItemPedidoCommand>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ILogger<DeleteItemPedidoCommandHandler> _logger;

    public DeleteItemPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        ILogger<DeleteItemPedidoCommandHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteItemPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByItemIdAsync(request.ItemId, cancellationToken);
        if (pedido is null)
        {
            throw new NotFoundException($"Item {request.ItemId} nao encontrado.");
        }

        try
        {
            pedido.RemoverItem(request.ItemId);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Falha ao remover item {ItemId}.", request.ItemId);
            throw;
        }

        _pedidoRepository.Update(pedido);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Item {ItemId} removido do pedido {PedidoId} e valor recalculado.", request.ItemId, pedido.Id);
    }
}
