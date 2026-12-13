
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TecnicosController : ControllerBase
{
    private readonly ITecnicoRepository _repository;

    public TecnicosController(ITecnicoRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar técnicos.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Solo Admin puede registrar técnicos.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Post([FromBody] Tecnico tecnico)
    {
        _repository.Agregar(tecnico);

        return Ok(new
        {
            mensaje = "Técnico agregado",
            id = tecnico.Id
        });
    }

    // Solo Admin puede eliminar técnicos.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var tecnico = _repository.ObtenerPorId(id);

        if (tecnico == null)
            throw new KeyNotFoundException(
                "Técnico no encontrado.");

        _repository.Eliminar(tecnico);

        return Ok(new
        {
            mensaje = "Técnico eliminado lógicamente."
        });
    }
}
