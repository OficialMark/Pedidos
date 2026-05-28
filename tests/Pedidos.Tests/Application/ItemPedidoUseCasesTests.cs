using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Pedidos.Application.Interfaces;
using Pedidos.Application.Mappings;
using Pedidos.Application.UseCases.DeleteItemPedido;
using Pedidos.Application.UseCases.ListItens;
using Pedidos.Application.UseCases.PagarPedido;
using Pedidos.Application.UseCases.UpdateItemPedido;
using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;
using Pedidos.Domain.Enums;

namespace Pedidos.Tests.Application;

[TestFixture]
public sealed class ItemPedidoUseCasesTests
{
    [Test]
    public async Task UpdateItemPedido_DeveRecalcularValorTotalDoPedidoAssociado()
    {
        var pedido = Pedido.Criar("Cliente A", [new ItemPedido("Produto", 1, 10m)]);
        var item = pedido.Itens.Single();

        var pedidoRepo = new FakePedidoRepository([pedido]);
        var mapper = BuildMapper();

        var handler = new UpdateItemPedidoCommandHandler(
            pedidoRepo,
            mapper,
            NullLogger<UpdateItemPedidoCommandHandler>.Instance);

        var response = await handler.Handle(
            new UpdateItemPedidoCommand(item.Id, "Produto Atualizado", 2, 10m),
            CancellationToken.None);

        Assert.That(response.Quantidade, Is.EqualTo(2));
        Assert.That(response.ProdutoNome, Is.EqualTo("Produto Atualizado"));
        Assert.That(pedido.ValorTotal, Is.EqualTo(20m));
    }

    [Test]
    public async Task DeleteItemPedido_DeveRemoverDoPedidoERecalcularValorTotal()
    {
        var pedido = Pedido.Criar(
            "Cliente A",
            [new ItemPedido("Produto A", 1, 10m), new ItemPedido("Produto B", 2, 5m)]);

        var itemParaRemover = pedido.Itens.Last();

        var handler = new DeleteItemPedidoCommandHandler(
            new FakePedidoRepository([pedido]),
            NullLogger<DeleteItemPedidoCommandHandler>.Instance);

        await handler.Handle(new DeleteItemPedidoCommand(itemParaRemover.Id), CancellationToken.None);

        Assert.That(pedido.Itens.Count, Is.EqualTo(1));
        Assert.That(pedido.ValorTotal, Is.EqualTo(10m));
    }

    [Test]
    public void DeleteItemPedido_UltimoItem_DeveLancarErroDeDominio()
    {
        var pedido = Pedido.Criar("Cliente A", [new ItemPedido("Produto A", 1, 10m)]);

        var handler = new DeleteItemPedidoCommandHandler(
            new FakePedidoRepository([pedido]),
            NullLogger<DeleteItemPedidoCommandHandler>.Instance);

        Assert.ThrowsAsync<DomainException>(async () =>
            await handler.Handle(new DeleteItemPedidoCommand(pedido.Itens.Single().Id), CancellationToken.None));
    }

    [Test]
    public async Task PagarPedido_DeveAlterarStatusParaPago()
    {
        var pedido = Pedido.Criar("Cliente A", [new ItemPedido("Produto A", 1, 10m)]);

        var handler = new PagarPedidoCommandHandler(
            new FakePedidoRepository([pedido]),
            BuildMapper(),
            NullLogger<PagarPedidoCommandHandler>.Instance);

        var response = await handler.Handle(new PagarPedidoCommand(pedido.Id), CancellationToken.None);

        Assert.That(response.Status, Is.EqualTo(PedidoStatus.Pago));
    }

    [Test]
    public async Task ListItens_DeveRetornarTodosOsItens()
    {
        var pedidoA = Pedido.Criar("Cliente A", [new ItemPedido("Item A", 1, 10m)]);
        var pedidoB = Pedido.Criar("Cliente B", [new ItemPedido("Item B", 2, 5m)]);
        var itens = pedidoA.Itens.Concat(pedidoB.Itens).ToList();

        var handler = new ListItensQueryHandler(
            new FakeItemPedidoRepository(itens),
            BuildMapper(),
            NullLogger<ListItensQueryHandler>.Instance);

        var response = await handler.Handle(new ListItensQuery(), CancellationToken.None);

        Assert.That(response.Count, Is.EqualTo(2));
    }

    private static IMapper BuildMapper()
    {
        var mapperConfig = new MapperConfiguration(
            cfg => cfg.AddProfile<PedidoMappingProfile>(),
            NullLoggerFactory.Instance);

        return mapperConfig.CreateMapper();
    }

    private sealed class FakeItemPedidoRepository : IItemPedidoRepository
    {
        private readonly List<ItemPedido> _itens;

        public FakeItemPedidoRepository(IEnumerable<ItemPedido> itens)
        {
            _itens = itens.ToList();
        }

        public Task<ItemPedido?> GetByIdAsync(Guid itemId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_itens.FirstOrDefault(item => item.Id == itemId));
        }

        public Task<IReadOnlyCollection<ItemPedido>> ListAllAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<ItemPedido>>(_itens);
        }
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
