using Microsoft.AspNetCore.Mvc;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _repository;

    // Inyeccion de Dependencias
    public ClientesController(IClienteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Cliente cliente)
    {
        _repository.Agregar(cliente);
        return Ok(new { mensaje = "Cliente agregado", id = cliente.Id });
    }

    // Endpoints:
    [HttpGet("error-404")]
    public IActionResult Forzar404()
    {
        throw new KeyNotFoundException("El cliente no existe en la BD.");
    }

    [HttpGet("error-400")]
    public IActionResult Forzar400()
    {
        throw new InvalidOperationException("Datos del cliente invalidos.");
    }

    [HttpGet("error-409")]
    public IActionResult Forzar409()
    {
        throw new Core.Domain.Exceptions.ConflictException("Ya existe un cliente con ese ID.");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var cliente = _repository.ObtenerPorId(id);
        if (cliente == null) 
            throw new KeyNotFoundException("Cliente no encontrado.");

        _repository.Eliminar(cliente);
        return Ok(new { mensaje = "Cliente eliminado (Soft Delete)." });
    }
}