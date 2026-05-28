using Pedidos.Domain.Entities;

namespace Pedidos.Application.Interfaces;

public interface IItemPedidoRepository
{
    Task<ItemPedido?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ItemPedido>> ListAllAsync(CancellationToken cancellationToken);
}
