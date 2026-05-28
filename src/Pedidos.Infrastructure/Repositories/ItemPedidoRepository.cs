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

    public async Task AddAsync(ItemPedido itemPedido, CancellationToken cancellationToken)
    {
        await _context.ItensPedido.AddAsync(itemPedido, cancellationToken);
    }

    public async Task<ItemPedido?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.ItensPedido.FirstOrDefaultAsync(item => item.Id == itemId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ItemPedido>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _context.ItensPedido
            .AsNoTracking()
            .OrderBy(item => item.ProdutoNome)
            .ThenBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }

    public void Update(ItemPedido itemPedido)
    {
        _context.ItensPedido.Update(itemPedido);
    }

    public void Remove(ItemPedido itemPedido)
    {
        _context.ItensPedido.Remove(itemPedido);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
