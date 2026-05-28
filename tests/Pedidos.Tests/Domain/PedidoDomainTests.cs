using Pedidos.Domain.Entities;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Tests.Domain;

[TestFixture]
public sealed class PedidoDomainTests
{
    [Test]
    public void CriarPedido_ComItens_DeveCalcularValorTotalCorretamente()
    {
        var itens = new List<ItemPedido>
        {
            new("Produto A", 2, 10.50m),
            new("Produto B", 1, 25.00m)
        };

        var pedido = Pedido.Criar("Joao Silva", itens);

        Assert.That(pedido.ValorTotal, Is.EqualTo(46.00m));
    }

    [Test]
    public void CriarPedido_SemItens_DeveSerInvalido()
    {
        var exception = Assert.Throws<DomainException>(() => Pedido.Criar("Cliente Teste", []));

        Assert.That(exception!.Message, Is.EqualTo("Pedido deve possuir ao menos um item."));
    }

    [Test]
    public void CriarItem_ComQuantidadeMenorOuIgualAZero_DeveSerInvalido()
    {
        var exception = Assert.Throws<DomainException>(() => new ItemPedido("Produto", 0, 10m));

        Assert.That(exception!.Message, Is.EqualTo("Quantidade deve ser maior que zero."));
    }

    [Test]
    public void CriarItem_ComPrecoUnitarioMenorOuIgualAZero_DeveSerInvalido()
    {
        var exception = Assert.Throws<DomainException>(() => new ItemPedido("Produto", 1, 0m));

        Assert.That(exception!.Message, Is.EqualTo("PrecoUnitario deve ser maior que zero."));
    }

    [Test]
    public void CancelarPedido_ComStatusPago_NaoDeveSerPermitido()
    {
        var pedido = Pedido.Criar("Cliente Teste", [new ItemPedido("Produto", 1, 20m)]);
        pedido.MarcarComoPago();

        var exception = Assert.Throws<DomainException>(() => pedido.Cancelar());

        Assert.That(exception!.Message, Is.EqualTo("Pedido pago nao pode ser cancelado."));
    }
}
