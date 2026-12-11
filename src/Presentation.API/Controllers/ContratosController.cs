using Microsoft.AspNetCore.Mvc;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratosController : ControllerBase
{
    private readonly IContratoRepository _repository;

    public ContratosController(IContratoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_repository.ObtenerTodos());

    [HttpPost]
    public IActionResult Post([FromBody] Contrato contrato)
    {
        _repository.Agregar(contrato);
        return Ok(new { mensaje = "Contrato agregado", id = contrato.Id });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var contrato = _repository.ObtenerPorId(id);
        if (contrato == null) throw new KeyNotFoundException("Contrato no encontrado.");
        _repository.Eliminar(contrato);
        return Ok(new { mensaje = "Contrato eliminado lógicamente." });
    }
}