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
        builder.HasOne(o => o.Contrato).WithMany().HasForeignKey(o => o.ContratoId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.Cuadrilla).WithMany().HasForeignKey(o => o.CuadrillaId)
               .OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(o => !o.IsDeleted);
        builder.HasData(
            new OrdenServicio
            {
                Id = Guid.Parse("e5000001-0000-4000-8000-000000000001"),
                NumeroOrden = "OS-2026-001",
                FechaInicioProgramada = new DateTime(2026, 12, 10, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 10, 12, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 12, 5, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 5, 16, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 11, 20, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 12, 6, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 6, 16, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 12, 7, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 7, 16, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 12, 8, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 8, 16, 0, 0, 0, DateTimeKind.Utc),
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
                FechaInicioProgramada = new DateTime(2026, 12, 9, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 9, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000008"),
                NumeroOrden = "OS-2026-008",
                FechaInicioProgramada = new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 14, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000009"),
                NumeroOrden = "OS-2026-009",
                FechaInicioProgramada = new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 15, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000010"),
                NumeroOrden = "OS-2026-010",
                FechaInicioProgramada = new DateTime(2024, 5, 11, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 5, 11, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000006"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000011"),
                NumeroOrden = "OS-2026-011",
                FechaInicioProgramada = new DateTime(2024, 6, 2, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 6, 2, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000007"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000012"),
                NumeroOrden = "OS-2026-012",
                FechaInicioProgramada = new DateTime(2024, 8, 26, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 8, 26, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000008"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000013"),
                NumeroOrden = "OS-2026-013",
                FechaInicioProgramada = new DateTime(2025, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 3, 19, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000009"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000014"),
                NumeroOrden = "OS-2026-014",
                FechaInicioProgramada = new DateTime(2025, 2, 9, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 2, 9, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000010"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000015"),
                NumeroOrden = "OS-2026-015",
                FechaInicioProgramada = new DateTime(2024, 11, 24, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 11, 24, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000011"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000016"),
                NumeroOrden = "OS-2026-016",
                FechaInicioProgramada = new DateTime(2024, 3, 28, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 3, 28, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000012"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000017"),
                NumeroOrden = "OS-2026-017",
                FechaInicioProgramada = new DateTime(2024, 5, 10, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 5, 10, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000013"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000018"),
                NumeroOrden = "OS-2026-018",
                FechaInicioProgramada = new DateTime(2024, 8, 2, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 8, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000014"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000019"),
                NumeroOrden = "OS-2026-019",
                FechaInicioProgramada = new DateTime(2025, 2, 3, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 2, 3, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000015"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000020"),
                NumeroOrden = "OS-2026-020",
                FechaInicioProgramada = new DateTime(2026, 1, 17, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 1, 17, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000016"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000021"),
                NumeroOrden = "OS-2026-021",
                FechaInicioProgramada = new DateTime(2026, 4, 11, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 4, 11, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000017"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000022"),
                NumeroOrden = "OS-2026-022",
                FechaInicioProgramada = new DateTime(2025, 2, 13, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 2, 13, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000018"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000023"),
                NumeroOrden = "OS-2026-023",
                FechaInicioProgramada = new DateTime(2025, 4, 16, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 4, 16, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000019"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000024"),
                NumeroOrden = "OS-2026-024",
                FechaInicioProgramada = new DateTime(2025, 7, 10, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 7, 10, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000020"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000025"),
                NumeroOrden = "OS-2026-025",
                FechaInicioProgramada = new DateTime(2025, 12, 22, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 12, 22, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000021"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000026"),
                NumeroOrden = "OS-2026-026",
                FechaInicioProgramada = new DateTime(2025, 12, 25, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 12, 25, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000022"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000027"),
                NumeroOrden = "OS-2026-027",
                FechaInicioProgramada = new DateTime(2026, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 3, 19, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000023"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000028"),
                NumeroOrden = "OS-2026-028",
                FechaInicioProgramada = new DateTime(2025, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 11, 1, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000024"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000029"),
                NumeroOrden = "OS-2026-029",
                FechaInicioProgramada = new DateTime(2025, 3, 24, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 3, 24, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000025"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000030"),
                NumeroOrden = "OS-2026-030",
                FechaInicioProgramada = new DateTime(2025, 6, 16, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 6, 16, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000026"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000031"),
                NumeroOrden = "OS-2026-031",
                FechaInicioProgramada = new DateTime(2025, 11, 8, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 11, 8, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000027"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000032"),
                NumeroOrden = "OS-2026-032",
                FechaInicioProgramada = new DateTime(2025, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 12, 2, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000028"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000033"),
                NumeroOrden = "OS-2026-033",
                FechaInicioProgramada = new DateTime(2024, 12, 25, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 12, 25, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000004"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000034"),
                NumeroOrden = "OS-2026-034",
                FechaInicioProgramada = new DateTime(2025, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 3, 19, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000005"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000035"),
                NumeroOrden = "OS-2026-035",
                FechaInicioProgramada = new DateTime(2024, 11, 1, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 11, 1, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000006"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000036"),
                NumeroOrden = "OS-2026-036",
                FechaInicioProgramada = new DateTime(2024, 3, 24, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 3, 24, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000007"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000037"),
                NumeroOrden = "OS-2026-037",
                FechaInicioProgramada = new DateTime(2024, 6, 16, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 6, 16, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000008"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000038"),
                NumeroOrden = "OS-2026-038",
                FechaInicioProgramada = new DateTime(2024, 11, 8, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 11, 8, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000009"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000039"),
                NumeroOrden = "OS-2026-039",
                FechaInicioProgramada = new DateTime(2024, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 12, 2, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000010"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000040"),
                NumeroOrden = "OS-2026-040",
                FechaInicioProgramada = new DateTime(2025, 2, 24, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 2, 24, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000011"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000041"),
                NumeroOrden = "OS-2026-041",
                FechaInicioProgramada = new DateTime(2024, 9, 19, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 9, 19, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000012"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000042"),
                NumeroOrden = "OS-2026-042",
                FechaInicioProgramada = new DateTime(2024, 8, 12, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 8, 12, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000013"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000043"),
                NumeroOrden = "OS-2026-043",
                FechaInicioProgramada = new DateTime(2024, 5, 24, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 5, 24, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000014"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000044"),
                NumeroOrden = "OS-2026-044",
                FechaInicioProgramada = new DateTime(2024, 9, 26, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2024, 9, 26, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000015"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000045"),
                NumeroOrden = "OS-2026-045",
                FechaInicioProgramada = new DateTime(2025, 11, 9, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 11, 9, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000016"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000046"),
                NumeroOrden = "OS-2026-046",
                FechaInicioProgramada = new DateTime(2026, 2, 1, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 2, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000017"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000047"),
                NumeroOrden = "OS-2026-047",
                FechaInicioProgramada = new DateTime(2025, 8, 6, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 8, 6, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000018"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000048"),
                NumeroOrden = "OS-2026-048",
                FechaInicioProgramada = new DateTime(2025, 7, 19, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 7, 19, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000019"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000049"),
                NumeroOrden = "OS-2026-049",
                FechaInicioProgramada = new DateTime(2025, 10, 12, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 10, 12, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000020"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000050"),
                NumeroOrden = "OS-2026-050",
                FechaInicioProgramada = new DateTime(2025, 8, 13, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2025, 8, 13, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Finalizada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000021"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000051"),
                NumeroOrden = "OS-2026-051",
                FechaInicioProgramada = new DateTime(2026, 12, 11, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 11, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000052"),
                NumeroOrden = "OS-2026-052",
                FechaInicioProgramada = new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000053"),
                NumeroOrden = "OS-2026-053",
                FechaInicioProgramada = new DateTime(2026, 12, 13, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 13, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000029"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000054"),
                NumeroOrden = "OS-2026-054",
                FechaInicioProgramada = new DateTime(2026, 12, 14, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 14, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Asignada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000030"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000055"),
                NumeroOrden = "OS-2026-055",
                FechaInicioProgramada = new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000031"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000056"),
                NumeroOrden = "OS-2026-056",
                FechaInicioProgramada = new DateTime(2026, 12, 16, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 16, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000032"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000057"),
                NumeroOrden = "OS-2026-057",
                FechaInicioProgramada = new DateTime(2026, 12, 17, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 17, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000033"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000058"),
                NumeroOrden = "OS-2026-058",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "En ejecución",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000035"),
                CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000059"),
                NumeroOrden = "OS-2026-059",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000060"),
                NumeroOrden = "OS-2026-060",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000061"),
                NumeroOrden = "OS-2026-061",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 13, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000029"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000062"),
                NumeroOrden = "OS-2026-062",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 14, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000030"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000063"),
                NumeroOrden = "OS-2026-063",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Pendiente",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000031"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000064"),
                NumeroOrden = "OS-2026-064",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 16, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Cancelada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000032"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new OrdenServicio
            {
                Id = Guid.Parse("e5000002-0000-4000-8000-000000000065"),
                NumeroOrden = "OS-2026-065",
                FechaInicioProgramada = new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc),
                FechaFinProgramada = new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc),
                Estado = "Cancelada",
                ContratoId = Guid.Parse("b2000001-0000-4000-8000-000000000033"),
                CuadrillaId = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}
