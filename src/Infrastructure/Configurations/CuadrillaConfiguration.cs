using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class CuadrillaConfiguration : IEntityTypeConfiguration<Cuadrilla>
{
    public void Configure(EntityTypeBuilder<Cuadrilla> builder)
    {
        builder.ToTable("Cuadrillas");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Codigo).IsRequired().HasMaxLength(20);
        builder.HasIndex(c => c.Codigo).IsUnique();
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}