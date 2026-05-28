using Pedidos.Domain.Entities;
using Pedidos.Domain.Enums;

namespace Pedidos.Application.Interfaces;

public interface IPedidoRepository
{
    Task AddAsync(Pedido pedido, CancellationToken cancellationToken);
    Task<Pedido?> GetByIdAsync(Guid pedidoId, CancellationToken cancellationToken);
    Task<Pedido?> GetByItemIdAsync(Guid itemId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Pedido>> ListAsync(PedidoStatus? status, int page, int pageSize, CancellationToken cancellationToken);
    Task<int> CountAsync(PedidoStatus? status, CancellationToken cancellationToken);
    void Update(Pedido pedido);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
