using Core.Application.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public class OrdenServicioValidator
{
    private readonly IContratoRepository _contratoRepo;
    private readonly IOrdenServicioRepository _ordenRepo;
    private readonly IMaterialRepository _materialRepo;

    public OrdenServicioValidator(
        IContratoRepository contratoRepo,
        IOrdenServicioRepository ordenRepo,
        IMaterialRepository materialRepo)
    {
        _contratoRepo = contratoRepo;
        _ordenRepo = ordenRepo;
        _materialRepo = materialRepo;
    }

    // Contrato vigente
    public void ValidarContratoVigente(Guid contratoId)
    {
        var contrato = _contratoRepo.ObtenerPorId(contratoId);
        if (contrato == null)
            throw new KeyNotFoundException("Contrato no encontrado.");

        if (contrato.FechaFin < DateTime.UtcNow)
            throw new ContratoVencidoException("El contrato está vencido y no puede generar órdenes.");
    }

    // Solapamiento de horarios por cuadrilla
    public void ValidarSolapamiento(Guid? cuadrillaId, DateTime inicio, DateTime fin)
    {
        if (cuadrillaId == null) return;

        var existeSolapamiento = _ordenRepo.ObtenerTodos()
            .Any(o => o.CuadrillaId == cuadrillaId
                      && o.Estado != "Finalizada"
                      && o.Estado != "Cancelada"
                      && inicio < o.FechaFinProgramada
                      && fin > o.FechaInicioProgramada);

        if (existeSolapamiento)
            throw new ConflictException("La cuadrilla ya tiene una orden en ese rango de fechas.");
    }

    // Stock suficiente
    public void ValidarStock(Guid materialId, int cantidadSolicitada)
    {
        var material = _materialRepo.ObtenerPorId(materialId);
        if (material == null)
            throw new KeyNotFoundException("Material no encontrado.");

        if (material.Stock < cantidadSolicitada)
            throw new StockInsuficienteException($"Stock insuficiente. Disponible: {material.Stock}, Solicitado: {cantidadSolicitada}.");
    }
}