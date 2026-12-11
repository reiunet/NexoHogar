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
        builder.Property(c => c.BudgetAmount).HasPrecision(18, 2);
        builder.Property(c => c.FechaInicio).IsRequired();
        builder.Property(c => c.FechaFin).IsRequired();
        builder.HasOne(c => c.Cliente).WithMany(cl => cl.Contratos)
               .HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(c => !c.IsDeleted);
        builder.HasData(
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                NumeroContrato = "CONT-2026-001",
                BudgetAmount = 12500.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000001"),
                FechaInicio = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                NumeroContrato = "CONT-2026-002",
                BudgetAmount = 28500.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000003"),
                FechaInicio = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                NumeroContrato = "CONT-2026-003",
                BudgetAmount = 8500.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000004"),
                FechaInicio = new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000004"),
                NumeroContrato = "CONT-2024-004",
                BudgetAmount = 7352.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000004"),
                FechaInicio = new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000005"),
                NumeroContrato = "CONT-2024-005",
                BudgetAmount = 8065.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000005"),
                FechaInicio = new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000006"),
                NumeroContrato = "CONT-2024-006",
                BudgetAmount = 8778.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000006"),
                FechaInicio = new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000007"),
                NumeroContrato = "CONT-2024-007",
                BudgetAmount = 9491.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000007"),
                FechaInicio = new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2024, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000008"),
                NumeroContrato = "CONT-2024-008",
                BudgetAmount = 10204.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000008"),
                FechaInicio = new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000009"),
                NumeroContrato = "CONT-2024-009",
                BudgetAmount = 10917.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000009"),
                FechaInicio = new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000010"),
                NumeroContrato = "CONT-2024-010",
                BudgetAmount = 11630.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000010"),
                FechaInicio = new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000011"),
                NumeroContrato = "CONT-2024-011",
                BudgetAmount = 12343.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000011"),
                FechaInicio = new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000012"),
                NumeroContrato = "CONT-2024-012",
                BudgetAmount = 13056.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000012"),
                FechaInicio = new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000013"),
                NumeroContrato = "CONT-2024-013",
                BudgetAmount = 13769.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000013"),
                FechaInicio = new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2024, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000014"),
                NumeroContrato = "CONT-2024-014",
                BudgetAmount = 14482.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000014"),
                FechaInicio = new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000015"),
                NumeroContrato = "CONT-2024-015",
                BudgetAmount = 15195.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000015"),
                FechaInicio = new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000016"),
                NumeroContrato = "CONT-2025-016",
                BudgetAmount = 15908.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000016"),
                FechaInicio = new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000017"),
                NumeroContrato = "CONT-2025-017",
                BudgetAmount = 16621.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000017"),
                FechaInicio = new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000018"),
                NumeroContrato = "CONT-2025-018",
                BudgetAmount = 17334.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000018"),
                FechaInicio = new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000019"),
                NumeroContrato = "CONT-2025-019",
                BudgetAmount = 18047.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000019"),
                FechaInicio = new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000020"),
                NumeroContrato = "CONT-2025-020",
                BudgetAmount = 18760.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000020"),
                FechaInicio = new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000021"),
                NumeroContrato = "CONT-2025-021",
                BudgetAmount = 19473.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000001"),
                FechaInicio = new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000022"),
                NumeroContrato = "CONT-2025-022",
                BudgetAmount = 20186.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000002"),
                FechaInicio = new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000023"),
                NumeroContrato = "CONT-2025-023",
                BudgetAmount = 20899.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000003"),
                FechaInicio = new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000024"),
                NumeroContrato = "CONT-2025-024",
                BudgetAmount = 21612.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000004"),
                FechaInicio = new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000025"),
                NumeroContrato = "CONT-2025-025",
                BudgetAmount = 22325.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000005"),
                FechaInicio = new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000026"),
                NumeroContrato = "CONT-2025-026",
                BudgetAmount = 23038.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000006"),
                FechaInicio = new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000027"),
                NumeroContrato = "CONT-2025-027",
                BudgetAmount = 23751.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000007"),
                FechaInicio = new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 7, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000028"),
                NumeroContrato = "CONT-2025-028",
                BudgetAmount = 24464.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000008"),
                FechaInicio = new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000029"),
                NumeroContrato = "CONT-2026-029",
                BudgetAmount = 33593.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000009"),
                FechaInicio = new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 11, 15, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000030"),
                NumeroContrato = "CONT-2026-030",
                BudgetAmount = 34510.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000010"),
                FechaInicio = new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000031"),
                NumeroContrato = "CONT-2026-031",
                BudgetAmount = 7427.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000011"),
                FechaInicio = new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 7, 15, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000032"),
                NumeroContrato = "CONT-2026-032",
                BudgetAmount = 8344.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000012"),
                FechaInicio = new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 8, 15, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000033"),
                NumeroContrato = "CONT-2026-033",
                BudgetAmount = 14500.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000007"),
                FechaInicio = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000034"),
                NumeroContrato = "CONT-2025-034",
                BudgetAmount = 9200.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000012"),
                FechaInicio = new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000035"),
                NumeroContrato = "CONT-2026-035",
                BudgetAmount = 19800.00m,
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000015"),
                FechaInicio = new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}
