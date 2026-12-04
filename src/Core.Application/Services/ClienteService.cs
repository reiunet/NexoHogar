using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public IEnumerable<Cliente> ObtenerTodos()
    {
        return _clienteRepository.ObtenerTodos();
    }

    public Cliente? ObtenerPorId(Guid id)
    {
        return _clienteRepository.ObtenerPorId(id);
    }

    public void Agregar(Cliente cliente)
    {
        _clienteRepository.Agregar(cliente);
    }
}