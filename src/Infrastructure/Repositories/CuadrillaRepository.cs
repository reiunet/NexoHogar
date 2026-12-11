using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class CuadrillaRepository : ICuadrillaRepository
{
    private readonly NexoHogarDbContext _context;

    public CuadrillaRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Cuadrilla> ObtenerTodos()
    {
        return _context.Cuadrillas.AsNoTracking().ToList();
    }

    public Cuadrilla? ObtenerPorId(Guid id)
    {
        return _context.Cuadrillas.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(Cuadrilla cuadrilla)
    {
        _context.Cuadrillas.Add(cuadrilla);
        _context.SaveChanges();
    }

    public void Eliminar(Cuadrilla cuadrilla)
    {
        cuadrilla.IsDeleted = true;
        cuadrilla.DeletedAt = DateTime.UtcNow;
        _context.Cuadrillas.Update(cuadrilla);
        _context.SaveChanges();
    }
}