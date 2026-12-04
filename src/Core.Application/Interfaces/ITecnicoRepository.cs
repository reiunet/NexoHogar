using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface ITecnicoRepository
{
    IEnumerable<Tecnico> ObtenerTodos();
    Tecnico? ObtenerPorId(Guid id);
    void Agregar(Tecnico tecnico);
    void Eliminar(Tecnico tecnico);
}