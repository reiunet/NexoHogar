using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly List<Cliente> _clientes = new();

    public IEnumerable<Cliente> ObtenerTodos()
    {
        return _clientes;
    }

    public Cliente? ObtenerPorId(Guid id)
    {
        return _clientes.FirstOrDefault(cliente => cliente.Id == id);
    }

    public void Agregar(Cliente cliente)
    {
        _clientes.Add(cliente);
    }
}