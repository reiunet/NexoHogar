using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class HerramientaRepository : IHerramientaRepository
{
    private readonly NexoHogarDbContext _context;

    public HerramientaRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Herramienta> ObtenerTodos()
    {
        return _context.Herramientas.AsNoTracking().ToList();
    }

    public Herramienta? ObtenerPorId(Guid id)
    {
        return _context.Herramientas.AsNoTracking().FirstOrDefault(h => h.Id == id);
    }

    public void Agregar(Herramienta herramienta)
    {
        _context.Herramientas.Add(herramienta);
        _context.SaveChanges();
    }

    public void Actualizar(Herramienta herramienta)
   {
    _context.Herramientas.Update(herramienta);
    _context.SaveChanges();
   }


    public void Eliminar(Herramienta herramienta)
    {
        herramienta.IsDeleted = true;
        herramienta.DeletedAt = DateTime.UtcNow;
        _context.Herramientas.Update(herramienta);
        _context.SaveChanges();
    }
}