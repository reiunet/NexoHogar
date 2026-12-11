using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class OrdenServicioRepository : IOrdenServicioRepository
{
    private readonly NexoHogarDbContext _context;

    public OrdenServicioRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<OrdenServicio> ObtenerTodos()
    {
        return _context.OrdenesServicio.AsNoTracking().ToList();
    }

    public OrdenServicio? ObtenerPorId(Guid id)
    {
        return _context.OrdenesServicio.AsNoTracking().FirstOrDefault(o => o.Id == id);
    }

    public void Agregar(OrdenServicio orden)
    {
        _context.OrdenesServicio.Add(orden);
        _context.SaveChanges();
    }

    public void Eliminar(OrdenServicio orden)
    {
        orden.IsDeleted = true;
        orden.DeletedAt = DateTime.UtcNow;
        _context.OrdenesServicio.Update(orden);
        _context.SaveChanges();
    }
}