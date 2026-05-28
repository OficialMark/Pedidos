using Microsoft.EntityFrameworkCore;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;
using Pedidos.Infrastructure.Persistence;

namespace Pedidos.Infrastructure.Repositories;

public sealed class ItemPedidoRepository : IItemPedidoRepository
{
    private readonly PedidosDbContext _context;

    public ItemPedidoRepository(PedidosDbContext context)
    {
        _context = context;
    }

    public async Task<ItemPedido?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.ItensPedido
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == itemId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ItemPedido>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _context.ItensPedido
            .AsNoTracking()
            .OrderBy(item => item.ProdutoNome)
            .ThenBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

}
