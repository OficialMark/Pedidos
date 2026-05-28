using Pedidos.Domain.Exceptions;

namespace Pedidos.Domain.Entities;

public class ItemPedido
{
    private const int ProdutoNomeMaxLength = 120;

    public Guid Id { get; private set; }
    public Guid? PedidoId { get; private set; }
    public string ProdutoNome { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;

    private ItemPedido()
    {
    }

    public ItemPedido(string produtoNome, int quantidade, decimal precoUnitario)
    {
        Id = Guid.NewGuid();
        DefinirDados(produtoNome, quantidade, precoUnitario);
    }

    public void Atualizar(string produtoNome, int quantidade, decimal precoUnitario)
    {
        DefinirDados(produtoNome, quantidade, precoUnitario);
    }

    public void DefinirPedidoId(Guid pedidoId)
    {
        if (pedidoId == Guid.Empty)
        {
            throw new DomainException("PedidoId invalido.");
        }

        PedidoId = pedidoId;
    }

    public void RemoverAssociacaoPedido()
    {
        PedidoId = null;
    }

    private void DefinirDados(string produtoNome, int quantidade, decimal precoUnitario)
    {
        if (string.IsNullOrWhiteSpace(produtoNome))
        {
            throw new DomainException("ProdutoNome e obrigatorio.");
        }

        if (produtoNome.Trim().Length > ProdutoNomeMaxLength)
        {
            throw new DomainException($"ProdutoNome deve ter no maximo {ProdutoNomeMaxLength} caracteres.");
        }

        if (quantidade <= 0)
        {
            throw new DomainException("Quantidade deve ser maior que zero.");
        }

        if (precoUnitario <= 0)
        {
            throw new DomainException("PrecoUnitario deve ser maior que zero.");
        }

        ProdutoNome = produtoNome.Trim();
        Quantidade = quantidade;
        PrecoUnitario = decimal.Round(precoUnitario, 2, MidpointRounding.AwayFromZero);
    }
}
