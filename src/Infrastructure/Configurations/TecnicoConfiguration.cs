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

        builder.HasData(
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000001"),
                Codigo = "TEC-001",
                Nombre = "Luis Alberto Gómez",
                Especialidad = "Climatización",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000002"),
                Codigo = "TEC-002",
                Nombre = "Pedro José Castillo",
                Especialidad = "Plomería",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000003"),
                Codigo = "TEC-003",
                Nombre = "Andrés Felipe Morales",
                Especialidad = "Electricidad",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000004"),
                Codigo = "TEC-004",
                Nombre = "Miguel Ángel Rojas",
                Especialidad = "Mantenimiento general",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}