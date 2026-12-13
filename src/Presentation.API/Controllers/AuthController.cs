
using Core.Application.DTOs.Auth;
using Core.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto loginDto,
        CancellationToken cancellationToken)
    {
        var resultado = await _authService.LoginAsync(
            loginDto,
            cancellationToken);

        if (resultado == null)
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas o usuario inactivo."
            });
        }

        return Ok(resultado);
    }
}
