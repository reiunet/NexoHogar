
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Application.Interfaces;

namespace Infrastructure.Persistence;

public class UsuarioSeeder
{
    private readonly NexoHogarDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;

    public UsuarioSeeder(
        NexoHogarDbContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        await CrearUsuarioSiNoExisteAsync(
            "Admin", RolUsuario.Admin, cancellationToken);

        await CrearUsuarioSiNoExisteAsync(
            "Employee", RolUsuario.Employee, cancellationToken);
    }

    private async Task CrearUsuarioSiNoExisteAsync(
        string prefijo,
        RolUsuario rol,
        CancellationToken cancellationToken)
    {
        string username = ObtenerConfiguracion(
            $"SeedUsers:{prefijo}:Username").Trim();

        string email = ObtenerConfiguracion(
            $"SeedUsers:{prefijo}:Email").Trim().ToLowerInvariant();

        string password = ObtenerConfiguracion(
            $"SeedUsers:{prefijo}:Password");

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException(
                $"El username o email de {prefijo} no puede estar vacío.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"La contraseña de {prefijo} no puede estar vacía.");
        }

        var existente = await _context.Usuarios
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                u => u.Username.ToLower() == username.ToLower() ||
                     u.Email.ToLower() == email,
                cancellationToken);

        if (existente != null)
        {
            bool mismaCuenta =
                existente.Username.Equals(
                    username, StringComparison.OrdinalIgnoreCase) &&
                existente.Email.Equals(
                    email, StringComparison.OrdinalIgnoreCase);

            if (!mismaCuenta || existente.Rol != rol)
            {
                throw new InvalidOperationException(
                    $"Conflicto con una cuenta existente para el rol {rol}.");
            }

            return;
        }

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = _passwordHasher.HashPassword(password),
            Rol = rol,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private string ObtenerConfiguracion(string clave)
    {
        var valor = _configuration[clave];

        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new InvalidOperationException(
                $"Falta configurar el parámetro: {clave}");
        }

        return valor;
    }
}
