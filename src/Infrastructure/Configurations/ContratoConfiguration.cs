using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class ContratoConfiguration : IEntityTypeConfiguration<Contrato>
{
    public void Configure(EntityTypeBuilder<Contrato> builder)
    {
        builder.ToTable("Contratos");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.NumeroContrato).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.NumeroContrato).IsUnique();
        
        // Corrección del profesor: precisión decimal (18,2)
        builder.Property(c => c.BudgetAmount).HasPrecision(18, 2);

        // Relación con Cliente y DeleteBehavior.Restrict
        builder.HasOne(c => c.Cliente)
               .WithMany(cl => cl.Contratos)
               .HasForeignKey(c => c.ClienteId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}