using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Core.Application.Services;

public class KpiService
{
    private readonly IContratoRepository _contratoRepo;
    private readonly ICuadrillaRepository _cuadrillaRepo;
    private readonly IOrdenServicioRepository _ordenRepo;
    private readonly IConsumoOrdenRepository _consumoRepo;

    public KpiService(
        IContratoRepository contratoRepo,
        ICuadrillaRepository cuadrillaRepo,
        IOrdenServicioRepository ordenRepo,
        IConsumoOrdenRepository consumoRepo)
    {
        _contratoRepo = contratoRepo;
        _cuadrillaRepo = cuadrillaRepo;
        _ordenRepo = ordenRepo;
        _consumoRepo = consumoRepo;
    }

    // KPI Contratos próximos a vencer (< 30 días)
    public int ContratosProximosAVencer()
    {
        var hoy = DateTime.UtcNow;
        return _contratoRepo.ObtenerTodos()
            .Count(c => c.FechaFin >= hoy && c.FechaFin <= hoy.AddDays(30));
    }

    // KPI Ocupación de cuadrillas (asignadas / disponibles)
    public double OcupacionCuadrillas()
    {
        var cuadrillas = _cuadrillaRepo.ObtenerTodos().ToList();
        if (cuadrillas.Count == 0) return 0;

        var ordenesActivas = _ordenRepo.ObtenerTodos()
            .Where(o => o.Estado == "Asignada" || o.Estado == "En ejecución")
            .Select(o => o.CuadrillaId)
            .Distinct()
            .Count(id => id.HasValue);

        return (double)ordenesActivas / cuadrillas.Count * 100;
    }

    // KPI Costo de materiales por orden vs Presupuesto del Contrato
    public IEnumerable<object> CostoMaterialesPorOrden()
    {
        var ordenes = _ordenRepo.ObtenerTodos().ToList();
        var contratos = _contratoRepo.ObtenerTodos().ToDictionary(c => c.Id);

        return ordenes.Select(o =>
        {
            var costo = _consumoRepo.ObtenerPorOrden(o.Id).Sum(c => c.Subtotal);
            var presupuesto = contratos.ContainsKey(o.ContratoId) ? contratos[o.ContratoId].BudgetAmount : 0;
            return new
            {
                Orden = o.NumeroOrden,
                CostoMateriales = costo,
                Presupuesto = presupuesto,
                ExcedePresupuesto = costo > presupuesto
            };
        });
    }

    // KPI Cumplimiento de órdenes (finalizadas / total)
    public double CumplimientoOrdenes()
    {
        var ordenes = _ordenRepo.ObtenerTodos().ToList();
        if (ordenes.Count == 0) return 0;

        var finalizadas = ordenes.Count(o => o.Estado == "Finalizada");
        return (double)finalizadas / ordenes.Count * 100;
    }
}