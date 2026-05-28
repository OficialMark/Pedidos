using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Pedidos.Application.Interfaces;
using Pedidos.Application.Mappings;
using Pedidos.Application.UseCases.ListPedidos;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Enums;

namespace Pedidos.Tests.Application;

[TestFixture]
public sealed class ListPedidosQueryHandlerTests
{
    [Test]
    public async Task Handle_DeveRespeitarFiltroPorStatus()
    {
        var pedidoNovo = Pedido.Criar("Cliente A", [new ItemPedido("Produto 1", 1, 10m)]);
        var pedidoPago1 = Pedido.Criar("Cliente B", [new ItemPedido("Produto 2", 2, 15m)]);
        pedidoPago1.MarcarComoPago();

        var pedidoPago2 = Pedido.Criar("Cliente C", [new ItemPedido("Produto 3", 3, 5m)]);
        pedidoPago2.MarcarComoPago();

        var repository = new FakePedidoRepository([pedidoNovo, pedidoPago1, pedidoPago2]);
        var mapper = BuildMapper();

        var handler = new ListPedidosQueryHandler(
            repository,
            mapper,
            NullLogger<ListPedidosQueryHandler>.Instance);

        var response = await handler.Handle(new ListPedidosQuery(PedidoStatus.Pago, 1, 10), CancellationToken.None);

        Assert.That(response.Items.Count, Is.EqualTo(2));
        Assert.That(response.Items.All(item => item.Status == PedidoStatus.Pago), Is.True);
        Assert.That(response.TotalItems, Is.EqualTo(2));
        Assert.That(response.TotalPages, Is.EqualTo(1));
    }

    private static IMapper BuildMapper()
    {
        var mapperConfig = new MapperConfiguration(
            cfg => cfg.AddProfile<PedidoMappingProfile>(),
            NullLoggerFactory.Instance);
        return mapperConfig.CreateMapper();
    }

    private sealed class FakePedidoRepository : IPedidoRepository
    {
        private readonly List<Pedido> _pedidos;

        public FakePedidoRepository(IEnumerable<Pedido> pedidos)
        {
            _pedidos = pedidos.ToList();
        }

        public Task AddAsync(Pedido pedido, CancellationToken cancellationToken)
        {
            _pedidos.Add(pedido);
            return Task.CompletedTask;
        }

        public Task<Pedido?> GetByIdAsync(Guid pedidoId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_pedidos.FirstOrDefault(pedido => pedido.Id == pedidoId));
        }

        public Task<Pedido?> GetByItemIdAsync(Guid itemId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_pedidos.FirstOrDefault(pedido => pedido.Itens.Any(item => item.Id == itemId)));
        }

        public Task<IReadOnlyCollection<Pedido>> ListAsync(PedidoStatus? status, int page, int pageSize, CancellationToken cancellationToken)
        {
            var query = _pedidos.AsQueryable();
            if (status.HasValue)
            {
                query = query.Where(pedido => pedido.Status == status.Value);
            }

            var result = query
                .OrderByDescending(pedido => pedido.DataCriacao)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyCollection<Pedido>>(result);
        }

        public Task<int> CountAsync(PedidoStatus? status, CancellationToken cancellationToken)
        {
            var count = status.HasValue
                ? _pedidos.Count(pedido => pedido.Status == status.Value)
                : _pedidos.Count;

            return Task.FromResult(count);
        }

        public void Update(Pedido pedido)
        {
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
