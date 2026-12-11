using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class HerramientaConfiguration : IEntityTypeConfiguration<Herramienta>
{
    public void Configure(EntityTypeBuilder<Herramienta> builder)
    {
        builder.ToTable("Herramientas");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Codigo).IsRequired().HasMaxLength(20);
        builder.HasIndex(h => h.Codigo).IsUnique();
        builder.Property(h => h.Nombre).IsRequired().HasMaxLength(150);
        builder.HasQueryFilter(h => !h.IsDeleted);
    }
}