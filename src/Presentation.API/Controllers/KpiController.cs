
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Services;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class KpiController : ControllerBase
{
    private readonly KpiService _kpiService;

    public KpiController(KpiService kpiService)
    {
        _kpiService = kpiService;
    }

    // Admin y Employee pueden consultar contratos por vencer.
    [HttpGet("contratos-por-vencer")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult ContratosPorVencer()
    {
        return Ok(new
        {
            total = _kpiService.ContratosProximosAVencer()
        });
    }

    // Admin y Employee pueden consultar ocupación.
    [HttpGet("ocupacion-cuadrillas")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult OcupacionCuadrillas()
    {
        return Ok(new
        {
            porcentaje = _kpiService.OcupacionCuadrillas()
        });
    }

    // Admin y Employee pueden consultar costos.
    [HttpGet("costo-materiales")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult CostoMateriales()
    {
        return Ok(_kpiService.CostoMaterialesPorOrden());
    }

    // Admin y Employee pueden consultar cumplimiento.
    [HttpGet("cumplimiento-ordenes")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult CumplimientoOrdenes()
    {
        return Ok(new
        {
            porcentaje = _kpiService.CumplimientoOrdenes()
        });
    }
}
