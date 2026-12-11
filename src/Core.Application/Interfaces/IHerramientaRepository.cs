using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IHerramientaRepository
{
    IEnumerable<Herramienta> ObtenerTodos();
    Herramienta? ObtenerPorId(Guid id);
    void Agregar(Herramienta herramienta);
    void Actualizar(Herramienta herramienta);
    void Eliminar(Herramienta herramienta);
}