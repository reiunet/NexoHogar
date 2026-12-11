using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IContratoRepository
{
    IEnumerable<Contrato> ObtenerTodos();
    Contrato? ObtenerPorId(Guid id);
    void Agregar(Contrato contrato);
    void Eliminar(Contrato contrato);
}