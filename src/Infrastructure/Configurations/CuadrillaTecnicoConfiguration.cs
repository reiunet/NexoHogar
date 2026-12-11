using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class CuadrillaTecnicoConfiguration : IEntityTypeConfiguration<CuadrillaTecnico>
{
    public void Configure(EntityTypeBuilder<CuadrillaTecnico> builder)
    {
        builder.ToTable("CuadrillaTecnicos");
        builder.HasKey(ct => new { ct.CuadrillaId, ct.TecnicoId });

        builder.HasOne(ct => ct.Cuadrilla)
               .WithMany(c => c.Tecnicos)
               .HasForeignKey(ct => ct.CuadrillaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ct => ct.Tecnico)
               .WithMany()
               .HasForeignKey(ct => ct.TecnicoId)
               .OnDelete(DeleteBehavior.Restrict);

        // Filtro global para evitar técnicos huérfanos de cuadrillas borradas
        builder.HasQueryFilter(ct => !ct.Cuadrilla.IsDeleted && !ct.Tecnico.IsDeleted);

        // Seeding para asignar técnicos a cuadrillas
        builder.HasData(
            new CuadrillaTecnico { CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"), TecnicoId = Guid.Parse("c3000001-0000-4000-8000-000000000001") },
            new CuadrillaTecnico { CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000001"), TecnicoId = Guid.Parse("c3000001-0000-4000-8000-000000000002") },
            new CuadrillaTecnico { CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000002"), TecnicoId = Guid.Parse("c3000001-0000-4000-8000-000000000003") },
            new CuadrillaTecnico { CuadrillaId = Guid.Parse("d4000001-0000-4000-8000-000000000003"), TecnicoId = Guid.Parse("c3000001-0000-4000-8000-000000000004") }
        );
    }
}