using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class MaterialRepository : IMaterialRepository
{
    private readonly NexoHogarDbContext _context;

    public MaterialRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Material> ObtenerTodos()
    {
        return _context.Materiales.AsNoTracking().ToList();
    }

    public Material? ObtenerPorId(Guid id)
    {
        return _context.Materiales.AsNoTracking().FirstOrDefault(m => m.Id == id);
    }

    public void Agregar(Material material)
    {
        _context.Materiales.Add(material);
        _context.SaveChanges();
    }

    public void Actualizar(Material material)
    {
    _context.Materiales.Update(material);
    _context.SaveChanges();
    }
    public void Eliminar(Material material)
    {
        material.IsDeleted = true;
        material.DeletedAt = DateTime.UtcNow;
        _context.Materiales.Update(material);
        _context.SaveChanges();
    }
}