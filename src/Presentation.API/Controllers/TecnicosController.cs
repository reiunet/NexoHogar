using Microsoft.AspNetCore.Mvc;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly ITecnicoRepository _repository;

    public TecnicosController(ITecnicoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Tecnico tecnico)
    {
        _repository.Agregar(tecnico);
        return Ok(new { mensaje = "Técnico agregado", id = tecnico.Id });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var tecnico = _repository.ObtenerPorId(id);
        if (tecnico == null) 
            throw new KeyNotFoundException("Técnico no encontrado.");

        _repository.Eliminar(tecnico);
        return Ok(new { mensaje = "Técnico eliminado lógicamente." });
    }
}