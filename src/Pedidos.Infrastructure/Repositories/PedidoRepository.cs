using Microsoft.EntityFrameworkCore;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enums;
using Pedidos.Infrastructure.Persistence;

namespace Pedidos.Infrastructure.Repositories;

public sealed class PedidoRepository : IPedidoRepository
{
    private readonly PedidosDbContext _context;

    public PedidoRepository(PedidosDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        await _context.Pedidos.AddAsync(pedido, cancellationToken);
    }

    public async Task<Pedido?> GetByIdAsync(Guid pedidoId, CancellationToken cancellationToken)
    {
        return await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido => pedido.Id == pedidoId, cancellationToken);
    }

    public async Task<Pedido?> GetByItemIdAsync(Guid itemId, CancellationToken cancellationToken)
    {
        return await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido => pedido.Itens.Any(item => item.Id == itemId), cancellationToken);
    }

    public async Task<IReadOnlyCollection<Pedido>> ListAsync(PedidoStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.Itens)
            .OrderByDescending(pedido => pedido.DataCriacao)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(pedido => pedido.Status == status.Value);
        }

        var skip = (page - 1) * pageSize;
        return await query.Skip(skip).Take(pageSize).ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(PedidoStatus? status, CancellationToken cancellationToken)
    {
        var query = _context.Pedidos.AsNoTracking().AsQueryable();
        if (status.HasValue)
        {
            query = query.Where(pedido => pedido.Status == status.Value);
        }

        return await query.CountAsync(cancellationToken);
    }

    public void Update(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
