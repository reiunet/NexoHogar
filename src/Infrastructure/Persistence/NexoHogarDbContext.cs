using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;

namespace Infrastructure.Persistence;

public class NexoHogarDbContext : DbContext
{
    public NexoHogarDbContext(DbContextOptions<NexoHogarDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Contrato> Contratos { get; set; }
    public DbSet<Tecnico> Tecnicos { get; set; }
    public DbSet<Cuadrilla> Cuadrillas { get; set; }
    public DbSet<OrdenServicio> OrdenesServicio { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuraciones
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NexoHogarDbContext).Assembly);
    }
}