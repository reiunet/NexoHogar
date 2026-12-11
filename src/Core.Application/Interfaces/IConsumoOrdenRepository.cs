using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IConsumoOrdenRepository
{
    IEnumerable<ConsumoOrden> ObtenerTodos();
    IEnumerable<ConsumoOrden> ObtenerPorOrden(Guid ordenId);
    void Agregar(ConsumoOrden consumo);
    void Eliminar(ConsumoOrden consumo);
}