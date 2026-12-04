using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Services;

public class ClienteService : IClienteRepository
{
    // Dummy DB con lista en memoria
    private static readonly List<Cliente> _clientes = new();

    public IEnumerable<Cliente> ObtenerTodos() => _clientes;

    public void Agregar(Cliente cliente)
    {
        _clientes.Add(cliente);
    }
}