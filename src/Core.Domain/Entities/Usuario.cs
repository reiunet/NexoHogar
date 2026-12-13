
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public RolUsuario Rol { get; set; }

    public bool IsActive { get; set; } = true;
}
