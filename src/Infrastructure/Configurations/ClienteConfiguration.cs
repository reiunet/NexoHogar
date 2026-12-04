using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain.Entities;

namespace Infrastructure.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Identificacion).IsRequired().HasMaxLength(20);
        builder.HasIndex(c => c.Identificacion).IsUnique();
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
        
        // Soft Delete global
        builder.HasQueryFilter(c => !c.IsDeleted);
        builder.HasData(
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000001"),
                Identificacion = "V-18456789",
                Nombre = "Carlos Eduardo Ramírez",
                Direccion = "Av. España, Barrio Obrero, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000002"),
                Identificacion = "V-21345678",
                Nombre = "María Fernanda Pérez",
                Direccion = "Pueblo Nuevo, Calle 14, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000003"),
                Identificacion = "J-40123456-7",
                Nombre = "Inversiones Los Andes C.A.",
                Direccion = "Zona Industrial de Paramillo, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000004"),
                Identificacion = "J-29876543-2",
                Nombre = "Residencias El Mirador C.A.",
                Direccion = "Av. 19 de Abril, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000005"),
                Identificacion = "V-16789432",
                Nombre = "José Antonio Hernández",
                Direccion = "Urbanización Mérida, La Concordia, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}