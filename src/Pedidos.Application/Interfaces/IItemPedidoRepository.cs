using Pedidos.Domain.Entities;

namespace Pedidos.Application.Interfaces;

public interface IItemPedidoRepository
{
    Task AddAsync(ItemPedido itemPedido, CancellationToken cancellationToken);
    Task<ItemPedido?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ItemPedido>> ListAllAsync(CancellationToken cancellationToken);
    void Update(ItemPedido itemPedido);
    void Remove(ItemPedido itemPedido);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
