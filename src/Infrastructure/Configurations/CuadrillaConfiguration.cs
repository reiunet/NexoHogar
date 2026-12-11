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
        builder.HasData(
            new Cuadrilla
            {
                Id = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                Codigo = "CUA-001",
                Responsable = "Luis Alberto Gómez",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cuadrilla
            {
                Id = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                Codigo = "CUA-002",
                Responsable = "Pedro José Castillo",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cuadrilla
            {
                Id = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                Codigo = "CUA-003",
                Responsable = "Andrés Felipe Morales",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}
