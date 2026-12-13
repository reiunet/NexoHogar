using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IMaterialRepository
{
    IEnumerable<Material> ObtenerTodos();
    Material? ObtenerPorId(Guid id);
    void Agregar(Material material);
    void Actualizar(Material material);
    void Eliminar(Material material);
}