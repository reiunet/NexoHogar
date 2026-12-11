using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface ICuadrillaRepository
{
    IEnumerable<Cuadrilla> ObtenerTodos();
    Cuadrilla? ObtenerPorId(Guid id);
    void Agregar(Cuadrilla cuadrilla);
    void Eliminar(Cuadrilla cuadrilla);
}