using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Application.DTOs.Material;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialController : ControllerBase
{
    private readonly IMaterialRepository _repository;

    public MaterialController(IMaterialRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar materiales.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Admin y Employee pueden registrar materiales.
    [HttpPost]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Post([FromBody] CrearMaterialDto dto)
    {
        var material = new Material
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Stock = dto.Stock,
            PrecioUnitario = dto.PrecioUnitario
        };

        _repository.Agregar(material);

        return Ok(new
        {
            mensaje = "Material agregado correctamente.",
            id = material.Id
        });
    }

    // Admin y Employee pueden actualizar materiales.
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Put(Guid id, [FromBody] ActualizarMaterialDto dto)
    {
        var material = _repository.ObtenerPorId(id);

        if (material == null)
            throw new KeyNotFoundException("Material no encontrado.");

        material.Codigo = dto.Codigo;
        material.Nombre = dto.Nombre;
        material.Stock = dto.Stock;
        material.PrecioUnitario = dto.PrecioUnitario;

        _repository.Actualizar(material);

        return Ok(new
        {
            mensaje = "Material actualizado correctamente."
        });
    }

    // Solo Admin puede eliminar materiales.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var material = _repository.ObtenerPorId(id);

        if (material == null)
            throw new KeyNotFoundException("Material no encontrado.");

        _repository.Eliminar(material);

        return Ok(new
        {
            mensaje = "Material eliminado (Soft Delete)."
        });
    }
}