using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class ConsumoOrdenRepository : IConsumoOrdenRepository
{
    private readonly NexoHogarDbContext _context;

    public ConsumoOrdenRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<ConsumoOrden> ObtenerTodos()
    {
        return _context.ConsumosOrden.AsNoTracking().ToList();
    }

    public IEnumerable<ConsumoOrden> ObtenerPorOrden(Guid ordenId)
    {
        return _context.ConsumosOrden
            .AsNoTracking()
            .Where(c => c.OrdenServicioId == ordenId)
            .ToList();
    }

    public void Agregar(ConsumoOrden consumo)
    {
        _context.ConsumosOrden.Add(consumo);
        _context.SaveChanges();
    }

    public void Eliminar(ConsumoOrden consumo)
    {
        consumo.IsDeleted = true;
        consumo.DeletedAt = DateTime.UtcNow;
        _context.ConsumosOrden.Update(consumo);
        _context.SaveChanges();
    }
}