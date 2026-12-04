using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IClienteRepository
{
    IEnumerable<Cliente> ObtenerTodos();
    void Agregar(Cliente cliente);
}