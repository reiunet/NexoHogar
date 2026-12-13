
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Core.Application.Interfaces;
using Core.Domain.Entities;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _repository;

    public ClientesController(IClienteRepository repository)
    {
        _repository = repository;
    }

    // Admin y Employee pueden consultar clientes.
    [HttpGet]
    [Authorize(Roles = "Admin,Employee")]
    public IActionResult Get()
    {
        return Ok(_repository.ObtenerTodos());
    }

    // Solo Admin puede registrar clientes.
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Post([FromBody] Cliente cliente)
    {
        _repository.Agregar(cliente);

        return Ok(new
        {
            mensaje = "Cliente agregado",
            id = cliente.Id
        });
    }

    // Endpoints de prueba para el middleware de excepciones.
    [HttpGet("error-404")]
    public IActionResult Forzar404()
    {
        throw new KeyNotFoundException(
            "El cliente no existe en la BD.");
    }

    [HttpGet("error-400")]
    public IActionResult Forzar400()
    {
        throw new InvalidOperationException(
            "Datos del cliente invalidos.");
    }

    [HttpGet("error-409")]
    public IActionResult Forzar409()
    {
        throw new Core.Domain.Exceptions.ConflictException(
            "Ya existe un cliente con ese ID.");
    }

    // Solo Admin puede eliminar clientes.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(Guid id)
    {
        var cliente = _repository.ObtenerPorId(id);

        if (cliente == null)
            throw new KeyNotFoundException(
                "Cliente no encontrado.");

        _repository.Eliminar(cliente);

        return Ok(new
        {
            mensaje = "Cliente eliminado (Soft Delete)."
        });
    }
}
