
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CuadrillasController : ControllerBase
{
    private readonly ICuadrillaRepository _repository;

    public CuadrillasController(ICuadrillaRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar cuadrillas.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Solo Admin puede registrar cuadrillas.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Post([FromBody] Cuadrilla cuadrilla)
    {
        _repository.Agregar(cuadrilla);

        return Ok(new
        {
            mensaje = "Cuadrilla agregada",
            id = cuadrilla.Id
        });
    }

    // Solo Admin puede eliminar cuadrillas.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var cuadrilla = _repository.ObtenerPorId(id);

        if (cuadrilla == null)
            throw new KeyNotFoundException(
                "Cuadrilla no encontrada.");

        _repository.Eliminar(cuadrilla);

        return Ok(new
        {
            mensaje = "Cuadrilla eliminada lógicamente."
        });
    }
}
