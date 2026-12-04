using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class TecnicoConfiguration : IEntityTypeConfiguration<Tecnico>
{
    public void Configure(EntityTypeBuilder<Tecnico> builder)
    {
        builder.ToTable("Tecnicos");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Codigo).IsRequired().HasMaxLength(20);
        builder.HasIndex(t => t.Codigo).IsUnique();
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(150);
        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}