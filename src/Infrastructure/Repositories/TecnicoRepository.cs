using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class TecnicoRepository : ITecnicoRepository
{
    private readonly NexoHogarDbContext _context;

    public TecnicoRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Tecnico> ObtenerTodos()
    {
        return _context.Tecnicos.AsNoTracking().ToList();
    }

    public Tecnico? ObtenerPorId(Guid id)
    {
        return _context.Tecnicos.AsNoTracking().FirstOrDefault(t => t.Id == id);
    }

    public void Agregar(Tecnico tecnico)
    {
        _context.Tecnicos.Add(tecnico);
        _context.SaveChanges();
    }

    public void Eliminar(Tecnico tecnico)
    {
        tecnico.IsDeleted = true;
        tecnico.DeletedAt = DateTime.UtcNow;
        _context.Tecnicos.Update(tecnico);
        _context.SaveChanges();
    }
}