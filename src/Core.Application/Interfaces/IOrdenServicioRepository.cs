using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IOrdenServicioRepository
{
    IEnumerable<OrdenServicio> ObtenerTodos();
    OrdenServicio? ObtenerPorId(Guid id);
    void Agregar(OrdenServicio orden);
    void Eliminar(OrdenServicio orden);
}