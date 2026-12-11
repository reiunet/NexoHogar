using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly NexoHogarDbContext _context;

    public ClienteRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Cliente> ObtenerTodos()
    {
        // .AsNoTracking()
        return _context.Clientes
            .AsNoTracking()
            .ToList();
    }

    public Cliente? ObtenerPorId(Guid id)
    {
        return _context.Clientes
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);
    }

    public void Agregar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        _context.SaveChanges();
    }

    public void Eliminar(Cliente cliente)
    {
        // Soft Delete
        cliente.IsDeleted = true;
        cliente.DeletedAt = DateTime.UtcNow;
        _context.Clientes.Update(cliente);
        _context.SaveChanges();
    }
}