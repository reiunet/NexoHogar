using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class OrdenServicioConfiguration : IEntityTypeConfiguration<OrdenServicio>
{
    public void Configure(EntityTypeBuilder<OrdenServicio> builder)
    {
        builder.ToTable("OrdenesServicio");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.NumeroOrden).IsRequired().HasMaxLength(50);
        builder.HasIndex(o => o.NumeroOrden).IsUnique();

        // Relación con Contrato (Restrict para no borrar contratos con órdenes)
        builder.HasOne(o => o.Contrato)
               .WithMany()
               .HasForeignKey(o => o.ContratoId)
               .OnDelete(DeleteBehavior.Restrict);

        // Relación con Cuadrilla (SetNull porque la cuadrilla puede no estar asignada aún)
        builder.HasOne(o => o.Cuadrilla)
               .WithMany()
               .HasForeignKey(o => o.CuadrillaId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(o => !o.IsDeleted);
    }
}