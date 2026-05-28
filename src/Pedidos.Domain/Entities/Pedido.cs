using Pedidos.Domain.Enums;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Domain.Entities;

public class Pedido
{
    private const int ClienteNomeMaxLength = 120;
    private readonly List<ItemPedido> _itens = [];

    public Guid Id { get; private set; }
    public string ClienteNome { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }
    public PedidoStatus Status { get; private set; }
    public decimal ValorTotal { get; private set; }
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    private Pedido()
    {
    }

    private Pedido(string clienteNome, IEnumerable<ItemPedido> itens)
    {
        Id = Guid.NewGuid();
        DefinirClienteNome(clienteNome);
        DataCriacao = DateTime.UtcNow;
        Status = PedidoStatus.Novo;
        DefinirItens(itens);
    }

    public static Pedido Criar(string clienteNome, IEnumerable<ItemPedido> itens)
    {
        return new Pedido(clienteNome, itens);
    }

    public void Cancelar()
    {
        if (Status == PedidoStatus.Pago)
        {
            throw new DomainException("Pedido pago nao pode ser cancelado.");
        }

        if (Status == PedidoStatus.Cancelado)
        {
            throw new DomainException("Pedido ja foi cancelado.");
        }

        Status = PedidoStatus.Cancelado;
    }

    public void MarcarComoPago()
    {
        if (Status == PedidoStatus.Pago)
        {
            throw new DomainException("Pedido ja esta pago.");
        }

        if (Status == PedidoStatus.Cancelado)
        {
            throw new DomainException("Pedido cancelado nao pode ser pago.");
        }

        Status = PedidoStatus.Pago;
    }

    public void AdicionarItem(string produtoNome, int quantidade, decimal precoUnitario)
    {
        var item = new ItemPedido(produtoNome, quantidade, precoUnitario);
        item.DefinirPedidoId(Id);
        _itens.Add(item);

        RecalcularValorTotal();
    }

    public void AtualizarItem(Guid itemId, string produtoNome, int quantidade, decimal precoUnitario)
    {
        var item = ObterItem(itemId);
        item.Atualizar(produtoNome, quantidade, precoUnitario);

        RecalcularValorTotal();
    }

    public void RemoverItem(Guid itemId)
    {
        if (_itens.Count == 1)
        {
            throw new DomainException("Pedido deve possuir ao menos um item.");
        }

        var item = ObterItem(itemId);
        _itens.Remove(item);

        RecalcularValorTotal();
    }

    public void RecalcularValorTotal()
    {
        ValorTotal = _itens.Sum(item => item.Subtotal);
    }

    private void DefinirClienteNome(string clienteNome)
    {
        if (string.IsNullOrWhiteSpace(clienteNome))
        {
            throw new DomainException("ClienteNome e obrigatorio.");
        }

        if (clienteNome.Trim().Length > ClienteNomeMaxLength)
        {
            throw new DomainException($"ClienteNome deve ter no maximo {ClienteNomeMaxLength} caracteres.");
        }

        ClienteNome = clienteNome.Trim();
    }

    private void DefinirItens(IEnumerable<ItemPedido> itens)
    {
        if (itens is null)
        {
            throw new DomainException("Itens e obrigatorio.");
        }

        var itensLista = itens.ToList();
        if (itensLista.Count == 0)
        {
            throw new DomainException("Pedido deve possuir ao menos um item.");
        }

        _itens.Clear();
        foreach (var item in itensLista)
        {
            item.DefinirPedidoId(Id);
            _itens.Add(item);
        }

        RecalcularValorTotal();
    }

    private ItemPedido ObterItem(Guid itemId)
    {
        if (itemId == Guid.Empty)
        {
            throw new DomainException("ItemId invalido.");
        }

        return _itens.FirstOrDefault(item => item.Id == itemId)
            ?? throw new DomainException($"Item {itemId} nao encontrado no pedido.");
    }
}
