
using Microsoft.EntityFrameworkCore;
using Core.Domain.Entities;
using Core.Application.Interfaces;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly NexoHogarDbContext _context;

    public UsuarioRepository(NexoHogarDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorUsernameOEmailAsync(
        string identificador,
        CancellationToken cancellationToken = default)
    {
        string valorNormalizado = identificador.Trim().ToLower();

        return await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Username.ToLower() == valorNormalizado ||
                     u.Email.ToLower() == valorNormalizado,
                cancellationToken
            );
    }
}
