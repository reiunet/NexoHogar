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

        // NUEVAS FECHAS PARA EL KPI 9.1
        builder.Property(c => c.FechaInicio).IsRequired();
        builder.Property(c => c.FechaFin).IsRequired();

        builder.HasOne(c => c.Cliente)
               .WithMany(cl => cl.Contratos)
               .HasForeignKey(c => c.ClienteId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(c => !c.IsDeleted);

        builder.HasData(
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000001"),
                NumeroContrato = "CONT-2026-001",
                BudgetAmount = 12500.00m,
                FechaInicio = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000001"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000002"),
                NumeroContrato = "CONT-2026-002",
                BudgetAmount = 28500.00m,
                FechaInicio = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc), // Próximo a vencer
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000003"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Contrato
            {
                Id = Guid.Parse("b2000001-0000-4000-8000-000000000003"),
                NumeroContrato = "CONT-2026-003",
                BudgetAmount = 8500.00m,
                FechaInicio = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                FechaFin = new DateTime(2027, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                ClienteId = Guid.Parse("a1000001-0000-4000-8000-000000000004"),
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}