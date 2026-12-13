
using Core.Application.DTOs.Auth;

namespace Core.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default);
}
