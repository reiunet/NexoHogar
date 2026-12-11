using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IClienteRepository
{
    IEnumerable<Cliente> ObtenerTodos();
    Cliente? ObtenerPorId(Guid id);
    void Agregar(Cliente cliente);
    void Eliminar(Cliente cliente); //Soft
}