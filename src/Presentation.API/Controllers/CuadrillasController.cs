using Microsoft.AspNetCore.Mvc;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuadrillasController : ControllerBase
{
    private readonly ICuadrillaRepository _repository;

    public CuadrillasController(ICuadrillaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_repository.ObtenerTodos());

    [HttpPost]
    public IActionResult Post([FromBody] Cuadrilla cuadrilla)
    {
        _repository.Agregar(cuadrilla);
        return Ok(new { mensaje = "Cuadrilla agregada", id = cuadrilla.Id });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var cuadrilla = _repository.ObtenerPorId(id);
        if (cuadrilla == null) throw new KeyNotFoundException("Cuadrilla no encontrada.");
        _repository.Eliminar(cuadrilla);
        return Ok(new { mensaje = "Cuadrilla eliminada lógicamente." });
    }
}