using Microsoft.AspNetCore.Mvc;
using Core.Application.Interfaces;
using Core.Application.Services;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdenesServicioController : ControllerBase
{
    private readonly IOrdenServicioRepository _repository;
    private readonly OrdenServicioValidator _validator;

    public OrdenesServicioController(IOrdenServicioRepository repository, OrdenServicioValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    [HttpGet]
    public IActionResult Get() => Ok(_repository.ObtenerTodos());

    [HttpPost]
    public IActionResult Post([FromBody] OrdenServicio orden)
    {
        // Validaciones de negocio antes de guardar
        _validator.ValidarContratoVigente(orden.ContratoId);
        _validator.ValidarSolapamiento(orden.CuadrillaId, orden.FechaInicioProgramada, orden.FechaFinProgramada);

        _repository.Agregar(orden);
        return Ok(new { mensaje = "Orden de servicio creada", id = orden.Id });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var orden = _repository.ObtenerPorId(id);
        if (orden == null) throw new KeyNotFoundException("Orden no encontrada.");
        _repository.Eliminar(orden);
        return Ok(new { mensaje = "Orden eliminada lógicamente." });
    }
}