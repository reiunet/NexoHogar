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

        builder.HasOne(o => o.Contrato)
               .WithMany()
               .HasForeignKey(o => o.ContratoId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Cuadrilla)
               .WithMany()
               .HasForeignKey(o => o.CuadrillaId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(o => !o.IsDeleted);

        builder.HasData(
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000001"),
                NumeroOrden = "OS-2026-001",
                FechaInicioProgramada = new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000002"),
                NumeroOrden = "OS-2026-002",
                FechaInicioProgramada = new DateTime(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 5, 16, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000003"),
                NumeroOrden = "OS-2026-003",
                FechaInicioProgramada = new DateTime(2026, 11, 20, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000004"),
                NumeroOrden = "OS-2026-004",
                FechaInicioProgramada = new DateTime(2026, 12, 6, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 6, 16, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000005"),
                NumeroOrden = "OS-2026-005",
                FechaInicioProgramada = new DateTime(2026, 12, 7, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 7, 16, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000006"),
                NumeroOrden = "OS-2026-006",
                FechaInicioProgramada = new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 8, 16, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000007"),
                NumeroOrden = "OS-2026-007",
                FechaInicioProgramada = new DateTime(2026, 12, 9, 8, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 9, 16, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}