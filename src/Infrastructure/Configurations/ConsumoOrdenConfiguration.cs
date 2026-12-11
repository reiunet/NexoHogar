using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class ConsumoOrdenConfiguration : IEntityTypeConfiguration<ConsumoOrden>
{
    public void Configure(EntityTypeBuilder<ConsumoOrden> builder)
    {
        builder.ToTable("ConsumosOrden");
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Subtotal).HasPrecision(18, 2);

        builder.HasOne(c => c.OrdenServicio)
               .WithMany()
               .HasForeignKey(c => c.OrdenServicioId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Material)
               .WithMany(m => m.Consumos)
               .HasForeignKey(c => c.MaterialId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}