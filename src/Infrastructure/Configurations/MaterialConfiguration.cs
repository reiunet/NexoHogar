using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materiales");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Codigo).IsRequired().HasMaxLength(20);
        builder.HasIndex(m => m.Codigo).IsUnique();
        builder.Property(m => m.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(m => m.PrecioUnitario).HasPrecision(18, 2);
        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}