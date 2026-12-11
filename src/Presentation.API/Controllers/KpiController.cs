using Microsoft.AspNetCore.Mvc;
using Core.Application.Services;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KpiController : ControllerBase
{
    private readonly KpiService _kpiService;

    public KpiController(KpiService kpiService)
    {
        _kpiService = kpiService;
    }

    [HttpGet("contratos-por-vencer")]
    public IActionResult ContratosPorVencer() => Ok(new { total = _kpiService.ContratosProximosAVencer() });

    [HttpGet("ocupacion-cuadrillas")]
    public IActionResult OcupacionCuadrillas() => Ok(new { porcentaje = _kpiService.OcupacionCuadrillas() });

    [HttpGet("costo-materiales")]
    public IActionResult CostoMateriales() => Ok(_kpiService.CostoMaterialesPorOrden());

    [HttpGet("cumplimiento-ordenes")]
    public IActionResult CumplimientoOrdenes() => Ok(new { porcentaje = _kpiService.CumplimientoOrdenes() });
}