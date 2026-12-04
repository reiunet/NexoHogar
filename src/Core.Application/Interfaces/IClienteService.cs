using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IClienteService
{
    IEnumerable<Cliente> ObtenerTodos();

    Cliente? ObtenerPorId(Guid id);

    void Agregar(Cliente cliente);
}