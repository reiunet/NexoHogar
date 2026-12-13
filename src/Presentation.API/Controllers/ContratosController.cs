
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContratosController : ControllerBase
{
    private readonly IContratoRepository _repository;

    public ContratosController(IContratoRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar contratos.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Solo Admin puede registrar contratos.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Post([FromBody] Contrato contrato)
    {
        _repository.Agregar(contrato);

        return Ok(new
        {
            mensaje = "Contrato agregado",
            id = contrato.Id
        });
    }

    // Solo Admin puede eliminar contratos.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var contrato = _repository.ObtenerPorId(id);

        if (contrato == null)
            throw new KeyNotFoundException(
                "Contrato no encontrado.");

        _repository.Eliminar(contrato);

        return Ok(new
        {
            mensaje = "Contrato eliminado lógicamente."
        });
    }
}
