
using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorUsernameOEmailAsync(
        string identificador,
        CancellationToken cancellationToken = default
    );
}
