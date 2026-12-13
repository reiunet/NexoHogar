using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Application.DTOs.Herramienta;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HerramientaController : ControllerBase
{
    private readonly IHerramientaRepository _repository;

    public HerramientaController(IHerramientaRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar herramientas.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Admin y Employee pueden registrar herramientas.
    [HttpPost]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Post([FromBody] CrearHerramientaDto dto)
    {
        var herramienta = new Herramienta
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Estado = dto.Estado
        };

        _repository.Agregar(herramienta);

        return Ok(new
        {
            mensaje = "Herramienta agregada correctamente.",
            id = herramienta.Id
        });
    }

    // Admin y Employee pueden actualizar herramientas.
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Put(Guid id, [FromBody] ActualizarHerramientaDto dto)
    {
        var herramienta = _repository.ObtenerPorId(id);

        if (herramienta == null)
            throw new KeyNotFoundException("Herramienta no encontrada.");

        herramienta.Codigo = dto.Codigo;
        herramienta.Nombre = dto.Nombre;
        herramienta.Estado = dto.Estado;

        _repository.Actualizar(herramienta);

        return Ok(new
        {
            mensaje = "Herramienta actualizada correctamente."
        });
    }

    // Solo Admin puede eliminar herramientas.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var herramienta = _repository.ObtenerPorId(id);

        if (herramienta == null)
            throw new KeyNotFoundException("Herramienta no encontrada.");

        _repository.Eliminar(herramienta);

        return Ok(new
        {
            mensaje = "Herramienta eliminada (Soft Delete)."
        });
    }
}