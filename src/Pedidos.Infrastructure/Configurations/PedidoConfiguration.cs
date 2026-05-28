using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pedidos.Domain.Entities;

namespace Pedidos.Infrastructure.Configurations;

public sealed class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.ClienteNome)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(pedido => pedido.DataCriacao)
            .IsRequired();

        builder.Property(pedido => pedido.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(pedido => pedido.ValorTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasMany(pedido => pedido.Itens)
            .WithOne()
            .HasForeignKey(item => item.PedidoId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(pedido => pedido.Itens)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
