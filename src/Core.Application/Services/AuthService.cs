
using Core.Application.DTOs.Auth;
using Core.Application.Interfaces;

namespace Core.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto?> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(loginDto.Identificador) ||
            string.IsNullOrWhiteSpace(loginDto.Password))
        {
            return null;
        }

        var usuario = await _usuarioRepository
            .ObtenerPorUsernameOEmailAsync(
                loginDto.Identificador,
                cancellationToken);

        if (usuario == null || !usuario.IsActive || usuario.IsDeleted)
        {
            return null;
        }

        bool passwordValido = _passwordHasher.VerifyPassword(
            loginDto.Password,
            usuario.PasswordHash);

        if (!passwordValido)
        {
            return null;
        }

        string token = _jwtService.GenerarToken(usuario);

        return new AuthResponseDto
        {
            Token = token,
            Username = usuario.Username,
            Email = usuario.Email,
            Rol = usuario.Rol.ToString()
        };
    }
}
