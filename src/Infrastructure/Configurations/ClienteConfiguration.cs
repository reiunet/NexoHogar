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
    }
}