using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Configurations;

public sealed class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.PedidoId)
            .IsRequired(false);

        builder.Property(item => item.ProdutoNome)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(item => item.Quantidade)
            .IsRequired();

        builder.Property(item => item.PrecoUnitario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.ToTable(tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_ItensPedido_Quantidade_Positive", "Quantidade > 0");
            tableBuilder.HasCheckConstraint("CK_ItensPedido_PrecoUnitario_Positive", "PrecoUnitario > 0");
        });
    }
}
