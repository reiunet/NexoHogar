using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Services;

public class ClienteService : IClienteRepository
{
    private static readonly List<Cliente> _clientes = new();

    public IEnumerable<Cliente> ObtenerTodos() => _clientes.Where(c => !c.IsDeleted); // Filtro lógico

    public Cliente? ObtenerPorId(Guid id) => _clientes.FirstOrDefault(c => c.Id == id && !c.IsDeleted);

    public void Agregar(Cliente cliente) => _clientes.Add(cliente);

    public void Eliminar(Cliente cliente) //Soft
    {
        cliente.IsDeleted = true;
        cliente.DeletedAt = DateTime.UtcNow;
    }
}