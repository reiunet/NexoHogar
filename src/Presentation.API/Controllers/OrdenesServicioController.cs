
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Application.Services;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdenesServicioController : ControllerBase
{
    private readonly IOrdenServicioRepository _repository;
    private readonly OrdenServicioValidator _validator;

    public OrdenesServicioController(
        IOrdenServicioRepository repository,
        OrdenServicioValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    // Admin y Employee pueden consultar órdenes.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Admin y Employee pueden registrar órdenes.
    [HttpPost]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Post([FromBody] OrdenServicio orden)
    {
        // Validaciones de negocio antes de guardar.
        _validator.ValidarContratoVigente(orden.ContratoId);

        _validator.ValidarSolapamiento(
            orden.CuadrillaId,
            orden.FechaInicioProgramada,
            orden.FechaFinProgramada);

        _repository.Agregar(orden);

        return Ok(new
        {
            mensaje = "Orden de servicio creada",
            id = orden.Id
        });
    }

    // Solo Admin puede eliminar órdenes.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var orden = _repository.ObtenerPorId(id);

        if (orden == null)
            throw new KeyNotFoundException("Orden no encontrada.");

        _repository.Eliminar(orden);

        return Ok(new
        {
            mensaje = "Orden eliminada lógicamente."
        });
    }
}
