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
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000006"),
                Identificacion = "V-20567891",
                Nombre = "Ana Lucía Contreras",
                Direccion = "Barrio Obrero, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000007"),
                Identificacion = "J-41234567-8",
                Nombre = "Conjunto Residencial La Colina C.A.",
                Direccion = "La Guayana, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000008"),
                Identificacion = "V-19876543",
                Nombre = "Roberto Enrique Molina",
                Direccion = "Pirineos, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000009"),
                Identificacion = "J-30987654-1",
                Nombre = "Comercializadora Andina C.A.",
                Direccion = "Av. Libertador, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000010"),
                Identificacion = "V-22334455",
                Nombre = "Daniela Sofía Rincón",
                Direccion = "Las Acacias, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000011"),
                Identificacion = "J-40112233-4",
                Nombre = "Edificio Torre Centro C.A.",
                Direccion = "Centro, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000012"),
                Identificacion = "V-17654321",
                Nombre = "Francisco Javier Méndez",
                Direccion = "La Concordia, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000013"),
                Identificacion = "J-39887766-5",
                Nombre = "Residencias Parque Real C.A.",
                Direccion = "Pueblo Nuevo, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000014"),
                Identificacion = "V-21445566",
                Nombre = "Gabriela Alejandra Suárez",
                Direccion = "Barrio Sucre, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000015"),
                Identificacion = "J-41556677-8",
                Nombre = "Servicios Médicos del Táchira C.A.",
                Direccion = "Av. 19 de Abril, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000016"),
                Identificacion = "V-18991234",
                Nombre = "Manuel Antonio Paredes",
                Direccion = "Pirineos II, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000017"),
                Identificacion = "J-40223344-5",
                Nombre = "Condominio Los Naranjos C.A.",
                Direccion = "La Guayana, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000018"),
                Identificacion = "V-23112233",
                Nombre = "Valentina Carolina Duarte",
                Direccion = "Paramillo, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000019"),
                Identificacion = "J-38776655-2",
                Nombre = "Panadería La Estación C.A.",
                Direccion = "Centro, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new Cliente
            {
                Id = Guid.Parse("a1000001-0000-4000-8000-000000000020"),
                Identificacion = "V-20119988",
                Nombre = "Andrés Felipe Cáceres",
                Direccion = "Urbanización Mérida, San Cristóbal, Táchira",
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        );
    }
}
