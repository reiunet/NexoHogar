using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class ContratoRepository : IContratoRepository
{
    private readonly NexoHogarDbContext _context;

    public ContratoRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Contrato> ObtenerTodos()
    {
        // Lectura optimizada sin tracking
        return _context.Contratos.AsNoTracking().ToList();
    }

    public Contrato? ObtenerPorId(Guid id)
    {
        return _context.Contratos.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(Contrato contrato)
    {
        _context.Contratos.Add(contrato);
        _context.SaveChanges();
    }

    public void Eliminar(Contrato contrato)
    {
        // Borrado lógico
        contrato.IsDeleted = true;
        contrato.DeletedAt = DateTime.UtcNow;
        _context.Contratos.Update(contrato);
        _context.SaveChanges();
    }
}