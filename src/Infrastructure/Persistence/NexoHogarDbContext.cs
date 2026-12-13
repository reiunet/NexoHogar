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
    
    // Nuevos DbSets
    public DbSet<Material> Materiales { get; set; }
    public DbSet<Herramienta> Herramientas { get; set; }
    public DbSet<ConsumoOrden> ConsumosOrden { get; set; }
    public DbSet<CuadrillaTecnico> CuadrillaTecnicos { get; set; }


    //fase de seguridad - fase 3

    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NexoHogarDbContext).Assembly);
    }
}