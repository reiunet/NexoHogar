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
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000005"),
                Codigo = "TEC-005",
                Nombre = "Daniel Enrique Vargas",
                Especialidad = "Electricidad",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000006"),
                Codigo = "TEC-006",
                Nombre = "José Manuel Cárdenas",
                Especialidad = "Plomería",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000007"),
                Codigo = "TEC-007",
                Nombre = "Ricardo Antonio Pérez",
                Especialidad = "Climatización",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000008"),
                Codigo = "TEC-008",
                Nombre = "Samuel David Rangel",
                Especialidad = "Refrigeración",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000009"),
                Codigo = "TEC-009",
                Nombre = "Carlos Andrés Medina",
                Especialidad = "Mantenimiento general",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Tecnico
            {
                Id = Guid.Parse("c3000001-0000-4000-8000-000000000010"),
                Codigo = "TEC-010",
                Nombre = "Javier Alejandro Torres",
                Especialidad = "Electricidad",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}
